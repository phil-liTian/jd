using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductChannelMapDomain
    {
        public long ProductID { get; set; }

        public ProductChannel ProductChannel { get; set; }

        public ProductChannelMapDomain()
        {
        }
    }
}
