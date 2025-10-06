using AgendaAPI.Models.DTOs.Requests;
using AgendaAPI.Models.DTOs.Responses;

namespace AgendaAPI.Services.Interfaces
{
    public interface IContactService
    {
        ContactForReadDto Create(ContactForCreateDto dto, int loggedUserId);
        void Delete(int id);
        List<ContactForReadDto> GetAllByUser(int userId);
        ContactForReadDto? GetByContactId(int contactId);
        ContactForReadDto? GetOneByUser(int userId, int contactId);
        void Update(ContactForUpdateDto dto, int contactId);
    }
}
