using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg
{
    /// <summary>
    /// 订单取消消息DTO
    /// </summary>
    public class OrderCancelModel
    {
        /// <summary>
        /// 京东订单编号
        /// </summary>
        public string OrderId { get; set; }
    }
}
