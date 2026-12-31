using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(INotifyConfigRepository))]
    public class NotifyConfigRepository: PayCenterBaseRepository<NotifyConfig,String>,INotifyConfigRepository
    {
        public async Task<List<NotifyConfig>> GetConfigByMallIds(IEnumerable<long> mallIds)
        {
            return await GetListAsync(a => mallIds.Contains(a.MallId)&&a.NotifyEvent==NotifyEvent.MaunalRefund);
        }
    }
}
