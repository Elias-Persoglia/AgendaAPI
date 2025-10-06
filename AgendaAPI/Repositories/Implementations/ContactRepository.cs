using AgendaAPI.Entities;
using AgendaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using AgendaAPI.Data;

// using ContactsApp.Persistence; // <-- ajusta este using al namespace real de tu AppDbContext

namespace AgendaAPI.Repositories.Implementations
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _ctx;

        public ContactRepository(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public void Create(Contact newContact)
        {
            _ctx.Contacts.Add(newContact);
            _ctx.SaveChanges(); // EF setea newContact.Id luego de guardar
        }

        public void Delete(int id)
        {
            var contact = _ctx.Contacts.Find(id);
            if (contact is null) return;
            _ctx.Contacts.Remove(contact);
            _ctx.SaveChanges();
        }

        public IEnumerable<Contact> GetAllByUser(int id)
        {
            return _ctx.Contacts
                      .AsNoTracking()
                      .Where(c => c.UserId == id)
                      .OrderBy(c => c.LastName)
                      .ThenBy(c => c.FirstName)
                      .ToList();
        }

        public Contact? GetByContactId(int contactId)
        {
            return _ctx.Contacts
                       .AsNoTracking()
                       .SingleOrDefault(c => c.Id == contactId);
        }

        public Contact? GetOneByUser(int userId, int contactId)
        {
            return _ctx.Contacts
                       .AsNoTracking()
                       .SingleOrDefault(c => c.Id == contactId && c.UserId == userId);
        }

        public void Update(Contact updatedContact, int contactId)
        {
            var existing = _ctx.Contacts.SingleOrDefault(c => c.Id == contactId);
            if (existing is null) return;

            // No cambiamos el owner (UserId)
            existing.FirstName = updatedContact.FirstName;
            existing.LastName = updatedContact.LastName;
            existing.Address = updatedContact.Address;
            existing.Number = updatedContact.Number;
            existing.Email = updatedContact.Email;
            existing.Image = updatedContact.Image;
            existing.Company = updatedContact.Company;
            existing.Description = updatedContact.Description;

            _ctx.SaveChanges();
        }
    }
}
