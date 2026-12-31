using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class CouponNotifyTaskRepo<TEntity> : CustomBaseRepository_Mongo<CouponNotifyTask<TEntity>, long>
    {
        public CouponNotifyTaskRepo() : base(collectionName: "CouponNotifyTask")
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
