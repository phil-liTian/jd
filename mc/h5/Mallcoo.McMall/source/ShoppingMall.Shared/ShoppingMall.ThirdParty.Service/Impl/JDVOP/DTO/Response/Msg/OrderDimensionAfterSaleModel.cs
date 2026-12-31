using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg
{
    /// <summary>
    /// 订单维度售后完成消息 Model
    /// </summary>
    public class OrderDimensionAfterSaleModel
    {
        /// <summary>
        /// 京东pin
        /// </summary>
        public string Pin { get; set; }

        /// <summary>
        /// 京东子订单号
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<string> BatchIds { get; set; }
    }
}
