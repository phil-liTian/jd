using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 订单确认接口
    /// </summary>
    public class OrderReceiptRequest: RequestModel
    {
        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }
    }
}
