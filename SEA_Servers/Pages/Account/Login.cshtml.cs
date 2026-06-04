using System.DirectoryServices; // Add these using statements
using System.DirectoryServices.AccountManagement;
using System.Runtime.Versioning; // For SupportedOSPlatform attribute
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // For IConfiguration
using Microsoft.Extensions.Logging; // For ILogger
using SEA_Servers.Models;

namespace SEA_Servers.Pages.Account // Corrected namespace
{
    [SupportedOSPlatform("windows")]
    public class LoginModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LoginModel> _logger;
        private readonly IConfiguration _configuration;

        // Constructor - inject required services
        public LoginModel(ILogger<LoginModel> logger, IConfiguration configuration, ApplicationDbContext context)
        {
            _logger = logger;
            _configuration = configuration;
            _context = context;
        }

        // Bind properties for the form inputs
        [BindProperty]
        public string Username { get; set; } = string.Empty; // Initialize to avoid null

        [BindProperty]
        public string Password { get; set; } = string.Empty; // Initialize to avoid null

        // Properties for displaying messages (consider using ModelState.AddModelError for errors instead)
        public string ErrorMessage { get; set; } = string.Empty;
        public string AlertMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            // Clear messages on initial GET
            ErrorMessage = string.Empty;
            AlertMessage = string.Empty;
        }

        public async Task<IActionResult> OnPostAsync() // Make it async consistently
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Username and password are required.";
                AlertMessage = "Please enter both username and password.";
                return Page();
            }

            // Get domain from configuration (e.g., appsettings.json)
            // Add "LdapSettings": { "Domain": "stc.corp" } to your appsettings.json
            var domain = _configuration.GetValue<string>("LdapSettings:Domain") ?? "stc.corp";
            _logger.LogInformation("Attempting LDAP login for user: {Username} on domain: {Domain}", Username, domain);

            // Construct domain username if not already in domain\user or user@domain format
            string domainUsername = Username.Contains("\\") || Username.Contains("@")
                ? Username
                : $"{domain}\\{Username}"; // Use domain from config

            // Extract sAMAccountName for AD lookup
            string samAccountName = Username.Contains("\\")
                ? Username.Split('\\')[1]
                : Username.Contains("@")
                    ? Username.Split('@')[0]
                    : Username;

            // --- LDAP Authentication ---
            if (!ValidateUser(domain, domainUsername, Password))
            {
                _logger.LogWarning("LDAP authentication failed for user: {Username}", Username);
                ErrorMessage = "Invalid username or password.";
                AlertMessage = "Login failed. Please check your credentials.";
                return Page();
            }
            _logger.LogInformation("LDAP authentication successful for user: {Username}", Username);

            // --- Fetch User Details from AD ---
            var userInfo = GetUserDetails(domain, samAccountName);
            if (userInfo == null)
            {
                _logger.LogError("Failed to retrieve user details from AD for: {SamAccountName}", samAccountName);
                ErrorMessage = "User found, but could not retrieve details.";
                AlertMessage = "Login succeeded, but user information could not be loaded.";
                return Page();
            }
            _logger.LogInformation("Retrieved user details from AD for: {SamAccountName}", samAccountName);

            // --- START: Save/Update User in Database ---
            try
            {
                var currentUserEmail = userInfo.Email?.Trim();
                if (!string.IsNullOrEmpty(currentUserEmail))
                {
                    // 1. Try to find the user in the local database
                    var localUser = await _context.Users
                        .FirstOrDefaultAsync(u => u.UserEmail == currentUserEmail);

                    if (localUser == null)
                    {
                        // 2a. User not found: Create a new user record
                        localUser = new Users
                        {
                            UserEmail = currentUserEmail,
                            FullName = userInfo.DisplayName,
                            PhotoBase64 = userInfo.PhotoBase64, // Store the base64 data URL
                            PhotoSource = "LDAP", // Indicate the source
                            LastUpdated = DateTime.UtcNow,
                            // Initialize login tracking fields
                            LastLoginTime = DateTime.UtcNow,
                            LoginCount = 1
                        };
                        _context.Users.Add(localUser);
                        _logger.LogInformation("Created new local user record for: {Email}", currentUserEmail);
                    }
                    else
                    {
                        // 2b. User found: Update existing record
                        localUser.FullName = userInfo.DisplayName ?? localUser.FullName;
                        // Consider if you always want to update the photo or only if it's missing/older
                        if (!string.IsNullOrEmpty(userInfo.PhotoBase64))
                        {
                            localUser.PhotoBase64 = userInfo.PhotoBase64;
                            localUser.PhotoSource = "LDAP";
                        }
                        localUser.LastUpdated = DateTime.UtcNow;
                        // Update login tracking fields
                        localUser.LastLoginTime = DateTime.UtcNow;
                        localUser.LoginCount += 1; // Increment login count

                        _context.Users.Update(localUser);
                        _logger.LogInformation("Updated local user record for: {Email}", currentUserEmail);
                    }

                    // 3. Save changes to the database
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Saved user login details for: {Email}", currentUserEmail);
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't necessarily stop the login process
                _logger.LogError(ex, "Error saving/updating user login details for: {Email}", userInfo.Email);
            }
            // --- END: Save/Update User in Database ---

            // --- Create Claims Principal ---
            // IMPORTANT: Don't store large data like photos in claims/cookies!
            // Claims are sent with every request and have size limits
            var claims = new List<Claim>
            {
                // Use NameIdentifier for the unique user ID (SamAccountName is common for AD)
                new Claim(ClaimTypes.NameIdentifier, userInfo.SamAccountName ?? Username),
                // Use Name for display name
                new Claim(ClaimTypes.Name, userInfo.DisplayName ?? Username),
                // Use Email claim
                new Claim(ClaimTypes.Email, userInfo.Email ?? "")
                // REMOVED: UserPhoto claim - retrieve from database instead when needed
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                // Configure cookie settings to prevent it from growing too large
                IsPersistent = false, // Session cookie by default
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8), // 8 hour expiration
                AllowRefresh = true
            };

            // --- Sign In the User ---
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

            _logger.LogInformation("User {Username} logged in successfully via LDAP.", Username);
            TempData["SuccessMessage"] = "Login successful!";

            // Redirect to the main page after successful login
            return RedirectToPage("/Servers/Index");
        }

        // --- LDAP Helper Methods ---

        [SupportedOSPlatform("windows")]
        private bool ValidateUser(string domain, string username, string password)
        {
            try
            {
                // Using 'domain' in PrincipalContext constructor attempts to connect to that domain's DC
                using (var context = new PrincipalContext(ContextType.Domain, domain))
                {
                    bool isValid = context.ValidateCredentials(username, password);
                    _logger.LogDebug("LDAP ValidateCredentials for {Username} returned: {IsValid}", username, isValid);
                    return isValid;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LDAP validation error for user {Username} on domain {Domain}", username, domain);
                return false;
            }
        }

        // Class to hold user info fetched from AD
        private class UserInfo
        {
            public string? SamAccountName { get; set; }
            public string? DisplayName { get; set; }
            public string? Email { get; set; }
            public string? PhotoBase64 { get; set; } // Should be data:image/jpeg;base64,...
        }

        [SupportedOSPlatform("windows")]
        private UserInfo? GetUserDetails(string domain, string samAccountName)
        {
            try
            {
                // 1. Use PrincipalContext and UserPrincipal for basic info
                using (var context = new PrincipalContext(ContextType.Domain, domain))
                using (var user = UserPrincipal.FindByIdentity(context, IdentityType.SamAccountName, samAccountName))
                {
                    if (user == null)
                    {
                        _logger.LogWarning("UserPrincipal.FindByIdentity returned null for sAMAccountName: {SamAccountName}", samAccountName);
                        return null;
                    }

                    // 2. Use DirectorySearcher for additional attributes like thumbnailPhoto
                    // Connect to the domain's default naming context
                    using (var rootEntry = new DirectoryEntry($"LDAP://{domain}"))
                    using (var searcher = new DirectorySearcher(rootEntry)) // Search from root
                    {
                        // Search filter for the specific user
                        searcher.Filter = $"(&(objectClass=user)(sAMAccountName={samAccountName}))";
                        // Specify which properties to load
                        searcher.PropertiesToLoad.Add("sAMAccountName"); // Redundant but explicit
                        searcher.PropertiesToLoad.Add("mail");
                        searcher.PropertiesToLoad.Add("displayName");
                        searcher.PropertiesToLoad.Add("givenName"); // Fallback for display name
                        searcher.PropertiesToLoad.Add("thumbnailPhoto");

                        var result = searcher.FindOne();
                        if (result == null)
                        {
                            _logger.LogWarning("DirectorySearcher.FindOne returned null for sAMAccountName: {SamAccountName}", samAccountName);
                            return null; // Shouldn't happen if UserPrincipal found it, but check anyway
                        }

                        var info = new UserInfo
                        {
                            SamAccountName = GetValueFromResult(result, "sAMAccountName") ?? user.SamAccountName,
                            // Prefer displayName, fallback to givenName, then SamAccountName
                            DisplayName = GetValueFromResult(result, "displayName") ??
                                          GetValueFromResult(result, "givenName") ??
                                          user.DisplayName ??
                                          samAccountName,
                            // Prefer mail attribute
                            Email = GetValueFromResult(result, "mail") ?? user.EmailAddress ?? ""
                        };

                        // Get photo - safe access with null checks
                        if (result.Properties["thumbnailPhoto"]?.Count > 0)
                        {
                            try
                            {
                                byte[]? photo = result.Properties["thumbnailPhoto"][0] as byte[];
                                if (photo != null && photo.Length > 0)
                                {
                                    // Encode as data URL
                                    info.PhotoBase64 = "data:image/jpeg;base64," + Convert.ToBase64String(photo);
                                }
                                else
                                {
                                    info.PhotoBase64 = ""; // Explicitly set empty if photo data is invalid
                                }
                            }
                            catch (Exception photoEx)
                            {
                                _logger.LogError(photoEx, "Error processing thumbnailPhoto for user {SamAccountName}", samAccountName);
                                info.PhotoBase64 = ""; // Set empty on error
                            }
                        }
                        else
                        {
                            // No photo found in AD
                            info.PhotoBase64 = ""; // Or set a default path if you have one: "/images/default-user.png"
                        }

                        return info;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user details from AD for sAMAccountName: {SamAccountName}", samAccountName);
                return null;
            }
        }

        // Helper to safely get a string value from a SearchResult
        [SupportedOSPlatform("windows")]
        private string? GetValueFromResult(SearchResult result, string propertyName)
        {
            if (result.Properties.Contains(propertyName) && result.Properties[propertyName]?.Count > 0)
            {
                return result.Properties[propertyName][0]?.ToString();
            }
            return null;
        }
    }
}