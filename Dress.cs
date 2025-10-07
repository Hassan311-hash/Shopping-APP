using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class Dress : Product
    {

        private String fabric { get; set; }
        private double fabrice_price { get; set; }

        public Dress()
        {
            this.fabric = null;
            this.fabrice_price = 0;
        }

        public void setFabric(String type)
        {

            fabric = type;
            if (type.ToLower() == "cotton")
                fabrice_price = 0;
            else if (type.ToLower() == "silk")
                fabrice_price = 500;
            else if (type.ToLower() == "wool")
                fabrice_price = 700;
            else
                fabrice_price = 0;
        }
        public double calPrice()
        {
            return fabrice_price + pPrice;
        }

    }
}
