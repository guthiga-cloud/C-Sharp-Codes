using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagement
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Grade { get; set; }
        public double GPA { get; set; }
        
        public override string ToString()
        {
            return $"{Id}. {Name} | Age: {Age} | Grade: {Grade} | GPA: {GPA:F2}";
        }
    }
    
    class StudentManager
    {
        private List<Student> students = new List<Student>();
        private int nextId = 1;
        
        public void AddStudent(string name, int age, string grade, double gpa)
        {
            students.Add(new Student 
            { 
                Id = nextId++, 
                Name = name, 
                Age = age, 
                Grade = grade, 
                GPA = gpa 
            });
            Console.WriteLine($"✓ Student {name} added successfully!");
        }
        
        public void DisplayAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students found!");
                return;
            }
            
            Console.WriteLine("\n=== All Students ===");
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
        }
        
        public void SearchStudent(string name)
        {
            var results = students.Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            if (results.Count == 0)
            {
                Console.WriteLine("No students found!");
                return;
            }
            
            Console.WriteLine($"\n=== Search Results for '{name}' ===");
            foreach (var student in results)
            {
                Console.WriteLine(student);
            }
        }
        
        public void UpdateStudent(int id, string name, int age, string grade, double gpa)
        {
            var student = students.Find(s => s.Id == id);
            if (student != null)
            {
                student.Name = name;
                student.Age = age;
                student.Grade = grade;
                student.GPA = gpa;
                Console.WriteLine($"✓ Student {id} updated successfully!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }
        }
        
        public void DeleteStudent(int id)
        {
            var student = students.Find(s => s.Id == id);
            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine($"✓ Student {student.Name} deleted!");
            }
            else
            {
                Console.WriteLine("Student not found!");
            }
        }
        
        public void ShowStatistics()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students to analyze!");
                return;
            }
            
            Console.WriteLine("\n=== Statistics ===");
            Console.WriteLine($"Total Students: {students.Count}");
            Console.WriteLine($"Average Age: {students.Average(s => s.Age):F1}");
            Console.WriteLine($"Average GPA: {students.Average(s => s.GPA):F2}");
            Console.WriteLine($"Highest GPA: {students.Max(s => s.GPA):F2}");
            Console.WriteLine($"Lowest GPA: {students.Min(s => s.GPA):F2}");
            Console.WriteLine($"Students by Grade:");
            foreach (var grade in students.GroupBy(s => s.Grade))
            {
                Console.WriteLine($"  {grade.Key}: {grade.Count()} student(s)");
            }
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();
            
            while (true)
            {
                Console.WriteLine("\n=== STUDENT MANAGEMENT SYSTEM ===");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Display All Students");
                Console.WriteLine("3. Search Student");
                Console.WriteLine("4. Update Student");
                Console.WriteLine("5. Delete Student");
                Console.WriteLine("6. Show Statistics");
                Console.WriteLine("7. Exit");
                Console.Write("Choose option: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        Console.Write("Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Age: ");
                        int age = int.Parse(Console.ReadLine());
                        Console.Write("Grade (e.g., A, B, C): ");
                        string grade = Console.ReadLine();
                        Console.Write("GPA: ");
                        double gpa = double.Parse(Console.ReadLine());
                        manager.AddStudent(name, age, grade, gpa);
                        break;
                    case "2":
                        manager.DisplayAllStudents();
                        break;
                    case "3":
                        Console.Write("Enter name to search: ");
                        manager.SearchStudent(Console.ReadLine());
                        break;
                    case "4":
                        Console.Write("Student ID: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("New Name: ");
                        name = Console.ReadLine();
                        Console.Write("New Age: ");
                        age = int.Parse(Console.ReadLine());
                        Console.Write("New Grade: ");
                        grade = Console.ReadLine();
                        Console.Write("New GPA: ");
                        gpa = double.Parse(Console.ReadLine());
                        manager.UpdateStudent(id, name, age, grade, gpa);
                        break;
                    case "5":
                        Console.Write("Student ID to delete: ");
                        manager.DeleteStudent(int.Parse(Console.ReadLine()));
                        break;
                    case "6":
                        manager.ShowStatistics();
                        break;
                    case "7":
                        Console.WriteLine("Goodbye!");
                        return;
                }
            }
        }
    }
}
