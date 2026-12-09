using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace EfCore_03Assign.Models
{
    internal class Category
    {
        public int Id { get; set; }
        public String Name { get; set; }
        public string? Description { get; set; }
        public int? ParentCategoryId { get; set; }

        public Category? ParentCategory { get; set; }
        public ICollection<Category> SubCategories { get; set; } = new HashSet<Category>();
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();

    }
}
