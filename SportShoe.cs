using System;

namespace PolymorphismDemo
{
    // First derived class - SPORT SHOE
    public class SportShoe : Shoe
    {
        // Additional attributes specific to sport shoes
        private string sportType;
        private bool hasAirCushion;

        // Constructor - calls base class constructor
        public SportShoe(string brand, string color, double size, decimal price, 
                        string sportType, bool hasAirCushion) 
            : base(brand, color, size, price)
        {
            this.sportType = sportType;
            this.hasAirCushion = hasAirCushion;
        }

        // Override the DisplayInfo method (Polymorphism in action)
        public override void DisplayInfo()
        {
            Console.WriteLine($"=== SPORT SHOE INFORMATION ===");
            Console.WriteLine($"Brand: {brand}");
            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Size: {size}");
            Console.WriteLine($"Price: ${price:F2}");
            Console.WriteLine($"Sport Type: {sportType}");
            Console.WriteLine($"Air Cushion: {(hasAirCushion ? "Yes" : "No")}");
        }

        // Override the GetShoeType method
        public override string GetShoeType()
        {
            return $"{sportType} Sport Shoe";
        }

        // Override the ShowUsage method
        public override void ShowUsage()
        {
            Console.WriteLine($"Perfect for {sportType} activities and athletic performance.");
        }
    }
}
