using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{

    [DependencyIoc(typeof(IWxNoSecPayRecordExtRepository))]
    public class WxNoSecPayRecordExtRepository : PayCenterBaseRepository<WxNoSecPayRecordExt, long>, IWxNoSecPayRecordExtRepository
    {

    }
}
