using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 定制单对账单导出
    /// </summary>
    public class CustomStatementExcelModel : ExcelModelBase
    {
        [ExcelCol("商户名称")]
        public string ShopName { get; set; }
        /// <summary>
        /// 微信支付单号
        /// </summary>
        [ExcelCol("第三方单号")]
        public string ThirdOrderNo { get; set; }

        [ExcelCol("支付时间")]
        public string PayTime { get; set; }

        [ExcelCol("订单号")]
        public string OrderNo { get; set; }

        [ExcelCol("确认收货时间")]
        public string ReceiptTime { get; set; }

        [ExcelCol("订单状态")]
        public string OrderStatus { get; set; }

        [ExcelCol("退单状态")]
        public string RefundOrderStatus { get; set; }

        [ExcelCol("支付方式")]
        public string PayType { get; set; }

        /// <summary>
        /// 下单时刻，优惠之后金额
        /// </summary>
        [ExcelCol("订单实付金额（元）")]
        public decimal OrderAmount { get; set; }

        [ExcelCol("优惠券优惠（元）")]
        public decimal CouponPromotion { get; set; }

        [ExcelCol("酒币优惠（元）")]
        public decimal BonusPromotion { get; set; }

        [ExcelCol("已退金额（元）")]
        public decimal RefundAmonut { get; set; }

        [ExcelCol("已退酒币优惠（元）")]
        public decimal RefundBonus { get; set; }

        /// <summary>
        /// 已退款之后金额
        /// </summary>
        [ExcelCol("订单实收总额（元）")]
        public decimal OrderTotal { get; set; }

        /// <summary>
        /// 商户实收
        /// </summary>
        [ExcelCol("平台实收")]
        public decimal PlatAmount { get; set; }

        [ExcelCol("经销商实收")]
        public decimal AgentAmount { get; set; }    
        
        [ExcelCol("分销员分佣")]
        public decimal DistBrokerage { get; set; }

        [ExcelCol("优惠券类型")]
        public string CouponType { get; set; }

        [ExcelCol("券码")]
        public string VCode { get; set; }

        [ExcelCol("券名称")]
        public string CouponName { get; set; }
        
        [ExcelCol("券抵扣金额")]
        public decimal CouponDiscount { get; set; }


        [ExcelCol("使用数量")]
        public int CouponQty { get; set; }
    }
}
