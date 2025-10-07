using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class HatAndScarf
    {
        private String accName { get; set; }
        public double accPrice { get; set; }
        public HatAndScarf()
        {
            this.accName = null;
            this.accPrice = 0;
        }

        public void displayAccessory()
        {
            Console.WriteLine("Accessory Name " + accName);
            Console.WriteLine("Accessory Price" + accPrice);
        }
        public void setAccessory(string type)
        {
            if (type.ToLower() == "hat")
            {
                accName = "hat";
                accPrice = 500;
            }
            else if (type.ToLower() == "scarf")
            {
                accName = "Scarf";
                accPrice = 700;
            }
            else
            {
                Console.WriteLine("Invalid Accessory");
            }
        }

    }
}
