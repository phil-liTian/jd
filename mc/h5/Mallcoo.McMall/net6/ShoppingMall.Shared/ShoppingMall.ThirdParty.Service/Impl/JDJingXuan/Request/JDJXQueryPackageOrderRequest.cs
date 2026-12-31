using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request
{
    /// <summary>
    /// 权益包订单查询接口
    /// </summary>
    public class JDJXQueryPackageOrderRequest: JDJXBaseRequest
    {
        /// <summary>
        /// 第三方订单ID
        /// 渠道方的该订单唯一ID值，必填。
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 菁卡订单号
        /// 菁卡侧该订单的主订单号
        /// </summary>
        public string jccaOrderNo { get; set; }
    }
}
