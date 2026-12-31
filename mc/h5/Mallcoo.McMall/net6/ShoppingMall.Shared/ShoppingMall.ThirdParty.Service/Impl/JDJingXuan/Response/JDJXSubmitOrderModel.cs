using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response
{
    /// <summary>
    /// 权益包下单接口
    /// </summary>
    public class JDJXSubmitOrderModel
    {
        /// <summary>
        /// 订单生成的状态
        /// 1 待下单
        /// 2 已下单
        /// 3 订单完成
        /// 4 已取消
        /// 10 待支付
        /// 11 支付中
        /// 12 支付完成
        /// 20 待发货
        /// 21 已发货
        /// 30 退款中
        /// 31 退款完成
        /// </summary>
        public int orderStatus { get; set; }

        /// <summary>
        /// 虚拟充值卡的兑换链接，该情况只涉及传了itemNo会返回
        /// </summary>
        public string couponUrl { get; set; }

        /// <summary>
        /// 返回兑换链接的有效期，该情况只涉及传了itemNo会返回。yyyyMMddHHmmss
        /// </summary>
        public string linkValidityEnd { get; set; }

        /// <summary>
        /// 虚拟充值卡的兑换卡密，该情况只涉及传了itemNo会返回
        /// </summary>
        public string couponValue { get; set; }

        /// <summary>
        /// 返回兑换卡密的有效期，该情况只涉及传了itemNo会返回。yyyyMMddHHmmss
        /// </summary>
        public string cardValidityEnd { get; set; }

        /// <summary>
        /// 权益包的有效期结束时间。yyyyMMddHHmmss
        /// </summary>
        public string pgValidityEnd { get; set; }

        /// <summary>
        /// 菁卡侧该订单的主订单号
        /// </summary>
        public string jccaOrderNo { get; set; }

        /// <summary>
        /// 菁卡侧权益使用兑换时生成的订单号，该情况只涉及传了itemNo会返回
        /// </summary>
        public string useOrderNo { get; set; }

        /// <summary>
        /// 可用库存量，对应权益包的剩余库存量
        /// </summary>
        public int packageLeftCount { get; set; }
    }
}
