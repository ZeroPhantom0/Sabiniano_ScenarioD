using System;

namespace CleanWaterTreatment
{
    public class CarbonFilter : WaterFilter
    {
        // Private field for encapsulation
        private string _debrisType;
        private double _filteredDebris;

        public string DebrisType
        {
            get { return _debrisType; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Debris type cannot be empty");
                _debrisType = value;
            }
        }

        public double FilteredDebris
        {
            get { return _filteredDebris; }
            private set { _filteredDebris = value; }
        }

        // Constructor using base()
        public CarbonFilter(string filterID, int usageCount, string debrisType)
            : base(filterID, usageCount)
        {
            DebrisType = debrisType;
            FilteredDebris = 0;
        }

        // Polymorphic implementation
        public override void ProcessWater(double amount)
        {
            Console.WriteLine($"\n[Carbon Filter] Processing {amount} liters of water...");
            Console.WriteLine($"Removing {DebrisType} debris from water");

            // Simulate debris filtering
            double debrisRemoved = amount * 0.15; // 15% of water volume is debris
            FilteredDebris += debrisRemoved;
            WaterProcessed += amount;
            UsageCount++;

            Console.WriteLine($"Debris removed: {debrisRemoved} kg");
            Console.WriteLine($"Total debris filtered: {FilteredDebris} kg");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Filter Type: Carbon Filter");
            Console.WriteLine($"Debris Type: {DebrisType}");
            Console.WriteLine($"Total Debris Filtered: {FilteredDebris} kg");
        }
    }
}