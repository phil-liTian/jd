using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 勾选购车商品 计算商品的会员折扣价格
    /// </summary>
    public class GetCartProductPriceRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 购车ID集合
        /// </summary>
        public List<long> CartIds { get; set; }
    }
}
