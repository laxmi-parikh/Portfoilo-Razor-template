using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfoilo.Database;

namespace Portfoilo.Controllers
{
    public class CertificationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CertificationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var certs = await _context.Certifications
                .OrderByDescending(c => c.IssuedDate)
                .ToListAsync();

            return View(certs);
        }
    }
}
