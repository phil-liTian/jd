namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 资金出境详情返回参数
    /// </summary>
    public class ShopFundOverseaDetailResult
    {
        /// <summary>
        /// 账户余额
        /// </summary>
        public decimal AccountBalance { get; set; }

        /// <summary>
        /// 冻结资金
        /// </summary>
        public decimal FreezeAmount { get; set; }
        /// <summary>
        /// 可出境金额
        /// </summary>
        public decimal FundOverseaAmount { get; set; }
        /// <summary>
        /// 退款期限内金额
        /// </summary>
        public decimal RefundPeriodAmount { get; set; }
    }
}
