using System;
using System.Collections.Generic;
using System.Linq;

namespace TodoListApp
{
    class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        
        public Task(int id, string title, string description)
        {
            Id = id;
            Title = title;
            Description = description;
            IsCompleted = false;
            CreatedAt = DateTime.Now;
        }
    }
    
    class TodoManager
    {
        private List<Task> tasks = new List<Task>();
        private int nextId = 1;
        
        public void AddTask(string title, string description = "")
        {
            tasks.Add(new Task(nextId++, title, description));
            Console.WriteLine("✓ Task added successfully!");
        }
        
        public void CompleteTask(int id)
        {
            var task = tasks.Find(t => t.Id == id);
            if (task != null && !task.IsCompleted)
            {
                task.IsCompleted = true;
                task.CompletedAt = DateTime.Now;
                Console.WriteLine($"✓ Task '{task.Title}' completed!");
            }
            else
            {
                Console.WriteLine("Task not found or already completed!");
            }
        }
        
        public void DeleteTask(int id)
        {
            var task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                Console.WriteLine($"✓ Task '{task.Title}' deleted!");
            }
            else
            {
                Console.WriteLine("Task not found!");
            }
        }
        
        public void ShowAllTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found!");
                return;
            }
            
            Console.WriteLine("\n=== All Tasks ===");
            foreach (var task in tasks)
            {
                string status = task.IsCompleted ? "[✓]" : "[ ]";
                Console.WriteLine($"{status} {task.Id}. {task.Title} - {task.Description}");
                if (task.IsCompleted)
                    Console.WriteLine($"   Completed: {task.CompletedAt}");
            }
        }
        
        public void ShowPendingTasks()
        {
            var pending = tasks.Where(t => !t.IsCompleted).ToList();
            if (pending.Count == 0)
            {
                Console.WriteLine("No pending tasks!");
                return;
            }
            
            Console.WriteLine("\n=== Pending Tasks ===");
            foreach (var task in pending)
            {
                Console.WriteLine($"[ ] {task.Id}. {task.Title} - Created: {task.CreatedAt.ToShortDateString()}");
            }
        }
        
        public void SearchTasks(string keyword)
        {
            var results = tasks.Where(t => t.Title.Contains(keyword) || t.Description.Contains(keyword)).ToList();
            if (results.Count == 0)
            {
                Console.WriteLine("No matching tasks found!");
                return;
            }
            
            Console.WriteLine($"\n=== Search Results for '{keyword}' ===");
            foreach (var task in results)
            {
                string status = task.IsCompleted ? "[✓]" : "[ ]";
                Console.WriteLine($"{status} {task.Id}. {task.Title}");
            }
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            TodoManager manager = new TodoManager();
            
            while (true)
            {
                Console.WriteLine("\n=== TODO LIST MANAGER ===");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Complete Task");
                Console.WriteLine("3. Delete Task");
                Console.WriteLine("4. Show All Tasks");
                Console.WriteLine("5. Show Pending Tasks");
                Console.WriteLine("6. Search Tasks");
                Console.WriteLine("7. Exit");
                Console.Write("Choose option: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        Console.Write("Enter title: ");
                        string title = Console.ReadLine();
                        Console.Write("Enter description (optional): ");
                        string desc = Console.ReadLine();
                        manager.AddTask(title, desc);
                        break;
                    case "2":
                        Console.Write("Enter task ID to complete: ");
                        manager.CompleteTask(int.Parse(Console.ReadLine()));
                        break;
                    case "3":
                        Console.Write("Enter task ID to delete: ");
                        manager.DeleteTask(int.Parse(Console.ReadLine()));
                        break;
                    case "4":
                        manager.ShowAllTasks();
                        break;
                    case "5":
                        manager.ShowPendingTasks();
                        break;
                    case "6":
                        Console.Write("Enter search keyword: ");
                        manager.SearchTasks(Console.ReadLine());
                        break;
                    case "7":
                        Console.WriteLine("Goodbye!");
                        return;
                }
            }
        }
    }
}
