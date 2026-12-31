using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ShopSettleInRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public List<long> ShopIds { get; set; }

        public ShopSettleInRequest() {
            ShopIds = new List<long>();
        }
    }
}
