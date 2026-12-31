using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(INoSecPayHistoryRepository))]
    public class NoSecPayHistoryRepository : PayCenterBaseRepository<NoSecPayHistory, long>, INoSecPayHistoryRepository
    {

    }
}
