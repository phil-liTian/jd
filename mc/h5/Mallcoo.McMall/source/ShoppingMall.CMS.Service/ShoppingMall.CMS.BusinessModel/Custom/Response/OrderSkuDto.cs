using ShoppingMall.Enum.Custom;
using System;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 订单SKU信息
    /// </summary>
    public class OrderSkuDto
    {

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrdeID { get; set; }

        /// <summary>
        /// 定制单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 原订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 当前酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 商品码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 订单商品状态
        /// </summary>
        public CustomOrderSkuStatus OrderSkuStatus { get; set; }

        /// <summary>
        /// 物流单号
        /// </summary>
        public string ExpressNo { get; set; }

        /// <summary>
        /// 续费状态
        /// </summary>
        public string RenewStatus { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public DateTime? ShipTime { get; set; }

        /// <summary>
        /// 收货时间
        /// </summary>
        public DateTime? ReceiptTime { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }
    }
}