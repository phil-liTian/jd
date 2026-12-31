using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Mc.Gift.ClientApp.ContractModel
{
    public  class OrderItemResponse:  ResponseModel<List<OrderItemModel>>
    {
        /// <summary>
        /// 物流方式
        /// </summary>
        [DataMember(Name = "ExpressType")]
        public ExpressType ExpressType { get; set; } = ExpressType.SelfPickUp;
        /// <summary>
        /// 订单ID
        /// </summary>
        [DataMember(Name = "OrderId")]
        public long OrderId { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        [DataMember(Name = "Status")]
        public OrderStatus Status { get; set; } = OrderStatus.Success;

        #region 2023年6月5日 过期退和自动退
        /// <summary>
        /// 是否支持随意退
        /// </summary>
        [DataMember(Name = "IsRefund")]
        public bool IsRefund { get; set; } = false;
        /// <summary>
        /// 是否需要审核
        /// </summary>
        [DataMember(Name = "IsRefundAudit")]
        public bool IsRefundAudit { get; set; } = false;
        /// <summary>
        /// 整单退
        /// </summary>
        [DataMember(Name = "IsWholeRefund")]
        public bool IsWholeRefund { get; set; } = false;
        /// <summary>
        /// 随时退
        /// </summary>
        [DataMember(Name = "IsAnyTimeRefund")]
        public bool IsAnyTimeRefund { get; set; } = false;
        /// <summary>
        /// 是否有退款
        /// </summary>
        [DataMember(Name = "IsHasRefund")]
        public bool IsHasRefund { get; set; } = false;
        /// <summary>
        /// 退款状态
        /// </summary>
        [DataMember(Name = "RefundStatus")]
        public RefundOrderStatus RefundStatus { get; set; }
        /// <summary>
        /// 退款单详情
        /// </summary>
        [DataMember(Name = "RefundOrderInfo")]
        public List<RefundOrderListModel> RefundOrderInfo { get; set; }
        #endregion
        /// <summary>
        /// 购买礼品数量
        /// </summary>
        [DataMember(Name = "RealCount")]
        public int RealCount { get; set; }

        /// <summary>
        /// 退还数量
        /// </summary>
        [DataMember(Name = "RefundCount")]
        public int RefundCount { get; set; }
    }

    public class OrderItemModel {
        /// <summary>
        /// 订单项
        /// </summary>
        public string OrderItemNo { get; set; }
        ///// <summary>
        ///// 投放的券
        ///// </summary>
        //public List<OrderItemCouponModel> CouponList { get; set; }
        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundOrderStatus Status { get; set; }
        /// <summary>
        /// 是否是退款单
        /// </summary>
        public bool IsRefundOrder { get; set; } = false;
        /// <summary>
        /// 数量
        /// </summary>
        public int count { get; set; }
        /// <summary>
        /// 退款ID
        /// </summary>
        public long RefundId { get; set; }
    }

    public class OrderItemCouponModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券状态
        /// </summary>
        public int CouponStatus { get; set; }

        /// <summary>
        /// 券码地址
        /// </summary>
        public string CodeUrl { get; set; }
    }
}
