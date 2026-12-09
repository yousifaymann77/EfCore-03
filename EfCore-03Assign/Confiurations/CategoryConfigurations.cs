using EfCore_03Assign.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_03Assign.Confiurations
{
    internal class CategoryConfigurations : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).IsRequired(false).HasMaxLength(500);

            builder.HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Category { Id = 1, Name = "Programming", Description = "All programming courses", ParentCategoryId = null },
                new Category { Id = 2, Name = "Backend", Description = null, ParentCategoryId = 1 },
                new Category { Id = 3, Name = "ASP.NET", Description = "Web development with .NET", ParentCategoryId = 2 },
                new Category { Id = 4, Name = "Design", Description = null, ParentCategoryId = null });
        }
    }
}
