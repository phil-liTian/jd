using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.ProviderEntity.Account;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.AccountProvider
{
    /// <summary>
    /// 个人账户相关操作
    /// </summary>
    public abstract class BaseAccountProvider<TAccount> : IAccountProvider where TAccount : BasePayAccount
    {
        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IPayChannelSignRecordRepository payChannelSignRecordRepository;
        protected readonly IPayAccountService _payAccountService;
        readonly IAppAccountRepository _appAccountRepository;

        public BaseAccountProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            payChannelSignRecordRepository = ObjectFactory.GetInstance<IPayChannelSignRecordRepository>(_services);

            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
        }


        /// <summary>
        /// 获取签约数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="guid"></param>
        /// <returns></returns>
        protected async Task<PayChannelSignRecord> GetStoreSignRequest(long mallId, string guid)
        {
            return await payChannelSignRecordRepository.GetPayChannelSignRecord(mallId, guid);
        }

        /// <summary>
        /// 签约回调方法
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public abstract Task<SignCallbackResult> SignCallback(string notify);

        /// <summary>
        /// 检查用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public abstract Task<CheckSignResponse> CheckSign(CheckSignRequest request);

        /// <summary>
        /// 获取签约参数
        /// </summary>
        /// <param name="signRequest"></param>
        /// <returns></returns>
        public abstract Task<SignResponse> GetSignParams(SignRequest signRequest);

        #region 共享方法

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
        /// 创建临时数据
        /// </summary>
        /// <param name="signRequest"></param>
        /// <returns></returns>
        protected async Task<PayChannelSignRecord> StoreRequestRecord(SignRequest signRequest)
        {
            var record = new PayChannelSignRecord()
            {
                ID = Guid.NewGuid().ToString("N"),
                CreateTime = DateTime.Now,
                MallId = signRequest.MallID,
                PayChannel = signRequest.PayChannel,
                ReturnUrl = signRequest.ReturnUrl,
                ShopId = signRequest.ShopId,
                UserId = signRequest.UserId,
            };
            await payChannelSignRecordRepository.InsertAsync(record);
            return record;
        }

        /// <summary>
        /// 插入签约记录
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        protected async Task<PayChannelSignRecord> InsertSignRecord(PayChannelSignRecord record)
        {
            await payChannelSignRecordRepository.InsertAsync(record);
            return record;
        }

        #endregion

    }
}
