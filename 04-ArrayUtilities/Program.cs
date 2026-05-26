using System;
using System.Linq;

namespace ArrayUtilities
{
    class ArrayHelper
    {
        public int FindMax(int[] arr) => arr.Max();
        public int FindMin(int[] arr) => arr.Min();
        public double FindAverage(int[] arr) => arr.Average();
        public int Sum(int[] arr) => arr.Sum();
        
        public int[] RemoveDuplicates(int[] arr) => arr.Distinct().ToArray();
        
        public int[][] ChunkArray(int[] arr, int size)
        {
            int chunks = (int)Math.Ceiling((double)arr.Length / size);
            int[][] result = new int[chunks][];
            
            for (int i = 0; i < chunks; i++)
            {
                int chunkSize = Math.Min(size, arr.Length - i * size);
                result[i] = new int[chunkSize];
                Array.Copy(arr, i * size, result[i], 0, chunkSize);
            }
            return result;
        }
        
        public int[] ReverseArray(int[] arr)
        {
            int[] reversed = new int[arr.Length];
            Array.Copy(arr, reversed, arr.Length);
            Array.Reverse(reversed);
            return reversed;
        }
        
        public int[] SortArray(int[] arr)
        {
            int[] sorted = new int[arr.Length];
            Array.Copy(arr, sorted, arr.Length);
            Array.Sort(sorted);
            return sorted;
        }
        
        public int[] FindEvenNumbers(int[] arr) => arr.Where(n => n % 2 == 0).ToArray();
        public int[] FindOddNumbers(int[] arr) => arr.Where(n => n % 2 != 0).ToArray();
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            ArrayHelper helper = new ArrayHelper();
            
            Console.WriteLine("=== Array Utilities Demo ===\n");
            
            Console.Write("Enter numbers separated by spaces: ");
            int[] numbers = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            
            Console.WriteLine($"\nOriginal array: [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Max: {helper.FindMax(numbers)}");
            Console.WriteLine($"Min: {helper.FindMin(numbers)}");
            Console.WriteLine($"Sum: {helper.Sum(numbers)}");
            Console.WriteLine($"Average: {helper.FindAverage(numbers):F2}");
            Console.WriteLine($"Even numbers: [{string.Join(", ", helper.FindEvenNumbers(numbers))}]");
            Console.WriteLine($"Odd numbers: [{string.Join(", ", helper.FindOddNumbers(numbers))}]");
            Console.WriteLine($"Without duplicates: [{string.Join(", ", helper.RemoveDuplicates(numbers))}]");
            Console.WriteLine($"Sorted: [{string.Join(", ", helper.SortArray(numbers))}]");
            Console.WriteLine($"Reversed: [{string.Join(", ", helper.ReverseArray(numbers))}]");
            
            // Chunk array demo
            int chunkSize = 3;
            var chunks = helper.ChunkArray(numbers, chunkSize);
            Console.WriteLine($"\nChunked into size {chunkSize}:");
            for (int i = 0; i < chunks.Length; i++)
            {
                Console.WriteLine($"  Chunk {i + 1}: [{string.Join(", ", chunks[i])}]");
            }
        }
    }
}
