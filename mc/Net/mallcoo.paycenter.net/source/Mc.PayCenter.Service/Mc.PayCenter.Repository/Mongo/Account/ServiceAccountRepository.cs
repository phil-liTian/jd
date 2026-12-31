using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Account
{
    [DependencyIoc(typeof(IServiceAccountRepository))]
    public class ServiceAccountRepository : PayCenterBaseRepository<ServiceAccount, long>, IServiceAccountRepository
    {


    }
}
