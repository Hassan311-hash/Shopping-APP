using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class Child : Dress
    {
        public String pName { get; set; }
        public String pCategory { get; set; }
        public double chilPrice { get; set; }

        public Child()
        {
            this.pName = "Child Dress";
            this.pCategory = "Child";
            this.chilPrice = 3000;
        }
    }
}
