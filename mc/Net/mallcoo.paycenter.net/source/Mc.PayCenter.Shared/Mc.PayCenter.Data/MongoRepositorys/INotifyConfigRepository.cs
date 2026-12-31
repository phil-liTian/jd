using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.ContactConfig;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface INotifyConfigRepository:IMongoRepository<NotifyConfig,String>
    {
        Task<List<NotifyConfig>> GetConfigByMallIds(IEnumerable<long> mallIds);
    }
}
