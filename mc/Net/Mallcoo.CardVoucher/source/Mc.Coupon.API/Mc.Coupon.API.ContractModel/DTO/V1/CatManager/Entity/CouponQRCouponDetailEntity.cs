namespace Mc.Coupon.API.ContractModel.DTO.V1
{
    /// <summary>
    /// 猫管家发券，单券详细
    /// </summary>
    public class CouponQRCouponDetailEntity
    {
        /// <summary>
        /// 发券表ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 选择券张数
        /// </summary>
        public int OptNumber { get; set; }
    }
}
