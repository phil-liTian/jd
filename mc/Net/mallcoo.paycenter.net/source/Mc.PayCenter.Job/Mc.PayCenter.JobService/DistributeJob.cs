using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Mc.PayCenter.JobService;

/**
 * 分布式人物Job
 */
public abstract class DistributeJob: IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        string lockKey = this.GetType().FullName;
        using (var distributeLock = distributedCache.DistributedLock("payJobLock" + lockKey, 100000))
        {
            if (distributeLock.GetLockResult())
            {
                await this.DistributeExecute(context);
            }
        }
    }

    public abstract Task DistributeExecute(IJobExecutionContext context);
}