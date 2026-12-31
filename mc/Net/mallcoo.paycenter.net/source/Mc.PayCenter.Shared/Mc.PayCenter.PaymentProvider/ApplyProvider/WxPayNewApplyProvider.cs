using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.ApplyProvider
{
    /// <summary>
    /// 微信收付通进件相关实现
    /// </summary>
    [DependencyIoc(typeof(IApplyProvider), ApplyChannelType.WxPayNew)]
    public class WxPayNewApplyProvider : BaseApplyProvider<WxBusinessApplyAccount>
    {
        protected readonly ISharingProfitReceiverRepository _sharingProfitReceiverRep;

        public WxPayNewApplyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services):base(_services)
        {
            _sharingProfitReceiverRep = ObjectFactory.GetInstance<ISharingProfitReceiverRepository>(_services);
        }

        public override Task<ChannelRspResult> ApplyMentOrderSubmit(ShopAccount shopAccount, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> ApplyWhiteBillSign(long accountId, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> AttachUpload(ShopAccount shopAccount, WxBusinessApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> ModifySettlement(long accountId, WxBusinessApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        public override Task QueryAddtionalProductApplyState(ShopAccount shopAccount, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<QueryApplyMentStateResult> QueryApplyState(ShopAccount shopAccount, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySettlementInfo(long accountId, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySignInfo(long accountId, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySubMchId(long accountId, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> SubmitAddtionalProduct(ShopAccount shopAccount, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> SubmitVerifyAmount(long accountId, WxBusinessApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 根据产品类型获取二级商编
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="productType"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, string productType, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 同步增开进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel">同步渠道</param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> SyncAddtionalOpenOrder(long accountId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> AddShareProfitReceiver(ShopAccount shopAccount, string body, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 获取支付账号类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private MerchantAccountType GetMerchantAccountType(ReceiversType type)
        {
            MerchantAccountType accountType = MerchantAccountType.Shop;
            switch (type)
            {
                case ReceiversType.MERCHANT_ID:
                    accountType = MerchantAccountType.Shop;
                    break;
                case ReceiversType.PERSONAL_OPENID:
                    accountType = MerchantAccountType.Personal;
                    break;
            }
            return accountType;
        }




        /// <summary>
        /// 获取分账接收方关系名称
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private string GetReceiversRelationTypeName(ReceiversRelationType type)
        {
            string typeName = "";
            switch (type)
            {
                case ReceiversRelationType.DISTRIBUTOR:
                    typeName= "DISTRIBUTOR";
                    break;
                case ReceiversRelationType.SUPPLIER:
                    typeName = "SUPPLIER";
                    break;
                case ReceiversRelationType.SERVICE_PROVIDER:
                    typeName = "SERVICE_PROVIDER";
                    break;
                case ReceiversRelationType.PLATFORM:
                    typeName = "PLATFORM";
                    break;
            }
            return typeName;
        }


        
    }
}
