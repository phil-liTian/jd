using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    [DependencyIoc(typeof(ICombineOrderCloseTaskRepository))]
    public class CombineOrderCloseTaskRepository : PayCenterBaseRepository<CombineOrderCloseTask, String>, ICombineOrderCloseTaskRepository
    {
        public Task<List<CombineOrderCloseTask>> GetTask(int limit, string lastid)
        {
            var filter = Filter.Lte(nameof(OrderCloseTask.RunTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastid))
            {
                filter = Filter.And(filter, Filter.Gt(nameof(OrderCloseTask.ID), lastid));
            }

            return GetListAsync(filter, limit: limit);
        }

        public Task RemoveMany(IEnumerable<string> ids)
        {
            var filter = Filter.In(nameof(CombineOrderCloseTask.ID), ids);
            return DeleteManyAsync(filter);
        }

        /// <summary>
        /// 变更任务执行时间
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task UpdateTaskRunTime(string id)
        {
            var filter = Filter.Eq(nameof(CombineOrderCloseTask.ID), id);
            var update = Update.Set(nameof(CombineOrderCloseTask.RunTime), DateTime.Now);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
