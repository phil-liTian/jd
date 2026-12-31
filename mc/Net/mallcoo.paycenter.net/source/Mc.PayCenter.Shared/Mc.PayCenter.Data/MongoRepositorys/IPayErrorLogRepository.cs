using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayErrorLogRepository:IMongoRepository<PayErrorLog,string>
    {
    }
}
