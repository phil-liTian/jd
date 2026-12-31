using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 资金出境余额查询仓储
    /// </summary>
    [DependencyIoc(typeof(IFundOverseaAmountQueryTaskRepository))]
    public class FundOverseaAmountQueryTaskRepository : PayCenterBaseRepository<FundOverseaAmountQueryTask, string>, IFundOverseaAmountQueryTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<FundOverseaAmountQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(FundOverseaAmountQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(FundOverseaAmountQueryTask.Locked), false),
                Filter.Lte(nameof(FundOverseaAmountQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(FundOverseaAmountQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(FundOverseaAmountQueryTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(FundOverseaAmountQueryTask.LockedTime), lockTime).Set(nameof(FundOverseaAmountQueryTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
