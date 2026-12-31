using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 物流信息列表 返回Model
    /// </summary>
    public class LogisticInfoOrderOpenModel
    {

        /// <summary>
        /// 承运人
        /// </summary>
        public string deliveryCarrier { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public long jdOrderId { get; set; }

        /// <summary>
        /// 配送单号
        /// </summary>
        public string deliveryOrderId { get; set; }

        /// <summary>
        /// 京东父订单号
        /// </summary>
        public long parentJdOrderId { get; set; }
    }
}
