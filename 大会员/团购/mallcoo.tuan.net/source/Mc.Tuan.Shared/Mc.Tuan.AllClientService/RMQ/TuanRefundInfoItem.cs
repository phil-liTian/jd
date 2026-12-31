using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.AllClientService.RMQ
{
    /// <summary>
    /// 退款实体
    /// </summary>
    public class TuanRefundInfoItem
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get;set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderNo { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public string RefundTime { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayTime { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 支付中心退款订单号
        /// </summary>
        public string PayRefundOrderId { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public int TuanType {  get; set; }
        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanID {  get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName {  get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 退还积分
        /// </summary>
        public decimal Score {  get; set; }
        /// <summary>
        /// 退货数量
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// 剩余可退数量
        /// </summary>
        public int CanRefundQuantity { get; set; }


    }
}
