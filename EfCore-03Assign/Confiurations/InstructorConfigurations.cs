using EfCore_03Assign.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_03Assign.Confiurations
{
    internal class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("Instructors");
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id).UseIdentityColumn(1, 1);
            builder.Property(i => i.FullName).IsRequired().HasMaxLength(100);
            builder.Property(i => i.Bio).IsRequired(false).HasMaxLength(500);
            builder.Property(i => i.JoinDate).IsRequired();

            builder.HasIndex(i => i.Email).IsUnique();

            builder.HasData(
                new Instructor { Id = 1, FullName = "Sara Hassan", Email = "sara@learn.com", Bio = "Backend developer and trainer", JoinDate = new DateTime(2023, 1, 15) },
                new Instructor { Id = 2, FullName = "Omar Khaled", Email = "omar@learn.com", Bio = null, JoinDate = new DateTime(2023, 6, 1) });
        }
    }
}
