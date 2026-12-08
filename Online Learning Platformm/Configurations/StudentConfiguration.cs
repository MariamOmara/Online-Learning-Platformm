using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Online_Learning_Platformm.Entities;

namespace Online_Learning_Platformm.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.FullName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(s => s.Email)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(s => s.DateOfBirth)
               .IsRequired();

        builder.HasIndex(s => s.Email).IsUnique();

        builder.HasData(
            new Student
            {
                Id = 1,
                FullName = "Omar Khaled",
                Email = "omar.khaled@example.com",
                DateOfBirth = new DateTime(2000, 5, 20)
            },
            new Student
            {
                Id = 2,
                FullName = "Mona Ali",
                Email = "mona.ali@example.com",
                DateOfBirth = new DateTime(1999, 11, 3)
            },
            new Student
            {
                Id = 3,
                FullName = "Youssef Adel",
                Email = "youssef.adel@example.com",
                DateOfBirth = new DateTime(2001, 8, 14)
            }
        );
    }
}