using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.SDK;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.RelateProvider
{
    /// <summary>
    /// 基础关联商户处理
    /// </summary>



    public abstract class BaseRelateProvider<TAccount> : IRelateProvider where TAccount : BaseRelateAccount
    {

        protected readonly IPlatformAccountService _platformAccountService;
        protected readonly IShopPayAccountService _shopPayAccountService;

        public BaseRelateProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            _shopPayAccountService = ObjectFactory.GetInstance<IShopPayAccountService>(_services);
        }

        /// <summary>
        /// 获取平台关联账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="relateChannel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        public async Task<TAccount> GetPlatfromAccount(long mallId, ApplyCategories relateChannel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccountByRelateChannel<TAccount>(mallId, relateChannel, platformId);
        }


        /// <summary>
        /// 提交关联申请
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> SubmitRelateApply(long accountId, long mallId, ApplyCategories relateChannel)
        {
            //获取商户账号
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(accountId);
            if (shopAccount == null)
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            var account = await this.GetPlatfromAccount(mallId, relateChannel);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var result = await RelateApplySubmit(shopAccount, account);
            return result;
        }
        /// <summary>
        /// 关联申请提交
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public abstract Task<ChannelRspResult> RelateApplySubmit(ShopAccount shopAccount, TAccount account);
    }
}
