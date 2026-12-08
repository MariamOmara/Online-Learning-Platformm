using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Online_Learning_Platformm.Entities;

namespace Online_Learning_Platformm.Configurations;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.FullName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(i => i.Email)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(i => i.Bio)
               .HasMaxLength(500);

        builder.Property(i => i.JoinDate)
               .IsRequired();

        builder.HasIndex(i => i.Email).IsUnique();

        builder.HasData(
    new Instructor
    {
        Id = 1,
        FullName = "Ahmed Hassan",
        Email = "ahmed.hassan@example.com",
        Bio = "Senior .NET developer and trainer",
        JoinDate = new DateTime(2023, 1, 15)
    },
    new Instructor
    {
        Id = 2,
        FullName = "Sara Mohamed",
        Email = "sara.mohamed@example.com",
        Bio = null,
        JoinDate = new DateTime(2023, 6, 1)
    }
);
    }
}