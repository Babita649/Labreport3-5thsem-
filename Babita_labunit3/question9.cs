using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Babita_labunit3
{/*
    abstract class Payment
    {
        protected string customerName;
        protected double amount;

        public Payment(string name, double amt)
        {
            customerName = name;
            amount = amt;
        }

        public abstract void ProcessPayment();
        public abstract void DisplayPaymentDetails();
    }

    class CreditCard : Payment
    {
        public CreditCard(string name, double amt) : base(name, amt) { }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing Credit Card Payment...");
        }

        public override void DisplayPaymentDetails()
        {
            Console.WriteLine("Customer: " + customerName);
            Console.WriteLine("Amount: " + amount);
            Console.WriteLine("Payment Method: Credit Card");
        }
    }

    class DebitCard : Payment
    {
        public DebitCard(string name, double amt) : base(name, amt) { }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing Debit Card Payment...");
        }

        public override void DisplayPaymentDetails()
        {
            Console.WriteLine("Customer: " + customerName);
            Console.WriteLine("Amount: " + amount);
            Console.WriteLine("Payment Method: Debit Card");
        }
    }

    class DigitalWallet : Payment
    {
        public DigitalWallet(string name, double amt) : base(name, amt) { }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing Digital Wallet Payment...");
        }

        public override void DisplayPaymentDetails()
        {
            Console.WriteLine("Customer: " + customerName);
            Console.WriteLine("Amount: " + amount);
            Console.WriteLine("Payment Method: Digital Wallet");
        }
    }

    class Program
    {
        static void Main()
        {
            Payment[] payments =
            {
            new CreditCard("Babita", 5000),
            new DebitCard("Nanami", 3000),
            new DigitalWallet("Muskan", 2000)
        };

            foreach (Payment p in payments)
            {
                p.ProcessPayment();
                p.DisplayPaymentDetails();
                Console.WriteLine();
            }
        }
    }*/
}
