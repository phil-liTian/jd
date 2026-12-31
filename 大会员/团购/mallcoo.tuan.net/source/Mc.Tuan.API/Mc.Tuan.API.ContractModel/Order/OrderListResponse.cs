using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class OrderListResponse
    {
        public List<OrderListItem> Orders { get; set; }
        /// <summary>
        /// 分页ID
        /// </summary>
        public string PreviousID { get; set; }
    }

    public class OrderListItem
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 子订单编号
        /// </summary>
        public string ItemNo { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 购买数量
        /// </summary>
        public int BuyQuantity { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayAmount { get; set; }
        /// <summary>
        /// 支付积分
        /// </summary>
        public double PayBonus { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public int PayStatus { get; set; }
        /// <summary>
        /// 是否有退款
        /// </summary>
        public bool HasRefund { get; set; }
        /// <summary>
        /// 退款单编号
        /// </summary>
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public double RefundAmount { get; set; }
        /// <summary>
        /// 退还积分
        /// </summary>
        public double RefundBouns { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public string RefundTime { get; set; }
    }

}
