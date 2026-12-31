using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Mc.Tuan.Job;

/**
 * 分布式任务基类
 */
public abstract class DistributeJob : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        string lockKey = this.GetType().FullName;
        using (var distributeLock = distributedCache.DistributedLock("tuanJobLock" + lockKey, 10000))
        {
            if (distributeLock.GetLockResult())
            {
                await this.DistributeExecute(context);
            }
        }
    }

    public abstract Task DistributeExecute(IJobExecutionContext context);
}