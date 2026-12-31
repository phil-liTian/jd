using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{

    /// <summary>
    /// 创建资金出境单任务
    /// </summary>
    [DependencyIoc(typeof(IFundOverseaOrderApplyTaskRepository))]
    public class FundOverseaOrderApplyTaskRepository : PayCenterBaseRepository<FundOverseaOrderApplyTask, string>, IFundOverseaOrderApplyTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<FundOverseaOrderApplyTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(FundOverseaOrderApplyTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(FundOverseaOrderApplyTask.Locked), false),
                Filter.Lte(nameof(FundOverseaOrderApplyTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(FundOverseaOrderApplyTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(FundOverseaOrderApplyTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(FundOverseaOrderApplyTask.LockedTime), lockTime).Set(nameof(FundOverseaOrderApplyTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
