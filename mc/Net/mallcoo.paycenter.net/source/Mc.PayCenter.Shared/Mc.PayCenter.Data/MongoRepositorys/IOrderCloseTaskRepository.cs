using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IOrderCloseTaskRepository : IMongoRepository<OrderCloseTask,String>
    {
        Task<List<OrderCloseTask>> GetTask(int limit, string lastid);
        Task RemoveMany(IEnumerable<string> ids);
    }
}
