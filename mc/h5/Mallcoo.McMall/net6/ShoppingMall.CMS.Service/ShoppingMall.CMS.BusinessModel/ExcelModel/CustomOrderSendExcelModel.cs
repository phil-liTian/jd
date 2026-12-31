using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{

    /// <summary>
    /// 订单发货信息导出
    /// </summary>
    public class CustomOrderSendExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        [ExcelCol("订单号")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        [ExcelCol("订单类型")]
        public string OrderType { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        [ExcelCol("定制商品编码")]
        public string BarCode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [ExcelCol("定制商品名称")]
        public string ProductName { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        [ExcelCol("酒体")]
        public string WineBody { get; set; }


        /// <summary>
        /// 酒窖状态
        /// </summary>
        [ExcelCol("定制单状态")]
        public string COrderStatus { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        [ExcelCol("风味")]
        public string Relish { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [ExcelCol("下单时间")]
        public string OrderTime { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        [ExcelCol("发货时间")]
        public string ShipTime { get; set; }

        /// <summary>
        /// 订单快递单号
        /// </summary>
        [ExcelCol("订单快递单号")]
        public string ExpressNO { get; set; }

        /// <summary>
        /// 优惠券优惠（元）
        /// </summary>
        [ExcelCol("优惠券优惠（元）")]
        public string CouponPromotion { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        [ExcelCol("券名称")]
        public string CouponName { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        [ExcelCol("券码")]
        public string CouponCode { get; set; }

    }
}
