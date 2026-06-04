// File: Pages/Servers/Create.cshtml.cs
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
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CreateModel> _logger;

        [BindProperty]
        public SEAServerDto SEAServerDto { get; set; } = new();

        public string? errorMessage { get; set; }
        public string? successMessage { get; set; }

        public CreateModel(ApplicationDbContext context, ILogger<CreateModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            _logger.LogInformation("OnGet called for Create page.");

            var userEmail = GetUserEmail();
            _logger.LogInformation("Raw Email Claim: '{Email}'", userEmail ?? "NULL");

            if (string.IsNullOrEmpty(userEmail))
            {
                errorMessage = "User email claim is missing. Please log in again.";
                _logger.LogWarning("User email claim is null or empty.");
                return Page();
            }

            var normalizedEmail = userEmail.Trim().ToLower();
            _logger.LogInformation("Normalized User Email: '{Email}'", normalizedEmail);

            try
            {
                // Find user's section based on Director, SM, or Delegate email
                var userSection = await _context.Sections
                    .Include(s => s.Director)
                    .Include(s => s.SectionDelegates)
                    .Where(s => (
                        (s.Director != null &&
                         s.Director.DirEmail != null &&
                         s.Director.DirEmail.Trim().ToLower() == normalizedEmail)
                        ||
                        (s.SectionEmail != null &&
                         s.SectionEmail.Trim().ToLower() == normalizedEmail)
                        ||
                        s.SectionDelegates.Any(sd =>
                            sd.DelegateEmail != null &&
                            sd.DelegateEmail.Trim().ToLower() == normalizedEmail)
                    ))
                    .FirstOrDefaultAsync();

                if (userSection == null)
                {
                    _logger.LogWarning("No section found for user email '{Email}'", normalizedEmail);
                    errorMessage = "Your account is not associated with any team. Contact your administrator.";
                    return Page();
                }

                _logger.LogInformation("Found section '{Section}' for user '{Email}'", userSection.SectionName, normalizedEmail);

                // ? Populate DTO with derived values (for display only)
                SEAServerDto.SEA_GD = userSection.Director?.DeptCode ?? "";
                SEAServerDto.SEA_DIR = userSection.Director?.DirName ?? "";
                SEAServerDto.SEA_DIR_Email = userSection.Director?.DirEmail ?? "";
                SEAServerDto.SEA_SM = userSection.SectionName;
                SEAServerDto.SEA_SM_Email = userSection.SectionEmail ?? "";

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnGet for Create page");
                errorMessage = "An error occurred while loading the form.";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                errorMessage = "Please correct the errors in the form.";
                _logger.LogWarning("Model state is invalid.");
                return Page();
            }

            var userEmail = GetUserEmail();
            if (string.IsNullOrEmpty(userEmail))
            {
                errorMessage = "Authentication error: User email not found.";
                return Page();
            }

            var normalizedEmail = userEmail.Trim().ToLower();

            try
            {
                // ?? Find the user's section (same logic as OnGet)
                var userSection = await _context.Sections
                    .Include(s => s.Director)
                    .Include(s => s.SectionDelegates)
                    .Where(s => (
                        (s.Director != null &&
                         s.Director.DirEmail != null &&
                         s.Director.DirEmail.Trim().ToLower() == normalizedEmail)
                        ||
                        (s.SectionEmail != null &&
                         s.SectionEmail.Trim().ToLower() == normalizedEmail)
                        ||
                        s.SectionDelegates.Any(sd =>
                            sd.DelegateEmail != null &&
                            sd.DelegateEmail.Trim().ToLower() == normalizedEmail)
                    ))
                    .FirstOrDefaultAsync();

                if (userSection == null)
                {
                    _logger.LogWarning("No section found for user email '{Email}' during server creation", normalizedEmail);
                    errorMessage = "Your account is not associated with any team. Contact your administrator.";
                    return Page();
                }

                var newServer = new SEAServer
                {
                    // ? Set the SectionId
                    SectionId = userSection.SectionId,

                    // Real columns only
                    SEA_IP = SEAServerDto.SEA_IP.Trim(),
                    SEA_APPLICATIONS = SEAServerDto.SEA_APPLICATIONS?.Trim(),
                    SEA_USERS = SEAServerDto.SEA_USERS?.Trim(),
                    SEA_APPDB = SEAServerDto.SEA_APPDB?.Trim(),
                    SEA_COMMENT = SEAServerDto.SEA_COMMENT?.Trim(),
                    ServerType = SEAServerDto.ServerType?.Trim(),
                    ConfirmDismantled = SEAServerDto.ConfirmDismantled,
                    ConfirmInactive = SEAServerDto.ConfirmInactive,

                    // System fields
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow
                };

                _context.SEAServers.Add(newServer);
                await _context.SaveChangesAsync();

                _logger.LogInformation("New server created successfully with ID: {ServerId} for Section: {SectionName}",
                    newServer.Id, userSection.SectionName);
                TempData["SuccessMessage"] = "New server created successfully!";
                return RedirectToPage("/Servers/Index");
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error creating server: {IP}", SEAServerDto.SEA_IP);
                errorMessage = $"Database error: {dbEx.InnerException?.Message ?? dbEx.Message}";
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating server: {IP}", SEAServerDto.SEA_IP);
                errorMessage = "An unexpected error occurred. Please try again.";
                return Page();
            }
        }

        private string? GetUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value
                   ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value;
        }
    }
}