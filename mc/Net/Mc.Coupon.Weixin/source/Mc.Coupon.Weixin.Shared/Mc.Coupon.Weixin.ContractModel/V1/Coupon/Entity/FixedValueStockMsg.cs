namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon
{
    public class FixedValueStockMsg
    {
        /// <summary>
        /// 面额，单位分
        /// </summary>
        public int coupon_amount { get; set; }
        /// <summary>
        /// 使用券金额门槛，单位分
        /// </summary>
        public int transaction_minimum { get; set; }
    }
}