using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IConsumeBonusTaskRepository))]
    public class ConsumeBonusTaskRepository:PayCenterBaseRepository<ConsumeBonusTask,String>,IConsumeBonusTaskRepository
    {
        public Task<List<ConsumeBonusTask>> GetWattingTask(int pageSize, string lastId)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.Gt(nameof(ConsumeBonusTask), lastId);
            filter = Filter.And(filter, Filter.Lt(nameof(ConsumeBonusTask.NextExtTime), DateTime.Now));
            filter = Filter.And(filter, Filter.Gt(nameof(ConsumeBonusTask.NextExtTime), DateTime.Now.AddHours(-1)));
            filter = Filter.And(filter, Filter.Eq(nameof(ConsumeBonusTask.State), NotifyState.Watting));
            var sort = Sort.Ascending(nameof(ConsumeBonusTask.ID));
            return GetListAsync(filter, null, sort, pageSize);
        }

        public Task<ConsumeBonusTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(ConsumeBonusTask.NextExtTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(ConsumeBonusTask.Locked), false),
                Filter.Lte(nameof(ConsumeBonusTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(ConsumeBonusTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(ConsumeBonusTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(ConsumeBonusTask.LockedTime), lockTime).Set(nameof(ConsumeBonusTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 根据交易单号获取其余task
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<ConsumeBonusTask> GetOtherJobByTradeNo(string tradeNo, string id)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(ConsumeBonusTask.TradeNo), tradeNo),
                Filter.Ne(nameof(ConsumeBonusTask.ID), id),
                Filter.Eq(nameof(ConsumeBonusTask.State), NotifyState.Watting)
                );
            var update = Update.Set(nameof(ConsumeBonusTask.State), NotifyState.RepeatData);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
