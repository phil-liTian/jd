using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Request
{
    /// <summary>
    /// 运单取消
    /// </summary>
    public class ExpressOrderCancelRequest
    {
        /// <summary>
        /// 用户openid，当add_source=2时无需填写（不发送物流服务通知）
        /// </summary>
        public string openid { get; set; }

        /// <summary>
        /// 快递公司ID
        /// </summary>
        public string delivery_id { get; set; }

        /// <summary>
        /// 	运单ID
        /// </summary>
        public string waybill_id { get; set; }

        /// <summary>
        /// 订单 ID
        /// </summary>
        public string order_id { get; set; }
    }
}
