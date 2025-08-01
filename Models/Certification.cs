using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Models
{
    public class Certification
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }

        [Required, StringLength(100)]
        public string Issuer { get; set; }

        [DataType(DataType.Date)]
        public DateTime IssuedDate { get; set; }

        [Url]
        public string? Link { get; set; } // Optional: link to certificate/badge
    }
}
