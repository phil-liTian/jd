using Mc.Invite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MP.Repository
{
    public class MQTaskRepository<TEntity> : BaseRepository.Mongo.CustomBaseRepository_Mongo<MQTask<TEntity>, long>
    {
        public MQTaskRepository() : base(collectionName: "CustomMQTask")
        {

        }
        public async Task<List<MQTask<TEntity>>> GetTaskListAsync(string type, int num, int status = 0)
        {
            if (await CountAsync(o => o.Type == type && o.Status == status) > 0)
            {
                var list = await GetListAsync(filterExp: o => o.Type == type && o.Status == status, limit: num);
                if (list != null)
                {
                    return list;

                }
            }
            return null;
        }
        public async Task<List<MQTask<TEntity>>> GetTaskListPageAsync(string type, int pageSize, int pageIndex = 1, int status = 0)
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

        public async Task SaveNewTask(MQTask<TEntity> entity)
        {
            await InsertAsync(entity);
        }
        public async Task SaveNewTaskList(IEnumerable<MQTask<TEntity>> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                item.Status = 0;
                await InsertAsync(item);
            }
        }

        public async Task SaveNewTaskList<T>(IEnumerable<MQTask<TEntity>> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                item.Status = 0;
                await InsertAsync(item);
            }
        }
    }
}
