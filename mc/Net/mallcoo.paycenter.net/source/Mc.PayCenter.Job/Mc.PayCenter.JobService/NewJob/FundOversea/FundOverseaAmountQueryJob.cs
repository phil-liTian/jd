using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob.FundOversea
{
    /// <summary>
    /// 资金出境金额查询任务
    /// </summary>
    [DependencyIoc(typeof(FundOverseaAmountQueryJob))]
    public class FundOverseaAmountQueryJob : JobBase<FundOverseaAmountQueryTask>
    {

        //完结分账处理任务
        private readonly IFundOverseaAmountQueryTaskRepository _taskRepository;

        private readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;

        protected readonly IShopAccountRepository _shopAccountRepository;

        private readonly IPlatformAccountService _platformAccountService;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        //订单相关
        private readonly IPaymentOrderRepository _paymentOrderRepository;

        public FundOverseaAmountQueryJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 5, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<IFundOverseaAmountQueryTaskRepository>(_services);

            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);

            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);

            _platformAccountService = ObjectFactory.GetInstance<IPlatformAccountService>(_services);
            services = _services;
            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
        }

        protected override async Task<FundOverseaAmountQueryTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(FundOverseaAmountQueryTask task)
        {
            await _taskRepository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(FundOverseaAmountQueryTask task, CancellationTokenSource token)
        {
            try
            {

                var fundOverseaPayOrder = await _fundOverseaPayOrderRep.GetAsync(task.ID);

                if (fundOverseaPayOrder == null)
                {
                    return false;
                }

                IFundOverseaProvider provider = ObjectFactory.GetInstance<IFundOverseaProvider>(services,task.PayChannel);
                if (provider == null)
                {
                    task.ErrMsg = ResponseCode.ChannelNotSupportFund.Description();
                    await IncreaCompensateTaskCount(task);
                    return true;
                }

                //获取商户支付账号
                var shopAccount = await _shopAccountRepository.GetAccountByShopId(fundOverseaPayOrder.MchId, 0);
                if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
                {
                    task.ErrMsg = ResponseCode.CurrentShopAccountNotFoundOrComplete.Description();
                    await IncreaCompensateTaskCount(task);
                    return true;
                }
                //获取电商服务商
                var account = await this.GetPlatfromAccount(task.MallId, task.PayChannel);
                if (account == null)
                {
                    task.ErrMsg = ResponseCode.PayAccountNotFound.Description();
                    await IncreaCompensateTaskCount(task);
                    return true;
                }
                //获取支付订单
                var paymentOrder = await _paymentOrderRepository.GetAsync(fundOverseaPayOrder.PaymentOrderId);
                //获取可出境金额
                var canFundOverseaAmount = await provider.AvailableAbroadAmountQuery(shopAccount, account, paymentOrder);
            }
            catch (Exception ex)
            {
                _log.Error($"资金出境金额查询任务：{task.ID},错误：{ex}");
                task.ErrMsg = ex.Message;
                await IncreaCompensateTaskCount(task);
                return false;
            }
            return true;
        }

        protected override Task UnLockTask(FundOverseaAmountQueryTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        /// <summary>
        /// 添加补偿重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task IncreaCompensateTaskCount(FundOverseaAmountQueryTask task)
        {
            try
            {
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }


        /// <summary>
        /// 获取平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        private async Task<BasePayAccount> GetPlatfromAccount(long mallId, int channel, long platformId = 0)
        {
            return await _platformAccountService.GetPlatfromAccount<BasePayAccount>(mallId, channel, platformId);
        }

    }
}
