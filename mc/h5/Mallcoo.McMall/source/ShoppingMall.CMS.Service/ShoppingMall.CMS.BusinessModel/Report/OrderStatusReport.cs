using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class OrderStatusReport
    {
        public string Name { get; set; }

        public int Count { get; set; }

        public float Rate { get; set; }

        public decimal Price { get; set; }
    }
}
