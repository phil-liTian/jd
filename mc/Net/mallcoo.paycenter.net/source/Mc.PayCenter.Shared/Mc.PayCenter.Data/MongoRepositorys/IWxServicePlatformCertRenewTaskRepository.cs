using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 微信服务商平台账号更新任务仓储
    /// </summary>
    public interface IWxServicePlatformCertRenewTaskRepository : IMongoRepository<WxServicePlatformCertRenewTask, long>
    {
        Task<WxServicePlatformCertRenewTask> GetOneJob(int timeOfLock);
    }
}
