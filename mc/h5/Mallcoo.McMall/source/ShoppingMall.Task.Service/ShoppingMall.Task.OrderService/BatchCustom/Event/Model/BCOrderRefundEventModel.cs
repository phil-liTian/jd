using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom.Event.Model
{
    /// <summary>
    /// 团单申请退款
    /// </summary>
    public class BCOrderRefundEventModel : BCOrderEventBasicModel
    {
        /// <summary>
        /// 退款时间
        /// </summary>
        public string RefundTime { get; set; }  
    }
}
