using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取经销商商品价格
    /// </summary>
   public class GetAgentProductRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// skuId
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 经销商用户Code
        /// </summary>
        public string UserCode { get; set; }
    }
}
