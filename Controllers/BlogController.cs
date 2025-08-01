using Microsoft.AspNetCore.Mvc;
using Portfoilo.Models;

namespace Portfoilo.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            var posts = new List<BlogPost>
        {
            new BlogPost
            {
                Id = 1,
                Title = "Modularity in ASP.NET Core",
                Summary = "Why modular structure boosts scalability and maintainability.",
                DatePublished = DateTime.Parse("2024-12-01"),
                Author = "Laxmi",
                CoverImageUrl = "/images/modularity.jpg"
            },
            // Add more sample posts
        };

            return View(posts);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(BlogPost model)
        {
            if (ModelState.IsValid)
            {
                // Save logic here (in-memory list or database)
                // For now, redirect to Index
                return RedirectToAction("Index");
            }

            return View(model);
        }
        public IActionResult Details(int id)
        {
            // In real apps, fetch from DB
            var post = new BlogPost
            {
                Id = id,
                Title = "Modularity in ASP.NET Core",
                Summary = "Why modular structure boosts scalability and maintainability.",
                Content = "<p>Here’s how modular folder structures empower better teamwork and long-term support...</p>",
                DatePublished = DateTime.Parse("2024-12-01"),
                Author = "Laxmi"
            };

            return View(post);
        }
    }
}
