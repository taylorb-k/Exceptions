using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Test case 1: Positive radius
                Circle circle1 = new Circle();
                circle1.SetRadius(5.0);
                Console.WriteLine("Test Case 1 (Positive Radius):");
                Console.WriteLine(circle1.ToString());
                Console.WriteLine();
            }
            catch (InvalidRadiusException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }

            try
            {
                // Test case 2: Negative radius
                Circle circle2 = new Circle();
                circle2.SetRadius(-2.5);
                Console.WriteLine("Test Case 2 (Negative Radius):");
                Console.WriteLine(circle2.ToString());
                Console.WriteLine();
            }
            catch (InvalidRadiusException ex)
            {
                Console.WriteLine("Test Case 2 (Negative Radius):");
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine();
            }

            try
            {
                // Test case 3: Zero radius
                Circle circle3 = new Circle();
                circle3.SetRadius(0);
                Console.WriteLine("Test Case 3 (Zero Radius):");
                Console.WriteLine(circle3.ToString());
                Console.WriteLine();
            }
            catch (InvalidRadiusException ex)
            {
                Console.WriteLine("Test Case 3 (Zero Radius):");
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine();
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
