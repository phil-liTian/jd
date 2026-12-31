using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ICombineOrderCloseTaskRepository : IMongoRepository<CombineOrderCloseTask, String>
    {
        Task<List<CombineOrderCloseTask>> GetTask(int limit, string lastid);
        Task RemoveMany(IEnumerable<string> ids);
        /// <summary>
        /// 变更任务执行时间
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task UpdateTaskRunTime(string id);
    }
}
