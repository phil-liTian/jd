using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 出库单取消
    /// </summary>
    public class CellarDeliveryCancelRequest : RequestModel
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒窖ID【必填】
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 寄送ID【必填】
        /// </summary>
        public long DeliveryID { get; set; }
    }
}
