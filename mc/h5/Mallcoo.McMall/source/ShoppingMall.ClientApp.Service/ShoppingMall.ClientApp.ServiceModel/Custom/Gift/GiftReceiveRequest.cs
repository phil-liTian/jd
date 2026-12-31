using Mallcoo.Lib.Enum;
using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 定制订单 接收转赠入参
    /// </summary>
    public class GiftReceiveRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 转赠码
        /// </summary>
        public string GiftCode { get; set; }
    }
}
