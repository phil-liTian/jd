using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAppNotifyTaskRepository))]
    public class AppNotifyTaskRepository : PayCenterBaseRepository<AppNotifyTaskModel, String>, IAppNotifyTaskRepository
    {
        public async Task<List<AppNotifyTaskModel>> GetWaitingTask(int pageSize, string lastId)
        {
            var filter = Filter.Eq(nameof(AppNotifyTaskModel.State), NotifyState.Watting);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(Filter.Gt(nameof(AppNotifyTaskModel.ID), lastId), filter);
            filter = Filter.And(
                Filter.Lt(nameof(AppRefundNotifyTaskModel.NextNotifyTime), DateTime.Now),
                filter);
            filter = Filter.And(filter, Filter.Gt(nameof(AppRefundNotifyTaskModel.NextNotifyTime), DateTime.Now.AddHours(-1)));
            var sort = Sort.Ascending(nameof(AppNotifyTaskModel.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<AppNotifyTaskModel> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(AppNotifyTaskModel.NextNotifyTime), DateTime.Now);

            //update  改为获取正常状态的任务，OutOfRetryCount超过重试次数的不再处理
            NotifyState[] notifyStateList = new NotifyState[] { NotifyState.Watting, NotifyState.Success, NotifyState.RepeatData };
            filter = Filter.And(Filter.In(nameof(AppNotifyTaskModel.State), notifyStateList),filter);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(AppNotifyTaskModel.Locked), false),
                Filter.Lte(nameof(AppNotifyTaskModel.LockedTime), now),
                Filter.Eq<bool?>(nameof(AppNotifyTaskModel.Locked), null),
                Filter.Eq<DateTime?>(nameof(AppNotifyTaskModel.LockedTime), null)
                ));
            var update = Update.Set(nameof(AppNotifyTaskModel.LockedTime), lockTime).Set(nameof(AppNotifyTaskModel.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 批量查询任务列表
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<AppNotifyTaskModel>> GetBatchListAsync(int limit = 1000)
        {
            var now = DateTime.Now;

            // TODO: 增加异步任务状态筛选
            var filter = Filter.Lte(nameof(AppNotifyTaskModel.NextNotifyTime), DateTime.Now.AddSeconds(-2));
            //允许查询的通知状态列表
            var notifyStateList = new NotifyState[] { NotifyState.Watting, NotifyState.Success };
            filter = Filter.And(
               Filter.In(nameof(AppNotifyTaskModel.State), notifyStateList),
              filter);
            filter = Filter.And(filter, Filter.Ne(nameof(AppNotifyTaskModel.Locked), true));
            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.NextNotifyTime),
                readPreference: ReadPreference.PrimaryPreferred,
                limit: limit, skip: 0);
            return list;
        }


        public async Task EnqueueFailAsync(List<string> ids) => await EnqueueAsync(ids, false);

        public async Task EnqueueSuccessAsync(List<string> ids) => await EnqueueAsync(ids, true);

        private async Task EnqueueAsync(List<string> ids, bool isLocked)
        {
            // TODO: 增加异步任务状态变更
            await UpdateManyAsync(x => ids.Contains(x.ID), Update
                .Set(x => x.Locked, isLocked)
                .Set(x => x.LockedTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 获取一条记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<AppNotifyTaskModel> DequeueTaskAsync(string id)
        {
            return await FindOneAndUpdateAsync(x => x.ID == id, Update
                .Inc(x => x.RetryCount, 1)
                .Set(x => x.Locked, true)
                .Set(x => x.LockedTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 释放一条记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task UnDequeueTaskAsync(string id)
        {
            await FindOneAndUpdateAsync(t => t.ID == id && t.State == NotifyState.Processing, Update
                        .Set(t => t.State, NotifyState.Watting)
                        .Set(t => t.LockedTime, DateTime.Now),
                        writeConcern: WriteConcern.Acknowledged);
        }
    }
}
