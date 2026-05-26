using System;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Advanced Calculator ===");
            Calculator calc = new Calculator();
            
            while (true)
            {
                Console.WriteLine("\n1. Add");
                Console.WriteLine("2. Subtract");
                Console.WriteLine("3. Multiply");
                Console.WriteLine("4. Divide");
                Console.WriteLine("5. Power");
                Console.WriteLine("6. Square Root");
                Console.WriteLine("7. Exit");
                Console.Write("Choose option: ");
                
                string choice = Console.ReadLine();
                if (choice == "7") break;
                
                Console.Write("Enter first number: ");
                double a = Convert.ToDouble(Console.ReadLine());
                
                if (choice != "6")
                {
                    Console.Write("Enter second number: ");
                    double b = Convert.ToDouble(Console.ReadLine());
                    
                    switch (choice)
                    {
                        case "1": Console.WriteLine($"Result: {calc.Add(a, b)}"); break;
                        case "2": Console.WriteLine($"Result: {calc.Subtract(a, b)}"); break;
                        case "3": Console.WriteLine($"Result: {calc.Multiply(a, b)}"); break;
                        case "4": Console.WriteLine($"Result: {calc.Divide(a, b)}"); break;
                        case "5": Console.WriteLine($"Result: {calc.Power(a, b)}"); break;
                    }
                }
                else
                {
                    Console.WriteLine($"Result: {calc.SquareRoot(a)}");
                }
            }
        }
    }
    
    class Calculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;
        public double Divide(double a, double b) 
        { 
            if (b == 0) throw new DivideByZeroException("Cannot divide by zero");
            return a / b;
        }
        public double Power(double a, double b) => Math.Pow(a, b);
        public double SquareRoot(double a) 
        {
            if (a < 0) throw new ArgumentException("Cannot take square root of negative number");
            return Math.Sqrt(a);
        }
    }
}
