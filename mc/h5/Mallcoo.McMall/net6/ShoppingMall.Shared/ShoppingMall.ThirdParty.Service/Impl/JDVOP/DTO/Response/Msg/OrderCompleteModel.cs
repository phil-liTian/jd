using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg
{
    /// <summary>
    /// 订单完成消息Model
    /// </summary>
    public class OrderCompleteModel
    {
        /// <summary>
        /// 此消息指固定为19：订单完成
        /// </summary>
        public int JdOrderState { get; set; }

        public string Pin { get; set; }

        public DateTime CompleteTime { get; set; }

        public string OrderId { get; set; }
    }
}
