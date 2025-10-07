using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class Men : Dress
    {
        public String pName { get; set; }
        public String pCategory { get; set; }
        public double menPrice { get; set; }

        public Men()
        {
            this.pName = "Men Dress";
            this.pCategory = "Men ";
            this.menPrice = 4000;
        }
    }
}
