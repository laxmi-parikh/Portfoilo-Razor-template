namespace Portfoilo.Models
{
    public class PortfolioViewModel
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string Intro { get; set; }

        public List<ProjectSummary> FeaturedProjects { get; set; }

        public string ContactUrl { get; set; }
        public string BlogUrl { get; set; }
    }

    public class ProjectSummary
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string DetailUrl { get; set; }
    }
}
