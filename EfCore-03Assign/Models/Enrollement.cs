using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_03Assign.Models
{
    internal class Enrollement
    {
            public int StudentId { get; set; }
            public Student Student { get; set; } = null!;
            public int CourseId { get; set; }
            public Course Course { get; set; } = null!;
            public DateTime EnrolledAt { get; set; }
            public int ProgressPercentage { get; set; }
            public EnrollmentStatus Status { get; set; }
            public decimal? FinalGrade { get; set; }    
        
    }
}
