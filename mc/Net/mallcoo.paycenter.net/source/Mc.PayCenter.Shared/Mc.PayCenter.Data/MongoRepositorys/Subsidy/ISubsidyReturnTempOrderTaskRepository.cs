using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ISubsidyReturnTempOrderTaskRepository : IMongoRepository<SubsidyReturnTempOrderTask, String>
    {
        Task<SubsidyReturnTempOrderTask> GetOneTask(int secons);
    }
}
