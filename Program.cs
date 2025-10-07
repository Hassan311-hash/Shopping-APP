using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class Product
    {
        public String pName { get; set; }
        public String pCategory { get; set; }
        public double pPrice { get; set; }

        public Product()
        {
            this.pName = null;
            this.pCategory = null;
            this.pPrice = 0;
        }

        public void displayInfo()
        {
            Console.WriteLine("Product Name" + pName);
            Console.WriteLine("Category " + pCategory);
            Console.WriteLine("Prouct Price" + pPrice);
        }






    }
}
