using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom.Event.Model
{
    /// <summary>
    /// 团单取消
    /// </summary>
    public class BCOrderCancelEventModel: BCOrderEventBasicModel
    {
        /// <summary>
        /// 取消时间
        /// </summary>
        public string CancelTime { get; set; }
    }
}
