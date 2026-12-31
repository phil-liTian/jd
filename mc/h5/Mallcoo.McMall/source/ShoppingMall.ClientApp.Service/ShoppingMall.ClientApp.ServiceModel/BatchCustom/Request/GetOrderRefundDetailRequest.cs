using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request
{
    /// <summary>
    /// 获取退款详情
    /// </summary>
    public class GetOrderRefundDetailRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量订单ID
        /// </summary>
        public long BCOrderID { get; set; }
    }
}
