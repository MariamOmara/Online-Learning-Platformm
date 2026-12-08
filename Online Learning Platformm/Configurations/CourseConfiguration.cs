using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Online_Learning_Platformm.Entities;
using Online_Learning_Platformm.Enums;

namespace Online_Learning_Platformm.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(c => c.Description)
               .HasMaxLength(1000);

        builder.Property(c => c.Price)
               .HasPrecision(10, 2);

        builder.Property(c => c.Level)
               .IsRequired();

        builder.Property(c => c.IsPublished)
               .IsRequired();

        builder.HasOne(c => c.Instructor)
               .WithMany(i => i.Courses)
               .HasForeignKey(c => c.InstructorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Category)
               .WithMany(cat => cat.Courses)
               .HasForeignKey(c => c.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Course
            {
                Id = 1,
                Title = "ASP.NET Core for Beginners",
                Description = "Build your first web app",
                Price = 499.99m,
                Level = CourseLevel.Beginner,
                IsPublished = true,
                PublishedDate = new DateTime(2024, 1, 10),
                InstructorId = 1,
                CategoryId = 3
            },
            new Course
            {
                Id = 2,
                Title = "Advanced EF Core",
                Description = "Deep dive into Entity Framework Core",
                Price = 899.00m,
                Level = CourseLevel.Advanced,
                IsPublished = true,
                PublishedDate = new DateTime(2024, 3, 5),
                InstructorId = 1,
                CategoryId = 2
            },
            new Course
            {
                Id = 3,
                Title = "UI Design Basics",
                Description = null,
                Price = 350.00m,
                Level = CourseLevel.Intermediate,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = 2,
                CategoryId = 4
            }
        );
    }
}