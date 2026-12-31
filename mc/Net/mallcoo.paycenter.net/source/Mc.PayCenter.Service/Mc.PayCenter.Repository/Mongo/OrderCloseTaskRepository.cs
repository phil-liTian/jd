using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo
{
    [DependencyIoc(typeof(IOrderCloseTaskRepository))]
    public class OrderCloseTaskRepository:PayCenterBaseRepository<OrderCloseTask,String>,IOrderCloseTaskRepository
    {
        public Task<List<OrderCloseTask>> GetTask(int limit, string lastid)
        {
            var filter = Filter.Lte(nameof(OrderCloseTask.RunTime),DateTime.Now);
            if (!string.IsNullOrEmpty(lastid))
            {
                filter = Filter.And(filter,Filter.Gt(nameof(OrderCloseTask.ID), lastid));
            }
            
            return GetListAsync(filter, limit: limit);
        }

        public Task RemoveMany(IEnumerable<string> ids)
        {
            var filter = Filter.In(nameof(OrderCloseTask.ID), ids);
            return DeleteManyAsync(filter);
        }
    }
}
