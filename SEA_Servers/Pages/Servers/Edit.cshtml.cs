using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SEA_Servers.Models;

namespace SEA_Servers.Pages.Servers
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public SEAServerDto SEAServerDto { get; set; } = new();

        public string? errorMessage { get; set; }
        public string? successMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (id == 0)
            {
                errorMessage = "Invalid server ID.";
                return Page();
            }

            var server = await _context.SEAServers
                .Include(s => s.Section)
                    .ThenInclude(sec => sec!.Director)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (server == null)
            {
                errorMessage = "Server not found.";
                return Page();
            }

            SEAServerDto = new SEAServerDto
            {
                Id = server.Id,
                SEA_IP = server.SEA_IP,
                SEA_APPLICATIONS = server.SEA_APPLICATIONS,
                SEA_USERS = server.SEA_USERS,
                SEA_APPDB = server.SEA_APPDB,
                SEA_COMMENT = server.SEA_COMMENT,
                //SEA_Delegate_Email = server.SEA_Delegate_Email,
                ServerType = server.ServerType,
                ConfirmDismantled = server.ConfirmDismantled,
                ConfirmInactive = server.ConfirmInactive,
                CreatedDate = server.CreatedDate,
                ModifiedDate = server.ModifiedDate,

                // ? For display only — not saved
                SEA_GD = server.Section?.Director?.DeptCode,
                SEA_DIR = server.Section?.Director?.DirName,
                SEA_DIR_Email = server.Section?.Director?.DirEmail,
                SEA_SM = server.Section?.SectionName,
                SEA_SM_Email = server.Section?.SectionEmail
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                errorMessage = "Please correct the errors in the form.";
                return Page();
            }

            var server = await _context.SEAServers.FindAsync(SEAServerDto.Id);
            if (server == null)
            {
                errorMessage = "Server not found.";
                return Page();
            }

            // ? Only update actual columns in SEAServer table
            server.SEA_IP = SEAServerDto.SEA_IP;
            server.SEA_APPLICATIONS = SEAServerDto.SEA_APPLICATIONS;
            server.SEA_USERS = SEAServerDto.SEA_USERS;
            server.SEA_APPDB = SEAServerDto.SEA_APPDB;
            server.SEA_COMMENT = SEAServerDto.SEA_COMMENT;
            server.ServerType = SEAServerDto.ServerType;
            //server.SEA_Delegate_Email = SEAServerDto.SEA_Delegate_Email;
            server.ConfirmDismantled = SEAServerDto.ConfirmDismantled;
            server.ConfirmInactive = SEAServerDto.ConfirmInactive;
            server.ModifiedDate = DateTime.Now;

            // ? Do NOT assign: SEA_GD, SEA_DIR, SEA_SM, etc.

            try
            {
                await _context.SaveChangesAsync();
                successMessage = "Server updated successfully.";
                return RedirectToPage("/Servers/Index");
            }
            catch (DbUpdateException ex)
            {
                errorMessage = $"Error saving changes: {ex.Message}";
                return Page();
            }
        }
    }
}