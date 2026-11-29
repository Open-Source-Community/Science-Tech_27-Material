using System;

namespace NexusCommerce.Models
{
    public class Product
    {
        private static int _nextId = 1;
        public static int TotalProductsCreated { get; private set; }

        private string _name = string.Empty;
        private decimal _price;

        public string Id { get; private set; }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Product name cannot be empty.", nameof(value));
                }
                _name = value.Trim();
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Price cannot be negative.", nameof(value));
                }
                _price = value;
            }
        }

        public int StockQuantity { get; private set; }

        public Product(string name, decimal price, int initialStock)
        {
            if (initialStock < 0)
            {
                throw new ArgumentException("Initial stock cannot be negative.", nameof(initialStock));
            }

            // Validate properties before incrementing static ID/counters
            Name = name;
            Price = price;
            StockQuantity = initialStock;

            Id = $"PROD-{_nextId++:D3}";
            TotalProductsCreated++;
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity to add must be greater than zero.", nameof(quantity));
            }
            StockQuantity += quantity;
        }

        public void DeductStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity to deduct must be greater than zero.", nameof(quantity));
            }
            if (quantity > StockQuantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for '{Name}'. Available: {StockQuantity}, Requested: {quantity}");
            }
            StockQuantity -= quantity;
        }

        public static void ResetCatalogStats()
        {
            _nextId = 1;
            TotalProductsCreated = 0;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"[Product #{Id}] {Name} - ${Price:F2} | In Stock: {StockQuantity}");
        }
    }
}
