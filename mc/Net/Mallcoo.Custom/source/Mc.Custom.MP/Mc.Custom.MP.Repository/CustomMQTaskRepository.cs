using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class CustomMQTaskRepository : CustomBaseRepository_Mongo<CustomMQTask, long>
    {
        public CustomMQTaskRepository() : base(collectionName: "CustomMQTask")
        {

        }
        public async Task<List<CustomMQTask>> GetTaskListAsync(string type, int num, int status = 0)
        {
            if (await CountAsync(o => o.Type == type && o.Status == status) > 0)
            {
                var list = await GetListAsync(filterExp: o => o.Type == type && o.Status == status, limit: num, sortExp: o => o.ID, sortType: MongoDB.Repository.SortType.Descending);
                if (list != null)
                {
                    return list;

                }
            }
            return null;
        }
        public async Task<List<CustomMQTask>> GetTaskListPageAsync(string type, int pageSize, int pageIndex = 1, int status = 0)
        {
            if (await CountAsync(o => o.Type == type && o.Status == status) > 0)
            {
                var list = await GetListAsync(filterExp: o => o.Type == type && o.Status == status, skip: (pageIndex - 1) * pageSize, limit: pageSize);
                if (list != null)
                {
                    return list;

                }
            }
            return null;
        }

        public async Task RemoveTaskList(IEnumerable<long> ids)
        {
            await DeleteManyAsync(o => ids.Contains(o.ID));
        }
        public async Task RemoveTaskList(int status)
        {
            await DeleteManyAsync(o => o.Status == status);
        }

        public async Task SaveNewTaskAsync(CustomMQTask entity)
        {
            await InsertAsync(entity);
        }
        public async Task SaveNewTaskListAsync(IEnumerable<CustomMQTask> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                item.Status = 0;
                //await InsertAsync(item);
            }
            await InsertBatchAsync(entitys);
        }

        public async Task SaveNewTaskList(IEnumerable<CustomMQTask> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                item.Status = 0;
                //await InsertAsync(item);
            }
            await InsertBatchAsync(entitys);
        }
    }
}
