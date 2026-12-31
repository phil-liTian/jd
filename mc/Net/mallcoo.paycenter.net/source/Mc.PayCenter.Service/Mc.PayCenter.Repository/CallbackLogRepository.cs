using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ICallBackLogRepository))]
    public class CallbackLogRepository:PayCenterBaseRepository<CallBackLog,String>,ICallBackLogRepository
    {
    }
}
