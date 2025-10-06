using AgendaAPI.Entities;
using AgendaAPI.Models.DTOs.Requests;
using AgendaAPI.Models.DTOs.Responses;
using AgendaAPI.Repositories.Interfaces;
using AgendaAPI.Services.Interfaces;


namespace AgendaAPI.Services.Implementations
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contacts;
        private readonly IUserRepository _users;

        public ContactService(IContactRepository contacts, IUserRepository users)
        {
            _contacts = contacts;
            _users = users;
        }

        public ContactForReadDto Create(ContactForCreateDto dto, int loggedUserId)
        {
            if (!_users.CheckIfUserExists(loggedUserId))
                throw new KeyNotFoundException("Owner user not found.");

            var entity = new Contact
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address,
                Number = dto.Number,
                Email = dto.Email,
                Image = dto.Image,
                Company = dto.Company,
                Description = dto.Description ?? string.Empty,
                UserId = loggedUserId
            };

            _contacts.Create(entity);

            return new ContactForReadDto
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Address = entity.Address,
                Number = entity.Number,
                Email = entity.Email,
                Image = entity.Image,
                Company = entity.Company,
                Description = entity.Description,
                UserId = entity.UserId
            };
        }

        public void Delete(int id)
        {
            var existing = _contacts.GetByContactId(id);
            if (existing is null) throw new KeyNotFoundException("Contact not found.");
            _contacts.Delete(id);
        }

        public List<ContactForReadDto> GetAllByUser(int userId)
        {
            return _contacts.GetAllByUser(userId)
                .Select(c => new ContactForReadDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Address = c.Address,
                    Number = c.Number,
                    Email = c.Email,
                    Image = c.Image,
                    Company = c.Company,
                    Description = c.Description,
                    UserId = c.UserId
                })
                .ToList();
        }

        public ContactForReadDto? GetByContactId(int contactId)
        {
            var c = _contacts.GetByContactId(contactId);
            return c is null ? null : new ContactForReadDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Address = c.Address,
                Number = c.Number,
                Email = c.Email,
                Image = c.Image,
                Company = c.Company,
                Description = c.Description,
                UserId = c.UserId
            };
        }

        public ContactForReadDto? GetOneByUser(int userId, int contactId)
        {
            var c = _contacts.GetOneByUser(userId, contactId);
            return c is null ? null : new ContactForReadDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Address = c.Address,
                Number = c.Number,
                Email = c.Email,
                Image = c.Image,
                Company = c.Company,
                Description = c.Description,
                UserId = c.UserId
            };
        }

        public void Update(ContactForUpdateDto dto, int contactId)
        {
            var existing = _contacts.GetByContactId(contactId);
            if (existing is null) throw new KeyNotFoundException("Contact not found.");

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.Address = dto.Address;
            existing.Number = dto.Number;
            existing.Email = dto.Email;
            existing.Image = dto.Image;
            existing.Company = dto.Company;
            existing.Description = dto.Description ?? string.Empty;

            _contacts.Update(existing, contactId);
        }
    }
}
