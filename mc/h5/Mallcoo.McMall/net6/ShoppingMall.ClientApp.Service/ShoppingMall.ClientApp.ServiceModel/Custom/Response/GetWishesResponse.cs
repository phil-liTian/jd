using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Request
{
    /// <summary>
    /// 获取寄语回参
    /// </summary>
    public class GetWishesResponse
    {
        /// <summary>
        ///CustomActivity ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 寄语配置
        /// </summary>
        public WishesSModel Wishes { get; set; }

    }

    
}
