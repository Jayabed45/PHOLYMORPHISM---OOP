using System;

namespace PolymorphismDemo
{
    // Base class - SHOE
    public class Shoe
    {
        // Protected fields - accessible by derived classes
        protected string brand;
        protected string color;
        protected double size;
        protected decimal price;

        // Constructor
        public Shoe(string brand, string color, double size, decimal price)
        {
            this.brand = brand;
            this.color = color;
            this.size = size;
            this.price = price;
        }

        // Virtual method - can be overridden by derived classes (Polymorphism)
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"=== SHOE INFORMATION ===");
            Console.WriteLine($"Brand: {brand}");
            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Size: {size}");
            Console.WriteLine($"Price: ${price:F2}");
        }

        // Virtual method for shoe type
        public virtual string GetShoeType()
        {
            return "Generic Shoe";
        }

        // Virtual method for usage
        public virtual void ShowUsage()
        {
            Console.WriteLine("This is a general purpose shoe.");
        }
    }
}
