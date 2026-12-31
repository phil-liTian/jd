using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 同步商户进件
    /// </summary>
    public interface ISyncShopApplyMentInfoTaskRepository : IMongoRepository<SyncShopApplyMentInfoTask, long>
    {
        Task<List<SyncShopApplyMentInfoTask>> GetWaittingTask(int pageSize, string lastId);

        Task<SyncShopApplyMentInfoTask> GetOneTask(int timeOfLock);
    }
}
