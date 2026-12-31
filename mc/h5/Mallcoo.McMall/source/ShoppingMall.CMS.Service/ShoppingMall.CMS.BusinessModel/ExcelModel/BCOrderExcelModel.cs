using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 批量定制单导出
    /// </summary>
    public class BCOrderExcelModel: ExcelModelBase
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        [ExcelCol("批量下单编号")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [ExcelCol("商品名称")]
        public string ProductName { get; set; }

        /// <summary>
        /// sku名称
        /// </summary>
        [ExcelCol("sku名称")]
        public string SkuName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [ExcelCol("数量")]
        public int Quantity { get; set; }

        /// <summary>
        /// 剩余数量
        /// </summary>
        [ExcelCol("剩余数量")]
        public int RemainQuantity { get; set; }

        /// <summary>
        /// 订单总计
        /// </summary>
        [ExcelCol("订单总计(元)")]
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 酒币抵扣数，比如429
        /// </summary>
        [ExcelCol("酒币抵扣数")]
        public decimal Points { get; set; }

        /// <summary>
        /// 酒币优惠价值，比如429
        /// </summary>
        [ExcelCol("酒币优惠(元)")]
        public decimal PointPromotion { get; set; }

        /// <summary>
        /// 优惠券优惠金额， 比如299.99 + 299.99=599.98
        /// </summary>
        [ExcelCol("优惠券优惠(元)")]
        public decimal CouponPromotion { get; set; }

        /// <summary>
        /// 实付金额，取BatchCustomOrderDetail的SubTotalPrice2，如168.02
        /// 实付金额 =  订单总计 -  优惠券优惠金额 -  酒币优惠价值
        /// </summary>
        [ExcelCol("实付金额(元)")]
        public decimal SubTotalPrice2 { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [ExcelCol("下单时间")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        [ExcelCol("下单人昵称")]
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        [ExcelCol("下单人手机号")]
        public string Mobile { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        [ExcelCol("支付方式")]
        public string PayTypeDesc { get; set; }

        /// <summary>
        /// 是否开发票
        /// </summary>
        [ExcelCol("是否开发票")]
        public string HaveInvoice { get; set; }

        /// <summary>
        /// 发票类型描述
        /// </summary>
        [ExcelCol("发票类型")]
        public string InvoiceTypeDesc { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [ExcelCol("状态")]
        public string OrderStatus { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [ExcelCol("退单状态")]
        public string ReturnOrderStatus { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        [ExcelCol("操作人")]
        public string Updator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [ExcelCol("操作时间")]
        public string UpdateTime { get; set; }

  
    }
}
