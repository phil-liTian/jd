using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 定制单导出 
    /// </summary>
    public class CustomOrderExcelModel: ExcelModelBase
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
        /// 用户昵称
        /// </summary>
        [ExcelCol("用户昵称")]
        public string UserName { get; set; }


        /// <summary>
        /// 用户ID
        /// </summary>
        [ExcelCol("用户ID")]
        public string UID { get; set; }


        /// <summary>
        /// 会员卡号
        /// </summary>
        [ExcelCol("会员卡号")]
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        [ExcelCol("用户手机号")]
        public string Mobile { get; set; }

        /// <summary>
        /// 会员等级
        /// </summary>
        [ExcelCol("会员等级")]
        public string CardTitle { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        [ExcelCol("酒体")]
        public string WineBody { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        [ExcelCol("风味")]
        public string Relish { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        [ExcelCol("酒标名称")]
        public string Label { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        [ExcelCol("酒标背景")]
        public string LabelBack { get; set; }


        /// <summary>
        /// 主标题文字
        /// </summary>
        [ExcelCol("主标题文字")]
        public string Title { get; set; }

        /// <summary>
        /// 寄语文字
        /// </summary>
        [ExcelCol("寄语文字")]
        public string Content { get; set; }

        /// <summary>
        /// 主标题文字字体
        /// </summary>
        [ExcelCol("主标题文字字体")]
        public string TitleTypeface { get; set; }

        /// <summary>
        /// 寄语文字字体
        /// </summary>
        [ExcelCol("主标题文字字体")]
        public string ContentTypeface { get; set; }

        /// <summary>
        /// 字体大小
        /// </summary>
        [ExcelCol("字体大小")]
        public string FontSize { get; set; }

        /// <summary>
        /// 酒窖状态
        /// </summary>
        [ExcelCol("定制单状态")]
        public string COrderStatus { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [ExcelCol("下单时间")]
        public string OrderTime { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [ExcelCol("支付时间")]
        public string PayTime { get; set; }

        /// <summary>
        /// 定制开始时间
        /// </summary>
        [ExcelCol("定制开始时间")]
        public string CustomStartTime { get; set; }

        /// <summary>
        /// 定制完成时间
        /// </summary>
        [ExcelCol("定制完成时间")]
        public string CustomEndTime { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        [ExcelCol("发货时间")]
        public string ShipTime { get; set; }

        /// <summary>
        /// 订单完成时间
        /// </summary>
        [ExcelCol("订单完成时间")]
        public string CompleteTime { get; set; }

        /// <summary>
        /// 收件人姓名
        /// </summary>
        [ExcelCol("收件人姓名")]
        public string Receiver { get; set; }

        /// <summary>
        /// 收件人联系方式
        /// </summary>
        [ExcelCol("收件人联系方式")]
        public string ReceiverMobile { get; set; }

        /// <summary>
        /// 收件人联系地址
        /// </summary>
        [ExcelCol("收件人地址")]
        public string ReceiverAddr { get; set; }

        /// <summary>
        /// 应付金额
        /// </summary>
        [ExcelCol("应付金额")]
        public string OrderAmount { get; set; }

        /// <summary>
        /// 订单总计
        /// </summary>
        [ExcelCol("订单总计")]
        public string OrderTotal { get; set; }

        /// <summary>
        /// 优惠券优惠（元）
        /// </summary>
        [ExcelCol("优惠券优惠（元）")]
        public string CouponPromotion { get; set; }

        /// <summary>
        /// 会员折扣优惠（元）
        /// </summary>
        [ExcelCol("会员折扣优惠（元）")]
        public string MemberPromotion { get; set; }

        /// <summary>
        /// 酒币抵扣数量
        /// </summary>
        [ExcelCol("酒币抵扣数量")]
        public string Bonus { get; set; }

        /// <summary>
        /// 酒币抵扣优惠（元）
        /// </summary>
        [ExcelCol("酒币抵扣优惠（元）")]
        public string BonusAmount { get; set; }

        /// <summary>
        /// 寄存服务费
        /// </summary>
        [ExcelCol("寄存服务费（元）")]
        public string ServiceFee { get; set; }

        /// <summary>
        /// 寄存费用优惠（元）
        /// </summary>
        [ExcelCol("寄存费用优惠（元）")]
        public string SFeePromotion { get; set; }

        /// <summary>
        /// 寄存费用实付
        /// </summary>
        [ExcelCol("寄存费用实付（元）")]
        public string SFeeAct { get; set; }

        /// <summary>
        /// 优惠总计（元）
        /// </summary>
        [ExcelCol("优惠总计（元）")]
        public string TotalPromotion { get; set; }

   

        /// <summary>
        /// 优惠退款（元）
        /// </summary>
        [ExcelCol("优惠退款（元）")]
        public string BackTotalPromotion { get; set; }

        /// <summary>
        /// 优惠退酒币
        /// </summary>
        [ExcelCol("优惠退酒币")]
        public string BackBonus { get; set; }

        /// <summary>
        /// 订单退款金额（元）
        /// </summary>
        [ExcelCol("订单退款金额（元）")]
        public string BackOrderAmount { get; set; }

        /// <summary>
        /// 订单实付金额（元）
        /// </summary>
        [ExcelCol("订单实付金额（元）")]
        public string OrderTotalAct { get; set; }

        /// <summary>
        /// 支持寄存
        /// </summary>
        [ExcelCol("支持寄存")]
        public string IsDeposit { get; set; }

        /// <summary>
        /// 当前寄存人姓名
        /// </summary>
        [ExcelCol("当前寄存人姓名")]
        public string Depositor { get; set; }

        /// <summary>
        /// 当前寄存人电话
        /// </summary>
        [ExcelCol("当前寄存人电话")]
        public string DepositorMobile { get; set; }

        /// <summary>
        /// 当前寄存方式
        /// </summary>
        [ExcelCol("当前寄存方式")]
        public string DepositName { get; set; }

        /// <summary>
        /// 寄存开始时间
        /// </summary>
        [ExcelCol("寄存开始时间")]
        public string StartTime { get; set; }

        /// <summary>
        /// 已累计寄存天数
        /// </summary>
        [ExcelCol("已累计寄存天数")]
        public int TotalDay { get; set; }

        /// <summary>
        /// 寄存超时天数
        /// </summary>
        [ExcelCol("寄存超时天数")]
        public int OverDay { get; set; }

        /// <summary>
        /// 寄存到期时间
        /// </summary>
        [ExcelCol("寄存到期时间")]
        public string EndTime { get; set; }

        /// <summary>
        /// 续费状态
        /// </summary>
        [ExcelCol("续费状态")]
        public string RenewStatus { get; set; }

        /// <summary>
        /// 寄存单状态
        /// </summary>
        [ExcelCol("寄存单状态")]
        public string CellarStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        [ExcelCol("支付方式")]
        public string PayType { get; set; }

        /// <summary>
        /// 转库状态
        /// </summary>
        [ExcelCol("转库状态")]
        public string ChangeStatus { get; set; }

        /// <summary>
        /// 转赠状态
        /// </summary>
        [ExcelCol("转赠状态")]
        public string GiftStatusDesc { get; set; }

        /// <summary>
        /// 是否自提
        /// </summary>
        [ExcelCol("是否自提")]
        public string SelfBuyDesc { get; set; }

        /// <summary>
        /// 是否扣减经销商库存
        /// </summary>
        [ExcelCol("是否扣减经销商库存")]
        public string IsAgentStock { get; set; }

        ///// <summary>
        ///// 是否退款
        ///// </summary>
        //[ExcelCol("是否退款")]
        //public string IsRefund { get; set; }

        /// <summary>
        /// 最后变更时间
        /// </summary>
        [ExcelCol("最后变更时间")]
        public string LastTime { get; set; }


        /// <summary>
        /// 订单快递单号
        /// </summary>
        [ExcelCol("订单快递单号")]
        public string ExpressNO { get; set; }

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

        /// <summary>
        /// 经销商开票状态
        /// </summary>
        [ExcelCol("经销商开票状态")]
        public string AgentInvoiceStatus { get; set; }

        /// <summary>
        /// 平台开票状态
        /// </summary>
        [ExcelCol("平台开票状态")]
        public string PlatformInvoiceStatus { get; set; }


        /// <summary>
        /// 开票类型
        /// </summary>
        [ExcelCol("开票类型")]
        public string InvoiceType { get; set; }


        /// <summary>
        /// 经销商券优惠返点
        /// </summary>
        [ExcelCol("经销商券优惠返点")]
        public decimal AgentCouponRebate { get; set; }

        /// <summary>
        /// 微信支付单号
        /// </summary>
        [ExcelCol("微信支付单号")]
        public string TransactionIds { get; set; }


        /// <summary>
        /// 下单人类型
        /// </summary>
        [ExcelCol("当前用户角色")]
        public string UType { get; set; }

       

        /// <summary>
        /// 上级姓名
        /// </summary>
        [ExcelCol("绑定上级姓名")]
        public string PName { get; set; }

        /// <summary>
        /// 上级手机号
        /// </summary>
        [ExcelCol("绑定上级手机号")]
        public string PMobile { get; set; }

        /// <summary>
        /// 上级用户类型
        /// </summary>
        [ExcelCol("绑定上级角色")]
        public string PUType { get; set; }
        /// <summary>
        /// 上级属于员工分享官
        /// </summary>
        [ExcelCol("上级属于员工分享官")]
        public string PIsStaffDistr { get; set; }

        /// <summary>
        /// 所属平台账号
        /// </summary>
        [ExcelCol("所属平台账号")]
        public string PlatformUserName { get; set; }

        /// <summary>
        /// 所属平台手机号
        /// </summary>
        [ExcelCol("所属平台手机号")]
        public string PlatformUserMobile { get; set; }

        /// <summary>
        /// 所属渠道
        /// </summary>
        [ExcelCol("所属渠道")]
        public string Channel { get; set; }

        /// <summary>
        /// 批量定制单号
        /// </summary>
        [ExcelCol("批量定制单号")]
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 所属上级分享官名称
        /// </summary>
        [ExcelCol("所属上级分享官名称")]
        public string PDName { get; set; }

        /// <summary>
        /// 所属上级分享官手机号
        /// </summary>
        [ExcelCol("所属上级分享官手机号")]
        public string PDMobile { get; set; }

      
    }
}
