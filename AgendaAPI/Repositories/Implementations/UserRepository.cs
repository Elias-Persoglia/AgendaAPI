using AgendaAPI.Entities;
using AgendaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using AgendaAPI.Data;
// using ContactsApp.Persistence; // <-- ajusta este using al namespace real de tu AppDbContext

namespace AgendaAPI.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _ctx;

        public UserRepository(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public bool CheckIfUserExists(int userId)
        {
            return _ctx.Users.AsNoTracking().Any(u => u.Id == userId);
        }

        public int Create(User newUser)
        {
            _ctx.Users.Add(newUser);
            _ctx.SaveChanges();
            return newUser.Id;
        }

        public List<User> GetAll()
        {
            return _ctx.Users
                       .AsNoTracking()
                       .OrderBy(u => u.LastName)
                       .ThenBy(u => u.FirstName)
                       .ToList();
        }

        public User? GetById(int userId)
        {
            return _ctx.Users
                       .AsNoTracking()
                       .SingleOrDefault(u => u.Id == userId);
        }

        public void RemoveUser(int userId)
        {
            var user = _ctx.Users.Find(userId);
            if (user is null) return;
            _ctx.Users.Remove(user);
            _ctx.SaveChanges();
        }

        public void Update(User updatedUser, int userId)
        {
            var existing = _ctx.Users.SingleOrDefault(u => u.Id == userId);
            if (existing is null) return;

            existing.FirstName = updatedUser.FirstName;
            existing.LastName = updatedUser.LastName;
            existing.Email = updatedUser.Email;
            existing.Password = updatedUser.Password; // en prod: hash + salt
            existing.State = updatedUser.State;

            _ctx.SaveChanges();
        }
    }
}
