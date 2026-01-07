using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Infrastructure.Data.Configurations
{
    public class MarksConfiguration : IEntityTypeConfiguration<Marks>
    {
        public void Configure(EntityTypeBuilder<Marks> builder)
        {
            builder.ToTable("Marks");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.ObtainedMarks)
                   .IsRequired();

            builder.Property(m => m.TotalMarks)
                   .IsRequired();

            builder.Property(m => m.StudentId)
                   .IsRequired();
        }
    }
}
