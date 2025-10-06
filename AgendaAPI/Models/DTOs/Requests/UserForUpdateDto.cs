using AgendaAPI.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace AgendaAPI.Models.DTOs.Requests
{
    public class UserForUpdateDto
    {
        [Required, MaxLength(60)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(60)]
        public string LastName { get; set; } = null!;

        [Required, MaxLength(120), EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Password { get; set; } = null!;

        public EntityState State { get; set; } = EntityState.Active;
    }
}
