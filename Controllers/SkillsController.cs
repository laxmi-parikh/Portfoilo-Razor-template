using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfoilo.Database;

namespace Portfoilo.Controllers
{
    public class SkillsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SkillsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var skills = await _context.Skills
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();

            return View(skills);
        }
    }
}
