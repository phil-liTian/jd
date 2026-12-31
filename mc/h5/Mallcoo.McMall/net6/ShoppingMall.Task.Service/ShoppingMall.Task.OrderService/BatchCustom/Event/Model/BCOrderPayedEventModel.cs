using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom.Event.Model
{
    /// <summary>
    /// 团单支付成功
    /// </summary>
    public class BCOrderPayedEventModel : BCOrderEventBasicModel
    {
        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayedTime { get;set; }
    }
}
