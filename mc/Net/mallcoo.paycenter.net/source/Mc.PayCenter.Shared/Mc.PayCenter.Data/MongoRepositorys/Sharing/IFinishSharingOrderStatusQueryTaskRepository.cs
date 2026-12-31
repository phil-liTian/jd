using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    public interface IFinishSharingOrderStatusQueryTaskRepository : IMongoRepository<FinishSharingOrderStatusQueryTask, string>
    {
        Task<FinishSharingOrderStatusQueryTask> GetOneTask(int secons);
    }
}
