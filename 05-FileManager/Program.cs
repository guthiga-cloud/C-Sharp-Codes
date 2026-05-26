using System;
using System.IO;

namespace FileManagerApp
{
    class FileManager
    {
        private string currentDirectory;
        
        public FileManager()
        {
            currentDirectory = Directory.GetCurrentDirectory();
        }
        
        public void CreateFile(string filename, string content)
        {
            string path = Path.Combine(currentDirectory, filename);
            File.WriteAllText(path, content);
            Console.WriteLine($"✓ File created: {filename}");
        }
        
        public void ReadFile(string filename)
        {
            string path = Path.Combine(currentDirectory, filename);
            if (File.Exists(path))
            {
                string content = File.ReadAllText(path);
                Console.WriteLine($"\n=== Content of {filename} ===\n{content}");
            }
            else
            {
                Console.WriteLine("File not found!");
            }
        }
        
        public void AppendToFile(string filename, string content)
        {
            string path = Path.Combine(currentDirectory, filename);
            File.AppendAllText(path, content);
            Console.WriteLine($"✓ Content appended to {filename}");
        }
        
        public void DeleteFile(string filename)
        {
            string path = Path.Combine(currentDirectory, filename);
            if (File.Exists(path))
            {
                File.Delete(path);
                Console.WriteLine($"✓ File deleted: {filename}");
            }
            else
            {
                Console.WriteLine("File not found!");
            }
        }
        
        public void ListFiles()
        {
            string[] files = Directory.GetFiles(currentDirectory);
            Console.WriteLine($"\n=== Files in {currentDirectory} ===");
            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);
                Console.WriteLine($"{Path.GetFileName(file)} - {info.Length} bytes - Modified: {info.LastWriteTime}");
            }
        }
        
        public void CreateDirectory(string dirName)
        {
            string path = Path.Combine(currentDirectory, dirName);
            Directory.CreateDirectory(path);
            Console.WriteLine($"✓ Directory created: {dirName}");
        }
        
        public void CopyFile(string source, string destination)
        {
            string sourcePath = Path.Combine(currentDirectory, source);
            string destPath = Path.Combine(currentDirectory, destination);
            File.Copy(sourcePath, destPath, true);
            Console.WriteLine($"✓ File copied from {source} to {destination}");
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            FileManager fm = new FileManager();
            
            while (true)
            {
                Console.WriteLine("\n=== FILE MANAGER ===");
                Console.WriteLine("1. Create File");
                Console.WriteLine("2. Read File");
                Console.WriteLine("3. Append to File");
                Console.WriteLine("4. Delete File");
                Console.WriteLine("5. List Files");
                Console.WriteLine("6. Create Directory");
                Console.WriteLine("7. Copy File");
                Console.WriteLine("8. Exit");
                Console.Write("Choose option: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        Console.Write("Filename: ");
                        string filename = Console.ReadLine();
                        Console.Write("Content: ");
                        string content = Console.ReadLine();
                        fm.CreateFile(filename, content);
                        break;
                    case "2":
                        Console.Write("Filename to read: ");
                        fm.ReadFile(Console.ReadLine());
                        break;
                    case "3":
                        Console.Write("Filename: ");
                        filename = Console.ReadLine();
                        Console.Write("Content to append: ");
                        content = Console.ReadLine();
                        fm.AppendToFile(filename, content);
                        break;
                    case "4":
                        Console.Write("Filename to delete: ");
                        fm.DeleteFile(Console.ReadLine());
                        break;
                    case "5":
                        fm.ListFiles();
                        break;
                    case "6":
                        Console.Write("Directory name: ");
                        fm.CreateDirectory(Console.ReadLine());
                        break;
                    case "7":
                        Console.Write("Source file: ");
                        string source = Console.ReadLine();
                        Console.Write("Destination file: ");
                        string dest = Console.ReadLine();
                        fm.CopyFile(source, dest);
                        break;
                    case "8":
                        Console.WriteLine("Goodbye!");
                        return;
                }
            }
        }
    }
}
