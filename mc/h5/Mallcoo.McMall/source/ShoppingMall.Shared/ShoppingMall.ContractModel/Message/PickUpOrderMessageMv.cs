using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Message
{
    /// <summary>
    /// 自提备货消息通知 jsonstr实体
    /// </summary>
    public class PickUpOrderMessageMv
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
    }
}
