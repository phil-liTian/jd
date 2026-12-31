namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 参与的券规则
    /// </summary>
    public class JoinCouponEntity
    {
        /// <summary>
        /// 唯一值
        /// </summary>
        public string GUID { get; set; }
        /// <summary>
        /// 券规则ID(Coupon.CardVoucherRule._id)
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券规则名称(Coupon.CardVoucherRule.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 投放ID(Coupon.PutInCouponManage._id)
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 卡券类型（Coupon.CardVoucherRule.Type）
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 每次发放数量
        /// </summary>
        public int SendCount { get; set; }

        /// <summary>
        /// 之前发放量（仅计算使用）
        /// </summary>
        public int BeforSendCount { get; set; }
    }
}