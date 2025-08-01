using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfoilo.Database;

namespace Portfoilo.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // List all projects
        public async Task<IActionResult> Index()
        {
            var projects = await _context.Projects.ToListAsync();
            return View(projects);
        }

        // View details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectID == id);
            if (project == null) return NotFound();

            return View(project);
        }
    }
}
