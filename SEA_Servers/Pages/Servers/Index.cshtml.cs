using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SEA_Servers.Models;
using System.Security.Claims;

namespace SEA_Servers.Pages.Servers
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ApplicationDbContext context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult OnGet() => Page();

        // Get servers data (only those with SectionId != null and user has access)
        public async Task<IActionResult> OnGetServersAsync()
        {
            try
            {
                var userEmail = GetUserEmail();
                if (string.IsNullOrEmpty(userEmail))
                {
                    return new JsonResult(new { data = new List<object>() });
                }

                var accessibleSectionIds = await GetAccessibleSectionIds(userEmail);
                if (!accessibleSectionIds.Any())
                {
                    return new JsonResult(new { data = new List<object>() });
                }

                var servers = await _context.SEAServers
                    .Where(s => s.SectionId != null && accessibleSectionIds.Contains(s.SectionId.Value))
                    .Include(s => s.Section)
                        .ThenInclude(sec => sec!.Director)
                    .Select(s => new
                    {
                        id = s.Id,
                        seaIp = s.SEA_IP ?? "",
                        applications = s.SEA_APPLICATIONS ?? "",
                        gd = s.Section!.Director!.DeptCode ?? "",
                        dir = s.Section.Director.DirName ?? "",
                        sm = s.Section.SectionName ?? "",
                        modifiedDate = s.ModifiedDate.ToString("yyyy-MM-dd HH:mm"),
                        dismantled = s.ConfirmDismantled,
                        inactive = s.ConfirmInactive
                    })
                    .OrderBy(s => s.id)
                    .ToListAsync();

                return new JsonResult(new { data = servers });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading servers");
                return new JsonResult(new { data = new List<object>() });
            }
        }

        // Update server status (Dismantled / Inactive)
        public async Task<IActionResult> OnPostUpdateStatusAsync(int id, string statusType, bool value)
        {
            try
            {
                _logger.LogInformation("Updating server {Id}: {StatusType} = {Value}", id, statusType, value);

                var userEmail = GetUserEmail();
                if (string.IsNullOrEmpty(userEmail))
                {
                    return new JsonResult(new { success = false, message = "Not authenticated" });
                }

                var server = await _context.SEAServers.FindAsync(id);
                if (server == null)
                {
                    return new JsonResult(new { success = false, message = "Server not found" });
                }

                if (!await HasAccessToServer(id, userEmail))
                {
                    return new JsonResult(new { success = false, message = "Access denied" });
                }

                if (statusType == "dismantled")
                {
                    server.ConfirmDismantled = value;
                }
                else if (statusType == "inactive")
                {
                    server.ConfirmInactive = value;
                }
                else
                {
                    return new JsonResult(new { success = false, message = "Invalid status type" });
                }

                server.ModifiedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return new JsonResult(new
                {
                    success = true,
                    message = "Status updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating server {Id}", id);
                return new JsonResult(new { success = false, message = "Update failed: " + ex.Message });
            }
        }

        public async Task<IActionResult> OnPostMoveAsync(int id)
        {
            try
            {
                _logger.LogInformation("Moving server {Id} (setting SectionId to null)", id);

                var userEmail = GetUserEmail();
                if (string.IsNullOrEmpty(userEmail))
                {
                    return new JsonResult(new { success = false, message = "Not authenticated" });
                }

                var server = await _context.SEAServers.FindAsync(id);
                if (server == null)
                {
                    return new JsonResult(new { success = false, message = "Server not found" });
                }

                if (!await HasAccessToServer(id, userEmail))
                {
                    return new JsonResult(new { success = false, message = "Access denied" });
                }

                // ✅ Set SectionId to null
                server.SectionId = null;
                server.ModifiedDate = DateTime.UtcNow;

                _context.SEAServers.Update(server);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Server {Id} moved successfully (SectionId set to null)", id);

                return new JsonResult(new
                {
                    success = true,
                    message = "Server moved successfully (SectionId set to null)"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moving server {Id}", id);
                return new JsonResult(new { success = false, message = "Move failed: " + ex.Message });
            }
        }

        // Helper: Get user email
        private string? GetUserEmail()
        {
            return User.FindFirst(c => c.Type.Contains("email", StringComparison.OrdinalIgnoreCase))?.Value?.Trim().ToLowerInvariant();
        }

        // Helper: Get accessible section IDs
        private async Task<List<int>> GetAccessibleSectionIds(string userEmail)
        {
            return await _context.Sections
                .Where(sec =>
                    (sec.SectionEmail != null && sec.SectionEmail.Trim().ToLower() == userEmail) ||
                    (sec.Director != null && sec.Director.DirEmail != null && sec.Director.DirEmail.Trim().ToLower() == userEmail) ||
                    _context.SectionDelegates.Any(sd =>
                        sd.SectionId == sec.SectionId &&
                        sd.DelegateEmail != null &&
                        sd.DelegateEmail.Trim().ToLower() == userEmail)
                )
                .Select(sec => sec.SectionId)
                .ToListAsync();
        }

        // Helper: Check if user has access to server
        private async Task<bool> HasAccessToServer(int serverId, string userEmail)
        {
            var server = await _context.SEAServers
                .Include(s => s.Section)
                    .ThenInclude(sec => sec!.Director)
                .FirstOrDefaultAsync(s => s.Id == serverId);

            if (server?.Section == null) return false;

            var section = server.Section;

            return section.Director?.DirEmail?.Trim().ToLower() == userEmail ||
                   section.SectionEmail?.Trim().ToLower() == userEmail ||
                   await _context.SectionDelegates.AnyAsync(sd =>
                       sd.SectionId == section.SectionId &&
                       sd.DelegateEmail!.Trim().ToLower() == userEmail);
        }
    }
}