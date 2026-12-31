namespace Mc.Custom.Entity.ZhongDaGuoJi
{
    /// <summary>
    /// 中大国际 券兑换规则
    /// </summary>
    public class ZDGJCouponExchangeRule : LBaseMPEntity
    {
        /// <summary>
        /// 兑换规则
        /// </summary>
        public string ExchangeRule { get; set; }
        /// <summary>
        /// 单次兑换积分上限
        /// </summary>
        public double ExchangeUpperLimit { get; set; }
    }
}
