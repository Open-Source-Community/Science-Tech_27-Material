namespace Session2.Models
{
    public abstract class PaymentMethod
    {
        public string Owner { get; }

        protected PaymentMethod(string owner)
        {
            Owner = owner;
        }

        public abstract bool Process(decimal amount);

        public void PrintReceipt(decimal amount, bool success)
        {
            string status = success ? "APPROVED" : "DECLINED";
            Console.WriteLine($"{Owner} - ${amount:F2} - {status}");
        }
    }

    public interface IRefundable
    {
        void Refund(decimal amount);
    }

    public class CreditCardPayment : PaymentMethod, IRefundable
    {
        public decimal AvailableCredit { get; private set; }

        public CreditCardPayment(string owner, decimal creditLimit) : base(owner)
        {
            AvailableCredit = creditLimit;
        }

        public override bool Process(decimal amount)
        {
            bool success = amount > 0 && amount <= AvailableCredit;
            if (success)
            {
                AvailableCredit -= amount;
            }

            PrintReceipt(amount, success);
            return success;
        }

        public void Refund(decimal amount)
        {
            AvailableCredit += amount;
            Console.WriteLine($"Refunded ${amount:F2} to {Owner}'s card.");
        }
    }

    public class WalletPayment : PaymentMethod
    {
        public decimal Balance { get; private set; }

        public WalletPayment(string owner, decimal balance) : base(owner)
        {
            Balance = balance;
        }

        public override bool Process(decimal amount)
        {
            bool success = amount > 0 && amount <= Balance;
            if (success)
            {
                Balance -= amount;
            }

            PrintReceipt(amount, success);
            return success;
        }
    }
}
