using EfCore_03Assign.Migrations;
using EfCore_03Assign.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCore_03Assign
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using OnlinePlatformDbContext context = new OnlinePlatformDbContext();

                // Create

                Console.WriteLine("\n=== Create Operations =====");

                AddInstructor(context,"Mohamed Hassan","mohamed@learn.com","Backend Developer",DateTime.Now);

                AddCourse(context,1,1,"ASP.NET Advanced",150m,CourseLevel.Advanced);

                AddStudents(context);

                EnrollStudent(context, 4, 4);


                // Read

                Console.WriteLine("\n========== Read Operations ==========");

                FindCourse(context, 1, "EF Core Deep Dive");

                FilterCourses(context, 40m, 150m);

                GetSubCategories(context, 1);

                GetCourseRoster(context, 1);


                // Update

                Console.WriteLine("\n=== Update Operations ====");

                ChangeCoursePrice(context, 1, 99.99m);

                UpdateEnrollmentProgress(context, 1, 2, 100);

                PublishCourse(context, 3);


                //  Delete

                Console.WriteLine("\n==== Delete Operations ====");

                UnenrollStudent(context, 1, 2);
                
                DeleteCategory(context, 1);

                SafeDeleteCategory(context, 1);

                DeleteCourse(context, 1);
             
            }

        #region 1 - Create
        static void AddInstructor(OnlinePlatformDbContext context, string fullName, string email, string? bio, DateTime joinedAt)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Instructor can not be added: name and email are required.");
                return;
            }
            if (context.Instructor.Any(i => i.Email == email))
            {
                Console.WriteLine($"Instructor can not be added: email '{email}' already exists.");
                return;
            }

            var instructor = new Instructor { FullName = fullName, Email = email, Bio = bio, JoinDate = joinedAt };
            context.Add(instructor);
            context.SaveChanges();

            Console.WriteLine($"Instructor Id = {instructor.Id}");
        }

        static void AddCourse(OnlinePlatformDbContext context, int instructorId, int categoryId, string title, decimal price, CourseLevel level)
        {
            if (!context.Instructor.Any(i => i.Id == instructorId))
            {
                Console.WriteLine($"Course not added: instructor {instructorId} does not exist.");
                return;
            }
            if (!context.Category.Any(c => c.Id == categoryId))
            {
                Console.WriteLine($"Course not added: category {categoryId} does not exist.");
                return;
            }

            var course = new Course
            {
                Name = title,
                Price = price,
                Level = level,
                IsPublished = false,
                InstructorId = instructorId,
                CategoryId = categoryId
            };
            context.Add(course);
            context.SaveChanges();

            Console.WriteLine($"Course Id = {course.Id}");
        }

        static void AddStudents(OnlinePlatformDbContext context)
        {
            var students = new List<Student>
        {
            new() { FullName = "Hana Tarek", Email = "hana@mail.com", DateOfBirth = new DateTime(2002, 4, 8) },
            new() { FullName = "Karim Nabil", Email = "karim@mail.com", DateOfBirth = new DateTime(2000, 11, 21) },
            new() { FullName = "Nour Ibrahim", Email = "nour@mail.com",   DateOfBirth = new DateTime(2003, 1, 17) }
        };

            context.Student.AddRange(students);
            context.SaveChanges();
            Console.WriteLine("Students Ids: " + string.Join(", ", students.Select(s => s.Id)));

        }

        static void EnrollStudent(OnlinePlatformDbContext context, int studentId, int courseId)
        {
            var student = context.Student.Find(studentId);
            if (student is null)
            {
                Console.WriteLine($"Enrollment refused: student {studentId} does not exist.");
                return;
            }

            var course = context.Course.Find(courseId);
            if (course is null)
            {
                Console.WriteLine($"Enrollment refused: course {courseId} does not exist.");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine($"Enrollment refused: course '{course.Name}' is not published.");
                return;
            }

            if (context.Enrollement.Find(studentId, courseId) is not null)
            {
                Console.WriteLine($"Enrollment refused: {student.FullName} is already enrolled in '{course.Name}'.");
                return;
            }

            context.Enrollement.Add(new Enrollement
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledAt = DateTime.Now,
                ProgressPercentage = 0,
                Status = EnrollmentStatus.Active
            });
            context.SaveChanges();

            Console.WriteLine($"{student.FullName} enrolled in '{course.Name}'.");
        }
        #endregion


        #region 2 - Read
        static void FindCourse(OnlinePlatformDbContext context, int courseId, string title)
        {
            var courseById = context.Course.Find(courseId);

            if (courseById is null)
            {
                Console.WriteLine($"Course with ID {courseId} not found.");
            }
            else
            {
                Console.WriteLine($"Course found by ID: {courseById.Id} , Name: {courseById.Name} , Price: {courseById.Price}");

            }

            var courseByTitle = context.Course.FirstOrDefault(c => c.Name == title);

            if (courseByTitle is null)
            {
                Console.WriteLine($"Course with title '{title}' not Exist");
            }
            else
            {
                Console.WriteLine($"Course found by title: {courseByTitle.Id} , Name: {courseByTitle.Name} , Price: {courseByTitle.Price}");
            }
        }


        static void FilterCourses(OnlinePlatformDbContext context, decimal minPrice, decimal maxPrice)
        {
            if (minPrice > maxPrice || minPrice < 0)
            {
                Console.WriteLine("Invalid price range.");
                return;
            }

            var courses = context.Course.Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                                        .OrderByDescending(c => c.Price)
                                        .Select(c => new { Title = c.Name, c.Level, c.Price })
                                        .ToList();
            if (!courses.Any())
            {
                Console.WriteLine("No courses found in this range.");
                return;
            }

            Console.WriteLine($"Courses between {minPrice} and {maxPrice}:");

            foreach (var course in courses)
            {
                Console.WriteLine(
                    $"Title: {course.Title} , Level: {course.Level} , Price: {course.Price}");
            }
        }

        static void GetSubCategories(OnlinePlatformDbContext context, int categoryId)
        {
            var category = context.Category.Find(categoryId);

            var subCategories = context.Category
                .Where(c => c.ParentCategoryId == categoryId)
                .ToList();

            Console.WriteLine($"Sub-categories of {category.Name}:");

            if (!subCategories.Any())
            {
                Console.WriteLine("This category has no sub-categories.");
            }
            else
            {
                foreach (var subCategory in subCategories)
                {
                    Console.WriteLine(
                        $"ID: {subCategory.Id} , Name: {subCategory.Name}");
                }
            }

            var topLevelCategories = context.Category
                .Where(c => c.ParentCategoryId == null)
                .ToList();

            Console.WriteLine("Top-level Categories:");

            foreach (var topCategory in topLevelCategories)
            {
                Console.WriteLine(
                    $"ID: {topCategory.Id} , Name: {topCategory.Name}");
            }
        }


        static void GetCourseRoster(OnlinePlatformDbContext context, int courseId)
        {
            var course = context.Course.Find(courseId);

            var studentIds = context.Enrollement
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            Console.WriteLine($"Course: {course.Name} ,Number of enrolled students: {studentIds.Count}");

            if (!studentIds.Any())
            {
                Console.WriteLine("No students enrolled in this course.");
                return;
            }

            // Get students using Contains
            var students = context.Student
                .Where(s => studentIds.Contains(s.Id))
                .ToList();

            Console.WriteLine("Students:");

            foreach (var student in students)
            {
                Console.WriteLine(
                    $"ID: {student.Id} , Name: {student.FullName}");
            }
        }

        #endregion


        #region 3 - Update
        static void ChangeCoursePrice(OnlinePlatformDbContext context, int courseId, decimal newPrice)
        {

            var course = context.Course.Find(courseId);

            if (newPrice < 0)
            {
                Console.WriteLine("Price cannot be negative.");
                return;
            }
            course.Price = newPrice;
            context.SaveChanges();

            Console.WriteLine($"Course new price {course.Price}.");
        }


        static void UpdateEnrollmentProgress(OnlinePlatformDbContext context, int studentId, int courseId, int newProgress)
        {
            if (newProgress < 0 || newProgress > 100)
            {
                Console.WriteLine(
                    "Invalid progress! Progress must be between 0 and 100.");
                return;
            }

            var enrollment = context.Enrollement.Find(courseId, studentId);

            if (enrollment is null)
            {
                Console.WriteLine(
                    $"Enrollment for student {studentId} in course {courseId} not found.");
                return;
            }

            enrollment.ProgressPercentage = newProgress;

            if (newProgress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }
            context.SaveChanges();
            Console.WriteLine($"Enrollment updated successfully Progress = {enrollment.ProgressPercentage} , Status = {enrollment.Status}");
        }


        static void PublishCourse(OnlinePlatformDbContext context, int courseId)
        {
            var course = context.Course.Find(courseId);

            if (course.IsPublished)
            {
                Console.WriteLine($"Course '{course.Name}' is already published.");
                return;
            }

            course.IsPublished = true;
            course.PublishDate = DateTime.Now;
            context.SaveChanges();

            Console.WriteLine($"Course '{course.Name}' published successfully on {course.PublishDate}.");
        }
        #endregion


        #region 4 - Delete
        static void UnenrollStudent(OnlinePlatformDbContext context, int studentId, int courseId)
        {
            var enrollment = context.Enrollement.Find(courseId, studentId);

            if (enrollment is null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }
            context.Enrollement.Remove(enrollment);
            context.SaveChanges();
            Console.WriteLine($"Student {studentId} successfully unenrolled from course {courseId}.");
        }


        static void DeleteCategory(OnlinePlatformDbContext context, int categoryId)
        {
            var category = context.Category.Find(categoryId);

            if (category is null)
            {
                Console.WriteLine($"Category {categoryId} not found.");
                return;
            }

            context.Category.Remove(category);

            try
            {
                context.SaveChanges();

                Console.WriteLine(
                    $"Category '{category.Name}' deleted successfully.");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Category could not be deleted: {ex.InnerException?.Message ?? ex.Message}");
                context.Entry(category).State = EntityState.Unchanged;
            }
        }

        static void SafeDeleteCategory(OnlinePlatformDbContext context, int categoryId)
        {
            var category = context.Category.Find(categoryId);
            if (category is null)
            {
                Console.WriteLine($"Category {categoryId} not found.");
                return;
            }
            bool hasSubCategories = context.Category.Any(c => c.ParentCategoryId == categoryId);
            if (hasSubCategories)
            {
                Console.WriteLine($"Cannot delete '{category.Name}': it has sub-categories.");
                return;
            }

            context.Category.Remove(category);
            context.SaveChanges();

            Console.WriteLine($"Category '{category.Name}' deleted successfully.");
        }


        static void DeleteCourse(OnlinePlatformDbContext context, int courseId)
        {
            var course = context.Course.Find(courseId);
            if (course is null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }
            int enrollmentsBefore = context.Enrollement.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments before deletion: {enrollmentsBefore}");

            context.Course.Remove(course);

            context.SaveChanges();
            int enrollmentsAfter = context.Enrollement.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments after deletion: {enrollmentsAfter}");

            Console.WriteLine($"Course '{course.Name}' deleted successfully.");
        } 
        #endregion
    }
}
