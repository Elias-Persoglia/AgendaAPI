using AgendaAPI.Entities;
using AgendaAPI.Models.DTOs.Requests;
using AgendaAPI.Models.DTOs.Responses;
using AgendaAPI.Repositories.Interfaces;
using AgendaAPI.Services.Interfaces;


namespace AgendaAPI.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;

        public UserService(IUserRepository users)
        {
            _users = users;
        }

        public bool CheckIfUserExists(int userId) => _users.CheckIfUserExists(userId);

        public UserForReadDto Create(UserForCreateDto dto)
        {
            var entity = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Password = dto.Password
            };

            var id = _users.Create(entity);
            var created = _users.GetById(id)!;

            return new UserForReadDto
            {
                Id = created.Id,
                FirstName = created.FirstName,
                LastName = created.LastName,
                Email = created.Email,
                State = created.State
            };
        }

        public IEnumerable<UserForReadDto> GetAll() =>
            _users.GetAll().Select(u => new UserForReadDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                State = u.State
            });

        public UserForReadDto? GetById(int userId)
        {
            var u = _users.GetById(userId);
            if (u is null) return null;

            return new UserForReadDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                State = u.State
            };
        }

        public void Update(UserForUpdateDto dto, int userId)
        {
            var entity = _users.GetById(userId) ?? throw new KeyNotFoundException("User not found.");
            entity.FirstName = dto.FirstName;
            entity.LastName = dto.LastName;
            entity.Email = dto.Email;
            entity.Password = dto.Password;
            entity.State = dto.State;

            _users.Update(entity, userId);
        }

        public void RemoveUser(int userId)
        {
            if (!_users.CheckIfUserExists(userId))
                throw new KeyNotFoundException("User not found.");
            _users.RemoveUser(userId);
        }
    }
}
