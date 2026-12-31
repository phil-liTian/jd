using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Order
{
    public  class OrderExportByNoAdvancedModel
    {
        [ExcelColumnName("订单号")]
        public string OrderNo { get; set; }
        [ExcelColumnName("礼品名称")]
        public string GiftName { get; set; }
        [ExcelColumnName("礼品编号")]
        public string GiftID { get; set; }
        [ExcelColumnName("库存来源")]
        public string GiftType { get; set; }
        [ExcelColumnName("礼品分类")]
        public string GiftCategoryName { get; set; }
        [ExcelColumnName("第三方礼品编码")]
        public string GiftNo { get; set; }
        [ExcelColumnName("姓名(昵称)")]
        public string UserName { get; set; }
        [ExcelColumnName("手机号")]
        public string Mobile { get; set; }
        [ExcelColumnName("会员卡号")]
        public string CardNo { get; set; }
        [ExcelColumnName("兑换数量")]
        public string RealCount { get; set; }
        [ExcelColumnName("兑换时间")]
        public string CreateTime { get; set; }
        [ExcelColumnName("支付方式")]
        public string GiftPayType { get; set; }
        [ExcelColumnName("支付积分")]
        public string RealFee { get; set; }
        [ExcelColumnName("应支付金额")]
        public string PayMoney { get; set; }
        [ExcelColumnName("支付状态")]
        public string PayStatus { get; set; }
        [ExcelColumnName("扣积分状态")]
        public string ReduceFeeStatus { get; set; }
        [ExcelColumnName("发券状态")]
        public string SendCouponStatus { get; set; }
        [ExcelColumnName("兑换状态")]
        public string Status { get; set; }
        [ExcelColumnName("客服台礼品")]
        public string IsMPGift { get; set; }

        //// ===== 高级物流列 =====
        //[ExcelColumnName("物流方式")]
        //public string ExpressType { get; set; }
        //[ExcelColumnName("发货状态")]
        //public string ShipStatus { get; set; }
        //[ExcelColumnName("收货人")]
        //public string ShippingName { get; set; }
        //[ExcelColumnName("收货人手机号")]
        //public string ShippingMobile { get; set; }
        //[ExcelColumnName("收货省市区")]
        //public string ProvincialAreas { get; set; }
        //[ExcelColumnName("收货地址")]
        //public string ShippingAddress { get; set; }
        //[ExcelColumnName("快递公司")]
        //public string ExpressCompany { get; set; }
        //[ExcelColumnName("快递单号")]
        //public string TrackingNumber { get; set; }

        [ExcelColumnName("备注")]
        public string Remarks { get; set; }
        [ExcelColumnName("是否有退款")]
        public string IsHasRefund { get; set; }
        [ExcelColumnName("退还数量")]
        public string RefundCount { get; set; }
        [ExcelColumnName("退还积分")]
        public string RefundBonus { get; set; }
        [ExcelColumnName("退还金额")]
        public string RefundAmount { get; set; }
        [ExcelColumnName("退还优惠")]
        public string RefundDiscountMoney { get; set; }
    }
}
