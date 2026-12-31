using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.GoodsTag;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.Mongo
{
    [DependencyIoc(typeof(IGoodsTagEnjoyFavorRollbackTaskRepository))]
    public class GoodsTagEnjoyFavorRollbackTaskRepository : PayCenterBaseRepository<GoodsTagEnjoyFavorRollbackTask, string>, IGoodsTagEnjoyFavorRollbackTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<GoodsTagEnjoyFavorRollbackTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(GoodsTagEnjoyFavorRollbackTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(GoodsTagEnjoyFavorRollbackTask.Locked), false),
                Filter.Lte(nameof(GoodsTagEnjoyFavorRollbackTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(GoodsTagEnjoyFavorRollbackTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(GoodsTagEnjoyFavorRollbackTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(GoodsTagEnjoyFavorRollbackTask.LockedTime), lockTime)
                    .Set(nameof(GoodsTagEnjoyFavorRollbackTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
