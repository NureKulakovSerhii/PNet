using BackEnd.Models;
using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackEnd.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(u => u.Password)
                .IsRequired();
            builder.Property(u => u.FirstName)
                .HasMaxLength(30);
            builder.Property(u => u.LastName)
                .HasMaxLength(30);
            builder.Property(u => u.RegistrationDate)
                .HasDefaultValueSql("GETDATE()");
            builder.HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
