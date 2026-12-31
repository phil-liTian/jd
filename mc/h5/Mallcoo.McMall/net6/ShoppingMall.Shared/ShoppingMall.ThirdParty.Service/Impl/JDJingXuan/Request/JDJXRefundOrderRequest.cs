using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request
{
    /// <summary>
    /// 退单接口
    /// </summary>
    public class JDJXRefundOrderRequest: JDJXBaseRequest
    {

        /// <summary>
        /// 第三方用户ID
        /// 传pin或手机号等用户ID。所有接口下的唯一用户ID标识。
        /// </summary>
        public string userId { get; set; }

        /// <summary>
        /// 第三方订单ID
        /// 渠道方的该订单唯一ID值，必填。
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 权益项编号
        /// 对应权益项的编号值
        /// </summary>
        public string itemNo { get; set; }

        /// <summary>
        /// 行权订单号
        /// 菁卡侧权益使用兑换时生成的订单号，该情况只涉及传了itemNo会返回。
        /// </summary>
        public string useOrderNo { get; set; }

        /// <summary>
        /// 退单类型
        /// 未使用状态退单=REFUNDED：
        /// 如权益组次数未使用，则将权益包关闭。
        /// 如权益组次数有使用，则返回，权益包已有使用，无法整单退。
        /// 
        /// 已使用状态退单=REFUND_RESIDUE：
        /// 无论是否使用都直接关闭权益包。
        /// </summary>
        public string refundOrderType { get; set; }

    }
}
