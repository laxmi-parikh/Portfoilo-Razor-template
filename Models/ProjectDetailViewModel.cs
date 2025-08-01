namespace Portfoilo.Models
{
    public class ProjectDetailViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> Technologies { get; set; }
        public string DateCompleted { get; set; }
        public string GitHubUrl { get; set; }
        public string ScreenshotUrl { get; set; }
    }
}
