using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ICurrentNotifyConfigRepository))]
    public class CurrentNotifyConfigRepository: PayCenterBaseRepository<CurrentNotifyConfig,string>,ICurrentNotifyConfigRepository
    {
        public async Task<List<CurrentNotifyConfig>> GetCurrentConfigByIds(IEnumerable<string> ids)
        {
            return await GetListAsync(a => ids.Contains(a.ID));
        }
    }
}
