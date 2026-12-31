using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Account
{
    /// <summary>
    /// 微信服务商平台证书任务仓储
    /// </summary>
    [DependencyIoc(typeof(IWxServicePlatformCertRenewTaskRepository))]
    public class WxServicePlatformCertRenewTaskRepository : PayCenterBaseRepository<WxServicePlatformCertRenewTask, long>, IWxServicePlatformCertRenewTaskRepository
    {
        public Task<WxServicePlatformCertRenewTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(WxServicePlatformCertRenewTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(WxServicePlatformCertRenewTask.Locked), false),
                Filter.Lte(nameof(WxServicePlatformCertRenewTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(WxServicePlatformCertRenewTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(WxServicePlatformCertRenewTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(WxServicePlatformCertRenewTask.LockedTime), lockTime).Set(nameof(WxServicePlatformCertRenewTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
