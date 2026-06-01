using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public List<Course> Courses { get; set; }

    public Student(int studentId, string name, int age)
    {
        StudentId = studentId;
        Name = name;
        Age = age;
        Courses = new List<Course>();
    }

    public bool Enroll(Course course)
    {
        if (Courses.Any(c => c.CourseId == course.CourseId))
            return false;

        Courses.Add(course);
        return true;
    }

    public string PrintDetails()
    {
        string courses = Courses.Count == 0
            ? "No courses"
            : string.Join(", ", Courses.Select(c => c.Title));

        return $"ID: {StudentId}, Name: {Name}, Age: {Age}, Courses: {courses}";
    }
}

class Instructor
{
    public int InstructorId { get; set; }
    public string Name { get; set; }
    public string Specialization { get; set; }

    public Instructor(int instructorId, string name, string specialization)
    {
        InstructorId = instructorId;
        Name = name;
        Specialization = specialization;
    }

    public string PrintDetails()
    {
        return $"ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
    }
}

class Course
{
    public int CourseId { get; set; }
    public string Title { get; set; }
    public Instructor Instructor { get; set; }

    public Course(int courseId, string title, Instructor instructor)
    {
        CourseId = courseId;
        Title = title;
        Instructor = instructor;
    }

    public string PrintDetails()
    {
        return $"ID: {CourseId}, Title: {Title}, Instructor: {Instructor.Name}";
    }
}

class SchoolStudentManager
{
    public List<Student> Students { get; set; } = new List<Student>();
    public List<Course> Courses { get; set; } = new List<Course>();
    public List<Instructor> Instructors { get; set; } = new List<Instructor>();

    public bool AddStudent(Student student)
    {
        if (FindStudent(student.StudentId) != null)
            return false;

        Students.Add(student);
        return true;
    }

    public bool AddCourse(Course course)
    {
        if (FindCourse(course.CourseId) != null)
            return false;

        Courses.Add(course);
        return true;
    }

    public bool AddInstructor(Instructor instructor)
    {
        if (FindInstructor(instructor.InstructorId) != null)
            return false;

        Instructors.Add(instructor);
        return true;
    }

    public Student FindStudent(int studentId)
    {
        return Students.FirstOrDefault(s => s.StudentId == studentId);
    }

    public Student FindStudentByName(string name)
    {
        return Students.FirstOrDefault(s => s.Name.ToLower().Contains(name.ToLower()));
    }

    public Course FindCourse(int courseId)
    {
        return Courses.FirstOrDefault(c => c.CourseId == courseId);
    }

    public Course FindCourseByName(string name)
    {
        return Courses.FirstOrDefault(c => c.Title.ToLower().Contains(name.ToLower()));
    }

    public Instructor FindInstructor(int instructorId)
    {
        return Instructors.FirstOrDefault(i => i.InstructorId == instructorId);
    }

    public bool EnrollStudentInCourse(int studentId, int courseId)
    {
        Student student = FindStudent(studentId);
        Course course = FindCourse(courseId);

        if (student == null || course == null)
            return false;

        return student.Enroll(course);
    }

    public bool UpdateStudent(int studentId, string newName, int newAge)
    {
        Student student = FindStudent(studentId);

        if (student == null)
            return false;

        student.Name = newName;
        student.Age = newAge;
        return true;
    }

    public bool DeleteStudent(int studentId)
    {
        Student student = FindStudent(studentId);

        if (student == null)
            return false;

        Students.Remove(student);
        return true;
    }

    public bool IsStudentEnrolledInCourse(int studentId, int courseId)
    {
        Student student = FindStudent(studentId);

        if (student == null)
            return false;

        return student.Courses.Any(c => c.CourseId == courseId);
    }

    public string GetInstructorNameByCourseName(string courseName)
    {
        Course course = FindCourseByName(courseName);

        if (course == null)
            return "Course not found";

        return course.Instructor.Name;
    }
}

class Program
{
    static SchoolStudentManager manager = new SchoolStudentManager();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== Student Management System =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. Enroll Student in Course");
            Console.WriteLine("5. Show All Students");
            Console.WriteLine("6. Show All Courses");
            Console.WriteLine("7. Show All Instructors");
            Console.WriteLine("8. Find Student by ID or Name");
            Console.WriteLine("9. Find Course by ID or Name");
            Console.WriteLine("10. Exit");
            Console.WriteLine("11. Check Student Enrolled in Course");
            Console.WriteLine("12. Get Instructor Name by Course Name");
            Console.WriteLine("13. Update Student");
            Console.WriteLine("14. Delete Student");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddStudent(); break;
                case "2": AddInstructor(); break;
                case "3": AddCourse(); break;
                case "4": EnrollStudent(); break;
                case "5": ShowAllStudents(); break;
                case "6": ShowAllCourses(); break;
                case "7": ShowAllInstructors(); break;
                case "8": FindStudent(); break;
                case "9": FindCourse(); break;
                case "10": return;
                case "11": CheckEnrollment(); break;
                case "12": GetInstructorByCourseName(); break;
                case "13": UpdateStudent(); break;
                case "14": DeleteStudent(); break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    static void AddStudent()
    {
        Console.Write("Enter Student ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Student Age: ");
        int age = int.Parse(Console.ReadLine());

        Student student = new Student(id, name, age);

        Console.WriteLine(manager.AddStudent(student)
            ? "Student added successfully."
            : "Student ID already exists.");
    }

    static void AddInstructor()
    {
        Console.Write("Enter Instructor ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter Instructor Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Specialization: ");
        string specialization = Console.ReadLine();

        Instructor instructor = new Instructor(id, name, specialization);

        Console.WriteLine(manager.AddInstructor(instructor)
            ? "Instructor added successfully."
            : "Instructor ID already exists.");
    }

    static void AddCourse()
    {
        if (manager.Instructors.Count == 0)
        {
            Console.WriteLine("Please add an instructor first.");
            return;
        }

        ShowAllInstructors();

        Console.Write("Enter Course ID: ");
        int courseId = int.Parse(Console.ReadLine());

        Console.Write("Enter Course Title: ");
        string title = Console.ReadLine();

        Console.Write("Enter Instructor ID: ");
        int instructorId = int.Parse(Console.ReadLine());

        Instructor instructor = manager.FindInstructor(instructorId);

        if (instructor == null)
        {
            Console.WriteLine("Instructor not found.");
            return;
        }

        Course course = new Course(courseId, title, instructor);

        Console.WriteLine(manager.AddCourse(course)
            ? "Course added successfully."
            : "Course ID already exists.");
    }

    static void EnrollStudent()
    {
        Console.Write("Enter Student ID: ");
        int studentId = int.Parse(Console.ReadLine());

        Console.Write("Enter Course ID: ");
        int courseId = int.Parse(Console.ReadLine());

        Console.WriteLine(manager.EnrollStudentInCourse(studentId, courseId)
            ? "Student enrolled successfully."
            : "Enrollment failed. Student/Course not found or already enrolled.");
    }

    static void ShowAllStudents()
    {
        if (manager.Students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        foreach (Student student in manager.Students)
            Console.WriteLine(student.PrintDetails());
    }

    static void ShowAllCourses()
    {
        if (manager.Courses.Count == 0)
        {
            Console.WriteLine("No courses found.");
            return;
        }

        foreach (Course course in manager.Courses)
            Console.WriteLine(course.PrintDetails());
    }

    static void ShowAllInstructors()
    {
        if (manager.Instructors.Count == 0)
        {
            Console.WriteLine("No instructors found.");
            return;
        }

        foreach (Instructor instructor in manager.Instructors)
            Console.WriteLine(instructor.PrintDetails());
    }

    static void FindStudent()
    {
        Console.Write("Search by ID or Name: ");
        string input = Console.ReadLine();

        Student student;

        if (int.TryParse(input, out int id))
            student = manager.FindStudent(id);
        else
            student = manager.FindStudentByName(input);

        Console.WriteLine(student != null ? student.PrintDetails() : "Student not found.");
    }

    static void FindCourse()
    {
        Console.Write("Search by ID or Name: ");
        string input = Console.ReadLine();

        Course course;

        if (int.TryParse(input, out int id))
            course = manager.FindCourse(id);
        else
            course = manager.FindCourseByName(input);

        Console.WriteLine(course != null ? course.PrintDetails() : "Course not found.");
    }

    static void UpdateStudent()
    {
        Console.Write("Enter Student ID to update: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter New Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter New Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.WriteLine(manager.UpdateStudent(id, name, age)
            ? "Student updated successfully."
            : "Student not found.");
    }

    static void DeleteStudent()
    {
        Console.Write("Enter Student ID to delete: ");
        int id = int.Parse(Console.ReadLine());

        Console.WriteLine(manager.DeleteStudent(id)
            ? "Student deleted successfully."
            : "Student not found.");
    }

    static void CheckEnrollment()
    {
        Console.Write("Enter Student ID: ");
        int studentId = int.Parse(Console.ReadLine());

        Console.Write("Enter Course ID: ");
        int courseId = int.Parse(Console.ReadLine());

        bool enrolled = manager.IsStudentEnrolledInCourse(studentId, courseId);

        Console.WriteLine(enrolled
            ? "Yes, student is enrolled in this course."
            : "No, student is not enrolled in this course.");
    }

    static void GetInstructorByCourseName()
    {
        Console.Write("Enter Course Name: ");
        string courseName = Console.ReadLine();

        Console.WriteLine("Instructor: " + manager.GetInstructorNameByCourseName(courseName));
    }
}