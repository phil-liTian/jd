using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 定制单获取对账单实体
    /// </summary>
    public class CustomStatementExcelDto
    {
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 微信支付单号
        /// </summary>
        public string ThirdOrderNo { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayTime { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 确认收货时间
        /// </summary>
        public string ReceiptTime { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string OrderStatus { get; set; }

        /// <summary>
        /// 退单状态
        /// </summary>
        public string RefundOrderStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string PayType { get; set; }

        /// <summary>
        /// 订单实付金额（元）---下单时刻，优惠之后金额
        /// </summary>
        public decimal OrderAmount { get; set; }

        /// <summary>
        /// 优惠券优惠（元）
        /// </summary>
        public decimal CouponPromotion { get; set; }

        /// <summary>
        /// 酒币优惠（元）
        /// </summary>
        public decimal BonusPromotion { get; set; }

        /// <summary>
        /// 已退金额（元）
        /// </summary>
        public decimal RefundAmonut { get; set; }
        /// <summary>
        /// 已退酒币优惠（元）
        /// </summary>
        public decimal RefundBonus { get; set; }

        /// <summary>
        ///订单实收总额（元）---- 已退款之后金额
        /// </summary>
        public decimal OrderTotal { get; set; }

        /// <summary>
        /// 平台实收--商户实收
        /// </summary>
        public decimal PlatAmount { get; set; }

        /// <summary>
        /// 经销商实收
        /// </summary>
        public decimal AgentAmount { get; set; }

        /// <summary>
        /// 分销员分佣
        /// </summary>
        public decimal DistBrokerage { get; set; }

        public List<CouponItemDto> CouponItems { get; set; }

        public CustomStatementExcelDto()
        {
            CouponItems = new List<CouponItemDto>();
        }
    }

    public class CouponItemDto {
        /// <summary>
        /// 优惠券类型
        /// </summary>
        public string CouponType { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券抵扣金额
        /// </summary>
        public decimal CouponDiscount { get; set; }

        /// <summary>
        /// 使用数量
        /// </summary>
        public int CouponQty { get; set; }
    }
}
