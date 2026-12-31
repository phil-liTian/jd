using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Cache;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Job
{
    /**
  * 分布式人物Job
  */
    public abstract class DistributeJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
            string lockKey = this.GetType().FullName;
            using (var distributeLock = distributedCache.DistributedLock("LiteAppJob:liteAppJobLock" + lockKey, 100000))
            {
                if (distributeLock.GetLockResult())
                {
                    await this.DistributeExecute(context);
                }
            }
        }

        public abstract Task DistributeExecute(IJobExecutionContext context);
    }

}
