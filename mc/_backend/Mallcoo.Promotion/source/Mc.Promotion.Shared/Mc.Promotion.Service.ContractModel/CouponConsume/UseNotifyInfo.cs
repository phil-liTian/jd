using System;

namespace Mc.Promotion.Service.ContractModel.ContractModel
{
    /// <summary>
    /// 券核销消息队列通知实体
    /// </summary>
    public class UseNotifyInfo
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 券投放渠道枚举
        /// </summary>
        public CouponChangeChannelV2 ChannelEnumValue { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 核销来源（1:猫管家 2：后台 3：口令核销 4 系统）
        /// </summary>
        public CouponChangeChannelV2 VerificationSource { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }
    }
}
