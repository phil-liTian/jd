using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class CancelOrderResponse:ResponseModel<CancelOrderModel>
    {

    }


    public class CancelOrderModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 订单已取消
        /// </summary>
        public bool OrderCanceled { get; set; }
    }
}
