using System;
using System.Collections.Generic;
using System.Text;



namespace ECommercePaymentSystem.Payments
{
    public abstract class PaymentProcessor
    {
        protected decimal Amount { get; set; }
        public abstract void ProcessPayment();

        public PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }
        public void PrintReceipt()
        {
            Console.WriteLine($"Payment receipt: Amount paid = {Amount}");
        }
    }
}

