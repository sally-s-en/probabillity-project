using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probabillity_project
{
    internal class Program
    {
        // Mean 
         static double CalculateMean(int[] data)
         {
            if (data.Length == 0) return 0;
 
            double px = 1.0 / data.Length;
            double expectedValue = 0;

            foreach (int x in data)
            {
                expectedValue += x * px;
            }

            return expectedValue;
        }

        //  Mode 
        static int CalculateMode(int[] data)
        {
           
          int maxFrequency = 0;
          int mode = data[0];
           for (int i = 0; i < data.Length; i++)
           {
             int count = 0;
    
             for (int j = 0; j < data.Length; j++)
             {
               if (data[i] == data[j])
                    count++;
             }

             if (count > maxFrequency)
             {
               maxFrequency = count;
               mode = data[i];
             }
           }   
             return mode;
        }

        // Median 
        static double CalculateMedian(int[] data)
        {
            int n = data.Length;

            if (n % 2 == 1)
            {
                
                return data[n / 2];
            }
            else
            {
                
                return (data[n / 2 - 1] + data[n / 2]) / 2.0;
            }
        }
        //  Variance
        static double CalculateVariance(int[] data, double mean)
        {
            double sumSquaredDifferences = 0;

            foreach (int num in data)
            {
                double difference = num - mean;
                sumSquaredDifferences += difference * difference;
            }

            return sumSquaredDifferences / data.Length;
        }

        //  Range (Difference between max and min)
        static int CalculateRange(int[] data)
        {
            return data.Max() - data.Min();
        }
        //  Percentile  
        static double CalculatePercentile(int[] data, double percentile)
        {
            Array.Sort(data);
            int n = data.Length;
            double index = (percentile / 100) * (n - 1);

            if (index == (int)index)
            {
                return data[(int)index];
            }
            else
            {
                int lower = (int)Math.Floor(index);
                int upper = (int)Math.Ceiling(index);
                double weight = index - lower;
                return data[lower] * (1 - weight) + data[upper] * weight;
            }
        }

        static void CheckOutliers(int[] data)
        { 
            var sorted = data.OrderBy(x => x).ToArray();
            int n = sorted.Length;

            double q1 = sorted[n / 4];
            double q3 = sorted[3 * n / 4];
            double iqr = q3 - q1;

            double lowerBound = q1 - (1.5 * iqr);
            double upperBound = q3 + (1.5 * iqr);

            Console.WriteLine($"Q1: {q1}, Q3: {q3}, IQR: {iqr}");
            Console.WriteLine($"Lower Bound: {lowerBound}, Upper Bound: {upperBound}");
            Console.WriteLine(new string('-', 40));
            foreach (int x in data)
            {
                if (x < lowerBound || x > upperBound) {
                    Console.WriteLine($"{x} -> OUTLIER"); }
                else{
                    Console.WriteLine($"{x} -> Normal"); }
            }
        }

        static void Main(string[] args)
        {
            int[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                       83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                       62, 109, 105, 183, 110 };

            int n = data.Length;

            Console.WriteLine("========== STATISTICS CALCULATOR ==========\n");
            Console.WriteLine($"Total Numbers: {n}");
            Console.WriteLine($"Numbers: {string.Join(", ", data)}\n");

            double mean = CalculateMean(data);
            int mode = CalculateMode(data);
            double median = CalculateMedian(data);
            double variance = CalculateVariance(data, mean);
            double stdDeviation = Math.Sqrt(variance);
            int range = CalculateRange(data);
            double p20 = CalculatePercentile(data, 20);
            double p50 = CalculatePercentile(data, 50);
            double q1 = CalculatePercentile(data, 25);  
            double q2 = CalculatePercentile(data, 50);  
            double q3 = CalculatePercentile(data, 75);  
            double iqr = q3 - q1;                        
            int sum = data.Sum();

            CheckOutliers(data);

            Console.WriteLine("========== CALCULATED     ==========\n");

            Console.WriteLine($"(i)   Mean:    {mean:F2}");
            Console.WriteLine($"(ii)  Mode:   {mode}");
            Console.WriteLine($"(iii) Median:  :   {median:F2}");
            Console.WriteLine($"(iv)  Variance:    {variance:F2}");
            Console.WriteLine($"(v)   P20 (20th Percentile):   {p20:F2}");
            Console.WriteLine($"(vi)  P50 (50th Percentile):   {p50:F2}");
            Console.WriteLine($"(vii) Third Quartile (Q3):     {q3:F2}");
            Console.WriteLine($"(viii) Second Quartile (Q2):   {q2:F2}");
            Console.WriteLine($"(ix)  Third Quartile (Q3):   {q3:F2}");
            Console.WriteLine($"(x)   Range:   {range}");
            Console.WriteLine($"(xi)  Interquartile Range:     {iqr:F2}");
            Console.WriteLine($"(xii) Standard Deviation:      {stdDeviation:F2}");
            Console.WriteLine($"(xiii) Summation of Values:    {sum}");

            
        }

    
    }
}
