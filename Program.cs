
using ECommercePaymentSystem.Payments;
using System;
using System.Collections.Generic;

namespace ECommercePaymentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<PaymentProcessor> pyObj = new List<PaymentProcessor>();

            Console.Write("Enter number of payments: ");
            int count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("\nSelect Payment Method:");
                Console.WriteLine("1. Credit Card");
                Console.WriteLine("2. PayPal");

                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter payment amount: ");
                decimal amount = Convert.ToDecimal(Console.ReadLine());

                if (choice == 1)
                {
                    pyObj.Add(new CreditCardProcessor(amount));
                }
                else if (choice == 2)
                {
                    pyObj.Add(new PayPalProcessor(amount));
                }
                else
                {
                    Console.WriteLine("Invalid payment method!");
                    i--;
                }
            }

            Console.WriteLine("\n========== RESULT==========");

            foreach (PaymentProcessor payment in pyObj)
            {
                Console.WriteLine("\n--------------------------------");

                payment.ProcessPayment();

                payment.PrintReceipt();
            }

            Console.WriteLine("\nProgram completed!");
        }
    }
}
