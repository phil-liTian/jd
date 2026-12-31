using Mc.Mall.GeneralEntity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PayChannels;
using Mc.PayCenter.Service.PayAccountConfig;

namespace Mc.PayCenter.Service.DICT
{
    /// <summary>
    /// 类型状态
    /// </summary>
    public static class PayCenter_DICT
    {
        #region 支付状态
        /// <summary>
        /// 支付状态
        /// </summary>
        public static readonly Dictionary<PayState, string> payStateDict = new Dictionary<PayState, string>()
        {
            {PayState.Watting,PayState.Watting.Description() },
            {PayState.Paying,PayState.Paying.Description() },
            {PayState.Success,PayState.Success.Description() },
            {PayState.Closed,PayState.Closed.Description() },
            //{PayState.None,PayState.None.Description() },
        };

        #endregion



        #region 支付渠道

        static MallSpecialChannelService _specialChannelService = new MallSpecialChannelService();
        static PayChannelService _channelService = new PayChannelService();

        /// <summary>
        /// 支付渠道
        /// </summary>
        public static async Task<Dictionary<string, string>> GetChannelsByMallId(long mallId)
        {
            var groups = await _channelService.GetGroups(mallId, 0);
            var gids = groups.Select(a => a.ID).ToList();
            var channels = await _channelService.GetChannelByGids(gids);
            var dic = new Dictionary<string, string>();
            foreach (var payGroup in groups)
            {
                var gchannels = channels.Where(a => a.GroupId == payGroup.ID).Select(a => a.EnumValue).ToList();
                if (gchannels.Any())
                {
                    var values = string.Join(",", gchannels);
                    dic.Add(values, payGroup.GroupName);
                }
            }
            return dic;
            //var dic=  new Dictionary<PayChannel, string>()
            //  {
            //      {PayChannel.WxMpPay, PayChannel.WxMpPay.Description()},
            //      {PayChannel.AliWapPay, PayChannel.AliWapPay.Description()},
            //      {PayChannel.WxOpenPay, PayChannel.WxOpenPay.Description()},
            //      {PayChannel.AliAppPay, PayChannel.AliAppPay.Description()},
            //      {PayChannel.AliAppPayV1, PayChannel.AliAppPayV1.Description()},
            //      {PayChannel.AliWapPayV1, PayChannel.AliWapPayV1.Description()},
            //      {PayChannel.UnionPay, PayChannel.UnionPay.Description()},
            //      {PayChannel.PaPay, PayChannel.PaPay.Description()},
            //      //{PayChannel.None,PayChannel.None.Description() },
            //  };
            //  var special = await _specialChannelService.GetById(mallId);
            //  if (special?.SpecialChannels?.Any() == true)
            //  {
            //      special.SpecialChannels.ForEach(c=>dic.Add(c,c.Description()));
            //  }
            //  return dic;
        }

        public static readonly Dictionary<string, string> PayChannelChDic = new Dictionary<string, string>
        {
            { "(2,10,88,89)","支付宝"},
            { "(8,9)","微信"},
            { "(13)","银联"},
            { "(18)","平安付"},
        };
        #endregion

        #region 退款状态
        /// <summary>
        /// 退款状态
        /// </summary>
        public static readonly Dictionary<RefundState, string> refundStateDict = new Dictionary<RefundState, string>()
        {
            {RefundState.PreRefund, RefundState.PreRefund.Description()},
            {RefundState.Refunding, RefundState.Refunding.Description()},
            {RefundState.Refunded, RefundState.Refunded.Description()},
            {RefundState.RefundFailed, RefundState.RefundFailed.Description()},
            {RefundState.Manual, RefundState.Manual.Description()},
            //{RefundState.None, RefundState.None.Description()},
        };

        #endregion

        #region 退款类型
        /// <summary>
        /// 退款类型
        /// </summary>
        public static readonly Dictionary<RefundType, string> refundTypeDict = new Dictionary<RefundType, string>()
        {
            { RefundType.Auto,RefundType.Auto.Description()},
            { RefundType.Reply,RefundType.Reply.Description()},
        };

        #endregion

        #region 任务类型
        /// <summary>
        /// 任务类型
        /// </summary>
        public static readonly Dictionary<ExportTaskType, string> exportTaskTypeDict = new Dictionary<ExportTaskType, string>()
        {
            { ExportTaskType.PaymentOrdersList,ExportTaskType.PaymentOrdersList.Description()},
            { ExportTaskType.TradeFlowList,ExportTaskType.TradeFlowList.Description()},
            { ExportTaskType.RefundOrderList,ExportTaskType.RefundOrderList.Description()},
            { ExportTaskType.RefundFlowList,ExportTaskType.RefundFlowList.Description()},
            { ExportTaskType.ManualRefundFlowList,ExportTaskType.ManualRefundFlowList.Description()},
            { ExportTaskType.TransactionFlowList,ExportTaskType.TransactionFlowList.Description()},
            { ExportTaskType.SubsidyOrderList,ExportTaskType.SubsidyOrderList.Description()},
            { ExportTaskType.SharingOrderList,ExportTaskType.SharingOrderList.Description()},
            { ExportTaskType.SharingReturnOrderList,ExportTaskType.SharingReturnOrderList.Description()},
            { ExportTaskType.FundOverseaOrderList,ExportTaskType.FundOverseaOrderList.Description()},
            { ExportTaskType.OfflineConsumeList,ExportTaskType.OfflineConsumeList.Description()},
        };
        #endregion

        #region 导出状态
        /// <summary>
        /// 导出状态
        /// </summary>
        public static readonly Dictionary<ExportTaskStatus, string> exportTaskStatusDict = new Dictionary<ExportTaskStatus, string>()
        {
            { ExportTaskStatus.Queue,ExportTaskStatus.Queue.Description()},
            { ExportTaskStatus.ExportIn,ExportTaskStatus.ExportIn.Description()},
            { ExportTaskStatus.ExportSuccess,ExportTaskStatus.ExportSuccess.Description()},
            { ExportTaskStatus.Failure,ExportTaskStatus.Failure.Description()},
            { ExportTaskStatus.Expired,ExportTaskStatus.Expired.Description()},
        };
        #endregion

        #region 通知事件
        /// <summary>
        /// 通知事件
        /// </summary>
        public static readonly Dictionary<NotifyEvent, string> notifyEventDict = new Dictionary<NotifyEvent, string>()
        {
            {NotifyEvent.MaunalRefund,NotifyEvent.MaunalRefund.Description() },
        };

        #endregion


        #region 应用系统
        /// <summary>
        /// 支付渠道
        /// </summary>
        public static readonly Dictionary<PayTarget, string> AppPayTarget = new Dictionary<PayTarget, string>()
        {
            {PayTarget.Cinema,PayTarget.Cinema.Description() },
            {PayTarget.CinemaCard,PayTarget.CinemaCard.Description() },
            {PayTarget.Groupon,PayTarget.Groupon.Description() },
            {PayTarget.Product,PayTarget.Product.Description() },
            {PayTarget.ParkFee,PayTarget.ParkFee.Description() },
            {PayTarget.PrepaidCard,PayTarget.PrepaidCard.Description() },
            {PayTarget.AuctionMoney,PayTarget.AuctionMoney.Description() },
            {PayTarget.AuctionOrder,PayTarget.AuctionOrder.Description() },
            {PayTarget.MMall,PayTarget.MMall.Description() },
            {PayTarget.Web,PayTarget.Web.Description() },
            //{PayChannel.None,PayChannel.None.Description() },
        };
        #endregion

        public static readonly Dictionary<RefundChannel, string> RefundChannelDic =
            new Dictionary<RefundChannel, string>
            {
                {RefundChannel.Ali, RefundChannel.Ali.Description() },
                {RefundChannel.WeiXin, RefundChannel.WeiXin.Description() },
                {RefundChannel.Cash, RefundChannel.Cash.Description() },
                {RefundChannel.Bank, RefundChannel.Bank.Description() },
            };
        public static readonly Dictionary<PayChannelType, string> PayChannelTypeDic =
            new Dictionary<PayChannelType, string>
            {
                {PayChannelType.Public,  PayChannelType.Public.Description() },
                {PayChannelType.Mall, PayChannelType.Mall.Description() }
            };
        public static readonly Dictionary<PayAccountType, string> PayAccountTypeDic =
            new Dictionary<PayAccountType, string>
            {
                {PayAccountType.AliAccount,  PayAccountType.AliAccount.Description() },
                {PayAccountType.AliOpen, PayAccountType.AliOpen.Description() },
                {PayAccountType.WxMp,  PayAccountType.WxMp.Description() },
                {PayAccountType.WxOpen,  PayAccountType.WxOpen.Description() },
                {PayAccountType.PaPay,  PayAccountType.PaPay.Description() },
                {PayAccountType.Union,  PayAccountType.Union.Description() },
                {PayAccountType.UmsWxPay,  PayAccountType.UmsWxPay.Description() },
                {PayAccountType.WftWxPay,  PayAccountType.WftWxPay.Description() },
                {PayAccountType.WxMin,  PayAccountType.WxMin.Description() },
                {PayAccountType.CmbPay,  PayAccountType.CmbPay.Description() },
                 {PayAccountType.JdPay,  PayAccountType.JdPay.Description() },
            };


        #region 分账相关

        /// <summary>
        /// 分账状态
        /// </summary>
        public static readonly Dictionary<SharingProfitStatus, string> ShareStateDict = new Dictionary<SharingProfitStatus, string>()
        {
            {SharingProfitStatus.WaitShare,SharingProfitStatus.WaitShare.Description() },
           {SharingProfitStatus.Sharing,SharingProfitStatus.Sharing.Description() },
           {SharingProfitStatus.Finished,SharingProfitStatus.Finished.Description() },
           {SharingProfitStatus.Failed,SharingProfitStatus.Failed.Description() },
           {SharingProfitStatus.WaitUnFreeze,SharingProfitStatus.WaitUnFreeze.Description() },
           {SharingProfitStatus.AutoRetry,SharingProfitStatus.AutoRetry.Description() },
        };

        /// <summary>
        /// 分账回退状态
        /// </summary>
        public static readonly Dictionary<ShareProfitReturnStatus, string> ShareReturnStateDict = new Dictionary<ShareProfitReturnStatus, string>()
        {
            {ShareProfitReturnStatus.Refunding,ShareProfitReturnStatus.Refunding.Description() },
            {ShareProfitReturnStatus.WaitCommissionReturn,ShareProfitReturnStatus.WaitCommissionReturn.Description() },
            {ShareProfitReturnStatus.WaitShopPaymentReturn,ShareProfitReturnStatus.WaitShopPaymentReturn.Description() },
            {ShareProfitReturnStatus.Returned,ShareProfitReturnStatus.Returned.Description() },
            {ShareProfitReturnStatus.RefturnFailed,ShareProfitReturnStatus.RefturnFailed.Description() },
            {ShareProfitReturnStatus.RetryReturning,ShareProfitReturnStatus.RetryReturning.Description() }
        };

        /// <summary>
        /// 分账渠道
        /// </summary>
        public static readonly Dictionary<int, string> ShareChannelDict = new Dictionary<int, string>()
        {
            {(int)PayChannel.WxPayNew,PayChannel.WxPayNew.Description() },
            {(int)PayChannel.WxBusinessCirclePay,PayChannel.WxBusinessCirclePay.Description() },
            {(int)PayChannel.AllInSharing,PayChannel.AllInSharing.Description() }
        };

        /// <summary>
        /// 分账类型
        /// </summary>
        public static readonly Dictionary<ProfitShareType, string> ProfitShareTypeDict = new Dictionary<ProfitShareType, string>()
        {
            {ProfitShareType.ShopPayment,ProfitShareType.ShopPayment.Description() },
            {ProfitShareType.Commission,ProfitShareType.Commission.Description() },
            {ProfitShareType.TradeCharge,ProfitShareType.TradeCharge.Description() },
            {ProfitShareType.FundClear,ProfitShareType.FundClear.Description() },
        };

        /// <summary>
        /// 分账回退类型
        /// </summary>
        public static readonly Dictionary<ShareProfitReturnType, string> ShareReturnTypeDict = new Dictionary<ShareProfitReturnType, string>()
        {
            {ShareProfitReturnType.ShopPayment,ShareProfitReturnType.ShopPayment.Description() },
            {ShareProfitReturnType.Commission,ShareProfitReturnType.Commission.Description() },
            {ShareProfitReturnType.TradeCharge,ShareProfitReturnType.TradeCharge.Description() },
            {ShareProfitReturnType.FundClear,ShareProfitReturnType.FundClear.Description() },
        };

        /// <summary>
        /// 分账回退状态
        /// </summary>
        public static readonly Dictionary<ShareProfitReturnStatus, string> ShareProfitReturnStatusDict = new Dictionary<ShareProfitReturnStatus, string>()
        {
            {ShareProfitReturnStatus.Refunding,ShareProfitReturnStatus.Refunding.Description() },
            {ShareProfitReturnStatus.WaitCommissionReturn,ShareProfitReturnStatus.WaitCommissionReturn.Description() },
            {ShareProfitReturnStatus.WaitShopPaymentReturn,ShareProfitReturnStatus.WaitShopPaymentReturn.Description() },
            {ShareProfitReturnStatus.Returned,ShareProfitReturnStatus.Returned.Description() },
            {ShareProfitReturnStatus.RefturnFailed,ShareProfitReturnStatus.RefturnFailed.Description() },
            {ShareProfitReturnStatus.RetryReturning,ShareProfitReturnStatus.RetryReturning.Description() },
        };


        #endregion

        #region 商户账号类型

        /// <summary>
        /// 商户账号类型
        /// </summary>
        public static readonly Dictionary<MerchantAccountType, string> ShopAccountTypeDict = new Dictionary<MerchantAccountType, string>()
        {
            {MerchantAccountType.Shop,MerchantAccountType.Shop.Description() },
            {MerchantAccountType.Mall,MerchantAccountType.Mall.Description() },
            {MerchantAccountType.MallcooPlatform,MerchantAccountType.MallcooPlatform.Description() },
             {MerchantAccountType.Personal,MerchantAccountType.Personal.Description() },
        };

        #endregion


        #region 进件业务相关


        /// <summary>
        /// 微信商户状态
        /// </summary>
        public static readonly Dictionary<MerchantState, string> WxMerchantStateDict = new Dictionary<MerchantState, string>()
        {
            {MerchantState.Checking,MerchantState.Checking.Description() },
            {MerchantState.AccountNeedVerify,MerchantState.AccountNeedVerify.Description() },
            {MerchantState.Auditing,MerchantState.Auditing.Description() },
             {MerchantState.Rejected,MerchantState.Rejected.Description() },
            {MerchantState.NeedSign,MerchantState.NeedSign.Description() },
            {MerchantState.Finish,MerchantState.Finish.Description() },
            {MerchantState.Frozen,MerchantState.Frozen.Description() },
            {MerchantState.Canceled,MerchantState.Canceled.Description() },
        };

        /// <summary>
        /// 京东商户状态
        /// </summary>
        public static readonly Dictionary<MerchantState, string> JdaMerchantStateDict = new Dictionary<MerchantState, string>()
        {
            {MerchantState.JdCommit,MerchantState.JdCommit.Description() },
            {MerchantState.INIT,MerchantState.INIT.Description() },
            {MerchantState.NOTPASS,MerchantState.NOTPASS.Description() },
             {MerchantState.NOTAUDIT,MerchantState.NOTAUDIT.Description() },
            {MerchantState.WAITCHANNELAUDIT,MerchantState.WAITCHANNELAUDIT.Description() },
            {MerchantState.REJECT_AND_RESUBMIT,MerchantState.REJECT_AND_RESUBMIT.Description() },
            {MerchantState.CERTIFICATION_TO_BE_PAID,MerchantState.CERTIFICATION_TO_BE_PAID.Description() },

            {MerchantState.AUTH_AUDIT,MerchantState.AUTH_AUDIT.Description() },
            {MerchantState.CONTRACT_TO_BE_CONFIRMED,MerchantState.CONTRACT_TO_BE_CONFIRMED.Description() },
            {MerchantState.WaitAuthorized,MerchantState.WaitAuthorized.Description() },
             {MerchantState.JdAuditing,MerchantState.JdAuditing.Description() },
            {MerchantState.PASS,MerchantState.PASS.Description() }
        };

        /// <summary>
        /// 微信进件主体类型
        /// </summary>
        public static readonly Dictionary<OrganizationType, string> WxOrganizationTypeDict = new Dictionary<OrganizationType, string>()
        {
            {OrganizationType.SmallBusiness,OrganizationType.SmallBusiness.Description() },
            {OrganizationType.IndividualBusiness,OrganizationType.IndividualBusiness.Description() },
            {OrganizationType.Enterprise,OrganizationType.Enterprise.Description() },
            {OrganizationType.GovernmentOrg,OrganizationType.GovernmentOrg.Description() },
            {OrganizationType.OtherOrg,OrganizationType.OtherOrg.Description() },
        };

        /// <summary>
        /// 四方聚合进件主体类型
        /// </summary>
        public static readonly Dictionary<JdACustomerType, string> JdaOrgTypeDict = new Dictionary<JdACustomerType, string>()
        {
            {JdACustomerType.COMPANY,JdACustomerType.COMPANY.Description() },
            {JdACustomerType.PERSON,JdACustomerType.PERSON.Description() },
            {JdACustomerType.INDIVIDUALBISS,JdACustomerType.INDIVIDUALBISS.Description() },
            {JdACustomerType.INSTITUTION,JdACustomerType.INSTITUTION.Description() }
        };

        /// <summary>
        /// 进件状态
        /// </summary>
        public static readonly Dictionary<ApplyMentStatus, string> ApplyMentStatusDict = new Dictionary<ApplyMentStatus, string>()
        {
            {ApplyMentStatus.WaitApply,ApplyMentStatus.WaitApply.Description() },
          {ApplyMentStatus.Applying,ApplyMentStatus.Applying.Description() },
          {ApplyMentStatus.ApplyFinished,ApplyMentStatus.ApplyFinished.Description() },
        };

        /// <summary>
        /// 进件渠道类型
        /// </summary>
        public static readonly Dictionary<ApplyChannelType, string> ApplyChannelTypeDict = new Dictionary<ApplyChannelType, string>()
        {
            {ApplyChannelType.WxPayNew,ApplyChannelType.WxPayNew.Description() },
            {ApplyChannelType.JdaWhiteBill,ApplyChannelType.JdaWhiteBill.Description() },
            {ApplyChannelType.JdaHeLiQrPay,ApplyChannelType.JdaHeLiQrPay.Description() },
            {ApplyChannelType.JdaHeLiPosPay,ApplyChannelType.JdaHeLiPosPay.Description() },
            {ApplyChannelType.WxBusinessCirclePay,ApplyChannelType.WxBusinessCirclePay.Description() },
            {ApplyChannelType.AllInSharing,ApplyChannelType.AllInSharing.Description() }
        };

        /// <summary>
        /// 支付业务状态
        /// </summary>
        public static readonly Dictionary<PayBusinessStatus, string> PayBusinessStatusDict = new Dictionary<PayBusinessStatus, string>()
        {
            {PayBusinessStatus.WaitActive,PayBusinessStatus.WaitActive.Description() },
            {PayBusinessStatus.Normal,PayBusinessStatus.Normal.Description() },
            {PayBusinessStatus.Stoped,PayBusinessStatus.Stoped.Description() }
        };

        #endregion

    }
}
