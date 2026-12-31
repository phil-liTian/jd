using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IWxPayPlatformCertUpdateTaskRepsitory : IMongoRepository<WxPayPlatformCertUpdateTask, long>
    {
        Task<WxPayPlatformCertUpdateTask> GetOneJob(int timeOfLock);
    }
}
