
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 抖音预下单节点
    /// </summary>
    public class TiktokNotifyRequest : TiktokNotifyBaseRequest
    {
        /// <summary>
        /// 相关信息的 json 字符串
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// pre_create_order：预下单回调
        /// pre_create_refund 退款申请回调
        /// payment 支付成功/支付取消
        /// refund：退款成功/退款失败
        /// verify:券码核销通知
        /// verify_cancel:撤销核销通知
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 回调版本,固定值："2.0"
        /// </summary>
        public string Version { get; set; }

    }
}
