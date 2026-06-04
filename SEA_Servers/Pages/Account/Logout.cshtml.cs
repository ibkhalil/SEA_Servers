using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
// Add logger if needed
// using Microsoft.Extensions.Logging;

namespace SEA_Servers.Pages.Account
{
    public class LogoutModel : PageModel
    {
        // private readonly ILogger<LogoutModel> _logger;
        // public LogoutModel(ILogger<LogoutModel> logger) // If using logger
        // {
        //     _logger = logger;
        // }

        public async Task<IActionResult> OnGet()
        {
            // Log the attempt if using logger
            // _logger.LogInformation("User '{User}' requested logout.", User?.Identity?.Name ?? "Anonymous");

            // Perform the sign-out operation - this clears the authentication cookie
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); // Specify scheme if needed, or just SignOutAsync() for all

            // Redirect to the home page or login page after successful logout
            // This is the server-side redirect, which is generally more reliable.
            return RedirectToPage("/Index"); // Or "/Account/Login"

            // If you *want* to stay on the Logout page and show the message,
            // you can just return Page(); after signing out.
            // However, the typical behavior is to redirect.
            // return Page();
        }

        // Optionally, handle POST if your link/button uses method="post"
        public async Task<IActionResult> OnPost()
        {
            await HttpContext.SignOutAsync();
            return RedirectToPage("/Index"); // Or "/Account/Login"
        }
    }
}