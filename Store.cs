using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    using System;
    using System.Collections.Generic;

    class Store
    {
        private List<Product> sProduct;
        private shoppingCart sCart;
        private string storeName;

        public Store()
        {
            this.sProduct = new List<Product>();
            this.sCart = new shoppingCart();
            this.storeName = "Console Based Shopping APP";
        }
        public void ResetCart()
        {
            sCart = new shoppingCart();
        }
        public shoppingCart Cart
        {
            get { return sCart; }
        }



        public void InputProducts()
        {


            Console.Write("How many products do you want to add? ");
            int totalProducts = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < totalProducts; i++)
            {
                Console.WriteLine($"\nEnter details for product {i + 1}:");

                Product p = new Product();

                Console.Write("Enter Product Name: ");
                p.pName = Console.ReadLine();

                Console.Write("Enter Product Category (Men/Women/Children/Accessory): ");
                p.pCategory = Console.ReadLine();

                Console.Write("Enter Product Price: ");
                p.pPrice = Convert.ToDouble(Console.ReadLine());

                sProduct.Add(p);
            }

            Console.WriteLine("\n All products added successfully!\n");
        }


        public void ShowAvailableProducts()
        {
            Console.WriteLine("\n=====" + storeName + " Available Products =====");
            for (int i = 0; i < sProduct.Count; i++)
            {
                Product p = sProduct[i];
                Console.WriteLine((i + 1) + ". " + p.pName + " (" + p.pCategory + ") - Rs. " + p.pPrice);
            }
        }


        public Product SelectProduct()
        {
            Console.Write("Enter product number: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice > 0 && choice <= sProduct.Count)
            {
                return sProduct[choice - 1];
            }
            else
            {
                Console.WriteLine("Invalid choice!");
                return null;
            }
        }

        public void AddToCart()
        {
            ShowAvailableProducts();
            Product selected = SelectProduct();

            if (selected == null)
                return;

            Console.Write("Enter quantity: ");
            int qty = Convert.ToInt32(Console.ReadLine());

            Console.Write("Add gift wrap (y/n): ");
            string gw = Console.ReadLine();
            bool giftWrap = (gw.ToLower() == "y");

            sCart.addItem(selected, qty, giftWrap);
            Console.WriteLine(" Item added to cart successfully!");
        }


        public void ManageCartMenu()
        {
            int option;
            do
            {
                Console.WriteLine("\n===== Shopping Cart Menu =====");
                Console.WriteLine("1. View Cart");
                Console.WriteLine("2. Add Item");
                Console.WriteLine("3. Update Quantity");
                Console.WriteLine("4. Remove Item");
                Console.WriteLine("5. Apply Promo Code");
                Console.WriteLine("6. Checkout");
                Console.WriteLine("7. Exit");
                Console.Write("Choose an option: ");
                option = Convert.ToInt32(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        sCart.ViewCart();
                        break;
                    case 2:
                        AddToCart();
                        break;
                    case 3:
                        Console.Write("Enter product name to update: ");
                        string nameU = Console.ReadLine();
                        Console.Write("Enter new quantity: ");
                        int newQty = Convert.ToInt32(Console.ReadLine());
                        sCart.UpdateQuantity(nameU, newQty);
                        break;
                    case 4:
                        Console.Write("Enter product name to remove: ");
                        string nameR = Console.ReadLine();
                        sCart.RemoveItem(nameR);
                        break;
                    case 5:
                        Console.Write("Enter promo code: ");
                        string code = Console.ReadLine();
                        sCart.ApplyPromoCode(code);
                        break;
                    case 6:
                        sCart.Checkout();
                        break;
                    case 7:
                        Console.WriteLine("Exiting the store...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

            } while (option != 7);
        }
    }
}
