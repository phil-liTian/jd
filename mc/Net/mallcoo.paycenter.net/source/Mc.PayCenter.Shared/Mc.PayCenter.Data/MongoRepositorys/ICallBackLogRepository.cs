using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Logs;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ICallBackLogRepository:IMongoRepository<CallBackLog,string>
    {
    }
}
