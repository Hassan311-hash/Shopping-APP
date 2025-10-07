using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class cartItem
    {
        public String product { get; set; }
        public double unitPrice { get; set; }
        public int qty { get; set; }
        public bool giftWrap { get; set; }
        public double totalPr { get; set; }

        public cartItem(string pro, double uP, int qty, bool gtwrp)
        {
            this.product = pro;
            this.unitPrice = uP;
            this.qty = qty;
            this.giftWrap = gtwrp;


        }
        public string GetProductName()
        {
            return product;
        }

        public int GetQuantity()
        {
            return qty;
        }

        public double GetTotalPrice()
        {
            return totalPr;
        }


        public void calculateItemTotal()
        {
            double subTotal = unitPrice * qty;
            if (giftWrap)
            {
                subTotal += 100 * qty;
            }
            if (qty > 3)
            {
                subTotal += subTotal * 0.9; ;
            }

            totalPr = subTotal;

        }
        public void displayCartItem()
        {
            Console.WriteLine("Name " + product);
            Console.WriteLine(" Quantity " + qty);
            Console.WriteLine("Gift Warp" + (giftWrap ? "yes" : "no"));
            Console.WriteLine("Total " + totalPr);
        }

    }
}
