using Mc.Custom.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    public static class DataDict
    {
        #region 港汇恒隆

        /// <summary>
        /// 会员卡等级提升审核状态字典
        /// </summary>
        public readonly static Dictionary<Enum.GHHL.MemberTypeUpStatus, string> GHHLMemberTypeUpStatus = new Dictionary<Enum.GHHL.MemberTypeUpStatus, string>()
        {
            {Enum.GHHL.MemberTypeUpStatus.WaitApprove, "待审核"},
            {Enum.GHHL.MemberTypeUpStatus.Approved,"已审核"},
            {Enum.GHHL.MemberTypeUpStatus.Reject,"已驳回"},
            {Enum.GHHL.MemberTypeUpStatus.Approving,"审核中"},
            {Enum.GHHL.MemberTypeUpStatus.Fail,"审核失败"}
        };
        #endregion

        #region 会员任务
        /// <summary>
        /// 任务类型
        /// </summary>
        public static IDictionary<Enum.MemberQuest.MemberQuestType, string> MemberQuestTypeDict = new Dictionary<Enum.MemberQuest.MemberQuestType, string>()
        {
            { Enum.MemberQuest.MemberQuestType.Forever,"永久任务"},
            { Enum.MemberQuest.MemberQuestType.Cycle,"周期任务"},
            { Enum.MemberQuest.MemberQuestType.Period,"限时任务"}
        };
        /// <summary>
        /// 任务循环周期
        /// </summary>
        public static IDictionary<Enum.MemberQuest.MemberQuestCycleType, string> MemberQuestCycleTypeDict = new Dictionary<Enum.MemberQuest.MemberQuestCycleType, string>()
        {
            { Enum.MemberQuest.MemberQuestCycleType.Day,"每日"},
            { Enum.MemberQuest.MemberQuestCycleType.Week,"每周"},
            { Enum.MemberQuest.MemberQuestCycleType.Month,"每月"},
            { Enum.MemberQuest.MemberQuestCycleType.Year,"每年"}
        };
        /// <summary>
        /// 任务达成类型
        /// </summary>
        public static IDictionary<Enum.MemberQuest.MemberQuestClearType, string> MemberQuestClearTypeDict = new Dictionary<Enum.MemberQuest.MemberQuestClearType, string>()
        {
            { Enum.MemberQuest.MemberQuestClearType.IMSActiveNum,"按IMS触发次数"},
            { Enum.MemberQuest.MemberQuestClearType.ConsumeNum,"按消费笔数"},
            { Enum.MemberQuest.MemberQuestClearType.ConsumeAmount,"按消费金额"},
        };
        #endregion

        #region 物品租赁
        /// <summary>
        /// 物品租赁期限-天
        /// </summary>
        public static IDictionary<Enum.Lease.LeaseDateLimit, string> LeaseItemDateLimit = new Dictionary<Enum.Lease.LeaseDateLimit, string>()
        {
            { Enum.Lease.LeaseDateLimit.today,"当天"},
            { Enum.Lease.LeaseDateLimit.tomorrow,"次日"},
            { Enum.Lease.LeaseDateLimit.dayAfterTomorrow,"第3天"},
            { Enum.Lease.LeaseDateLimit.aWeek,"第7天"},
            { Enum.Lease.LeaseDateLimit.halfAMonth,"第15天"}
        };
        ///// <summary>
        ///// 物品状态
        ///// </summary>
        //public static IDictionary<Enum.Lease.LeaseItemStatus, string> LeaseItemStatus = new Dictionary<Enum.Lease.LeaseItemStatus, string>()
        //{
        //    { Enum.Lease.LeaseItemStatus.None,"--"},
        //    { Enum.Lease.LeaseItemStatus.OnShelves,"已上架"},
        //    { Enum.Lease.LeaseItemStatus.OutShelves,"已下架"},
        //    { Enum.Lease.LeaseItemStatus.Delete,"已删除"}
        //};
        #endregion

        #region 专属首页定制
        /// <summary>
        /// 物品租赁期限-天
        /// </summary>
        public static IDictionary<Enum.DYC.DisplayMode, string> DisplayModeDict = new Dictionary<Enum.DYC.DisplayMode, string>()
        {
            { Enum.DYC.DisplayMode.one,""},
            { Enum.DYC.DisplayMode.two,""},
            { Enum.DYC.DisplayMode.three,""},
            { Enum.DYC.DisplayMode.four,""},
        };
        #endregion

        #region Pos小票拍照积分

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<PosTicketBonusStatus, string> CsTicketBonusStatusDict = new Dictionary<PosTicketBonusStatus, string>()
        {
            //{PosTicketBonusStatus.WaitApprove, "待审核"},
            {PosTicketBonusStatus.Approved,"处理成功"},
            //{PosTicketBonusStatus.Reject,"驳回"},
            {PosTicketBonusStatus.Approving,"处理中"},
            {PosTicketBonusStatus.Fail,"处理失败"},
        };
        #endregion

        #region 消费积分支付方式
        public readonly static Dictionary<ClientUser.Enum.PayType, string> ConsumePayType = new Dictionary<ClientUser.Enum.PayType, string>()
        {
            { ClientUser.Enum.PayType.Cash,ClientUser.Enum.PayType.Cash.Description() },
            {ClientUser.Enum.PayType.AliPay,ClientUser.Enum.PayType.AliPay.Description() },
            {ClientUser.Enum.PayType.WeiXin,ClientUser.Enum.PayType.WeiXin.Description() },
            {ClientUser.Enum.PayType.BankCard,ClientUser.Enum.PayType.BankCard.Description() },
            {ClientUser.Enum.PayType.PaPay,ClientUser.Enum.PayType.PaPay.Description() },
            {ClientUser.Enum.PayType.MeiTuan,ClientUser.Enum.PayType.MeiTuan.Description() },
            {ClientUser.Enum.PayType.QQPay,ClientUser.Enum.PayType.QQPay.Description() },
            {ClientUser.Enum.PayType.Unionpay,ClientUser.Enum.PayType.Unionpay.Description() },
            {ClientUser.Enum.PayType.Check,ClientUser.Enum.PayType.Check.Description() },
            {ClientUser.Enum.PayType.StoredCard,ClientUser.Enum.PayType.StoredCard.Description() },
            {ClientUser.Enum.PayType.Coupon,ClientUser.Enum.PayType.Coupon.Description() },
            {ClientUser.Enum.PayType.BaiTiao,ClientUser.Enum.PayType.BaiTiao.Description() },
            {ClientUser.Enum.PayType.Other,ClientUser.Enum.PayType.Other.Description() },
        };
        #endregion

        #region 消费优惠类型
        public readonly static Dictionary<ClientUser.Enum.PromotionType, string> ConsumePromotionType = new Dictionary<ClientUser.Enum.PromotionType, string>()
        {
            {ClientUser.Enum.PromotionType.Discount,ClientUser.Enum.PromotionType.Discount.Description() },
            {ClientUser.Enum.PromotionType.FullReduction,ClientUser.Enum.PromotionType.FullReduction.Description() },
            {ClientUser.Enum.PromotionType.RandomReduction,ClientUser.Enum.PromotionType.RandomReduction.Description() },
            {ClientUser.Enum.PromotionType.FreeShipping,ClientUser.Enum.PromotionType.FreeShipping.Description() },
            {ClientUser.Enum.PromotionType.PointDeduction,ClientUser.Enum.PromotionType.PointDeduction.Description() },
            {ClientUser.Enum.PromotionType.Coupon,ClientUser.Enum.PromotionType.Coupon.Description() },
            {ClientUser.Enum.PromotionType.Other,ClientUser.Enum.PromotionType.Other.Description() },
        };
        #endregion
    }
}
