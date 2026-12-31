using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Enum.Order;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class TuanOrderDetailRequest : UserRequestBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }

        public CouponFilterStatus CouponFilterStatus { get; set; }
    }
}
