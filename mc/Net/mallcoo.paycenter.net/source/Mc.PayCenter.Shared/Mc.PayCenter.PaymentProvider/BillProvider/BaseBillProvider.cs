using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.BillProvider
{
    /// <summary>
    /// 基础账单管理
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class BaseBillProvider<TAccount> : IBillProvider where TAccount : BasePayAccount
    {
        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IPayChannelRepository _channelRepository;

        protected readonly IShopPayAccountService _shopPayAccountService;

        public BaseBillProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _channelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            _shopPayAccountService = ObjectFactory.GetInstance<IShopPayAccountService>(_services);

        }

        /// <summary>
        /// 拿去支付账号
        /// </summary>
        /// <param name="MallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<TAccount> GetAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<TAccount>(mallId, channel, platformId);
        }

        /// <summary>
        /// 资金交易账单下载
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<string> FundTradeBillDownLoad(PlatformAccount platformAccount, string billDate)
        {

            var account = await this.GetAccount(0, (int)PayChannel.WxPayNew, platformAccount.ID) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return await this.FundTradeBillDownLoad(billDate, account);
        }
        public abstract Task<string> FundTradeBillDownLoad(string billDate, TAccount account);


        /// <summary>
        /// 商户资金账单下载
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<string> MerchantFundFlowBillDownLoad(PlatformAccount platformAccount, string billDate)
        {
            var account = await this.GetAccount(0, (int)PayChannel.WxPayNew, platformAccount.ID) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return await this.MerchantFundFlowBillDownLoad(billDate, account);
        }
        public abstract Task<string> MerchantFundFlowBillDownLoad(string billDate, TAccount account);


        /// <summary>
        /// 资金账单下载
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<string> FundFlowBillDownLoad(PlatformAccount platformAccount, string billDate)
        {
            var account = await this.GetAccount(0, (int)PayChannel.WxPayNew, platformAccount.ID) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return await this.FundFlowBillDownLoad(billDate, account);
        }
        public abstract Task<string> FundFlowBillDownLoad(string billDate, TAccount account);



        /// <summary>
        /// 渠道二级商户资金账单下载
        /// </summary>
        /// <param name="spAccountId">平台服务商Id</param>
        /// <param name="billDate">账单日期</param>
        /// <param name="channel">渠道</param>
        /// <param name="channelMchId">渠道商户Id</param>
        /// <returns></returns>
        public async Task<BillDownLoadResponse> ChannelMerchantBillDownLoad(string billDate, int channel = (int)PayChannel.WxPayNew, long spAccountId = 0, string channelMchId = "")
        {
            var account = await this.GetAccount(0, channel, spAccountId) as TAccount;
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return await this.ChannelMerchantBillDownLoad(billDate, account, channel, channelMchId);
        }

        public abstract Task<BillDownLoadResponse> ChannelMerchantBillDownLoad(string billDate, TAccount account, int channel, string channelMchId);



        /// <summary>
        /// 账单渠道信息查询
        /// </summary>
        /// <param name="spAccountId">平台服务商Id</param>
        /// <param name="billDate">账单日期</param>
        /// <param name="channel">渠道</param>
        /// <param name="channelMchId">渠道商户Id</param>
        /// <returns></returns>

        public async Task<FundBillChannelInfo> ChannelAccountInfoQuery(long channelMchId, long shopId, long mallId, int channel)
        {
            FundBillChannelInfo result = null;

            //获取支付账号
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountByShopId(shopId);
            if (shopAccount == null)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            }
            result= await this.ChannelAccountInfoQuery(channel,shopAccount.ID);

            //支付渠道信息
            var ch = await _channelRepository.GetByEnum((int)channel);
            result.IconUrl = ch?.IconUrl ?? "";
            return result;
        }
        /// <summary>
        /// 获取渠道信息
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="mchNo"></param>
        /// <returns></returns>
        public abstract  Task<FundBillChannelInfo> ChannelAccountInfoQuery(int channel, long mchId);
    }
}
