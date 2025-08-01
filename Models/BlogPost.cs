using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Summary { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime DatePublished { get; set; } = DateTime.Now;

        public string Author { get; set; }

        public string CoverImageUrl { get; set; }
    }
}
