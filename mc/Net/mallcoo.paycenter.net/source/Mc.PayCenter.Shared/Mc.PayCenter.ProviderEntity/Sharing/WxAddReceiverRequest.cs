using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 微信添加分账接收方请求体
    /// </summary>
    public class WxAddReceiverRequest
    {
        /// <summary>
        /// 接收方类型
        /// </summary>
        public ReceiversType Type { get; set; }

        /// <summary>
        /// 接收方账号类型是MERCHANT_ID时，是商户号。类型是PERSONAL_OPENID时，是个人openid
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 接收方名称，当type为MERCHANT_ID时，接收方名称是商户全称。
        /// </summary>
        public string MchName { get; set; }

        /// <summary>
        /// 与分账方的关系类型，默认PLATFORM：平台
        /// </summary>
        public ReceiversRelationType RelationType { get; set; }
    }
}
