using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Util
{
    public static class Dicts
    {
        public readonly static Dictionary<OrderStatus, string> OrderStatusDict = new Dictionary<OrderStatus, string>()
        {
            {OrderStatus.Unpay, "待支付" },
            {OrderStatus.Payed, "订单完成" },
            {OrderStatus.User_Close, "订单关闭" },
            {OrderStatus.Invalid,"订单失效" }
        };

        public readonly static Dictionary<BuyTheWayType, string> BuyTheWayTypeDict = new Dictionary<BuyTheWayType, string>()
        {
            {BuyTheWayType.OnLine_Pay, "线上购买" },
            {BuyTheWayType.CDKey, "兑换码兑换" },
        };

        public readonly static Dictionary<PrivilegeGrantChannel, string> GrantChannelDict = new Dictionary<PrivilegeGrantChannel, string>()
        {
            {PrivilegeGrantChannel.OffLine_Pos, PrivilegeGrantChannel.OffLine_Pos.Description() },
            {PrivilegeGrantChannel.Marketing_Automation, PrivilegeGrantChannel.Marketing_Automation.Description() },
            {PrivilegeGrantChannel.MemberProCard, PrivilegeGrantChannel.MemberProCard.Description() },
            {PrivilegeGrantChannel.CRM, PrivilegeGrantChannel.CRM.Description() },
        };

        public readonly static Dictionary<PrivilegeType, string> PrivilegeTypeDict = new Dictionary<PrivilegeType, string>()
        {
            {PrivilegeType.ShowOnly, PrivilegeType.ShowOnly.Description() },
            {PrivilegeType.Third_Party, PrivilegeType.Third_Party.Description() },
            {PrivilegeType.Marketing_Automation, PrivilegeType.Marketing_Automation.Description() },
            //{PrivilegeType.Initiative_Get, PrivilegeType.Initiative_Get.Description() },
        };

        public readonly static Dictionary<PrivilegeGrantType, string> PrivilegeGrantTypeDict = new Dictionary<PrivilegeGrantType, string>()
        {
            {PrivilegeGrantType.Marketing_Automation_Grant, PrivilegeGrantType.Marketing_Automation_Grant.Description() },
            {PrivilegeGrantType.OffLine_Pay_Discounts, PrivilegeGrantType.OffLine_Pay_Discounts.Description() },
            {PrivilegeGrantType.Coupon, PrivilegeGrantType.Coupon.Description() },
            {PrivilegeGrantType.Point, PrivilegeGrantType.Point.Description() },
            {PrivilegeGrantType.RedPacket, PrivilegeGrantType.RedPacket.Description() },
            {PrivilegeGrantType.Consume_Double_Point, PrivilegeGrantType.Consume_Double_Point.Description() },
            {PrivilegeGrantType.Other, PrivilegeGrantType.Other.Description() },
        };

        public readonly static Dictionary<int, string> MemberPlusExtStatusDict = new Dictionary<int, string>()
        {
            {1, MemberPlusStatus.Take_Effect.Description() },
            {2, MemberPlusStatus.Expire.Description() },
            {-1000, "已冻结" },
            {3, MemberPlusStatus.Un_Effect.Description() },
            {4, MemberPlusStatus.Lost_Effect.Description() },
        };

        public readonly static Dictionary<RedeemCodeStatus, string> RedeemCodeStatus = new Dictionary<RedeemCodeStatus, string>()
        {
            { Enum.RedeemCodeStatus.Redeemed,Enum.RedeemCodeStatus.Redeemed.Description()},
            { Enum.RedeemCodeStatus.NotRedeem,Enum.RedeemCodeStatus.NotRedeem.Description()},
            { Enum.RedeemCodeStatus.Expired,Enum.RedeemCodeStatus.Expired.Description()},
        };

        /// <summary>
        /// 付费会员操作类型字典
        /// </summary>
        public readonly static Dictionary<MemberPlusOperateType, string> MemberPlusOperateTypeDict = new Dictionary<MemberPlusOperateType, string>()
        {
            { MemberPlusOperateType.Pay,MemberPlusOperateType.Pay.Description() },
            { MemberPlusOperateType.Renew, MemberPlusOperateType.Renew.Description() },
            { MemberPlusOperateType.Activate,MemberPlusOperateType.Activate.Description() },
            { MemberPlusOperateType.ExchangeCardLevel,MemberPlusOperateType.ExchangeCardLevel.Description() }
        };

        /// <summary>
        /// 订单退款状态
        /// </summary>
        public readonly static Dictionary<RefundState, string> RefundStateDict = new Dictionary<RefundState, string>()
        {
            { RefundState.NeverRefund,RefundState.NeverRefund.Description() },
            { RefundState.Refunding,RefundState.Refunding.Description() },
            { RefundState.Success,RefundState.Success.Description() },
            { RefundState.Fail,RefundState.Fail.Description() }
        };

        /// <summary>
        /// 订单退款审核状态
        /// </summary>
        public readonly static Dictionary<AuditState, string> RefundAuditStateDict = new Dictionary<AuditState, string>()
        {
            { AuditState.Waiting,AuditState.Waiting.Description() },
            { AuditState.Pass,AuditState.Pass.Description() },
            { AuditState.Reject,AuditState.Reject.Description() },
        };
    }
}