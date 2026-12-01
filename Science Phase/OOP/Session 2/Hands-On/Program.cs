using Session2.Models;

namespace Session2
{
    public class Program
    {
        public static void Main()
        {
            // TODO 5: Create a card (limit 500) and wallet (balance 100).
            // Process 150 on each, refund the card, and print its available credit.
            var card = new CreditCardPayment("Shalaby", 500m);
            var wallet = new WalletPayment("Shalaby", 100m);

            card.Process(150m);
            wallet.Process(150m);
            card.Refund(150m);
            Console.WriteLine($"Card credit: ${card.AvailableCredit:F2}");

            // TODO 6: Use the wallet through PaymentMethod and check refund support.
            PaymentMethod method = wallet;
            method.Process(50m);

            if (method is IRefundable)
            {
                Console.WriteLine("This method supports refunds.");
            }
            else
            {
                Console.WriteLine("This method does not support refunds.");
            }

            // TODO 7: Uncomment to see why an abstract class cannot be instantiated.
            // PaymentMethod generic = new PaymentMethod("Nobody");
        }
    }
}
