using AgendaAPI.Models.Enums;

namespace AgendaAPI.Models.DTOs.Responses
{
    public class UserForReadDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public EntityState State { get; set; }
    }
}
