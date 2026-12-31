using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.FundOversea
{
    /// <summary>
    /// 创建资金出境单任务
    /// </summary>
    [DependencyIoc(typeof(ICreateFundOverseaOrderTaskRepository))]
    public class CreateFundOverseaOrderTaskRepository : PayCenterBaseRepository<FundOverseaOrderCreateTask, string>, ICreateFundOverseaOrderTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<FundOverseaOrderCreateTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(FundOverseaOrderCreateTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(FundOverseaOrderCreateTask.Locked), false),
                Filter.Lte(nameof(FundOverseaOrderCreateTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(FundOverseaOrderCreateTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(FundOverseaOrderCreateTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(FundOverseaOrderCreateTask.LockedTime), lockTime).Set(nameof(FundOverseaOrderCreateTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
