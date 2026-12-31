using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.JD.JDProduct
{
    /// <summary>
    /// 京东开普勒订单 第三方接口创建订单失败 手动给用户退款 接口入参
    /// </summary>
    public class JDOrderRefundByHandRequest
    {

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string RefundReason { get; set; }


            
    }
}
