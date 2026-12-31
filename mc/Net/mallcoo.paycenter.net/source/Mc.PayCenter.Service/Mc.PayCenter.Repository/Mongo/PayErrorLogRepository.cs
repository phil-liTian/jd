using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo
{
    [DependencyIoc(typeof(IPayErrorLogRepository))]
    public class PayErrorLogRepository:PayCenterBaseRepository<PayErrorLog,string>,IPayErrorLogRepository
    {
    }
}
