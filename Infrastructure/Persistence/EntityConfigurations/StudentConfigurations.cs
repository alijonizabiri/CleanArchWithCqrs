using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class StudentConfigurations : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(student => student.UserId);

        builder.Property(student => student.UserId);
        
        builder.Property(student => student.FirstName)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(student => student.LastName)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(student => student.DateOfBirth)
            .IsRequired();
        
        builder.HasOne(student => student.User)
            .WithOne(user => user.Student)
            .HasForeignKey<Student>(student => student.UserId);
    }
}
