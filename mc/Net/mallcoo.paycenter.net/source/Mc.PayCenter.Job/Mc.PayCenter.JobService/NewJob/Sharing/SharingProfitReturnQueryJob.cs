using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 分账回退查询任务
    /// </summary>
    [DependencyIoc(typeof(SharingProfitReturnQueryJob))]
    public class SharingProfitReturnQueryJob : JobBase<SharingProfitReturnQueryTask>
    {
        protected readonly ISharingProfitReturnQueryTaskRepository _taskRepository;
        //分账回退订单
        protected readonly ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRep;

        protected readonly ISharingProfitReturnTaskRepository _sharingProfitReturnTaskRep;

        protected readonly ISharingProfitOrderRepository _sharingProfitOrderRep;

        readonly IMcPayProcess _process;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public SharingProfitReturnQueryJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 1000, 50)
        {
            services = _services;
            _taskRepository = ObjectFactory.GetInstance<ISharingProfitReturnQueryTaskRepository>(_services);
            _sharingProfitReturnOrderRep = ObjectFactory.GetInstance<ISharingProfitReturnOrderRepository>(_services);

            _sharingProfitReturnTaskRep = ObjectFactory.GetInstance<ISharingProfitReturnTaskRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _process = ObjectFactory.GetInstance<IMcPayProcess>(_services);
        }

        protected override Task<SharingProfitReturnQueryTask> GetJobTask(int secons)
        {
            return _taskRepository.GetOneTask(secons);
        }

        protected override Task RemoveTask(SharingProfitReturnQueryTask task)
        {
            return _taskRepository.Remove(task.ID);
        }
        /// <summary>
        /// 运行任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SharingProfitReturnQueryTask task, CancellationTokenSource token)
        {
            try
            {
                var shareReturnOrder = await _sharingProfitReturnOrderRep.GetAsync(task.ID);

                if (shareReturnOrder == null)
                {
                    task.ErrMsg = "分账回退单为空";
                    await IncremTaskCount(task);
                    return true;
                }

                var provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services,task.Channel);
                //如果此方法返回true，表示该任务可以终结
                if (await provider.ProcessReturnOrderShareData(shareReturnOrder))
                {
                    return true;
                }
                //如果此方法返回true，并不表示回退请求成功，而是表示该任务可以终结
                if (await provider.OrderSharingReturnQuery(shareReturnOrder))
                {
                    //3秒以后执行
                    task.Interval = 3;
                    task.ErrMsg = "分账回退成功";
                    await SetNextExeTime(task);
                    return false;
                }
                task.ErrMsg = "分账回退处理中";
                await IncremTaskCount(task);
                return false;
            }
            catch (Exception ex)
            {
                var mcEx = ex as McPayException;
                if (mcEx != null)
                {
                    task.ErrMsg = mcEx.Message;
                    if (mcEx.Code == (int)ResponseCode.RetryShareReturning)
                    {
                        //重新生成分账回退任务
                        await _sharingProfitReturnTaskRep.InsertAsync(new SharingProfitReturnTask()
                        {
                            MallId = task.MallId,
                            NextExeTime = DateTime.Now.AddSeconds(5),
                            Channel = task.Channel,
                            Interval = 15,
                            RetryCount = 0,
                            ID = task.ID
                        });
                        task.ErrMsg = "分账回退失败，重新生成分账回退任务";
                        await IncremTaskCount(task);
                        return true;
                    }
                    else
                    {
                        task.ErrMsg = ex.Message;
                        await IncremTaskCount(task);
                        return false;
                    }
                }
                else
                {
                    task.ErrMsg = ex.Message;
                    await IncremTaskCount(task);
                    _log.Error($"分账回退异常,分账单号：{task.ID},{ex}");
                    return false;
                }
            }
        }

        protected override Task UnLockTask(SharingProfitReturnQueryTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        /// <summary>
        /// 设置下次执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task SetNextExeTime(SharingProfitReturnQueryTask task)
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



        private async Task IncremTaskCount(SharingProfitReturnQueryTask task)
        {
            try
            {
                task.Interval *= 2;
                task.RetryCount++;
                if (task.Interval > 3600)
                    task.Interval = 3600;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

    }
}
