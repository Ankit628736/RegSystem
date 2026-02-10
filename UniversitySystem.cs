using System;
using System.Collections.Generic;
using System.Linq;

namespace University_Course_Registration_System
{
    // =========================
    // University System Class
    // =========================
    public class UniversitySystem
    {
        public Dictionary<string, Course> AvailableCourses { get; private set; }
        public Dictionary<string, Student> Students { get; private set; }

        public UniversitySystem()
        {
            AvailableCourses = new Dictionary<string, Course>();
            Students = new Dictionary<string, Student>();
        }

        public void AddCourse(string code, string name, int credits, int maxCapacity = 50, List<string> prerequisites = null)
        {
            // TODO:
            // 1. Throw ArgumentException if course code exists
            if (AvailableCourses.ContainsKey(code))
                throw new ArgumentException("Course already exists.");

            // 2. Create Course object
            // 3. Add to AvailableCourses
            AvailableCourses.Add(code, new Course(code, name, credits, maxCapacity, prerequisites));
        }

        public void AddStudent(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
        {
            // TODO:
            // 1. Throw ArgumentException if student ID exists
            if (Students.ContainsKey(id))
                throw new ArgumentException("Student already exists.");

            // 2. Create Student object
            // 3. Add to Students dictionary
            Students.Add(id, new Student(id, name, major, maxCredits, completedCourses));
        }

        public bool RegisterStudentForCourse(string studentId, string courseCode)
        {
            // TODO:
            // 1. Validate student and course existence
            if (!Students.ContainsKey(studentId) || !AvailableCourses.ContainsKey(courseCode))
            {
                Console.WriteLine("Student or course not found.");
                return false;
            }

            // 2. Call student.AddCourse(course)
            bool success = Students[studentId].AddCourse(AvailableCourses[courseCode]);

            // 3. Display meaningful messages
            Console.WriteLine(success ? "Registration successful." : "Registration failed.");
            return success;
        }

        public bool DropStudentFromCourse(string studentId, string courseCode)
        {
            // TODO:
            // 1. Validate student existence
            if (!Students.ContainsKey(studentId))
            {
                Console.WriteLine("Student not found.");
                return false;
            }

            return Students[studentId].DropCourse(courseCode);
        }

        public void DisplayAllCourses()
        {
            // TODO:
            // Display course code, name, credits, enrollment info
            foreach (var c in AvailableCourses.Values)
                Console.WriteLine($"{c.CourseCode} | {c.CourseName} | {c.Credits} | {c.GetEnrollmentInfo()}");
        }

        public void DisplayStudentSchedule(string studentId)
        {
            // TODO:
            // Validate student existence
            // Call student.DisplaySchedule()
            if (!Students.ContainsKey(studentId))
            {
                Console.WriteLine("Student not found.");
                return;
            }

            Students[studentId].DisplaySchedule();
        }

        public void DisplaySystemSummary()
        {
            // TODO:
            // Display total students, total courses, average enrollment
            int totalEnroll = AvailableCourses.Values.Sum(c =>
                int.Parse(c.GetEnrollmentInfo().Split('/')[0]));

            double avg = AvailableCourses.Count == 0 ? 0 : (double)totalEnroll / AvailableCourses.Count;

            Console.WriteLine($"Total Students: {Students.Count}");
            Console.WriteLine($"Total Courses: {AvailableCourses.Count}");
            Console.WriteLine($"Average Enrollment: {avg:F1}");
        }
    }
}
