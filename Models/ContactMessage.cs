namespace Portfoilo.Models
{
    using System.ComponentModel.DataAnnotations;
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? Phone { get; set; } // Optional

        [Required, StringLength(1000)]
        public string Message { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
