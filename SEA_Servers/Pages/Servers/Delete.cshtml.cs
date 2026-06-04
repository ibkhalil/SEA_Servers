using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SEA_Servers.Models;

namespace SEA_Servers.Pages.Servers
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext context;

        public DeleteModel(ApplicationDbContext context)
        {
            this.context = context;
        }
        public IActionResult OnGet(int id)
        {
            var server = context.SEAServers.Find(id);
            if (server != null)
            {
                context.SEAServers.Remove(server);
                context.SaveChanges();
                
            }
            return RedirectToPage("/Servers/Index");
        }
    }
}
