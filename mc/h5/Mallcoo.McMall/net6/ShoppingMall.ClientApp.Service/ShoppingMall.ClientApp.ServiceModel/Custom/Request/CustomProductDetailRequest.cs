using Raven.Rpc.IContractModel;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 定制商品详情接口入参
    /// </summary>
    public class CustomProductDetailRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 活动类型  暂时仅支持品鉴箱 押金的类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }
    }
}
