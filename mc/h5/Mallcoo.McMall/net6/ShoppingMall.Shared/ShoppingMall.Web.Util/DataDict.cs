using Mc.Mall.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    public static class DataDict
    {
        #region 订单状态
        /// <summary>
        /// 订单状态（总）
        /// </summary>
        public static Dictionary<OrderStatus, string> OrderStatusDict = new Dictionary<OrderStatus, string>()
        {
            {OrderStatus.Unpay, "未支付"},
            {OrderStatus.Payed, "已支付"},
            {OrderStatus.Accepted, "已受理"},
            {OrderStatus.Send, "已发货"},
            //{OrderStatus.Refunding, "申请退款中"},
            //{OrderStatus.RefundAudited, "退款已审核"},
            //{OrderStatus.Refunded, "退款已完成"},
            {OrderStatus.Accomplished, "成功交易订单"},
            //{OrderStatus.Expired, "已过期"},
            {OrderStatus.AuditClose, "交易关闭"},
            //{OrderStatus.Returning, "退货中"},
            {OrderStatus.SystemClose, "交易关闭"}
        };

        public static Dictionary<OrderStatus, string> OrderStatusDictForAllinPay = new Dictionary<OrderStatus, string>()
        {
            {OrderStatus.Unpay, "未支付"},
            {OrderStatus.Payed, "待充值"},
            {OrderStatus.Accepted, "待充值"},
            {OrderStatus.Send, "已充值"},
            //{OrderStatus.Refunding, "申请退款中"},
            //{OrderStatus.RefundAudited, "退款已审核"},
            //{OrderStatus.Refunded, "退款已完成"},
            {OrderStatus.Accomplished, "已充值"},
            //{OrderStatus.Expired, "已过期"},
            {OrderStatus.AuditClose, "交易关闭"},
            //{OrderStatus.Returning, "退货中"},
            {OrderStatus.SystemClose, "交易关闭"}
        };


        /// <summary>
        /// 订单状态（前端使用）
        /// </summary>
        public static Dictionary<OrderStatus, string> OrderStatusFrontDict = new Dictionary<OrderStatus, string>()
        {
            {OrderStatus.Unpay, "等待买家付款"},
            {OrderStatus.Payed, "买家已付款"},
            {OrderStatus.Accepted, "等待卖家发货"},
            {OrderStatus.Send, "卖家已发货"},
            //{OrderStatus.Refunding, "退款中"},
            //{OrderStatus.RefundAudited, "退款中"},
            //{OrderStatus.Refunded, "退款成功"},
            {OrderStatus.Accomplished, "交易成功"},
            //{OrderStatus.Expired, "交易关闭"},
            {OrderStatus.AuditClose, "交易关闭"},
            //{OrderStatus.Returning, "退货中"},
            {OrderStatus.SystemClose, "交易关闭"}
        };

        /// <summary>
        /// 退款状态（前端使用）
        /// </summary>
        public static Dictionary<ReturnOrderStatus, string> ReturnOrderStatusFrontDict = new Dictionary<ReturnOrderStatus, string>()
        {
            {ReturnOrderStatus.Request, "退款审核中"},
            {ReturnOrderStatus.Reject, "退款被驳回"},
            {ReturnOrderStatus.WaitReturn, "等待退款"},
            {ReturnOrderStatus.Returned, "退款成功"},
            {ReturnOrderStatus.ReturnFail, "退款失败"},
            {ReturnOrderStatus.Approved, "审核通过"},
            {ReturnOrderStatus.Delivering, "退货中"},
            {ReturnOrderStatus.Canceled, "取消退款"}
        };

        /// <summary>
        /// 退款状态（状态汇总）
        /// </summary>
        public static Dictionary<ReturnOrderStatus, string> ReturnOrderStatusSumDict = new Dictionary<ReturnOrderStatus, string>()
        {
            {ReturnOrderStatus.Request, "退款中"},
            {ReturnOrderStatus.Reject, ""},
            {ReturnOrderStatus.WaitReturn, "退款中"},
            {ReturnOrderStatus.Returned, "退款成功"},
            {ReturnOrderStatus.ReturnFail, "退款失败"},
            {ReturnOrderStatus.Approved, "退款中"},
            {ReturnOrderStatus.Delivering, "退货中"},
            {ReturnOrderStatus.Canceled, ""}
        };

        #endregion

        #region 发货方式
        /// <summary>
        /// 发货方式
        /// </summary>
        public readonly static Dictionary<DeliverType, string> DeliverTypeDict = new Dictionary<DeliverType, string>()
        {
            {DeliverType.Logistics,"物流"},
            {DeliverType.StorePickup,"上门自提"},
            {DeliverType.Coupon,"卡券"},
            {DeliverType.Virtual,"虚拟商品"},
        };
        #endregion

        #region 运送方式类型字典
        /// <summary>
        /// 运送方式类型字典
        /// </summary>
        public readonly static Dictionary<TransportFormType, string> TransportFormDict = new Dictionary<TransportFormType, string>()
        {
            //{TransportFormType.StorePickup, "自提"},
            {TransportFormType.Express, "快递"},
            {TransportFormType.EMS,"EMS"},
            {TransportFormType.General, "平邮"},
            {TransportFormType.JDSend, "京东速配"},
            {TransportFormType.JDProduct, "京东自营"}
        };
        #endregion

        #region 支付方式
        /// <summary>
        /// 支付方式 主要展示
        /// </summary>
        public static Dictionary<PayType, string> PayTypeDict = new Dictionary<PayType, string>()
        {
            {PayType.UnionPay, "银联在线支付"},
            {PayType.CinemaCard, "会员卡支付"},
            {PayType.AliPay, "支付宝客户端支付"},
            {PayType.WeixinPay,"微信开放平台"},
            {PayType.UnionPayControl,"银联控件支付"},
            {PayType.MpPay,"微信公众平台"},
            {PayType.AliPayWap,"支付宝支付"},
            {PayType.BaiDuWapPay,"百度支付"},
            {PayType.MemberPoint,"会员积分支付"},
            {PayType.HandOperate,"手动发送"},
            {PayType.UnionPayAllWay, "银联全渠道支付"},
        };

        /// <summary>
        /// 支付方式 前端展示
        /// </summary>
        public static Dictionary<PayType, string> PayTypeFDict = new Dictionary<PayType, string>()
        {
            {PayType.UnionPay, "银联"},
            {PayType.CinemaCard, "会员卡"},
            {PayType.AliPay, "支付宝"},
            {PayType.WeixinPay,"微信"},
            {PayType.UnionPayControl,"银联"},
            {PayType.MpPay,"微信"},
            {PayType.AliPayWap,"支付宝"},
            {PayType.AliWapPay,"支付宝"},
            {PayType.BaiDuWapPay,"百度"},
            {PayType.MemberPoint,"会员积分"},
            {PayType.HandOperate,"手动发送"},
            {PayType.UnionPayAllWay, "银联"},
        };
        #endregion

        #region 发票内容

        /// <summary>
        /// 发票内容类型字典
        /// </summary>
        public readonly static Dictionary<int, string> InvoiceContentDict = new Dictionary<int, string>()
        {
            {1, "明细"},
            {2, "办公用品"},
            {3, "电脑配件"},
            {4, "耗材"},
        };


        /// <summary>
        /// 发票内容抬头字典
        /// </summary>
        public readonly static Dictionary<InvoiceTitleType, string> InvoiceTitleTypeDict = new Dictionary<InvoiceTitleType, string>()
        {
            {InvoiceTitleType.Person, "个人"},
            {InvoiceTitleType.Company, "公司"},
        };

        /// <summary>
        /// 不支持开增值税发票提示文案
        /// </summary>
        public readonly static string VATInvoiceTips = "存在不支持开增值税发票的商品";

        #endregion

        #region 第三方订单状态描述
        /// <summary>
        /// 第三方订单状态（状态汇总）
        /// </summary>
        public static Dictionary<ThirdPartyOrderStatus, string> ThirdPartyOrderStatusDict = new Dictionary<ThirdPartyOrderStatus, string>()
        {
            {ThirdPartyOrderStatus.None, ""},
            {ThirdPartyOrderStatus.UnCreated, "未创建"},
            {ThirdPartyOrderStatus.UnPayed, "未支付"},
            {ThirdPartyOrderStatus.Payed, "已支付"},
            {ThirdPartyOrderStatus.CreateFailed, "创建订单失败"},
            {ThirdPartyOrderStatus.PayFailed, "支付订单失败"},
            {ThirdPartyOrderStatus.HKECM_PayNotCustomDelivery, "已支付待清关"},
            {ThirdPartyOrderStatus.HKECM_CustomDeliveryInt, "清关申请中"},
            {ThirdPartyOrderStatus.HKECM_Complete, "完成"},
            {ThirdPartyOrderStatus.HKECM_CustomDeliveryFail, "清关失败"},
        };


        /// <summary>
        /// 第三方订单状态（状态汇总）
        /// </summary>
        public static Dictionary<ThirdPartyOrderStatus, string> ThirdPartyOrderStatusDictForAllinPay = new Dictionary<ThirdPartyOrderStatus, string>()
        {
            {ThirdPartyOrderStatus.None, ""},
            {ThirdPartyOrderStatus.UnCreated, "待充值"},
            {ThirdPartyOrderStatus.UnPayed, "待充值"},
            {ThirdPartyOrderStatus.Payed, "已充值"},
            {ThirdPartyOrderStatus.CreateFailed, "充值失败"},
            {ThirdPartyOrderStatus.PayFailed, "充值失败"},
            {ThirdPartyOrderStatus.HKECM_PayNotCustomDelivery, "已支付待清关"},
            {ThirdPartyOrderStatus.HKECM_CustomDeliveryInt, "清关申请中"},
            {ThirdPartyOrderStatus.HKECM_Complete, "完成"},
            {ThirdPartyOrderStatus.HKECM_CustomDeliveryFail, "清关失败"},
        };

        /// <summary>
        /// 第三方订单退款状态（状态汇总）
        /// </summary>
        public static Dictionary<ThirdPartyReturnOrderStatus, string> ThirdPartyReturnOrderStatusDict = new Dictionary<ThirdPartyReturnOrderStatus, string>()
        {
            {ThirdPartyReturnOrderStatus.None, ""},
            {ThirdPartyReturnOrderStatus.Request, "第三方申请中"},
            {ThirdPartyReturnOrderStatus.Canceled, ""},
            {ThirdPartyReturnOrderStatus.ReturnFail, "第三方退款失败"},
            {ThirdPartyReturnOrderStatus.WaitReturn, "第三方退款中"},
            {ThirdPartyReturnOrderStatus.Returned, "第三方退款成功"},
        };
        #endregion

        #region 分销客户来源

        /// <summary>
        /// 获取分销客户来源
        /// </summary>
        /// <param name="dataSource"></param>
        /// <returns></returns>
        public static DisCustomerSource GetDisCustomerSource(DataSource dataSource)
        {
            DisCustomerSource disCustomerSource = DisCustomerSource.None;
            switch (dataSource)
            {
                case DataSource.Web:
                    disCustomerSource = DisCustomerSource.Web;
                    break;
                case DataSource.MiniWeixin:
                    disCustomerSource = DisCustomerSource.MiniWeixin;
                    break;
                default:
                    disCustomerSource = DisCustomerSource.None;
                    break;
            }
            return disCustomerSource;
        }
        #endregion

        #region 优惠核销标识

        /// <summary>
        /// 优惠券-可叠加
        /// </summary>
        public const int CouponFold = 1;

        /// <summary>
        /// 优惠券-不可叠加
        /// </summary>
        public const int CouponNoFold = 2;


        /// <summary>
        /// 满额立减
        /// </summary>
        public const int MoneyOff_FullMoney = 3;

        /// <summary>
        /// 满件立减
        /// </summary>
        public const int MoneyOff_FullQuantity = 4;

        /// <summary>
        /// 积分抵扣
        /// </summary>
        public const int BonusToMoney = 5;

        /// <summary>
        /// 勋章优惠
        /// </summary>
        public const int Medal = 6;
        #endregion

        #region 券投放渠道

        
        /// <summary>
        /// 电商普通商品/优惠券活动投放渠道
        /// </summary>
        public const long Coupon_Channel_Shopping = 25;

        /// <summary>
        /// 电商抖音商品投放渠道
        /// </summary>
        public const long Coupon_Channel_Tiktok = 59;
        #endregion

        /// <summary>
        /// 微信发货信息上传（支付方式）
        /// </summary>
        public readonly static List<Mc.Mall.Enum.PayType> CAN_UPLOAD_PAYTYPELIST = new List<Mc.Mall.Enum.PayType> {
        Mc.Mall.Enum.PayType.WxMin,
        Mc.Mall.Enum.PayType.MpPay,
        Mc.Mall.Enum.PayType.WeixinPay,
        Mc.Mall.Enum.PayType.WxBusinessCirclePay,
        Mc.Mall.Enum.PayType.WxPayNew,
        Mc.Mall.Enum.PayType.WxPointNoSec
        };
    }
}
