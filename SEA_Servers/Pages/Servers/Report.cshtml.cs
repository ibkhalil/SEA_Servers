// File: Pages/Servers/Report.cshtml.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SEA_Servers.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SEA_Servers.Pages.Servers
{
    [Authorize]
    public class ReportModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ReportModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ReportItem> ReportData { get; set; } = new List<ReportItem>();
        public IList<string> UniqueGDs { get; set; } = new List<string>();
        public IList<string> UniqueDIRs { get; set; } = new List<string>();
        public IList<string> UniqueSMs { get; set; } = new List<string>();

        public string? CurrentFilterGD { get; set; }
        public string? CurrentFilterDIR { get; set; }
        public string? CurrentFilterSM { get; set; }

        public int UnassignedServerCount { get; set; }

        public async Task OnGetAsync(string? gd, string? dir, string? sm)
        {
            CurrentFilterGD = gd;
            CurrentFilterDIR = dir;
            CurrentFilterSM = sm;

            // Count unassigned servers
            UnassignedServerCount = await _context.SEAServers
                .Where(s => s.SectionId == null)
                .CountAsync();

            // STEP 1: Start with base query + includes
            var baseQuery = _context.SEAServers
                .Include(s => s.Section)
                    .ThenInclude(sec => sec!.Director);

            // STEP 2: Apply filters
            IQueryable<SEAServer> query = baseQuery;

            if (!string.IsNullOrEmpty(gd))
            {
                if (gd == "No Owner")
                {
                    query = query.Where(s =>
                        s.SectionId == null ||
                        s.Section!.DirId == null ||
                        string.IsNullOrEmpty(s.Section.Director!.DeptCode)
                    );
                }
                else
                {
                    query = query.Where(s =>
                        s.SectionId != null &&
                        s.Section!.DirId != null &&
                        s.Section.Director!.DeptCode == gd
                    );
                }
            }

            if (!string.IsNullOrEmpty(dir))
            {
                if (dir == "No Owner")
                {
                    query = query.Where(s =>
                        s.SectionId == null ||
                        s.Section!.DirId == null ||
                        string.IsNullOrEmpty(s.Section.Director!.DirName)
                    );
                }
                else
                {
                    query = query.Where(s =>
                        s.SectionId != null &&
                        s.Section!.DirId != null &&
                        s.Section.Director!.DirName == dir
                    );
                }
            }

            if (!string.IsNullOrEmpty(sm))
            {
                if (sm == "No Owner")
                {
                    query = query.Where(s =>
                        s.SectionId == null ||
                        string.IsNullOrEmpty(s.Section!.SectionName)
                    );
                }
                else
                {
                    query = query.Where(s =>
                        s.SectionId != null &&
                        s.Section!.SectionName == sm
                    );
                }
            }

            // STEP 3: GroupBy and select report data
            ReportData = await query
                .GroupBy(s => new
                {
                    GD = s.Section != null && s.Section.Director != null ? s.Section.Director.DeptCode : "No Owner",
                    DIR = s.Section != null && s.Section.Director != null ? s.Section.Director.DirName : "No Owner",
                    SM = s.Section != null ? s.Section.SectionName : "No Owner"
                })
                .Select(g => new ReportItem
                {
                    GD = g.Key.GD ?? "No Owner",
                    DIR = g.Key.DIR ?? "No Owner",
                    SM = g.Key.SM ?? "No Owner",
                    Count = g.Count()
                })
                .OrderBy(r => r.GD)
                .ThenBy(r => r.DIR)
                .ThenBy(r => r.SM)
                .ToListAsync();

            // Populate dropdowns
            var allServers = _context.SEAServers
                .Include(s => s.Section)
                    .ThenInclude(sec => sec!.Director);

            UniqueGDs = await allServers
                .Select(s => s.Section != null && s.Section.Director != null ? s.Section.Director.DeptCode : "No Owner")
                .Select(x => x ?? "No Owner")
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            UniqueDIRs = await allServers
                .Select(s => s.Section != null && s.Section.Director != null ? s.Section.Director.DirName : "No Owner")
                .Select(x => x ?? "No Owner")
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            UniqueSMs = await allServers
                .Select(s => s.Section != null ? s.Section.SectionName : "No Owner")
                .Select(x => x ?? "No Owner")
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();
        }
    }

    public class ReportItem
    {
        public string GD { get; set; } = "No Owner";
        public string DIR { get; set; } = "No Owner";
        public string SM { get; set; } = "No Owner";
        public int Count { get; set; }
    }
}
