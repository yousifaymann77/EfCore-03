using EfCore_03Assign.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_03Assign.Confiurations
{
    internal class CourseConfiurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).UseIdentityColumn(1, 1);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).IsRequired(false).HasMaxLength(500);
            builder.Property(c => c.Price).HasPrecision(10, 2).IsRequired();
            builder.Property(c => c.Level).IsRequired();
            builder.Property(c => c.IsPublished).IsRequired();
            builder.Property(c => c.PublishDate).IsRequired(false);

            builder.HasOne(c => c.Instructor)
                .WithMany(c => c.Courses)
                .HasForeignKey(c => c.InstructorId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Category)
                .WithMany(c => c.Courses)
                .HasForeignKey(c => c.CategoryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasData(
                new Course { Id = 1, Name = "ASP.NET Core Fundamentals", Description = "Intro to ASP.NET Core", Price = 49.99m, Level = CourseLevel.Beginner, IsPublished = true, PublishDate = new DateTime(2024, 1, 10), InstructorId = 1, CategoryId = 3 },
                new Course { Id = 2, Name = "EF Core Deep Dive", Description = "Code-first and migrations", Price = 79.00m, Level = CourseLevel.Intermediate, IsPublished = true, PublishDate = new DateTime(2024, 2, 20), InstructorId = 1, CategoryId = 2 },
                new Course { Id = 3, Name = "Advanced C# Patterns", Description = null, Price = 120.00m, Level = CourseLevel.Advanced, IsPublished = false, PublishDate = null, InstructorId = 2, CategoryId = 1 },
                new Course { Id = 4, Name = "UI Design Basics", Description = "Design principles", Price = 35.50m, Level = CourseLevel.Beginner, IsPublished = true, PublishDate = new DateTime(2024, 3, 5), InstructorId = 2, CategoryId = 4 });

        }
    }
}
