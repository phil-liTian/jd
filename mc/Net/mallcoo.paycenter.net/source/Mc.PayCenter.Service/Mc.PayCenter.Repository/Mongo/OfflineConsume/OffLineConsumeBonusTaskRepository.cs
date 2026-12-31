using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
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
    /// 线下消费积分任务仓储
    /// </summary>
    [DependencyIoc(typeof(IOffLineConsumeBonusTaskRepository))]
    public class OffLineConsumeBonusTaskRepository : PayCenterBaseRepository<OffLineConsumeBonusTask, long>, IOffLineConsumeBonusTaskRepository
    {
        public Task<List<OffLineConsumeBonusTask>> GetWattingTask(int pageSize, string lastId)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.Gt(nameof(OffLineConsumeBonusTask), lastId);
            filter = Filter.And(filter, Filter.Lt(nameof(OffLineConsumeBonusTask.NextExtTime), DateTime.Now));
            filter = Filter.And(filter, Filter.Gt(nameof(OffLineConsumeBonusTask.NextExtTime), DateTime.Now.AddHours(-1)));
            filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeBonusTask.State), NotifyState.Watting));
            var sort = Sort.Ascending(nameof(OffLineConsumeBonusTask.ID));
            return GetListAsync(filter, null, sort, pageSize);
        }

        public Task<OffLineConsumeBonusTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(OffLineConsumeBonusTask.NextExtTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(OffLineConsumeBonusTask.Locked), false),
                Filter.Lte(nameof(OffLineConsumeBonusTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(OffLineConsumeBonusTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(OffLineConsumeBonusTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(OffLineConsumeBonusTask.LockedTime), lockTime).Set(nameof(OffLineConsumeBonusTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 根据交易单号获取其余task
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<OffLineConsumeBonusTask> GetOtherJobByTradeNo(string tradeNo, long id)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(OffLineConsumeBonusTask.TradeNo), tradeNo),
                Filter.Ne(nameof(OffLineConsumeBonusTask.ID), id),
                Filter.Eq(nameof(OffLineConsumeBonusTask.State), NotifyState.Watting)
                );
            var update = Update.Set(nameof(OffLineConsumeBonusTask.State), NotifyState.RepeatData);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
