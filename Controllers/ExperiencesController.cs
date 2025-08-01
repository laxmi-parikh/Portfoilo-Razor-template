using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfoilo.Database;
using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Controllers
{
    public class ExperiencesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExperiencesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var experiences = await _context.Experience
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();

            return View(experiences);
        }
    }
}
