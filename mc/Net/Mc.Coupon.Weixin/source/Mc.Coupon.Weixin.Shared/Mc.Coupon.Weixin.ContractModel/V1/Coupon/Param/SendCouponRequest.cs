using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon
{
    public class SendCouponRequest
    {
        /// <summary>
        /// 微信为每个批次分配的唯一id
        /// </summary>
        public string stock_id { get; set; }
        /// <summary>
        /// 商户此次发放凭据号（格式：商户id+日期+流水号），商户侧需保持唯一性
        /// </summary>
        public string out_request_no { get; set; }
        /// <summary>
        /// 微信为发券方商户分配的公众账号ID
        /// </summary>
        public string appid { get; set; }
        /// <summary>
        /// 批次创建方商户号
        /// </summary>
        public string stock_creator_mchid { get; set; }
        /// <summary>
        /// 指定面额发券场景，券面额，其他场景不需要填，单位分
        /// </summary>
        public int? coupon_value { get; set; }
        /// <summary>
        /// 指定面额发券批次门槛，其他场景不需要，单位分
        /// </summary>
        public int? coupon_minimum { get; set; }
    }
}
