using EventApp.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Infrastracture.Configurations
{
    public class ParticipantConfiguration:IEntityTypeConfiguration<Participant>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Participant> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.EventId)
                .IsRequired();

            builder.Property(p => p.UserId)
                .IsRequired();

            builder.Property(p => p.RegisteredAt)
                .IsRequired();

            builder.HasOne<Event>()
                   .WithMany(e => e.Participants)
                   .HasForeignKey(p => p.EventId);

            builder.HasOne<User>()
                   .WithMany(u => u.AttendingEvents)
                   .HasForeignKey(p => p.UserId);
        }
    }
}
