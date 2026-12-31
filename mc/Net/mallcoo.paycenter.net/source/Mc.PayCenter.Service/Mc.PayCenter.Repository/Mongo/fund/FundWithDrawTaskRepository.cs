using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.fund
{
    [DependencyIoc(typeof(IFundWithDrawTaskRepository))]
    public class FundWithDrawTaskRepository : PayCenterBaseRepository<FundWithDrawTask, string>, IFundWithDrawTaskRepository
    {
        public async Task Add(FundWithDrawTask task)
        {
            await this.InsertAsync(task);
        }

        /// <summary>
        /// 根据时间倒叙取任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<FundWithDrawTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(FundWithDrawTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(FundWithDrawTask.Locked), false),
                Filter.Lte(nameof(FundWithDrawTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(FundWithDrawTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(FundWithDrawTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(FundWithDrawTask.LockedTime), lockTime)
                .Set(nameof(FundWithDrawTask.Locked), true)
                .Set(nameof(FundWithDrawTask.NextExeTime), lockTime);//锁住时间
            var sort = Sort.Ascending(nameof(FundWithDrawTask.NextExeTime));
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
