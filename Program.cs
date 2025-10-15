using System;
using System.Collections.Generic;

namespace PolymorphismDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("    POLYMORPHISM DEMONSTRATION IN C#");
            Console.WriteLine("=================================================\n");

            // Create instances of different shoe types
            Shoe genericShoe = new Shoe("Generic Brand", "White", 9.0, 50.00m);
            SportShoe runningShoe = new SportShoe("Nike", "Red", 10.5, 120.00m, "Running", true);
            FormalShoe businessShoe = new FormalShoe("Clarks", "Black", 9.5, 180.00m, "Leather", true, "Business meetings");

            // Store shoes in a list to demonstrate polymorphism
            List<Shoe> shoeCollection = new List<Shoe>
            {
                genericShoe,
                runningShoe,
                businessShoe
            };

            Console.WriteLine("DEMONSTRATING POLYMORPHISM:");
            Console.WriteLine("Same method call, different behaviors based on object type\n");

            // Polymorphism in action - same method call produces different results
            for (int i = 0; i < shoeCollection.Count; i++)
            {
                Console.WriteLine($"--- SHOE {i + 1} ---");
                
                // Each object will call its own version of these methods
                shoeCollection[i].DisplayInfo();
                Console.WriteLine($"Type: {shoeCollection[i].GetShoeType()}");
                shoeCollection[i].ShowUsage();
                Console.WriteLine();
            }

            Console.WriteLine("=================================================");
            Console.WriteLine("POLYMORPHISM CONCEPTS DEMONSTRATED:");
            Console.WriteLine("=================================================");
            Console.WriteLine("1. METHOD OVERRIDING: Each derived class overrides");
            Console.WriteLine("   the virtual methods from the base class");
            Console.WriteLine("2. RUNTIME POLYMORPHISM: The correct method is called");
            Console.WriteLine("   based on the actual object type at runtime");
            Console.WriteLine("3. INHERITANCE: Derived classes inherit from base class");
            Console.WriteLine("4. VIRTUAL METHODS: Base class methods marked as virtual");
            Console.WriteLine("   can be overridden in derived classes");
            Console.WriteLine("=================================================");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
