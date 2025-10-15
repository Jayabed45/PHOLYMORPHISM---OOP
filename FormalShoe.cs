using System;

namespace PolymorphismDemo
{
    // Second derived class - FORMAL SHOE
    public class FormalShoe : Shoe
    {
        // Additional attributes specific to formal shoes
        private string material;
        private bool hasLaces;
        private string occasion;

        // Constructor - calls base class constructor
        public FormalShoe(string brand, string color, double size, decimal price,
                         string material, bool hasLaces, string occasion)
            : base(brand, color, size, price)
        {
            this.material = material;
            this.hasLaces = hasLaces;
            this.occasion = occasion;
        }

        // Override the DisplayInfo method (Polymorphism in action)
        public override void DisplayInfo()
        {
            Console.WriteLine($"=== FORMAL SHOE INFORMATION ===");
            Console.WriteLine($"Brand: {brand}");
            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Size: {size}");
            Console.WriteLine($"Price: ${price:F2}");
            Console.WriteLine($"Material: {material}");
            Console.WriteLine($"Has Laces: {(hasLaces ? "Yes" : "No")}");
            Console.WriteLine($"Occasion: {occasion}");
        }

        // Override the GetShoeType method
        public override string GetShoeType()
        {
            return $"{material} Formal Shoe";
        }

        // Override the ShowUsage method
        public override void ShowUsage()
        {
            Console.WriteLine($"Ideal for {occasion} and professional settings.");
        }
    }
}
