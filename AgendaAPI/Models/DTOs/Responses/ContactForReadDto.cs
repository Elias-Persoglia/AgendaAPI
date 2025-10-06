namespace AgendaAPI.Models.DTOs.Responses
{
    public class ContactForReadDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Address { get; set; }
        public string? Number { get; set; }
        public string? Email { get; set; }
        public string? Image { get; set; }
        public string? Company { get; set; }
        public string? Description { get; set; }
        public int UserId { get; set; }
    }
}
