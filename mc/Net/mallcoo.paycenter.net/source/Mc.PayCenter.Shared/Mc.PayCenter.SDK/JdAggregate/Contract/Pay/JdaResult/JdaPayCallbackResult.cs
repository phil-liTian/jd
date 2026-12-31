using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaResult
{
    /// <summary>
    /// 四方支付通知回调
    /// </summary>
    public class JdaPayCallbackResult
    {
        /// <summary>
        /// 商户订单号
        /// </summary>
        public string requestNum { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderNum { get; set; }

        /// <summary>
        /// 订单完成时间
        /// </summary>
        public string completeTime { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public string orderAmount { get; set; }

        /// <summary>
        ///  银行流水号
        /// </summary>
        public string bankRequestNum { get; set; }

        /// <summary>
        /// 支付单订单状态
        /// </summary>
        public string bankStatus { get; set; }

        /// <summary>
        /// 支付失败错误码
        /// </summary>
        public string bankErrorCode { get; set; }

        /// <summary>
        /// 支付失败错误码
        /// </summary>
        public string bankErrorDes { get; set; }

        /// <summary>
        /// 分账状态，同步分账返回
        /// </summary>
        public string legerStatus { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 自定义扩展字段
        /// </summary>
        public string extraInfo { get; set; }

        /// <summary>
        /// 优惠券金额
        /// </summary>
        public string couponAmount { get; set; }

        /// <summary>
        /// 优惠劵数量
        /// </summary>
        public string couponCount { get; set; }

        /// <summary>
        /// 用户去除红包实际支付金额
        /// </summary>
        public string cashFee { get; set; }

        /// <summary>
        /// 应结金额
        /// </summary>
        public string settlementTotalFee { get; set; }

        /// <summary>
        /// 订单支付时间
        /// </summary>
        public string bankOrderTime { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string bankType { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public string tradeType { get; set; }

        /// <summary>
        /// 银行订单号
        /// </summary>
        public string bankTradeNum { get; set; }

        /// <summary>
        /// 用户openid
        /// </summary>
        public string openID { get; set; }
    }
}
