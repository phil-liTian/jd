using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 资金账单单次获取任务仓储
    /// </summary>
    [DependencyIoc(typeof(IFundBillSingleGainTaskRepository))]
    public class FundBillSingleGainTaskRepository : PayCenterBaseRepository<FundBillSingleGainTask, long>, IFundBillSingleGainTaskRepository
    {
        /// <summary>
        /// 获取单挑数据
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        public async Task<FundBillSingleGainTask> GetOneTask(int secons)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(secons);
            var filter = Filter.Lte(nameof(FundBillSingleGainTask.NextExeTime), DateTime.Now);

            filter = Filter.And(filter, Filter.Or(
               Filter.Eq(nameof(FundBillSingleGainTask.Locked), false),
                   Filter.Lte(nameof(FundBillSingleGainTask.LockedTime), now),
                   Filter.Eq<bool?>(nameof(FundBillSingleGainTask.Locked), null),
                   Filter.Eq<DateTime?>(nameof(FundBillSingleGainTask.LockedTime), null)
                   ));
            var update = Update.Set(nameof(FundBillSingleGainTask.LockedTime), lockTime)
                .Set(nameof(FundBillSingleGainTask.NextExeTime), lockTime)
                .Set(nameof(FundBillSingleGainTask.Locked), true);
            var sort = Sort.Ascending(nameof(FundBillSingleGainTask.LockedTime));
            return await FindOneAndUpdateAsync(filter, update, false, sort);
        }
    }
}
