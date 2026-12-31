using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.ContactConfig;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ICurrentNotifyConfigRepository:IMongoRepository<CurrentNotifyConfig,String>
    {
        Task<List<CurrentNotifyConfig>> GetCurrentConfigByIds(IEnumerable<string> ids);
    }
}
