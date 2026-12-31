using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Model
{

    /// <summary>
    /// 抖音退款扩展点返回结果
    /// </summary>
    public class TiktokRefundCallbackModel
    {
        /// <summary>
        /// 开发者侧退款单号，长度 <= 64 byte
        /// </summary>
        public string out_refund_no { get; set; }


        /// <summary>
        /// 退款单详情页跳转地址
        /// </summary>
        public OrderEntrySchema order_entry_schema { get; set; }

        /// <summary>
        /// 退款结果通知地址，必须是 https 类型。若不填，默认使用行业模板配置-消息通知中的退款回调地址。长度 <= 512 byte
        /// </summary>
        public string notify_url { get; set; }
    }
}
