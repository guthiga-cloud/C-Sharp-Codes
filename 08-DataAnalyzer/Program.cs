using System;
using System.Linq;
using System.Collections.Generic;

namespace DataAnalyzerApp
{
    class Statistics
    {
        public double Mean(double[] data) => data.Average();
        
        public double Median(double[] data)
        {
            var sorted = data.OrderBy(x => x).ToArray();
            int mid = sorted.Length / 2;
            return sorted.Length % 2 == 0 ? (sorted[mid - 1] + sorted[mid]) / 2 : sorted[mid];
        }
        
        public double[] Mode(double[] data)
        {
            var groups = data.GroupBy(x => x);
            int maxCount = groups.Max(g => g.Count());
            return groups.Where(g => g.Count() == maxCount).Select(g => g.Key).ToArray();
        }
        
        public double StandardDeviation(double[] data)
        {
            double mean = Mean(data);
            double sumSquaredDiff = data.Sum(x => Math.Pow(x - mean, 2));
            return Math.Sqrt(sumSquaredDiff / data.Length);
        }
        
        public double Variance(double[] data) => Math.Pow(StandardDeviation(data), 2);
        
        public double[] FindOutliers(double[] data)
        {
            double q1 = Percentile(data, 25);
            double q3 = Percentile(data, 75);
            double iqr = q3 - q1;
            double lowerBound = q1 - 1.5 * iqr;
            double upperBound = q3 + 1.5 * iqr;
            
            return data.Where(x => x < lowerBound || x > upperBound).ToArray();
        }
        
        private double Percentile(double[] data, double percentile)
        {
            var sorted = data.OrderBy(x => x).ToArray();
            double index = (percentile / 100.0) * (sorted.Length - 1);
            int lowerIndex = (int)Math.Floor(index);
            int upperIndex = (int)Math.Ceiling(index);
            
            if (lowerIndex == upperIndex)
                return sorted[lowerIndex];
            
            double weight = index - lowerIndex;
            return sorted[lowerIndex] * (1 - weight) + sorted[upperIndex] * weight;
        }
        
        public double Correlation(double[] x, double[] y)
        {
            if (x.Length != y.Length) throw new ArgumentException("Arrays must have same length");
            
            double meanX = Mean(x);
            double meanY = Mean(y);
            
            double numerator = 0;
            double sumX = 0;
            double sumY = 0;
            
            for (int i = 0; i < x.Length; i++)
            {
                double diffX = x[i] - meanX;
                double diffY = y[i] - meanY;
                numerator += diffX * diffY;
                sumX += Math.Pow(diffX, 2);
                sumY += Math.Pow(diffY, 2);
            }
            
            double denominator = Math.Sqrt(sumX * sumY);
            return denominator == 0 ? 0 : numerator / denominator;
        }
        
        public Dictionary<string, double> SummaryStatistics(double[] data)
        {
            return new Dictionary<string, double>
            {
                ["Count"] = data.Length,
                ["Sum"] = data.Sum(),
                ["Mean"] = Mean(data),
                ["Median"] = Median(data),
                ["StdDev"] = StandardDeviation(data),
                ["Variance"] = Variance(data),
                ["Min"] = data.Min(),
                ["Max"] = data.Max(),
                ["Range"] = data.Max() - data.Min()
            };
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Statistics stats = new Statistics();
            
            Console.WriteLine("=== Data Analyzer ===\n");
            
            Console.Write("Enter numbers separated by spaces: ");
            double[] data;
            try
            {
                data = Console.ReadLine().Split(' ').Select(double.Parse).ToArray();
            }
            catch
            {
                // Default data if input is invalid
                data = new double[] { 12, 15, 14, 10, 13, 15, 11, 12, 13, 100, 14, 12, 11, 13 };
                Console.WriteLine($"Using default data: [{string.Join(", ", data)}]");
            }
            
            Console.WriteLine($"\nDataset: [{string.Join(", ", data)}]");
            
            var summary = stats.SummaryStatistics(data);
            Console.WriteLine("\n=== Basic Statistics ===");
            foreach (var stat in summary)
            {
                Console.WriteLine($"{stat.Key,-10}: {stat.Value:F2}");
            }
            
            double[] mode = stats.Mode(data);
            Console.WriteLine($"\nMode(s): [{string.Join(", ", mode)}]");
            
            double[] outliers = stats.FindOutliers(data);
            if (outliers.Length > 0)
                Console.WriteLine($"Outliers: [{string.Join(", ", outliers)}]");
            else
                Console.WriteLine("No outliers detected");
            
            // Correlation demo with sample data
            double[] x = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            double[] y = { 2, 4, 6, 8, 10, 12, 14, 16, 18, 20 };
            double correlation = stats.Correlation(x, y);
            Console.WriteLine($"\nCorrelation (x vs y): {correlation:F4} (Perfect positive correlation)");
            
            // Frequency distribution
            Console.WriteLine("\n=== Frequency Distribution ===");
            var frequencies = data.GroupBy(x => Math.Floor(x)).OrderBy(g => g.Key);
            foreach (var group in frequencies)
            {
                Console.WriteLine($"{group.Key:F0} - {group.Key + 1:F0}: {group.Count()} times");
            }
        }
    }
}
