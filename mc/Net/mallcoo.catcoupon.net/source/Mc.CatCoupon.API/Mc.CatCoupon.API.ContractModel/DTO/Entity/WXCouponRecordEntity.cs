using Mc.CatCoupon.Enum;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 返回的券信息
    /// </summary>
    public class WXCouponRecordEntity
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券规则名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 券规则副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 领取状态描述
        /// </summary>
        public string WXReceiveStateDesc { get; set; }

        /// <summary>
        /// 券选择张数量
        /// </summary>
        public int PutCount { get; set; }

        /// <summary>
        /// 券有效期
        /// </summary>
        public string CouponDesc { get; set; }

        /// <summary>
        /// 是否已经领取成功
        /// </summary>
        public bool IsReceivedSuccess { get; set; }
    }
}
