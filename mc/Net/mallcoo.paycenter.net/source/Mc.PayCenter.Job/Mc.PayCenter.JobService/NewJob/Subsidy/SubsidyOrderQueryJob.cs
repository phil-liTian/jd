using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Repository.Mongo.Subsidy;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.JobService.NewJob.Subsidy
{
    /// <summary>
    /// 补差查询任务
    /// </summary>
    [DependencyIoc(typeof(SubsidyOrderQueryJob))]
    public class SubsidyOrderQueryJob : JobBase<SubsidyOrderQueryTask>
    {
        private ISubsidyOrderQueryTaskRepository subsidyOrderQueryTaskRepository;
        private IPayOrderExtendRepository payOrderExtendRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public SubsidyOrderQueryJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            services = _services;
            subsidyOrderQueryTaskRepository = ObjectFactory.GetInstance<ISubsidyOrderQueryTaskRepository>(_services);
            payOrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
        }

        protected override async Task<SubsidyOrderQueryTask> GetJobTask(int secons)
        {
            //return null;
            return await subsidyOrderQueryTaskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(SubsidyOrderQueryTask task)
        {
            await subsidyOrderQueryTaskRepository.Remove(task.ID);
        }

        /// <summary>
        /// 执行单支付单的补差任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task<bool> RunTask(SubsidyOrderQueryTask task, CancellationTokenSource token)
        {
            if (task.RetryCount > 20)
            {
                task.ErrMsg = "超过最大重试次数";
                await IncremTaskCount(task);
                return true;
            }
            try
            {
                //补差查询目前 仅支持通联支付场景
                var provider = ObjectFactory.GetInstance<ICombineSubsidyProvider>(services, (int)task.SharingChannel);
                return await provider.SubsidyQuery(task);
            }
            catch (Exception ex)
            {
                _log.Error($"补差查询任务，ID：{task.ID},错误：{ex.Message}", ex);
                task.ErrMsg = ex.Message;
                await IncremTaskCount(task);
                return false;
            }
        }

        private async Task IncremTaskCount(SubsidyOrderQueryTask task)
        {
            try
            {
                task.Interval *= 2;
                task.RetryCount++;
                if (task.Interval > 3600)
                    task.Interval = 3600;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await subsidyOrderQueryTaskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        protected override async Task UnLockTask(SubsidyOrderQueryTask task)
        {
            task.Locked = false;
            await subsidyOrderQueryTaskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
