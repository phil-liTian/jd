namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 
    /// </summary>
    public class FundOverseaPoolAmountResponse
    {
        /// <summary>
        /// 可出境金额
        /// </summary>
        public long CanOverSeaAmount { get; set; }

        /// <summary>
        /// 不可出境金额
        /// </summary>
        public long CanNotOverSeaAmount { get; set; }

        /// <summary>
        /// 已出境金额
        /// </summary>
        public long OverSeaAmount { get; set; }

        /// <summary>
        /// 是否启用资金出境
        /// </summary>
        public bool FundOverSeaEnabled { get; set; }
        /// <summary>
        /// 退款期限（天）
        /// </summary>
        public int RefundPeriod { get; set; }

    }
}
