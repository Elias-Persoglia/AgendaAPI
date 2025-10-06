using AgendaAPI.Entities;

using Microsoft.EntityFrameworkCore;

namespace AgendaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Contact> Contacts => Set<Contact>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => x.Email).IsUnique();
                b.Property(x => x.State).HasConversion<int>().HasDefaultValue(EntityState.Active);
                b.HasMany(x => x.Contacts)
                 .WithOne(c => c.User)
                 .HasForeignKey(c => c.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Contact>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Description).HasDefaultValue(string.Empty);
            });
        }
    }
}
