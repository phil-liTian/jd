using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取经销商商品价格
    /// </summary>
    public class GetAgentProductModel
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 属性1值ID
        /// </summary>
        public string Property1ValueID { get; set; }

        /// <summary>
        /// 属性2值ID
        /// </summary>
        public string Property2ValueID { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public decimal Price { get; set; }
    }
}
