using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 增开进件业务
    /// </summary>
    [DependencyIoc(typeof(AddtionalOpenApplyMentJob))]
    public class AddtionalOpenApplyMentJob : JobBase<AddtionalOpenApplyMentTask>
    {
        readonly IAddtionalOpenApplyMentTaskRepository _taskRepository;

        readonly IApplyBusinessService _applyBusinessService;


        readonly IShopPayAccountService _shopPayAccountService;

        readonly IJdaShopApplyMentsInfoRepository _jdaApplyMentInfoRep;

        readonly IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;

        readonly IJdaShopApplyMentOrderStateRepository _jdaOrderStateInfoRep;

        readonly Log _log;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public AddtionalOpenApplyMentJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50)
        {
            _taskRepository = ObjectFactory.GetInstance<IAddtionalOpenApplyMentTaskRepository>(_services);
            _applyBusinessService = ObjectFactory.GetInstance<IApplyBusinessService>(_services);

            _log = new Log(nameof(AddtionalOpenApplyMentJob));
            services = _services;

            _shopPayAccountService = ObjectFactory.GetInstance<IShopPayAccountService>(_services);

            _jdaApplyMentInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);

            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);

            _jdaOrderStateInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderStateRepository>(_services);
        }

        protected override Task<AddtionalOpenApplyMentTask> GetJobTask(int timeOfLock)
        {
            return _taskRepository.GetOneTask(timeOfLock);
        }
        /// <summary>
        /// 运行Task
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(AddtionalOpenApplyMentTask task, CancellationTokenSource token)
        {
            try
            {
                if (task.RetryCount > 1)
                {
                    task.ErrMsg += "超出重试次数";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                IApplyProvider provider = ObjectFactory.GetInstance<IApplyProvider>(services,task.ApplyChannel);
                if (provider == null)
                {
                    task.ErrMsg += ResponseCode.ChannelNotSupportFund.Description();
                    task.RetryCount += 1;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }

                //获取商户账号
                var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(task.ShopAccountId);
                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    task.ErrMsg += ResponseCode.ShopPayAccountIsError.Description();
                    task.RetryCount += 1;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
                //增开进件
                var submitResult = await provider.SubmitAddtionalApplyMentOrder(shopAccount.ID, shopAccount.MallId, task.ApplyChannel);
                if (submitResult.IsSuccess)
                {
                    task.ErrMsg += submitResult.Message;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                else
                {
                    task.ErrMsg += submitResult.Message;
                    task.RetryCount += 1;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _log.Info("进件提交异常：AccountId:{0},异常:{1}", task.ShopAccountId, ex);
                return true;
            }
        }
        protected override Task RemoveTask(AddtionalOpenApplyMentTask task)
        {
            return _taskRepository.Remove(task.ID);
        }

        protected override Task UnLockTask(AddtionalOpenApplyMentTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
