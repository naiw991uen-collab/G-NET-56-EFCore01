using EF_Core_Assignment_01.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_Assignment_01.Contexts
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EventHub;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrganizerProfile>(e =>
            {
                e.HasOne(o=>o.Organizer)
                 .WithOne(p=>p.Profile)
                 .HasForeignKey<OrganizerProfile>(o=>o.OrganizerId)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Badge>(e =>
            {
                e.HasOne(a => a.Attendee)
                 .WithOne(b => b.Badge)
                 .HasForeignKey<Badge>(a => a.AttendeeId)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Registration> Registrations{ get; set; }
    }
}
