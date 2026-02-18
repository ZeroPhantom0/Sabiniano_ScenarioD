using System;

namespace CleanWaterTreatment
{
    public abstract class WaterFilter
    {
        // Private fields
        private string _filterID;
        private int _usageCount;
        private double _waterProcessed;

        // Public Properties with validation
        public string FilterID
        {
            get { return _filterID; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Filter ID cannot be empty");
                _filterID = value;
            }
        }

        public int UsageCount
        {
            get { return _usageCount; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Usage count cannot be negative");
                _usageCount = value;
            }
        }

        public double WaterProcessed
        {
            get { return _waterProcessed; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Water processed cannot be negative");
                _waterProcessed = value;
            }
        }

        // Constructor
        public WaterFilter(string filterID, int usageCount)
        {
            FilterID = filterID;
            UsageCount = usageCount;
            WaterProcessed = 0;
        }

        // Abstract method - forces polymorphism
        public abstract void ProcessWater(double amount);

        // Virtual method with exception handling
        public virtual double CalculateEfficiency()
        {
            try
            {
                if (WaterProcessed == 0)
                    throw new DivideByZeroException("Cannot calculate efficiency: No water has been processed yet");

                return (WaterProcessed / UsageCount) * 100;
            }
            catch (DivideByZeroException)
            {
                throw; // Re-throw to be handled at higher level
            }
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Filter ID: {FilterID}");
            Console.WriteLine($"Usage Count: {UsageCount}");
            Console.WriteLine($"Water Processed: {WaterProcessed} liters");
        }
    }
}