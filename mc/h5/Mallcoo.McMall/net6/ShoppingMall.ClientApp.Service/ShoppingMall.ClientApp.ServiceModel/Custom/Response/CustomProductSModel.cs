using ShoppingMall.ClientApp.ServiceModel.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 酉无忌商品详情接口出参
    /// </summary>
    public class CustomProductSModel: ProductSModel
    {
        /// <summary>
        /// 是否可以加入购物车
        /// </summary>
        public bool CanShoppingCart { get; set; }


        /// <summary>
        /// 活动类型
        /// </summary>
        public int ActType { get; set; }

        /// <summary>
        /// 是否可以分享
        /// </summary>
        public bool CanShare { get; set; }
    }
}
