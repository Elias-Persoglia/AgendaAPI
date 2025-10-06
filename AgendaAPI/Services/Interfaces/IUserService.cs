using AgendaAPI.Models.DTOs.Requests;
using AgendaAPI.Models.DTOs.Responses;

namespace AgendaAPI.Services.Interfaces
{
    public interface IUserService
    {
        bool CheckIfUserExists(int userId);
        UserForReadDto Create(UserForCreateDto dto);
        IEnumerable<UserForReadDto> GetAll();
        UserForReadDto? GetById(int userId);
        void Update(UserForUpdateDto dto, int userId);
        void RemoveUser(int userId);
    }
}
