using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IWxNosecRePayTaskRepository:IMongoRepository<WxNosecRePayTask,string>
    {
        Task<WxNosecRePayTask> GetOne(int seconds);
    }
}
