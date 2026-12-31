using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.DICT
{
    /// <summary>
    /// 卡券各类型
    /// </summary>
    public static class DataDict_CardVoucher
    {
        #region 卡券类型

        /// <summary>
        /// 卡券类型
        /// </summary>
        public readonly static Dictionary<CardVoucherType, string> CardVoucherTypeDict = new Dictionary<CardVoucherType, string>()
        {
            {CardVoucherType.Vouchers, CardVoucherType.Vouchers.Description()},
            {CardVoucherType.DiscountCoupon, CardVoucherType.DiscountCoupon.Description()},
            {CardVoucherType.ExchangeVoucher, CardVoucherType.ExchangeVoucher.Description()},
            {CardVoucherType.Coupon, CardVoucherType.Coupon.Description()},
            {CardVoucherType.ParkingTicket, CardVoucherType.ParkingTicket.Description()},
            {CardVoucherType.EntranceVoucher, CardVoucherType.EntranceVoucher.Description()}
        };

        public static Dictionary<CardVoucherType, string> CardVoucherTypeDicts = new Dictionary<CardVoucherType, string>();

        #endregion

        #region 券变更状态
        /// <summary>
        /// 券变更状态
        /// </summary>
        public readonly static Dictionary<CouponChangeType, string> CouponChangeTypeDict = new Dictionary<CouponChangeType, string>()
        {
            {CouponChangeType.Receive,CouponChangeType.Receive.Description() },
            {CouponChangeType.Use,CouponChangeType.Use.Description() },
            {CouponChangeType.Expire,CouponChangeType.Expire.Description() },
            {CouponChangeType.CancelVerification,CouponChangeType.CancelVerification.Description() },
            {CouponChangeType.ReturnCoupon,CouponChangeType.ReturnCoupon.Description() },
            {CouponChangeType.Freezed,CouponChangeType.Freezed.Description() },
            {CouponChangeType.Deleted,CouponChangeType.Deleted.Description() },
            {CouponChangeType.Donation,CouponChangeType.Donation.Description() },
            {CouponChangeType.Restore,CouponChangeType.Restore.Description() }
        };
        #endregion

        #region 使用状态

        /// <summary>
        /// 使用状态
        /// </summary>
        public readonly static Dictionary<UseCouponState, string> UseCouponStateDict = new Dictionary<UseCouponState, string>()
        {
            {UseCouponState.None, UseCouponState.Normal.Description()},
            {UseCouponState.Used, UseCouponState.Used.Description()},
            {UseCouponState.Expire, UseCouponState.Expire.Description()},
            {UseCouponState.Normal, UseCouponState.Normal.Description()},
            {UseCouponState.GroupbuyCancel, UseCouponState.GroupbuyCancel.Description()}
        };

        #endregion

        #region 领取状态

        /// <summary>
        /// 领取状态
        /// </summary>
        public readonly static Dictionary<ReceiveState, string> ReceiveStateDict = new Dictionary<ReceiveState, string>()
        {
            {ReceiveState.None, ReceiveState.NotReceive.Description()},
            {ReceiveState.Receive, ReceiveState.Receive.Description()},
            {ReceiveState.NotReceive, ReceiveState.NotReceive.Description()}
        };

        #endregion

        #region 领取平台

        /// <summary>
        /// 领取平台
        /// </summary>
        public readonly static Dictionary<OPType, string> OPTypeDict = new Dictionary<OPType, string>()
        {
            {OPType.Android, OPType.Android.Description()},
            {OPType.IOS, OPType.IOS.Description()},
            {OPType.Web, OPType.Web.Description()},
            {OPType.WeiXin, OPType.WeiXin.Description()}
        };

        #endregion

        #region 核销类型

        /// <summary>
        /// 核销类型
        /// </summary>
        public readonly static Dictionary<VerificationType, string> VerificationTypeDict = new Dictionary<VerificationType, string>()
        {
            //{VerificationType.NotVerification, VerificationType.NotVerification.Description()},
            {VerificationType.MallVerification, VerificationType.MallVerification.Description()},
            {VerificationType.ShopVerification, VerificationType.ShopVerification.Description()}
        };

        #endregion

        #region 导出类型

        /// <summary>
        /// 导出类型
        /// </summary>
        public readonly static Dictionary<ExportTaskType, string> ExportTypeDict = new Dictionary<ExportTaskType, string>()
        {
            {ExportTaskType.CardVoucherInfoList, ExportTaskType.CardVoucherInfoList.Description()},
            {ExportTaskType.ThirdPartyVCode, ExportTaskType.ThirdPartyVCode.Description()},
            {ExportTaskType.VoucherChannelList, ExportTaskType.VoucherChannelList.Description()},
            {ExportTaskType.OfflineCouponList, ExportTaskType.OfflineCouponList.Description()},
            {ExportTaskType.OfflineDeliveryList, ExportTaskType.OfflineDeliveryList.Description()},
            {ExportTaskType.DeliveryPointList, ExportTaskType.DeliveryPointList.Description()},
            {ExportTaskType.CancelList, ExportTaskType.CancelList.Description()},
            {ExportTaskType.PutInChannelList, ExportTaskType.PutInChannelList.Description()},
            {ExportTaskType.CouponCodeExport_Code,ExportTaskType.CouponCodeExport_Code.Description() },
            {ExportTaskType.CouponCodeExport_ScanCode,ExportTaskType.CouponCodeExport_ScanCode.Description() },
            {ExportTaskType.CouponDonationList,ExportTaskType.CouponDonationList.Description() },
            {ExportTaskType.JoinShopExport,ExportTaskType.JoinShopExport.Description() }
        };

        #endregion

        #region 导出状态

        /// <summary>
        /// 导出状态
        /// </summary>
        public readonly static Dictionary<ExportTaskStatus, string> ExportStatusDict = new Dictionary<ExportTaskStatus, string>()
        {
            {ExportTaskStatus.Queue, ExportTaskStatus.Queue.Description()},
            {ExportTaskStatus.ExportIn, ExportTaskStatus.ExportIn.Description()},
            {ExportTaskStatus.ExportSuccess, ExportTaskStatus.ExportSuccess.Description()},
            {ExportTaskStatus.Failure, ExportTaskStatus.Failure.Description()},
            {ExportTaskStatus.Expired, ExportTaskStatus.Expired.Description()}
        };

        #endregion

        #region 审核状态

        /// <summary>
        /// 审核状态
        /// </summary>
        public readonly static Dictionary<CheckState, string> CheckStateDict = new Dictionary<CheckState, string>()
        {
            {CheckState.Pending, CheckState.Pending.Description()},
            {CheckState.Failure, CheckState.Failure.Description()},
            {CheckState.Success, CheckState.Success.Description()},
            {CheckState.WeiGuiXiaJia, CheckState.WeiGuiXiaJia.Description()}
            //{CheckState.ShenHeZhong, CheckState.ShenHeZhong.Description()}
        };

        #endregion 

        /// <summary>
        /// 状态
        /// </summary>
        public readonly static Dictionary<State, string> StateDict = new Dictionary<State, string>()
        {
            {State.None, State.None.Description()},
            {State.Normal, State.Normal.Description() },
            {State.Deleted, State.Deleted.Description() }
        };

        #region 撤销核销原因
        /// <summary>
        /// 撤销核销原因
        /// </summary>
        public readonly static Dictionary<CancelType, string> CancelTypeDict = new Dictionary<CancelType, string>()
        {
            { CancelType.MoreThanOne, CancelType.MoreThanOne.Description()},
            {CancelType.Fault, CancelType.Fault.Description() }
        };

        #endregion 

        #region 投放类型
        /// <summary>
        /// 投放类型(增加或减少)
        /// </summary>
        public readonly static Dictionary<OperatorType, string> OperatorDict = new Dictionary<Enum.OperatorType, string>()
        {
            {OperatorType.AddDelivery,OperatorType.AddDelivery.Description() },
            {OperatorType.ReduceDelivery,OperatorType.ReduceDelivery.Description() },
            {OperatorType.InitDelivery,OperatorType.InitDelivery.Description() }
        };
        #endregion

        #region 投放点类型
        /// <summary>
        /// 投放点类型
        /// </summary>
        public readonly static Dictionary<DeliveryPointType, string> DeliveryDict = new Dictionary<DeliveryPointType, string>()
        {
            {DeliveryPointType.Shop,DeliveryPointType.Shop.Description() },
            {DeliveryPointType.Mall,DeliveryPointType.Mall.Description() },
            {DeliveryPointType.Other,DeliveryPointType.Other.Description() }
        };
        #endregion

        #region 跳转链接
        /// <summary>
        /// 跳转链接
        /// </summary>
        public readonly static Dictionary<JumpType, string> JumpTypeDict = new Dictionary<JumpType, string>()
        {
            {JumpType.Lottery,JumpType.Lottery.Description() },
            {JumpType.GetCouponPage,JumpType.GetCouponPage.Description() },
            //{JumpType.GetPointsPage,JumpType.GetPointsPage.Description() },//暂时不做
            {JumpType.Activity,JumpType.Activity.Description() },
            {JumpType.Preferential,JumpType.Preferential.Description() },
            {JumpType.Link,JumpType.Link.Description() }
        };
        #endregion


        #region 下载类型

        /// <summary>
        /// 下载类型
        /// </summary>
        public readonly static Dictionary<DownLoadType, string> DownLoadTypeDict = new Dictionary<DownLoadType, string>()
        {
            {DownLoadType.All,DownLoadType.All.Description() },
            {DownLoadType.NotDownLoad,DownLoadType.NotDownLoad.Description() },
            {DownLoadType.SelSection,DownLoadType.SelSection.Description() }
        };

        #endregion 

        #region 模板类型
        /// <summary>
        /// 模板类型
        /// </summary>
        public readonly static Dictionary<TemplateType, string> TemplateDict = new Dictionary<TemplateType, string>()
        {
            {TemplateType.Horizontal,TemplateType.Horizontal.Description() },
            {TemplateType.Vertical,TemplateType.Vertical.Description() }
        };
        #endregion

        #region 模板key
        /// <summary>
        /// 模板key
        /// </summary>
        public readonly static Dictionary<string, string> TempleteKeyDict = new Dictionary<string, string>()
        {
            { "50X70-1","50X70-1" },
            { "50X90-1","50X90-1" },
            { "50X90-2","50X90-2" },
            { "68X140-1","68X140-1" }
        };

        #endregion


        #region 猫管家发券2.0 

        #region 操作类型
        /// <summary>
        /// 操作类型
        /// </summary>
        public readonly static Dictionary<CatOperatorType, string> CatOperatorTypeDict = new Dictionary<CatOperatorType, string>()
        {
            {CatOperatorType.AddDelivery,CatOperatorType.AddDelivery.Description() },
            {CatOperatorType.ReduceDelivery,CatOperatorType.ReduceDelivery.Description() },
            {CatOperatorType.InitDelivery,CatOperatorType.InitDelivery.Description() },
            {CatOperatorType.AddUser,CatOperatorType.AddUser.Description() },
            {CatOperatorType.ReduceUser,CatOperatorType.ReduceUser.Description() }
        };
        #endregion

        #region 发券方式
        /// <summary>
        /// 发券方式
        /// </summary>
        public readonly static Dictionary<CatSendCouponType, string> CatSendCouponTypeDict = new Dictionary<CatSendCouponType, string>()
        {
            {CatSendCouponType.AppointUser,CatSendCouponType.AppointUser.Description() },
            {CatSendCouponType.QrCode,CatSendCouponType.QrCode.Description() },
            {CatSendCouponType.LongTermQRCode,CatSendCouponType.LongTermQRCode.Description() }
        };
        #endregion

        #endregion


        #region 券变更渠道(渠道代表业务类型)
        /// <summary>
        /// 券变更渠道(渠道代表业务类型)
        /// </summary>
        public readonly static Dictionary<CouponChangeChannelV2, string> CouponChangeChannelV2Dict = new Dictionary<CouponChangeChannelV2, string>()
        {
            {CouponChangeChannelV2.MallManager, CouponChangeChannelV2.MallManager.Description()},
            {CouponChangeChannelV2.MP, CouponChangeChannelV2.MP.Description() },
            {CouponChangeChannelV2.PassWord, CouponChangeChannelV2.PassWord.Description() },

            {CouponChangeChannelV2.UserSystem, CouponChangeChannelV2.UserSystem.Description() },
            {CouponChangeChannelV2.Parking, CouponChangeChannelV2.Parking.Description() },
            {CouponChangeChannelV2.OpenPlatform, CouponChangeChannelV2.OpenPlatform.Description() },
            {CouponChangeChannelV2.Groupbuy, CouponChangeChannelV2.Groupbuy.Description() },
            {CouponChangeChannelV2.ClientUser, CouponChangeChannelV2.ClientUser.Description() },
            {CouponChangeChannelV2.Activity, CouponChangeChannelV2.Activity.Description() },
            {CouponChangeChannelV2.Promotion, CouponChangeChannelV2.Promotion.Description() },
            {CouponChangeChannelV2.Lottery, CouponChangeChannelV2.Lottery.Description() },
            {CouponChangeChannelV2.CheckIn, CouponChangeChannelV2.CheckIn.Description() },
            {CouponChangeChannelV2.PrintSendCoupon, CouponChangeChannelV2.PrintSendCoupon.Description() },
            {CouponChangeChannelV2.MPSendCoupon, CouponChangeChannelV2.MPSendCoupon.Description() },
            {CouponChangeChannelV2.PointsForGift, CouponChangeChannelV2.PointsForGift.Description() },
            {CouponChangeChannelV2.Questionnaire, CouponChangeChannelV2.Questionnaire.Description() },
            {CouponChangeChannelV2.RedemptionCode, CouponChangeChannelV2.RedemptionCode.Description() },
            {CouponChangeChannelV2.Incentive, CouponChangeChannelV2.Incentive.Description() },
            {CouponChangeChannelV2.MallcooShopBox, CouponChangeChannelV2.MallcooShopBox.Description() },
            {CouponChangeChannelV2.ReciveOrder, CouponChangeChannelV2.ReciveOrder.Description() },
            {CouponChangeChannelV2.GiftCard, CouponChangeChannelV2.GiftCard.Description() },
            {CouponChangeChannelV2.MarketingAutomation, CouponChangeChannelV2.MarketingAutomation.Description() },
            {CouponChangeChannelV2.MovementOfCloudMedal, CouponChangeChannelV2.MovementOfCloudMedal.Description() },
            {CouponChangeChannelV2.Invitation,CouponChangeChannelV2.Invitation.Description()},
            {CouponChangeChannelV2.ElectronicSeal,CouponChangeChannelV2.ElectronicSeal.Description()},
            {CouponChangeChannelV2.Cinema,CouponChangeChannelV2.Cinema.Description()},
            {CouponChangeChannelV2.BirthdayGift,CouponChangeChannelV2.BirthdayGift.Description()},
            {CouponChangeChannelV2.UpgradeGift,CouponChangeChannelV2.UpgradeGift.Description()},
            {CouponChangeChannelV2.OpenCard,CouponChangeChannelV2.OpenCard.Description()},
            {CouponChangeChannelV2.MarketingAutomationActive,CouponChangeChannelV2.MarketingAutomationActive.Description()},
            {CouponChangeChannelV2.MarketingAutomationRealTime,CouponChangeChannelV2.MarketingAutomationRealTime.Description()},
            {CouponChangeChannelV2.MarketingAutomationTiming,CouponChangeChannelV2.MarketingAutomationTiming.Description()},
            {CouponChangeChannelV2.ShoppingMall,CouponChangeChannelV2.ShoppingMall.Description()},
            {CouponChangeChannelV2.FrogPro,CouponChangeChannelV2.FrogPro.Description()},
            {CouponChangeChannelV2.CommunityCircle,CouponChangeChannelV2.CommunityCircle.Description()},
            {CouponChangeChannelV2.MarketingAutomationActive_Group,CouponChangeChannelV2.MarketingAutomationActive_Group.Description()},
            {CouponChangeChannelV2.MarketingAutomationRealTime_Group,CouponChangeChannelV2.MarketingAutomationRealTime_Group.Description()},
            {CouponChangeChannelV2.MarketingAutomationTiming_Group,CouponChangeChannelV2.MarketingAutomationTiming_Group.Description()},
            {CouponChangeChannelV2.Incentive_Group,CouponChangeChannelV2.Incentive_Group.Description()},
            {CouponChangeChannelV2.PackageSpree,CouponChangeChannelV2.PackageSpree.Description()},
            {CouponChangeChannelV2.MallcooPay,CouponChangeChannelV2.MallcooPay.Description()},
            {CouponChangeChannelV2.SYGJActivity,CouponChangeChannelV2.SYGJActivity.Description()},
            {CouponChangeChannelV2.AppStoreLottery,CouponChangeChannelV2.AppStoreLottery.Description()},
            {CouponChangeChannelV2.BaiDe,CouponChangeChannelV2.BaiDe.Description()},
            {CouponChangeChannelV2.CouGetHub,CouponChangeChannelV2.CouGetHub.Description()},
            {CouponChangeChannelV2.CDCustomTaskSystem,CouponChangeChannelV2.CDCustomTaskSystem.Description()},
        };
        #endregion

        #region 券可限制的核销渠道(渠道代表核销业务类型)
        /// <summary>
        /// 券核销渠道(渠道代表核销业务类型)
        /// </summary>
        public readonly static Dictionary<CouponChangeChannelV2, string> ApplyUseChannelDict = new Dictionary<CouponChangeChannelV2, string>()
        {
            {CouponChangeChannelV2.MP, CouponChangeChannelV2.MP.Description() },
            {CouponChangeChannelV2.MallManager, CouponChangeChannelV2.MallManager.Description()},
            {CouponChangeChannelV2.OpenPlatform, CouponChangeChannelV2.OpenPlatform.Description() + "（第三方）" },
            {CouponChangeChannelV2.PassWord, CouponChangeChannelV2.PassWord.Description() },
            {CouponChangeChannelV2.ElectronicSeal,CouponChangeChannelV2.ElectronicSeal.Description() },
            {CouponChangeChannelV2.Cinema,CouponChangeChannelV2.Cinema.Description() },
            {CouponChangeChannelV2.ShoppingMall,CouponChangeChannelV2.ShoppingMall.Description() + "（支持补差）" },
            {CouponChangeChannelV2.MallcooPay,CouponChangeChannelV2.MallcooPay.Description() + "（支持补差）" },
            {CouponChangeChannelV2.PointsForGift,CouponChangeChannelV2.PointsForGift.Description() },
        };
        #endregion

        #region 券的核销渠道(渠道代表核销业务类型)
        /// <summary>
        /// 券核销渠道(渠道代表核销业务类型)
        /// </summary>
        public readonly static Dictionary<CouponChangeChannelV2, string> UseChannelDict = new Dictionary<CouponChangeChannelV2, string>()
        {
            {CouponChangeChannelV2.MP, CouponChangeChannelV2.MP.Description() },
            {CouponChangeChannelV2.MallManager, CouponChangeChannelV2.MallManager.Description()},
            {CouponChangeChannelV2.OpenPlatform, CouponChangeChannelV2.OpenPlatform.Description() },
            {CouponChangeChannelV2.PassWord, CouponChangeChannelV2.PassWord.Description() },
            {CouponChangeChannelV2.ElectronicSeal,CouponChangeChannelV2.ElectronicSeal.Description() },
            {CouponChangeChannelV2.Parking,CouponChangeChannelV2.Parking.Description() },
            {CouponChangeChannelV2.Cinema,CouponChangeChannelV2.Cinema.Description() },
            {CouponChangeChannelV2.ShoppingMall,CouponChangeChannelV2.ShoppingMall.Description() },
            {CouponChangeChannelV2.MallcooPay,CouponChangeChannelV2.MallcooPay.Description() },
        };
        #endregion

    }
}
