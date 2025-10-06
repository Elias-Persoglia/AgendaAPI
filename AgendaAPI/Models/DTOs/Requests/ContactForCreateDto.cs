using System.ComponentModel.DataAnnotations;

namespace AgendaAPI.Models.DTOs.Requests
{
    public class ContactForCreateDto
    {
        [Required, MaxLength(60)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(60)]
        public string LastName { get; set; } = null!;

        [MaxLength(120)]
        public string? Address { get; set; }

        [MaxLength(30)]
        public string? Number { get; set; }

        [MaxLength(120), EmailAddress]
        public string? Email { get; set; }

        [MaxLength(300)]
        public string? Image { get; set; }

        [MaxLength(120)]
        public string? Company { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
