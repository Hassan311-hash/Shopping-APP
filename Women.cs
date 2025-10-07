using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment___01
{
    class Women : Dress
    {
        private String pName { get; set; }
        private String pCategory { get; set; }
        private double womenPrice { get; set; }

        public Women()
        {
            this.pName = "Women Dress";
            this.pCategory = "Women";
            this.womenPrice = 6000;
        }
    }
}
