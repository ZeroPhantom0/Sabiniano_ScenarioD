using System;

namespace CleanWaterTreatment
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Clean-Water Treatment Plant System ===\n");

            // Main try-catch-finally block for robustness
            try
            {
                // Create filter objects (polymorphism in action)
                WaterFilter carbonFilter = new CarbonFilter("CF-001", 5, "Sediment");
                WaterFilter chemicalFilter = new ChemicalFilter("CH-002", 3, 85.5);

                // Process water with both filters
                ProcessFilterOperation(carbonFilter, 100);
                ProcessFilterOperation(chemicalFilter, 150);

                // Demonstrate efficiency calculation
                Console.WriteLine("\n=== Calculating Filter Efficiency ===");
                CalculateAndDisplayEfficiency(carbonFilter);
                CalculateAndDisplayEfficiency(chemicalFilter);

                // Create a new filter with no water processed to trigger exception
                WaterFilter newFilter = new CarbonFilter("CF-003", 0, "Activated Carbon");
                Console.WriteLine("\n=== Testing Exception Scenario ===");
                CalculateAndDisplayEfficiency(newFilter); // This will cause DivideByZeroException

                // Test validation with invalid input
                Console.WriteLine("\n=== Testing Validation ===");
                TestInvalidInput();
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"\n[ERROR] Division Error: {ex.Message}");
                Console.WriteLine("Please process some water first before checking efficiency.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n[ERROR] Invalid Argument: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\n[ERROR] Operation Failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ERROR] Unexpected Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\n" + new string('=', 40));
                Console.WriteLine("System Shutdown - Session Ended");
                Console.WriteLine(new string('=', 40));
            }
        }

        // Polymorphic method - works with any WaterFilter type
        static void ProcessFilterOperation(WaterFilter filter, double waterAmount)
        {
            Console.WriteLine($"\n--- Processing with {filter.GetType().Name} ---");
            filter.ProcessWater(waterAmount);
            filter.DisplayInfo();
        }

        static void CalculateAndDisplayEfficiency(WaterFilter filter)
        {
            try
            {
                double efficiency = filter.CalculateEfficiency();
                Console.WriteLine($"{filter.GetType().Name} Efficiency: {efficiency:F2}%");
            }
            catch (DivideByZeroException)
            {
                throw; // Re-throw to be handled in Main
            }
        }

        static void TestInvalidInput()
        {
            try
            {
                // This will throw ArgumentException
                ChemicalFilter invalidFilter = new ChemicalFilter("CF-004", -5, 50);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation caught: {ex.Message}");
            }
        }
    }
}