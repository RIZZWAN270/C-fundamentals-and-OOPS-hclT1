using System;
using System.Collections.Generic;
using System.Text;  

namespace ECommercePaymentSystem.Payments
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
           
            Console.WriteLine("Validating credit card details...");
            Console.WriteLine("Credit card authorized successfully!");
            Console.WriteLine($"Processing credit card payment of {Amount}");
        }
    }
}
