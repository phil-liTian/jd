using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys.Subsidy;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.Mongo.Subsidy
{
    /// <summary>
    /// 合单补差拆分检查任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISubsidyCombineCheckOrderTaskRepository))]
    public class SubsidyCombineCheckOrderTaskRepository : PayCenterBaseRepository<SubsidyCombineCheckOrderTask, string>, ISubsidyCombineCheckOrderTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SubsidyCombineCheckOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SubsidyCombineCheckOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SubsidyCombineCheckOrderTask.Locked), false),
                Filter.Lte(nameof(SubsidyCombineCheckOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SubsidyCombineCheckOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SubsidyCombineCheckOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SubsidyCombineCheckOrderTask.LockedTime), lockTime).Set(nameof(SubsidyCombineCheckOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
