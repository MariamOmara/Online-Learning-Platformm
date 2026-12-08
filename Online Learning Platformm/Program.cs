using Microsoft.EntityFrameworkCore;
using Online_Learning_Platformm.Data;
using Online_Learning_Platformm.Entities;
using Online_Learning_Platformm.Enums;

namespace Online_Learning_Platformm;

internal class Program
{
    static void Main(string[] args)
    {
        // ================= CREATE =================
        Console.WriteLine("=== CREATE ===");
        AddInstructor();
        AddCourse(instructorId: 1, categoryId: 3);
        AddCourse(instructorId: 99, categoryId: 3);
        AddStudents();

        Console.WriteLine();
        EnrollStudent(studentId: 4, courseId: 1);    
        EnrollStudent(studentId: 1, courseId: 1);   
        EnrollStudent(studentId: 4, courseId: 3);    
        EnrollStudent(studentId: 99, courseId: 1);   
        EnrollStudent(studentId: 4, courseId: 99);   

        // ================= READ =================
        Console.WriteLine();
        Console.WriteLine("=== READ ===");
        FindCourse(id: 2, title: "Advanced EF Core");
        FindCourse(id: 99, title: "No Such Course");

        Console.WriteLine();
        FilterCourses(minPrice: 400m, maxPrice: 900m);
        FilterCourses(minPrice: 5000m, maxPrice: 6000m);

        Console.WriteLine();
        ShowSubCategories(parentId: 1);
        ShowSubCategories(parentId: 2);
        ShowSubCategories(parentId: 3);              // leaf -> none
        ShowTopLevelCategories();

        Console.WriteLine();
        ShowRoster(courseId: 1);
        ShowRoster(courseId: 99);

        // ================= UPDATE =================
        Console.WriteLine();
        Console.WriteLine("=== UPDATE ===");
        ChangePrice(courseId: 1, newPrice: 549.99m); // valid
        ChangePrice(courseId: 1, newPrice: -5m);     // invalid price
        ChangePrice(courseId: 99, newPrice: 100m);   // not found

        Console.WriteLine();
        UpdateProgress(studentId: 2, courseId: 1, progress: 70);   // valid
        UpdateProgress(studentId: 2, courseId: 1, progress: 150);  // out of range
        UpdateProgress(studentId: 2, courseId: 1, progress: 100);  // -> Completed
        UpdateProgress(studentId: 99, courseId: 1, progress: 50);  // not found

        Console.WriteLine();
        PublishCourse(courseId: 4);   // Docker Fundamentals (change the Id if yours is different)
        PublishCourse(courseId: 4);   // already published
        PublishCourse(courseId: 99);  // not found

        // ================= DELETE =================
        Console.WriteLine();
        Console.WriteLine("=== DELETE ===");
        Unenroll(studentId: 4, courseId: 1);   // removes enrollment
        Unenroll(studentId: 4, courseId: 1);   // not found now

        Console.WriteLine();
        DeleteCategoryUnsafe(categoryId: 1);   // has sub-categories -> DB refuses, we catch it
        DeleteCategorySafe(categoryId: 1);     // checks first -> friendly message
        var tempCategoryId = CreateTempCategory();
        DeleteCategorySafe(tempCategoryId);    // leaf category -> deleted

        Console.WriteLine();
        var tempCourseId = CreateTempCourse(); // temporary course with 2 enrollments
        DeleteCourse(tempCourseId);            // enrollments are cascade-deleted
    }

    // ---------------------------------------------------------------
    // CREATE
    // ---------------------------------------------------------------

    static void AddInstructor()
    {
        using var context = new AppDbContext();

        var email = "khaled.samir@example.com";

        if (context.Instructors.Any(i => i.Email == email))
        {
            Console.WriteLine($"Instructor with email {email} already exists.");
            return;
        }

        var instructor = new Instructor
        {
            FullName = "Khaled Samir",
            Email = email,
            Bio = "Cloud and DevOps trainer",
            JoinDate = DateTime.Now
        };

        context.Instructors.Add(instructor);
        context.SaveChanges();

        Console.WriteLine($"Instructor added. Generated Id = {instructor.Id}");
    }

    static void AddCourse(int instructorId, int categoryId)
    {
        using var context = new AppDbContext();

        if (!context.Instructors.Any(i => i.Id == instructorId))
        {
            Console.WriteLine($"Cannot add course: instructor {instructorId} does not exist.");
            return;
        }

        if (!context.Categories.Any(c => c.Id == categoryId))
        {
            Console.WriteLine($"Cannot add course: category {categoryId} does not exist.");
            return;
        }

        var title = "Docker Fundamentals";

        if (context.Courses.Any(c => c.Title == title))
        {
            Console.WriteLine($"Course '{title}' already exists.");
            return;
        }

        var course = new Course
        {
            Title = title,
            Description = "Containers from zero to hero",
            Price = 600m,
            Level = CourseLevel.Beginner,
            IsPublished = false,
            PublishedDate = null,
            InstructorId = instructorId,
            CategoryId = categoryId
        };

        context.Courses.Add(course);
        context.SaveChanges();

        Console.WriteLine($"Course added. Generated Id = {course.Id}");
    }

    static void AddStudents()
    {
        using var context = new AppDbContext();

        if (context.Students.Any(s => s.Email == "nour.fathy@example.com"))
        {
            Console.WriteLine("Students already added before.");
            return;
        }

        var students = new List<Student>
        {
            new Student
            {
                FullName = "Nour Fathy",
                Email = "nour.fathy@example.com",
                DateOfBirth = new DateTime(2002, 2, 12)
            },
            new Student
            {
                FullName = "Hana Tarek",
                Email = "hana.tarek@example.com",
                DateOfBirth = new DateTime(2000, 9, 30)
            },
            new Student
            {
                FullName = "Karim Wael",
                Email = "karim.wael@example.com",
                DateOfBirth = new DateTime(1998, 12, 5)
            }
        };

        context.Students.AddRange(students);
        context.SaveChanges();

        Console.WriteLine("Students added. Generated Ids:");
        foreach (var s in students)
        {
            Console.WriteLine($"  {s.FullName} -> Id = {s.Id}");
        }
    }

    static void EnrollStudent(int studentId, int courseId)
    {
        using var context = new AppDbContext();

        if (!context.Students.Any(s => s.Id == studentId))
        {
            Console.WriteLine($"Enrollment refused: student {studentId} does not exist.");
            return;
        }

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Enrollment refused: course {courseId} does not exist.");
            return;
        }

        if (!course.IsPublished)
        {
            Console.WriteLine($"Enrollment refused: course '{course.Title}' is not published.");
            return;
        }

        if (context.Enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId))
        {
            Console.WriteLine($"Enrollment refused: student {studentId} is already enrolled in course {courseId}.");
            return;
        }

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.Now,
            Progress = 0,
            Status = EnrollmentStatus.Active,
            FinalGrade = null
        };

        context.Enrollments.Add(enrollment);
        context.SaveChanges();

        Console.WriteLine($"Student {studentId} enrolled in course '{course.Title}'.");
    }

    // ---------------------------------------------------------------
    // READ
    // ---------------------------------------------------------------

    static void FindCourse(int id, string title)
    {
        using var context = new AppDbContext();

        var byId = context.Courses.Find(id);
        if (byId == null)
        {
            Console.WriteLine($"Find by Id {id}: not found.");
        }
        else
        {
            Console.WriteLine($"Find by Id {id}: {byId.Title} | {byId.Level} | Price = {byId.Price}");
        }

        var byTitle = context.Courses.FirstOrDefault(c => c.Title == title);
        if (byTitle == null)
        {
            Console.WriteLine($"Find by title '{title}': not found.");
        }
        else
        {
            Console.WriteLine($"Find by title '{title}': Id = {byTitle.Id} | {byTitle.Level} | Price = {byTitle.Price}");
        }
    }

    static void FilterCourses(decimal minPrice, decimal maxPrice)
    {
        using var context = new AppDbContext();

        if (minPrice > maxPrice)
        {
            Console.WriteLine("Invalid range: the minimum price is greater than the maximum price.");
            return;
        }

        var courses = context.Courses
            .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
            .OrderByDescending(c => c.Price)
            .Select(c => new { c.Title, c.Level, c.Price })
            .ToList();

        Console.WriteLine($"Courses priced between {minPrice} and {maxPrice}:");

        if (courses.Count == 0)
        {
            Console.WriteLine("  No courses found in this price range.");
            return;
        }

        foreach (var c in courses)
        {
            Console.WriteLine($"  {c.Title} | {c.Level} | {c.Price}");
        }
    }

    // Read: direct sub-categories of one category (no Include needed)
    static void ShowSubCategories(int parentId)
    {
        using var context = new AppDbContext();

        var parent = context.Categories.Find(parentId);
        if (parent == null)
        {
            Console.WriteLine($"Sub-categories: category {parentId} not found.");
            return;
        }

        var children = context.Categories
            .Where(c => c.ParentCategoryId == parentId)
            .ToList();

        Console.WriteLine($"Sub-categories of '{parent.Name}':");

        if (children.Count == 0)
        {
            Console.WriteLine("  (none)");
            return;
        }

        foreach (var c in children)
        {
            Console.WriteLine($"  {c.Name}");
        }
    }

    // Read: top-level categories are the ones with no parent
    static void ShowTopLevelCategories()
    {
        using var context = new AppDbContext();

        var topLevel = context.Categories
            .Where(c => c.ParentCategoryId == null)
            .ToList();

        Console.WriteLine("Top-level categories:");
        foreach (var c in topLevel)
        {
            Console.WriteLine($"  {c.Name}");
        }
    }

    // Read: students enrolled in a course, in two simple queries (no joins)
    static void ShowRoster(int courseId)
    {
        using var context = new AppDbContext();

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Roster: course {courseId} not found.");
            return;
        }

        // Step 1: the ids of the enrolled students
        var studentIds = context.Enrollments
            .Where(e => e.CourseId == courseId)
            .Select(e => e.StudentId)
            .ToList();

        // Step 2: the students with those ids
        var students = context.Students
            .Where(s => studentIds.Contains(s.Id))
            .ToList();

        Console.WriteLine($"Roster of '{course.Title}' ({students.Count} students):");

        if (students.Count == 0)
        {
            Console.WriteLine("  (no students enrolled)");
            return;
        }

        foreach (var s in students)
        {
            Console.WriteLine($"  {s.FullName} ({s.Email})");
        }
    }

    // ---------------------------------------------------------------
    // UPDATE
    // ---------------------------------------------------------------

    static void ChangePrice(int courseId, decimal newPrice)
    {
        using var context = new AppDbContext();

        if (newPrice < 0)
        {
            Console.WriteLine($"Price change refused: {newPrice} is not a valid price.");
            return;
        }

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Price change refused: course {courseId} not found.");
            return;
        }

        var oldPrice = course.Price;
        course.Price = newPrice;
        context.SaveChanges();

        Console.WriteLine($"Price of '{course.Title}' changed from {oldPrice} to {newPrice}.");
    }

    // Update: progress must be 0-100; 100 marks the enrollment as Completed
    static void UpdateProgress(int studentId, int courseId, int progress)
    {
        using var context = new AppDbContext();

        if (progress < 0 || progress > 100)
        {
            Console.WriteLine($"Progress update refused: {progress} is outside 0-100.");
            return;
        }

        // Composite key -> Find takes both key values in order
        var enrollment = context.Enrollments.Find(studentId, courseId);
        if (enrollment == null)
        {
            Console.WriteLine($"Progress update refused: student {studentId} is not enrolled in course {courseId}.");
            return;
        }

        enrollment.Progress = progress;

        if (progress == 100)
        {
            enrollment.Status = EnrollmentStatus.Completed;
        }
        else if (enrollment.Status == EnrollmentStatus.Completed)
        {
            enrollment.Status = EnrollmentStatus.Active;
        }

        context.SaveChanges();

        Console.WriteLine($"Student {studentId} progress in course {courseId} = {progress}% ({enrollment.Status}).");
    }

    static void PublishCourse(int courseId)
    {
        using var context = new AppDbContext();

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Publish refused: course {courseId} not found.");
            return;
        }

        if (course.IsPublished)
        {
            Console.WriteLine($"Publish refused: '{course.Title}' is already published.");
            return;
        }

        course.IsPublished = true;
        course.PublishedDate = DateTime.Now;
        context.SaveChanges();

        Console.WriteLine($"Course '{course.Title}' published on {course.PublishedDate:yyyy-MM-dd}.");
    }

    // ---------------------------------------------------------------
    // DELETE
    // ---------------------------------------------------------------

    static void Unenroll(int studentId, int courseId)
    {
        using var context = new AppDbContext();

        var enrollment = context.Enrollments.Find(studentId, courseId);
        if (enrollment == null)
        {
            Console.WriteLine($"Unenroll refused: student {studentId} is not enrolled in course {courseId}.");
            return;
        }

        context.Enrollments.Remove(enrollment);
        context.SaveChanges();

        Console.WriteLine($"Student {studentId} was unenrolled from course {courseId}.");
    }

    // Delete category - version 1: just try it and catch the database error
    static void DeleteCategoryUnsafe(int categoryId)
    {
        using var context = new AppDbContext();

        var category = context.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"[Unsafe] Category {categoryId} not found.");
            return;
        }

        try
        {
            context.Categories.Remove(category);
            context.SaveChanges();
            Console.WriteLine($"[Unsafe] Category '{category.Name}' deleted.");
        }
        catch (DbUpdateException ex)
        {
            // Restrict delete behavior: SQL Server refuses to delete a parent that is still referenced
            Console.WriteLine($"[Unsafe] Delete failed: {ex.InnerException?.Message ?? ex.Message}");
        }
    }

    // Delete category - version 2: check first, then delete only if safe
    static void DeleteCategorySafe(int categoryId)
    {
        using var context = new AppDbContext();

        var category = context.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"[Safe] Category {categoryId} not found.");
            return;
        }

        if (context.Categories.Any(c => c.ParentCategoryId == categoryId))
        {
            Console.WriteLine($"[Safe] Cannot delete '{category.Name}': it still has sub-categories.");
            return;
        }

        if (context.Courses.Any(c => c.CategoryId == categoryId))
        {
            Console.WriteLine($"[Safe] Cannot delete '{category.Name}': it still has courses.");
            return;
        }

        context.Categories.Remove(category);
        context.SaveChanges();

        Console.WriteLine($"[Safe] Category '{category.Name}' deleted.");
    }

    // Delete course: show the enrollment count before and after
    static void DeleteCourse(int courseId)
    {
        using var context = new AppDbContext();

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Delete refused: course {courseId} not found.");
            return;
        }

        var before = context.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments of '{course.Title}' before delete: {before}");

        context.Courses.Remove(course);
        context.SaveChanges();

        var after = context.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments of course {courseId} after delete: {after}");

        
    }

    // ---------------------------------------------------------------
    // Helpers used only to make the delete demos re-runnable
    // ---------------------------------------------------------------

    static int CreateTempCategory()
    {
        using var context = new AppDbContext();

        var existing = context.Categories.FirstOrDefault(c => c.Name == "Temporary Category");
        if (existing != null)
        {
            return existing.Id;
        }

        var category = new Category
        {
            Name = "Temporary Category",
            Description = "Created only to be deleted",
            ParentCategoryId = null
        };

        context.Categories.Add(category);
        context.SaveChanges();

        return category.Id;
    }

    static int CreateTempCourse()
    {
        using var context = new AppDbContext();

        var course = new Course
        {
            Title = "Temporary Course",
            Description = "Created only to be deleted",
            Price = 100m,
            Level = CourseLevel.Beginner,
            IsPublished = true,
            PublishedDate = DateTime.Now,
            InstructorId = 1,
            CategoryId = 3,
            Enrollments = new List<Enrollment>
            {
                new Enrollment { StudentId = 1, EnrollmentDate = DateTime.Now, Progress = 0, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = 2, EnrollmentDate = DateTime.Now, Progress = 0, Status = EnrollmentStatus.Active }
            }
        };

        context.Courses.Add(course);
        context.SaveChanges();

        return course.Id;
    }
}