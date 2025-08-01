using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfoilo.Database;
using Portfoilo.Models;

namespace Portfoilo.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET form
        public IActionResult Index() => View();

        // POST form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactMessage contact)
        {
            if (ModelState.IsValid)
            {
                _context.ContactMessages.Add(contact);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thank you for your message!";
                return RedirectToAction("Index");
            }

            return View(contact);
        }
    }
}
