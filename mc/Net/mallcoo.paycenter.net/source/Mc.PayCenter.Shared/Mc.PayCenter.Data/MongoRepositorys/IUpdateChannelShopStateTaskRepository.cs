using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IUpdateChannelShopStateTaskRepository : IMongoRepository<UpdateChannelShopStateTask, long>
    {
        Task<List<UpdateChannelShopStateTask>> GetPreTasks(int limit);

        Task ExecuteInsertOrUpdateAsync(UpdateChannelShopStateTask stateTask, ExecuteRecord executeRecord, bool isUpsert = true);
    }
}
