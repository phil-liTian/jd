using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 拆分支付合单分账业务
    /// </summary>
    [DependencyIoc(typeof(SharingCombineOrderJob))]
    public class SharingCombineOrderJob : JobBase<SharingCombineOrderTask>
    {
        readonly ISharingCombineOrderTaskRepository _taskRepository;


        ISubsidyCombineOrderTaskRepository _subsidyCombineOrderTaskRepository;
        IPayOrderExtendRepository _orderExtendRepository;
        ISubsidyOrderTaskRepository _subsidyOrderTaskRepository;
        ISubsidyOrderRepository _subsidyOrderRepository;
        ICombineOrderRepository _combineOrderRepository;
        ICacheService _cacheService;
        IAppAccountService _accountService;
        IPaymentOrderRepository _paymentOrderRepository;
        ISharingProfitBaseOrderRepository _sharingProfitBaseOrderRep;
        ISharingProfitOrderRepository _sharingProfitOrderRep;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        private IShopAccountRepository _ShopAccountRepository;

        public SharingCombineOrderJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<ISharingCombineOrderTaskRepository>(_services);


            _subsidyCombineOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyCombineOrderTaskRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _subsidyOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyOrderTaskRepository>(_services);
            _subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            _combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _sharingProfitBaseOrderRep= ObjectFactory.GetInstance<ISharingProfitBaseOrderRepository>(_services);

            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            services = _services;
            _ShopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
        }


        /// <summary>
        /// 获取执行的任务
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        protected override async Task<SharingCombineOrderTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(SharingCombineOrderTask task)
        {
            await _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SharingCombineOrderTask task, CancellationTokenSource token)
        {
            var combineOrder = await _combineOrderRepository.GetByOrderNo(task.ID);
            if (combineOrder != null && combineOrder.SharingChannel > 0)
            {
                //分账渠道存在 则合单分账场景
                return await CombineRunTask(task, combineOrder);
            }

            try
            {
                var provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services, task.Channel);
                if (provider == null)
                {
                    task.ErrMsg = Enum.ResponseCode.ChannelNotSupportFund.Description();
                    await IncremTaskCount(task);
                    return true;
                }

                var response = await provider.CreateSharingProfitOrderInfo(task);

                if (!response.IsSuccess)
                {
                    task.ErrMsg = response.Message;
                    await IncremTaskCount(task);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _log.Error("分账拆分任务异常:Id:{0},异常原因:{1}",ex);
                return true;
            }


            return true;
        }

        private async Task<bool> CombineRunTask(SharingCombineOrderTask task, CombinePaymentOrder combineOrder)
        {
            try
            {
                var combineProvider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)combineOrder.SharingChannel);
                var combineresponse = await combineProvider.CreateSharingProfitOrderInfo(task);

                if (!combineresponse.IsSuccess)
                {
                    task.ErrMsg = combineresponse.Message;
                    await IncremTaskCount(task);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                _log.Error("合单分账拆分任务异常:Id:{0},异常原因:{1}", task.ID, ex.Message, ex);
                task.ErrMsg = ex.Message;
                await IncremTaskCount(task);
                return false;
            }   
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        protected override Task UnLockTask(SharingCombineOrderTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        /// <summary>
        /// 设置下次执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        async Task<bool> IncremTaskCount(SharingCombineOrderTask task)
        {
            try
            {
                if (task.Interval <= 0)
                {
                    task.Interval = 5;
                }
                task.Interval *= 2;
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                if (task.Interval >= 3600)
                {
                    task.Interval = 3600;
                }
                await _taskRepository.InsertOrUpdateAsync(task, false);
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
