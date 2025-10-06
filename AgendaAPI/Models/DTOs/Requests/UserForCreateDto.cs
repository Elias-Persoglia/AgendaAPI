using System.ComponentModel.DataAnnotations;

namespace AgendaAPI.Models.DTOs.Requests
{
    public class UserForCreateDto
    {
        [Required, MaxLength(60)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(60)]
        public string LastName { get; set; } = null!;

        [Required, MaxLength(120), EmailAddress]
        public string Email { get; set; } = null!;

        // En prod: hash + salt, acá seguimos el diagrama
        [Required, MaxLength(200)]
        public string Password { get; set; } = null!;
    }
}
