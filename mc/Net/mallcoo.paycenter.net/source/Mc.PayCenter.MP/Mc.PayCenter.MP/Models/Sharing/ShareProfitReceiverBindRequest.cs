using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 绑定分账接收方
    /// </summary>
    public class ShareProfitReceiverBindRequest
    {
        /// <summary>
        /// 分账接收方名称
        /// </summary>
        public string MchName { get; set; }
        /// <summary>
        /// 分账接收方商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 分账接收方类型
        /// </summary>
        public ReceiversType ReceiveType { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 账号Id
        /// </summary>
        public long AccountId { get; set; }
    }
}