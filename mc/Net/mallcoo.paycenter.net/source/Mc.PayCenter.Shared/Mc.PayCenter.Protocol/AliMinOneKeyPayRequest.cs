using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付宝小程序一键支付接口参数模型（仅供车场使用）
    /// 在生成支付单参数（PayOrderRequest）的基础上，附加渠道预下单（PayRequest）所需的参数
    /// </summary>
    public class AliMinOneKeyPayRequest : PayOrderRequest
    {
        /// <summary>
        /// 支付发起者在支付宝小程序下的用户ID（buyer_id），如果是小程序授权码，则传code
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 渠道预下单的通知页面地址（等同于原 GetPayParams 的 ReturnUrl），
        /// 一般为包装后的中转地址；不传则回退使用 ReturnUrl
        /// </summary>
        public string NotifyReturnUrl { get; set; }

        /// <summary>
        /// 支付宝小程序appid，指定小程序appid完成支付动作，如：2021002182604419
        /// </summary>
        public string LiteAppId { get; set; }

        /// <summary>
        /// 选中的分期数
        /// </summary>
        public int PlanSelect { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; } = PayChannel.None;
    }
}