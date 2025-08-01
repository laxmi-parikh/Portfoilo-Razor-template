using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Portfoilo.Models;

namespace Portfoilo.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
    public IActionResult Index()
    {
        var model = new PortfolioViewModel
        {
            Name = "Laxmi",
            Title = "Software Architect | ASP.NET Core Specialist",
            Intro = "Architecting modular, scalable platforms with ASP.NET Core and SQL Server.",
            FeaturedProjects = new List<ProjectSummary>
        {
            new ProjectSummary
            {
                Title = "Clinic App",
                Description = "Workflow automation with EF Core and secure Windows deployment.",
                DetailUrl = "/Projects/Details/1"
            },
            // Add more featured projects here
        },
            ContactUrl = "/Contact",
            BlogUrl = "/Blog"
        };

        return View(model);
    }

    public IActionResult Details(int id)
    {
        // Simulated data, later connect to a real database or service
        var project = new ProjectDetailViewModel
        {
            Id = id,
            Title = "Clinic App",
            Description = "Windows-based medical screening platform streamlining patient intake, using EF Core for data validation.",
            Technologies = new List<string> { "ASP.NET Core", "Entity Framework Core", "SQL Server", "Bootstrap" },
            DateCompleted = "2024-03-10",
            GitHubUrl = "https://github.com/YourRepo/ClinicApp",
            ScreenshotUrl = "/images/clinic-app-thumb.jpg"
        };

        return View(project);
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
