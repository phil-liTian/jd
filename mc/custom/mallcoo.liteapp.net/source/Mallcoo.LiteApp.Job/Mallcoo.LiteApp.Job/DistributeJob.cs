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
        static Log _log = new Log("DistributeJob");
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
                string lockKey = this.GetType().FullName;
                _log.Info(lockKey+"开始执行");
                using (var distributeLock = distributedCache.DistributedLock("LiteAppJob:liteAppJobLock" + lockKey, 100000))
                {
                    if (distributeLock.GetLockResult())
                    {
                        await this.DistributeExecute(context);
                    }
                }
            }
            catch (Exception ex)
            {

                _log.Info(ex.Message);
            }

        }

        public abstract Task DistributeExecute(IJobExecutionContext context);
    }

}
