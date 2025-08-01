using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Models
{
    public class Testimonial
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string AuthorName { get; set; }

        [DataType(DataType.MultilineText)]
        public string Text { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        // Optional: Link to a specific project
        public int? ProjectID { get; set; }
        public Project? Project { get; set; }
    }
}
