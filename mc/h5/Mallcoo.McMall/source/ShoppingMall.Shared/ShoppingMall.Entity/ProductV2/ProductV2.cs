using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.ProductV2
{
    public class ProductV2
    {
        public string ProductCategoryID { get; set; }

        public string ProductColorID { get; set; }

        public string Picture { get; set; }

        public int StoreCount { get; set; }

        public double Price { get; set; }

        public string Code { get; set; }
    }
}
