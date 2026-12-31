using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.ClientApp.ContractModel
{
    public  class OrderItemRequest:BaseMallIDRequest 
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 1.未使用
        /// 2.已使用
        /// 3.有退款
        /// 不传则全部
        /// </summary>
        public int? QueryType { get; set; }
    }
}
