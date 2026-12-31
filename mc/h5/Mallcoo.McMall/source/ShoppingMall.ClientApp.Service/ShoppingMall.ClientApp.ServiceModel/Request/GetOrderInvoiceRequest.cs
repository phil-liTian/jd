using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取订单开票信息
    /// </summary>
    public class GetOrderInvoiceRequest : RequestModel
    {
        public long MallID { get; set; }

        public long OrderID { get; set; }
    }
}
