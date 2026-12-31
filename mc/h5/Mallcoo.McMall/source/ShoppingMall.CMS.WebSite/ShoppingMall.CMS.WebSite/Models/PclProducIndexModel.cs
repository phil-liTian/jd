using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    public class PclProducIndexModel
    {
        public List<ProductChannel> ProductChannels { get; set; }
        
        public ProductOneDomain ProductOneDomain { get; set; }

        public MallConfig MallConfig { get; set; }

        public PclProducIndexModel()
        {
            this.ProductChannels=new List<ProductChannel>();
        }
    }
}