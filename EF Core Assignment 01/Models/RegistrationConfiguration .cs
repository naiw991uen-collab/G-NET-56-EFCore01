using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_Assignment_01.Models;

public class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
{
    public void Configure(EntityTypeBuilder<Registration> builder)
    {
        builder.ToTable("Regestrations");

        builder.HasKey(r => new
        {
            r.AttendeeId,
            r.EventId
        });

        builder.Property(r=>r.Note)
               .HasMaxLength(200);

        builder.Property(r => r.AttendeeId)
               .IsRequired();

        builder.HasOne(a => a.Attendee)
               .WithMany(r => r.Registrations)
               .HasForeignKey(r => r.AttendeeId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(e => e.Event)
               .WithMany(r => r.Registrations)
               .HasForeignKey(r => r.EventId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}
