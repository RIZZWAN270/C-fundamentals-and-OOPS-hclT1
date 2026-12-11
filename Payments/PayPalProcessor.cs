using System;
using System.Collections.Generic;
using System.Text;

namespace ECommercePaymentSystem.Payments
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine("Redirecting to PayPal for payment...");
            Console.WriteLine("PayPal payment authorized successfully!");
            Console.WriteLine($"Processing PayPal payment of {Amount}");
        }
    }
}
