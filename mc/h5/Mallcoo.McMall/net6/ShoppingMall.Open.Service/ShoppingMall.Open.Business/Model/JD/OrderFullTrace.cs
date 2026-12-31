using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.JD
{
    public class OrderFullTraceRequest
    {
        /// <summary>
        /// 京东订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 消息ID
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 消息时间
        /// </summary>
        public string time { get; set; }
        
    }
}
