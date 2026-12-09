using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_03Assign.Models
{
    internal class Student
    {
            public int Id { get; set; }
            public string FullName { get; set; } = null!; 
            public string Email { get; set; } = null!;
            public DateTime DateOfBirth { get; set; }

            public ICollection<Enrollement> Enrollments { get; set; } = new HashSet<Enrollement>();

        
    }
    
}
