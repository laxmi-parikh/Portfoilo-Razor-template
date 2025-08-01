using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Models
{
    public class Project
    {
        public int ProjectID { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }

        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        public string TechStack { get; set; }

        [Url]
        public string DemoURL { get; set; }

        [Url]
        public string RepoURL { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }
    }
}
