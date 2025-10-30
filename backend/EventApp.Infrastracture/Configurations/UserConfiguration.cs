using Microsoft.EntityFrameworkCore;
using EventApp.Domain.Entity;

namespace EventApp.Infrastracture.Configurations
{
    public class UserConfiguration:IEntityTypeConfiguration<User>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.PasswordHash)
                .IsRequired();

            builder.HasMany(u => u.OrganizedEvents)
                   .WithOne(e => e.OrganizerId)
                   .HasForeignKey(e => e.OrganizerId);

            builder.HasMany(u => u.AttendingEvents)
                   .WithOne(p => p.User)
                   .HasForeignKey(p => p.UserId);
        }
    }
}
