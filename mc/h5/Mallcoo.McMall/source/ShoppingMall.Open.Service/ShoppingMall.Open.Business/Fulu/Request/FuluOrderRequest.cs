using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Fulu.Request
{
    /// <summary>
    /// 订单结果通知
    /// </summary>
    public class FuluOrderRequest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 交易完成时间，格式为：yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string chargeFinishTime { get; set; }

        /// <summary>
        /// 外部订单号
        /// </summary>
        public string outOrderNo { get; set; }

        /// <summary>
        /// 订单状态：success-成功，processing-处理中，failed-失败，untreated-未处理（非必填）
        /// </summary>
        public string orderStatus { get; set; }

        /// <summary>
        /// 充值描述
        /// </summary>
        public string rechargeDescription { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public string productId { get; set; }

        /// <summary>
        /// 交易单价
        /// </summary>
        // 注意：这里使用了string类型，但建议根据实际需求考虑使用decimal类型
        public string price { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public string buyNum { get; set; }

        /// <summary>
        /// 运营商流水号
        /// </summary>
        public string operatorSerialNumber { get; set; }
    }
}
