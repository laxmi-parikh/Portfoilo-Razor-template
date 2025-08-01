using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Models
{
    public class Experience
    {
        public int ExperienceID { get; set; }

        [Required, StringLength(100)]
        public string Company { get; set; }

        [Required, StringLength(100)]
        public string Role { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [DataType(DataType.MultilineText)]
        public string Summary { get; set; }
    }
}
