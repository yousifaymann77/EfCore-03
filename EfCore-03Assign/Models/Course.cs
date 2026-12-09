using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_03Assign.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public CourseLevel Level { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishDate { get; set; }
        public int InstructorId { get; set; }

        public Instructor Instructor { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<Enrollement> Enrollments { get; set; } = new HashSet<Enrollement>();

    }
}
