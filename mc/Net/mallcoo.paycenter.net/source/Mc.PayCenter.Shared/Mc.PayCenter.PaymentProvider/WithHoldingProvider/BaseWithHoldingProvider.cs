using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.ProviderEntity.WithHolding;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.WithHoldingProvider
{
    /// <summary>
    /// 基类代扣相关方法
    /// </summary>
    public abstract class BaseWithHoldingProvider<TAccount> : IWithHoldingProvider where TAccount : BasePayAccount
    {
        protected readonly IPlatformAccountService _platformAccountService;

        public BaseWithHoldingProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
        }

        public abstract void AccountClose();
        public abstract void AccountOpen();
        public abstract void AccountQuery();
        public abstract Task<PlanCalculateResult> PlanCalculate(CombinePaymentOrder order);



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
    }
}
