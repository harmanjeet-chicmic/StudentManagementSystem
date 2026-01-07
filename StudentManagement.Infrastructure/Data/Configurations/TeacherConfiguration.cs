using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Infrastructure.Data.Configurations
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.ToTable("Teachers");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.PasswordHash)
                   .IsRequired();

            builder.Property(t => t.Role)
                   .IsRequired();
        }
    }
}
