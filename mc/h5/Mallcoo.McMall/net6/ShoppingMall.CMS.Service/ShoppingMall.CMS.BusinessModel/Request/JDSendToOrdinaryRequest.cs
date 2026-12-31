using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 京东速配单 转成普通物流订单
    /// </summary>
    public class JDSendToOrdinaryRequest
    {
        /// <summary>
        /// 订单Id
        /// </summary>
        public long OrderId { get; set; }

        public long MallId { get;set; }

        /// <summary>
        /// 物流公司Id
        /// </summary>
        public long ExpressCompanyId { get; set; }

        /// <summary>
        /// 物流单号
        /// </summary>
        public string ExpressNumber { get; set; }
    }
}
