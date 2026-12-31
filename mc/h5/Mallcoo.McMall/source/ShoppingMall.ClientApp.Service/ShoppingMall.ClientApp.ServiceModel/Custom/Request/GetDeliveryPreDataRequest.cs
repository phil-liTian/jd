using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取寄送单定制预览页信息接口
    /// </summary>
    public class GetDeliveryPreDataRequest : RequestModel
    {
        /// <summary>
        /// 寄送单ID
        /// </summary>
        public long DeliveryID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
