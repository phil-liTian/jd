using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.YTG.Request
{
    /// <summary>
    /// 获取新店
    /// </summary>
    public class YtgGetShopProductRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

    }
}
