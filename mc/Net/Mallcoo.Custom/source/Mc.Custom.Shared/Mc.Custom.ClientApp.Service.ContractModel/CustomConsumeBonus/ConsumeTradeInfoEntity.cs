namespace Mc.Custom.ClientApp.Service.ContractModel.CustomConsumeBonus
{
    /// <summary>
    /// 定制扫码积分查询小票交易信息标准返回
    /// </summary>
    public class ConsumeTradeInfoEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public string devShopCode { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        /// 交易时间,示例：2019-11-21 12:07:00
        /// </summary>
        public string tradeTime { get; set; }
        /// <summary>
        /// 交易编号
        /// </summary>
        public string tradeSerialNo { get; set; }
        /// <summary>
        /// 实付金额
        /// </summary>
        public double amount { get; set; }
        /// <summary>
        /// 订单总金额=应付金额+优惠金额
        /// </summary>
        public double totalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double discountAmount { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string deviceID { get; set; }
    }
}
