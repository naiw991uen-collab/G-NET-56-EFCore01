using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_Assignment_01.Models;
public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events");

        builder.HasKey(e => e.Id);

        builder.Property(e=>e.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(e=>e.Description)
               .IsRequired();

        builder.HasOne(e => e.ParentEvent)
               .WithMany(e => e.Sessions)
               .HasForeignKey(e => e.ParentEventId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e=>e.MaxAttendees)
                .IsRequired();

        builder.HasOne(o=>o.Organizer)
               .WithMany(e=>e.Events)
               .HasForeignKey(o=>o.OrganizerId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.Property<DateTime>("CreatedAt")
               .IsRequired().HasDefaultValueSql("GETDATE()");
        builder.Property<DateTime>("UpdatedAt")
               .IsRequired().HasDefaultValueSql("GETDATE()");
               
    }
}
