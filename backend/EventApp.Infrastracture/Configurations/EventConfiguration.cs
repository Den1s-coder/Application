using EventApp.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Infrastracture.Configurations
{
    public class EventConfiguration:IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.Description)
                .HasMaxLength(1000);

            builder.Property(e => e.StartAt)
                .IsRequired();

            builder.Property(e => e.EndAt)
                .IsRequired();

            builder.Property(e => e.Location)
                .HasMaxLength(300);

            builder.Property(e => e.Capacity);

            builder.Property(e => e.Visibility)
                .IsRequired();

            builder.HasMany(e => e.Participants)
                   .WithOne(p => p.Event)
                   .HasForeignKey(p => p.EventId);
        }
    }
}
