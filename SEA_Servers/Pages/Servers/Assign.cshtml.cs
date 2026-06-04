// File: Pages/Servers/Assign.cshtml.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SEA_Servers.Models;
using System.Security.Claims;

namespace SEA_Servers.Pages.Servers
{
    [Authorize]
    public class AssignModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AssignModel> _logger;

        public AssignModel(ApplicationDbContext context, ILogger<AssignModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var userEmail = GetUserEmail();
            if (string.IsNullOrEmpty(userEmail))
            {
                SetFallbackTeamInfo();
                return Page();
            }

            try
            {
                var teamInfo = await (
                    from sec in _context.Sections
                    join dir in _context.Directors on sec.DirId equals dir.DirId into dirGroup
                    from dir in dirGroup.DefaultIfEmpty()
                    where
                        (!string.IsNullOrEmpty(sec.SectionEmail) &&
                         EF.Functions.Like(sec.SectionEmail, $"%{userEmail}%"))
                        ||
                        (dir != null &&
                         !string.IsNullOrEmpty(dir.DirEmail) &&
                         EF.Functions.Like(dir.DirEmail, $"%{userEmail}%"))
                        ||
                        _context.SectionDelegates.Any(sd =>
                            sd.SectionId == sec.SectionId &&
                            !string.IsNullOrEmpty(sd.DelegateEmail) &&
                            EF.Functions.Like(sd.DelegateEmail, $"%{userEmail}%"))
                    orderby dir != null ? dir.DeptCode : "", dir != null ? dir.DirName : "", sec.SectionName
                    select new
                    {
                        GD = dir != null ? dir.DeptCode : "N/A",
                        DIR = dir != null ? dir.DirName : "N/A",
                        SM = sec.SectionName ?? "N/A"
                    }
                ).FirstOrDefaultAsync();

                if (teamInfo != null)
                {
                    ViewData["UserGD"] = teamInfo.GD;
                    ViewData["UserDIR"] = teamInfo.DIR;
                    ViewData["UserSM"] = teamInfo.SM;
                }
                else
                {
                    _logger.LogWarning("No team found for {Email}. Using fallback.", userEmail);
                    SetFallbackTeamInfo();
                }

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnGetAsync");
                SetFallbackTeamInfo();
                return Page();
            }
        }
        public async Task<IActionResult> OnGetUnassignedServersAsync()
        {
            var servers = await _context.SEAServers
                .Where(s => s.SectionId == null)
                .Select(s => new UnassignedServerDto
                {
                    Id = s.Id,
                    SEA_IP = s.SEA_IP ?? "",
                    SEA_APPLICATIONS = s.SEA_APPLICATIONS ?? "",
                    SEA_USERS = s.SEA_USERS ?? "",
                    SEA_APPDB = s.SEA_APPDB ?? "",
                    SEA_COMMENT = s.SEA_COMMENT ?? "",
                    ServerType = s.ServerType ?? "",
                    CreatedDate = s.CreatedDate.ToString("yyyy-MM-dd HH:mm"),
                    ModifiedDate = s.ModifiedDate.ToString("yyyy-MM-dd HH:mm"),
                    ConfirmDismantled = s.ConfirmDismantled,
                    ConfirmInactive = s.ConfirmInactive
                })
                .ToListAsync();

            return new JsonResult(new { data = servers });
        }

        //private async Task<bool> HasAccessToServer(int serverId, string userEmail)
        //{
        //    return await _context.SEAServers
        //        .Include(s => s.Section)
        //            .ThenInclude(sec => sec.Director)
        //        .Where(s => s.Id == serverId)
        //        .AnyAsync(s =>
        //            // User is SM
        //            (s.Section.SectionEmail != null &&
        //             s.Section.SectionEmail.Trim().ToLower() == userEmail)
        //            ||
        //            // User is DIR
        //            (s.Section.Director != null &&
        //             s.Section.Director.DirEmail != null &&
        //             s.Section.Director.DirEmail.Trim().ToLower() == userEmail)
        //            ||
        //            // User is Delegate
        //            _context.SectionDelegates.Any(sd =>
        //                sd.SectionId == s.Section.SectionId &&
        //                sd.DelegateEmail != null &&
        //                sd.DelegateEmail.Trim().ToLower() == userEmail)
        //        );
        //}
        public async Task<IActionResult> OnPostAssignServerAsync([FromBody] AssignServerRequest request)
        {
            if (request?.ServerId == null)
                return new JsonResult(new { success = false, error = "Server ID is required" });

            var userEmail = GetUserEmail();
            if (string.IsNullOrEmpty(userEmail))
                return new JsonResult(new { success = false, error = "User email not found" });

            try
            {
                _logger.LogInformation("Assigning server {ServerId} for user '{Email}'", request.ServerId, userEmail);

                // ?? Use raw SQL with LIKE for robust matching
                var sectionId = await _context.Sections
                    .FromSqlRaw(@"
                SELECT TOP 1 s.SectionId
                FROM Sections s
                LEFT JOIN Directors d ON s.DirId = d.DirId
                LEFT JOIN SectionDelegates sd ON s.SectionId = sd.SectionId
                WHERE 
                    (sd.DelegateEmail IS NOT NULL AND LOWER(LTRIM(RTRIM(sd.DelegateEmail))) LIKE '%' + LOWER(LTRIM(RTRIM(@email))) + '%')
                    OR
                    (s.SectionEmail IS NOT NULL AND LOWER(LTRIM(RTRIM(s.SectionEmail))) LIKE '%' + LOWER(LTRIM(RTRIM(@email))) + '%')
                    OR
                    (d.DirEmail IS NOT NULL AND LOWER(LTRIM(RTRIM(d.DirEmail))) LIKE '%' + LOWER(LTRIM(RTRIM(@email))) + '%')
                ", new SqlParameter("@email", userEmail))
                    .Select(s => s.SectionId)
                    .FirstOrDefaultAsync();

                if (sectionId == 0)
                {
                    _logger.LogWarning("No section found for '{Email}'", userEmail);
                    return new JsonResult(new
                    {
                        success = false,
                        error = $"You are not assigned to any section. Your email '{userEmail}' was not found in the system."
                    });
                }

                var server = await _context.SEAServers.FindAsync(request.ServerId);
                if (server == null || server.SectionId != null)
                    return new JsonResult(new { success = false, error = "Server not found or already assigned" });

                // ? Assign
                server.SectionId = sectionId;
                server.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Server {Id} assigned to Section {SectionId}", server.Id, sectionId);

                var sectionName = await _context.Sections
                    .Where(s => s.SectionId == sectionId)
                    .Select(s => s.SectionName)
                    .FirstOrDefaultAsync() ?? "Unknown";

                return new JsonResult(new
                {
                    success = true,
                    message = $"Server {server.SEA_IP} assigned to '{sectionName}'"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to assign server {Id}", request.ServerId);
                return new JsonResult(new
                {
                    success = false,
                    error = "Assignment failed: " + ex.Message
                });
            }
        }
        private string? GetUserEmail()
        {
            var email = User.FindFirst(c => c.Type.Contains("email", StringComparison.OrdinalIgnoreCase))?.Value;
            if (string.IsNullOrEmpty(email))
                return null;

            email = email.Trim().ToLower(); // Only in memory
            _logger.LogInformation("User email: '{Email}'", email);
            return email;
        }

        private void SetFallbackTeamInfo()
        {
            var name = User.Identity?.Name?.Split('@')[0] ?? "User";
            ViewData["UserGD"] = $"GD-{name}";
            ViewData["UserDIR"] = $"DIR-{name}";
            ViewData["UserSM"] = name;
        }
    }

    public class AssignServerRequest
    {
        public int ServerId { get; set; }
        public int? SectionId { get; set; }
    }
}