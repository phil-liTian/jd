using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取购物车 预览信息 
    /// </summary>
    public class GetCartDetailRequest: RequestModel
    {
        /// <summary>
        /// 购物车ID
        /// </summary>
        public long CartID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


    }
}
