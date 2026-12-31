using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 发起支付接口参数模型
    /// </summary>
    public class PayRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 支付单号（等同订单号）
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付渠道 1微信公众号，2支付宝，3微信开放平台
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 支付发起者在公众号下openid,如果是小程序支付，则传code
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 通知页面地址
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 微信小程序appid，指定小程序appid完成支付动作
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

        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderNo;
        }
    }
}
