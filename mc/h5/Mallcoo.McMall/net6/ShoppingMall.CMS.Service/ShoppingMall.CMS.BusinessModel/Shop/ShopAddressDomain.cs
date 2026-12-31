using ShoppingMall.Entity;
using ShoppingMall.Entity.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商户地址返回
    /// </summary>
    public class ShopAddressDomain
    {
        public int Count { get; set; }

        public List<ShopAddress> ShopAddressList { get; set; }

        public ShopAddressDomain()
        {
            this.ShopAddressList = new List<ShopAddress>();
        }
    }
}
