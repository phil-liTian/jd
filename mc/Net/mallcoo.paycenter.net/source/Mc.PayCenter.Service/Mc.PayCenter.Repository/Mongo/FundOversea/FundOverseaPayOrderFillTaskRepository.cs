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
    /// 资金出境订单填充任务仓储
    /// </summary>
    [DependencyIoc(typeof(IFundOverseaPayOrderFillTaskRepository))]
    public class FundOverseaPayOrderFillTaskRepository : PayCenterBaseRepository<FundOverseaPayOrderFillTask, string>, IFundOverseaPayOrderFillTaskRepository
    {
        public Task<FundOverseaPayOrderFillTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(FundOverseaPayOrderFillTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(FundOverseaPayOrderFillTask.Locked), false),
                Filter.Lte(nameof(FundOverseaPayOrderFillTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(FundOverseaPayOrderFillTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(FundOverseaPayOrderFillTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(FundOverseaPayOrderFillTask.LockedTime), lockTime).Set(nameof(FundOverseaPayOrderFillTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
