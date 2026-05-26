using System;
using System.Text;
using System.Linq;

namespace StringUtilities
{
    class StringManipulator
    {
        public string ReverseString(string str)
        {
            char[] chars = str.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }
        
        public int CountVowels(string str)
        {
            return str.ToLower().Count(c => "aeiou".Contains(c));
        }
        
        public int CountConsonants(string str)
        {
            return str.ToLower().Count(c => "bcdfghjklmnpqrstvwxyz".Contains(c));
        }
        
        public bool IsPalindrome(string str)
        {
            string cleaned = new string(str.ToLower().Where(char.IsLetterOrDigit).ToArray());
            return cleaned == ReverseString(cleaned);
        }
        
        public string CapitalizeWords(string str)
        {
            return string.Join(" ", str.Split(' ').Select(word => 
                char.ToUpper(word[0]) + word.Substring(1).ToLower()));
        }
        
        public int CountWords(string str)
        {
            return str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }
        
        public string Truncate(string str, int maxLength)
        {
            if (str.Length <= maxLength) return str;
            return str.Substring(0, maxLength) + "...";
        }
        
        public string RemoveDuplicates(string str)
        {
            return new string(str.ToCharArray().Distinct().ToArray());
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            StringManipulator manipulator = new StringManipulator();
            
            Console.WriteLine("=== String Utilities Demo ===\n");
            
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();
            
            Console.WriteLine($"\nOriginal: {input}");
            Console.WriteLine($"Reversed: {manipulator.ReverseString(input)}");
            Console.WriteLine($"Vowels: {manipulator.CountVowels(input)}");
            Console.WriteLine($"Consonants: {manipulator.CountConsonants(input)}");
            Console.WriteLine($"Word count: {manipulator.CountWords(input)}");
            Console.WriteLine($"Capitalized: {manipulator.CapitalizeWords(input)}");
            Console.WriteLine($"Without duplicates: {manipulator.RemoveDuplicates(input)}");
            Console.WriteLine($"Truncated (10 chars): {manipulator.Truncate(input, 10)}");
            Console.WriteLine($"Is Palindrome: {manipulator.IsPalindrome(input)}");
            
            // Test with known palindrome
            Console.WriteLine($"\n'racecar' is palindrome: {manipulator.IsPalindrome("racecar")}");
            Console.WriteLine($"'hello' is palindrome: {manipulator.IsPalindrome("hello")}");
        }
    }
}
