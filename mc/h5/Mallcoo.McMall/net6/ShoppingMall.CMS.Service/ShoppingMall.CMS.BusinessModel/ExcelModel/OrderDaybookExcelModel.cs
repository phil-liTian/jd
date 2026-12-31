using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 流水单导出
    /// </summary>
    public class OrderDaybookExcelModel : ExcelModelBase
    {

        [ExcelCol("商场名称")]
        public string MallName { get; set; }

        [ExcelCol("商户名称")]
        public string ShopName { get; set; }

        [ExcelCol("商铺自定义编号")]
        public string ShopCode { get; set; }

        [ExcelCol("商铺订单编号")]
        public string TradeRebateNo { get; set; }

        [ExcelCol("支付单号")]
        public string PayOrderNo { get; set; }

        [ExcelCol("第三方支付单号")]
        public string TransactionID { get; set; }

        [ExcelCol("支付时间")]
        public string PayDateTime { get; set; }

        [ExcelCol("订单编号")]
        public string OrderNo { get; set; }

        [ExcelCol("确认收货时间")]
        public string ReceiptTime { get; set; }

        [ExcelCol("订单状态")]
        public string OrderStatus { get; set; }

        [ExcelCol("支付方式")]
        public string PayType { get; set; }

        [ExcelCol("成本总价(元)")]
        public string TotalCostAmount { get; set; }

        [ExcelCol("用户实付运费(元)")]
        public string PostFee { get; set; }

        [ExcelCol("京东速配/第三方运费(元)")]
        public string ThirdPostFee { get; set; }

        [ExcelCol("订单实付金额(元)")]
        public string OrderAmount { get; set; }

        [ExcelCol("订单实付积分")]
        public string OrderPoints { get; set; }

        [ExcelCol("手续费(元)")]
        public string Charge { get; set; }

        [ExcelCol("手续费税率(%)")]
        public string ChargeRate { get; set; }

        [ExcelCol("秒杀优惠(元)")]
        public string Seckill { get; set; }

        [ExcelCol("优惠券优惠(元)")]
        public string Coupon { get; set; }

        [ExcelCol("满减优惠(元)")]
        public string MoneyOff { get; set; }

        [ExcelCol("拼团优惠(元)")]
        public string Group { get; set; }

        [ExcelCol("勋章优惠(元)")]
        public string Medal { get; set; }

        [ExcelCol("推广优惠(元)")]
        public string Distribution { get; set; }

        [ExcelCol("积分抵现优惠(元)")]
        public string PointsCash { get; set; }

        [ExcelCol("积分抵现使用积分数")]
        public string PointsCashForPoints { get; set; }

        [ExcelCol("会员折扣金额(元)")]
        public string Member { get; set; }

        [ExcelCol("会员折扣积分")]
        public string MemberPoints { get; set; }


        [ExcelCol("抖音活动优惠")]
        public string TiktokActivity { get; set; }

        [ExcelCol("秒杀商场补差(元)")]
        public string SeckillSC { get; set; }

        [ExcelCol("优惠券商场补差(元)")]
        public string CouponSC { get; set; }

        [ExcelCol("满减商场补差(元)")]
        public string MoneyOffSC { get; set; }

        [ExcelCol("拼团商场补差(元)")]
        public string GroupSC { get; set; }

        [ExcelCol("勋章商场补差(元)")]
        public string MedalSC { get; set; }

        [ExcelCol("积分抵现商场补差(元)")]
        public string PointsCashSC { get; set; }

        [ExcelCol("会员优惠商场补差(元)")]
        public string MemberPromotionSC { get; set; }

        [ExcelCol("已退款金额(元)")]
        public string BackAmount { get; set; }

        [ExcelCol("已退款积分")]
        public string BackPoints { get; set; }

        [ExcelCol("已退运费")]
        public string BackPostFee { get; set; }

        [ExcelCol("订单总额")]
        public string TotalOrderAmount { get; set; }

        [ExcelCol("订单总积分")]
        public string TotalOrderPoints { get; set; }

        [ExcelCol("满减预算控制")]
        public string IsMoneyOffBudget { get; set; }

        [ExcelCol("满减预算退还(元)")]
        public string MoneyOffBudgetBack { get; set; }
        

        [ExcelCol("积分抵现预算控制")]
        public string IsPointsCashBudget { get; set; }

        [ExcelCol("积分抵现预算退还(元)")]
        public string PointsCashBudgetBack { get; set; }

        [ExcelCol("商户实收")]
        public string ShopActualAmount { get; set; }

        [ExcelCol("平台运费实收")]
        public string PlatActualAmount { get; set; }

        [ExcelCol("优惠券类型")]
        public string CouponType { get; set; }

        [ExcelCol("券码")]
        public string VCode { get; set; }

        [ExcelCol("券名称")]
        public string CouponName { get; set; }

        [ExcelCol("券抵扣金额")]
        public string CouponAmount { get; set; }

        [ExcelCol("券使用数量")]
        public string CouponQty { get; set; }

        public OrderDaybookExcelModel()
        {

        }
    }
}
