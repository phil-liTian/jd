namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon
{
    public class SingleitemInfo
    {
        /// <summary>
        /// 单品id
        /// </summary>
        public string goods_id { get; set; }
        /// <summary>
        /// 单品数量
        /// </summary>
        public int quantity { get; set; }
        /// <summary>
        /// 单品价格
        /// </summary>
        public int price { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public int discount_amount { get; set; }
    }
}