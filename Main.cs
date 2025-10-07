using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class Program
    {
        static void Main(string[] args)
        {
            Store store = new Store();
            saleReport report = new saleReport();

            Console.WriteLine("===== Welcome to Console Based Shopping App =====\n");

            store.InputProducts();

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n===== MAIN MENU =====");
                Console.WriteLine("1. View Available Products");
                Console.WriteLine("2. Manage Shopping Cart");
                Console.WriteLine("3. Checkout");
                Console.WriteLine("4. View Sales Report");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        store.ShowAvailableProducts();
                        break;

                    case "2":
                        store.ManageCartMenu();
                        break;

                    case "3":
                        Console.WriteLine("\n--- Checkout Started ---");
                        store.Cart.Checkout();
                        report.AddTransaction(store.Cart);
                        store.ResetCart();
                        break;

                    case "4":
                        report.ShowReport();
                        break;

                    case "5":
                        exit = true;
                        Console.WriteLine("Thank you for using the Shopping App!");
                        break;

                    default:
                        Console.WriteLine("Invalid option! Please try again.");
                        break;
                }
            }
        }
    }
}
