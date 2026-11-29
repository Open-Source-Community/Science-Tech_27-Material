using System;

namespace NexusCommerce.Models
{
    public class Customer
    {
        private static int _nextId = 1;
        public static int TotalCustomersCreated { get; private set; }

        private string _fullName = string.Empty;
        private string _email = string.Empty;

        public string Id { get; private set; }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Full name cannot be empty or whitespace.", nameof(value));
                }
                _fullName = value.Trim();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains('@') || !value.Contains('.'))
                {
                    throw new ArgumentException("Email must be a valid address containing '@' and '.'.", nameof(value));
                }
                _email = value.Trim();
            }
        }

        public bool IsVip { get; private set; }

        public Customer(string fullName, string email)
        {
            // Validate properties before incrementing static ID/counters
            FullName = fullName;
            Email = email;
            IsVip = false;

            Id = $"CUST-{_nextId++:D3}";
            TotalCustomersCreated++;
        }

        public void PromoteToVip()
        {
            IsVip = true;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"[Customer #{Id}] {FullName} <{Email}> | VIP: {IsVip}");
        }
    }
}
