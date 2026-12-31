using System.Collections.Generic;

namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon
{
    /// <summary>
    /// 券核销信息
    /// </summary>
    public class CouponConsumeInfo
    {
        /// <summary>
        /// 核销时间
        /// </summary>
        public string  consume_time { get; set; }
        /// <summary>
        /// 核销商户号
        /// </summary>
        public string consume_mchid { get; set; }
        /// <summary>
        /// 核销订单号
        /// </summary>
        public string transaction_id { get; set; }
        /// <summary>
        /// 商户下单单品信息
        /// </summary>
        public List<SingleitemInfo> goods_detail { get; set; }
    }
}