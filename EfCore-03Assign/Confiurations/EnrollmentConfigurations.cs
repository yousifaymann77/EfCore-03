using EfCore_03Assign.Migrations;
using EfCore_03Assign.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_03Assign.Confiurations
{
    internal class EnrollmentConfigurations : IEntityTypeConfiguration<Enrollement>
    {
        public void Configure(EntityTypeBuilder<Enrollement> builder)
        {
            builder.ToTable("Enrollement");
            builder.HasKey(e => new { e.StudentId, e.CourseId });
            builder.Property(e => e.EnrolledAt).IsRequired();
            builder.Property(e => e.ProgressPercentage).IsRequired();
            builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
            builder.Property(e => e.FinalGrade).HasPrecision(5, 2).IsRequired(false);

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Enrollment_Progress", "[ProgressPercentage] BETWEEN 0 AND 100"));

            builder.HasOne(e => e.Student)
                   .WithMany(e => e.Enrollments)
                   .HasForeignKey(e => e.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Enrollement { StudentId = 1, CourseId = 1, EnrolledAt = new DateTime(2024, 2, 1), ProgressPercentage = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.5m },
                new Enrollement { StudentId = 1, CourseId = 2, EnrolledAt = new DateTime(2024, 3, 1), ProgressPercentage = 40, Status = EnrollmentStatus.Active, FinalGrade = null },
                new Enrollement { StudentId = 2, CourseId = 1, EnrolledAt = new DateTime(2024, 2, 5), ProgressPercentage = 10, Status = EnrollmentStatus.Dropped, FinalGrade = null },
                new Enrollement { StudentId = 3, CourseId = 4, EnrolledAt = new DateTime(2024, 3, 10), ProgressPercentage = 65, Status = EnrollmentStatus.Active, FinalGrade = null });

        }
        
    }
}
