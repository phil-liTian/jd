namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 核销商家
    /// </summary>
    public class JoinShop
    {
        /// <summary>
        ///商家ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商家Logo
        /// </summary>
        public string Logo { get; set; }
    }
}
