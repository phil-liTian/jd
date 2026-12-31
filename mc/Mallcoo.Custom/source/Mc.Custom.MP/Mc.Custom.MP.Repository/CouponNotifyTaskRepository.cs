using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class CouponNotifyTaskRepository<TEntity> : CustomBaseRepository_Mongo<CouponNotifyTask<TEntity>, long>
    {
        public CouponNotifyTaskRepository() : base(collectionName: "CouponNotifyTask")
        {

        }
        public async Task<List<CouponNotifyTask<TEntity>>> GetTaskListAsync(int num)
        {
            var list = await GetListAsync(limit: num);
            if (list != null)
            {
                return list;
            }
            return null;
        }

        public async Task RemoveTaskList(IEnumerable<long> ids)
        {
            await DeleteManyAsync(o => ids.Contains(o.ID));
        }

        public async Task SaveNewTask(CouponNotifyTask<TEntity> entity)
        {
            await InsertAsync(entity);
        }
        public async Task SaveNewTaskList(IEnumerable<CouponNotifyTask<TEntity>> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                await InsertAsync(item);
            }
        }

        public async Task SaveNewTaskList<T>(IEnumerable<CouponNotifyTask<TEntity>> entitys)
        {
            //await InsertBatchAsync(entitys);
            foreach (var item in entitys)
            {
                await InsertAsync(item);
            }
        }
    }
}
