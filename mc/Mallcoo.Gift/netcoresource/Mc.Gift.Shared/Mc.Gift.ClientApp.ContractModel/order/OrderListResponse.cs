using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.ClientApp.ContractModel.order
{
    public  class OrderListResponse : ResponseModel<List<OrderModel>>
    {


    }

    public class OrderModel { 

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftId { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 购买数量
        /// </summary>
        public int RealCount { get; set; }
        /// <summary>
        ///支付积分
        /// </summary>
        public double RealFee { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }
        /// <summary>
        /// 兑换时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 购买人姓名
        /// </summary>
        public string UserName { get; set; }


        /// <summary>
        /// 支付状态
        /// </summary>
        public int PayStatus { get; set; }
        /// <summary>
        /// 是否退款
        /// </summary>
        public bool IsHasRefund { get; set; }
        /// <summary>
        /// 已退金额
        /// </summary>
        public double RefundAmount { get; set; }
        /// <summary>
        /// 已退积分
        /// </summary>
        public double RefundBonus { get; set; }
        /// <summary>
        /// 子订单项
        /// </summary>
        public List<OrderItemsModel> OrderItems { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
    }

    public class OrderItemsModel {
        /// <summary>
        /// 子订单项
        /// </summary>
        public string OrderItemNo { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderNo { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public double RefundAmount { get; set; }
        /// <summary>
        /// 退款积分
        /// </summary>
        public double RefundBonus { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime? RefundTime { get; set; }
        /// <summary>
        /// 是否退款
        /// </summary>
        public bool IsRefund { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public int Count { get; set; }
    }
}
