using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class shoppingCart
    {
        List<cartItem> cartItemlist;
        private String promoCode { get; set; }
        private double totalAmount { get; set; }
        private double discountAmount { get; set; }

        public shoppingCart()
        {
            this.cartItemlist = new List<cartItem>();
            this.promoCode = null;
            this.totalAmount = 0;
            this.discountAmount = 0;
        }
        public double GetTotalAmount()
        {
            return totalAmount;
        }

        public List<cartItem> GetItems()
        {
            return cartItemlist;
        }


        public void addItem(Product item, int qty, bool giftwrp)
        {
            bool found = false;

            foreach (cartItem c in cartItemlist)
            {
                if (c.product == item.pName)
                {
                    c.qty += qty;
                    c.calculateItemTotal();
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                cartItem newItem = new cartItem(item.pName, item.pPrice, qty, giftwrp);
                newItem.calculateItemTotal();
                cartItemlist.Add(newItem);
            }
        }

        public void RemoveItem(string name)
        {
            for (int i = 0; i < cartItemlist.Count; i++)
            {
                if (cartItemlist[i].product == name)
                {
                    cartItemlist.RemoveAt(i);
                    Console.WriteLine(name + " removed from cart.");
                    return;
                }
            }
            Console.WriteLine("Item not found in cart.");
        }

        public void UpdateQuantity(string name, int newQty)
        {
            foreach (cartItem c in cartItemlist)
            {
                if (c.product == name)
                {
                    c.qty = newQty;
                    c.calculateItemTotal();
                    Console.WriteLine("Quantity updated for " + name);
                    return;
                }
            }
            Console.WriteLine("Item not found in cart.");
        }

        public void ViewCart()
        {
            Console.WriteLine("\n------ Cart Items ------");
            foreach (cartItem c in cartItemlist)
            {
                c.displayCartItem();
                Console.WriteLine("------------------------");
            }
        }

        public void CalculateTotal()
        {
            totalAmount = 0;
            discountAmount = 0;

            foreach (cartItem c in cartItemlist)
            {
                totalAmount += c.qty;
            }


            if (totalAmount > 20000)
            {
                discountAmount += totalAmount * 0.05;
            }


            if (promoCode == "SALE10")
            {
                discountAmount += totalAmount * 0.10;
            }

            totalAmount -= discountAmount;
        }

        public void ApplyPromoCode(string code)
        {
            promoCode = code;
        }


        public void Checkout()
        {
            Console.WriteLine("\n===== Checkout Summary =====");
            ViewCart();
            CalculateTotal();
            Console.WriteLine("Total Discount: Rs. " + discountAmount);
            Console.WriteLine("Final Bill: Rs. " + totalAmount);
            Console.WriteLine("=============================\n");


            cartItemlist.Clear();
        }





    }
}
