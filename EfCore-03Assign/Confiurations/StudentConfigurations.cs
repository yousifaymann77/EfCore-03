using EfCore_03Assign.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_03Assign.Confiurations
{
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.FullName).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Email).IsRequired().HasMaxLength(150);
            builder.Property(s => s.DateOfBirth).IsRequired();

            builder.HasIndex(s => s.Email).IsUnique();

            builder.HasData(
                new Student { Id = 1, FullName = "Ahmed Ali", Email = "ahmed@mail.com", DateOfBirth = new DateTime(2000, 5, 12) },
                new Student { Id = 2, FullName = "Mona Samir", Email = "mona@mail.com", DateOfBirth = new DateTime(2001, 9, 30) },
                new Student { Id = 3, FullName = "Youssef Adel", Email = "youssef@mail.com", DateOfBirth = new DateTime(1999, 12, 3) });
        }
    }
}
