using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Request
{
    /// <summary>
    /// 查询运单轨迹
    /// </summary>
    public class ExpressPathGetRequest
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
    }
}
