using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class saleReport
    {
        Dictionary<String, int> saleRp;
        private double totalsale { get; set; }
        private String mostSoldItem { get; set; }

        public saleReport()
        {
            this.saleRp = new Dictionary<string, int>();
            this.totalsale = 0;
            this.mostSoldItem = "";
        }
        public void AddTransaction(shoppingCart cart)
        {

            totalsale = totalsale + cart.GetTotalAmount();


            foreach (cartItem item in cart.GetItems())
            {
                string name = item.GetProductName();
                int quantity = item.GetQuantity();


                if (saleRp.ContainsKey(name))
                {
                    saleRp[name] = saleRp[name] + quantity;
                }
                else
                {
                    saleRp.Add(name, quantity);
                }
            }


        }

        public void ShowReport()
        {
            Console.WriteLine("\n===== SALES REPORT =====");

            if (saleRp.Count == 0)
            {
                Console.WriteLine("No sales recorded yet.");
                return;
            }

            Console.WriteLine("Item-wise Sales:");
            foreach (var entry in saleRp)
            {
                Console.WriteLine($"- {entry.Key}: {entry.Value} sold");
            }

            Console.WriteLine("\nTotal Sales Amount: Rs. " + totalsale);
            Console.WriteLine("Most Sold Item: " + (string.IsNullOrEmpty(mostSoldItem) ? "N/A" : mostSoldItem));
            Console.WriteLine("========================\n");
        }


    }
}
