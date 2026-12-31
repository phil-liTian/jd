using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request
{
    /// <summary>
    /// 批量下单取消
    /// </summary>
    public class CancelBCRefundRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 退单ID
        /// </summary>
        public long BCOrderRefundID { get; set; }
    }
}
