using System;
using NexusCommerce.Models;

namespace NexusCommerce
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("===============================================");
            Console.WriteLine("   NEXUSCOMMERCE - WEEKS 1-2: OOP & ENCAPSULATION");
            Console.WriteLine("===============================================\n");

            // 1. Instantiate Products and Customer via Parameterized Constructors
            Console.WriteLine("--- Registered Catalog Products ---");
            Product laptop = new Product("Developer Workstation Laptop", 1899.99m, 12);
            Product keyboard = new Product("Mechanical Tactile Keyboard", 129.50m, 45);
            laptop.DisplayDetails();
            keyboard.DisplayDetails();
            Console.WriteLine();

            Console.WriteLine("--- Registered Customer ---");
            Customer customer = new Customer("Amr Mostafa", "amr.mostafa@example.com");
            customer.DisplayDetails();
            Console.WriteLine();

            // 2. Demonstrate Static Class-Level State
            Console.WriteLine("--- System Telemetry (Static State) ---");
            Console.WriteLine($"Total Products in Catalog: {Product.TotalProductsCreated}");
            Console.WriteLine($"Total Registered Customers: {Customer.TotalCustomersCreated}\n");

            // 3. Demonstrate Reference-Type Behavior
            Console.WriteLine("--- Reference Type Demonstration ---");
            Product laptopReference = laptop;
            laptopReference.Price = 1799.99m;
            Console.WriteLine($"Original Laptop Price after Reference Mutation: ${laptop.Price:F2} (Matches copy!)\n");

            // 4. Demonstrate Inventory Operations
            Console.WriteLine("--- Inventory Operations ---");
            laptop.AddStock(5);
            Console.WriteLine($"After Adding 5 Units: Stock = {laptop.StockQuantity}");
            laptop.DeductStock(3);
            Console.WriteLine($"After Deducting 3 Units: Stock = {laptop.StockQuantity}\n");

            // 5. Demonstrate Invariant Defenses
            Console.WriteLine("--- Testing Invariant Defenses ---");

            Console.WriteLine("Attempting to deduct 20 units (exceeds stock)...");
            try
            {
                laptop.DeductStock(20);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"[BLOCKED AS EXPECTED]: {ex.Message}");
            }

            Console.WriteLine("Attempting to set negative price...");
            try
            {
                laptop.Price = -50.00m;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[BLOCKED AS EXPECTED]: {ex.Message}");
            }

            Console.WriteLine("Attempting to create invalid product (empty name)...");
            try
            {
                Product invalidProduct = new Product("   ", 99.99m, 10);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[BLOCKED AS EXPECTED]: {ex.Message}");
            }

            Console.WriteLine($"Total Products after failed creation: {Product.TotalProductsCreated}");
        }
    }
}