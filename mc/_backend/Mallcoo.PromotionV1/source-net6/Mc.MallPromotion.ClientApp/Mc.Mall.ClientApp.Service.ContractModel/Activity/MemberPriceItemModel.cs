namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 会员优惠价模型
    /// </summary>
    public class MemberPriceItemModel
    {
        /// <summary>
        /// 会员ID
        /// </summary>
        public string MemberID { get; set; }

        /// <summary>
        /// 会员类型
        /// </summary>
        public string MemberType { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayAmount { get; set; }

        /// <summary>
        /// 支付积分
        /// </summary>
        public int DeductionBonus { get; set; }

        /// <summary>
        /// 会员名称
        /// </summary>
        public string MemberName { get; set; }
    }
}