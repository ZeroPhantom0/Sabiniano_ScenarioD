using System;

namespace CleanWaterTreatment
{
    public class ChemicalFilter : WaterFilter
    {
        // Private fields for encapsulation
        private double _chemicalLevel;
        private double _chemicalUsed;

        public double ChemicalLevel
        {
            get { return _chemicalLevel; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Chemical level must be between 0 and 100");
                _chemicalLevel = value;
            }
        }

        public double ChemicalUsed
        {
            get { return _chemicalUsed; }
            private set { _chemicalUsed = value; }
        }

        // Constructor using base()
        public ChemicalFilter(string filterID, int usageCount, double initialChemicalLevel)
            : base(filterID, usageCount)
        {
            ChemicalLevel = initialChemicalLevel;
            ChemicalUsed = 0;
        }

        // Polymorphic implementation
        public override void ProcessWater(double amount)
        {
            Console.WriteLine($"\n[Chemical Filter] Processing {amount} liters of water...");
            Console.WriteLine($"Current chemical level: {ChemicalLevel}%");

            // Check if enough chemicals available
            if (ChemicalLevel <= 0)
            {
                throw new InvalidOperationException("Cannot process water: No chemicals remaining in filter");
            }

            // Simulate chemical treatment
            double chemicalsConsumed = amount * 0.05; // 5% chemical concentration
            if (chemicalsConsumed > ChemicalLevel)
            {
                chemicalsConsumed = ChemicalLevel;
                Console.WriteLine("Warning: Low chemical level - partial treatment only");
            }

            ChemicalLevel -= chemicalsConsumed;
            ChemicalUsed += chemicalsConsumed;
            WaterProcessed += amount;
            UsageCount++;

            Console.WriteLine($"Chemicals consumed: {chemicalsConsumed:F2}%");
            Console.WriteLine($"Remaining chemical level: {ChemicalLevel:F2}%");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Filter Type: Chemical Filter");
            Console.WriteLine($"Chemical Level: {ChemicalLevel:F2}%");
            Console.WriteLine($"Total Chemicals Used: {ChemicalUsed:F2}%");
        }
    }
}