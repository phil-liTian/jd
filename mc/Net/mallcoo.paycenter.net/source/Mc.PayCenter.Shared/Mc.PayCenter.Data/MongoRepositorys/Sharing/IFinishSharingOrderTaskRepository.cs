using Mc.PayCenter.Entity.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data
{
    public interface IFinishSharingOrderTaskRepository : IMongoRepository<FinishSharingOrderTask, string>
    {
        Task Add(FinishSharingOrderTask task);

        Task<FinishSharingOrderTask> GetOneTask(int secons);
    }
}
