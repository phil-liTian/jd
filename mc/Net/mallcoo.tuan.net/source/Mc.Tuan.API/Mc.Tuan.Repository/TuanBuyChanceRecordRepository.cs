using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanBuyChanceRecordRepository))]
    public class TuanBuyChanceRecordRepository : BaseRepository_Mongo<TuanBuyChanceRecord, string>, ITuanBuyChanceRecordRepository
    {
        class TuanBuyChanceRecordRepositorySync : BaseSyncRepository<TuanBuyChanceRecord, string>
        {
            public TuanBuyChanceRecord GetTuanBuyChanceRecordSync(long mallId, long  activityId,long userId)
            {
                if (mallId < 0 || activityId <= 0 || userId<=0)
                    return null;
                var filter = Filter.Eq(t => t.MallId, mallId)
                    & Filter.Eq(t => t.UserId, userId)
                    & Filter.Eq(t => t.ActivityId, activityId);
                return base.Get(filter);
            }
            /// <summary>
            /// 同步更新购买机会
            /// </summary>
            /// <param name="record"></param>
            /// <param name="count"></param>
            /// <returns></returns>
            public bool UpdateBuyChanceRecordSync(TuanBuyChanceRecord record, int count)
            {
                var filter = Filter.Eq(t => t.MallId, record.MallId)
                              & Filter.Eq(t => t.UserId, record.UserId)
                              & Filter.Eq(t => t.ActivityId, record.ActivityId);
                var update = Update.Set(nameof(TuanBuyChanceRecord.MallId), record.MallId)
                    .Set(nameof(TuanBuyChanceRecord.ActivityId), record.ActivityId)
                    .Set(nameof(TuanBuyChanceRecord.UserId), record.UserId)
                    .Inc(nameof(TuanBuyChanceRecord.TotalCount), count)
                    .Set(nameof(TuanBuyChanceRecord.CreateTime), record.CreateTime)
                    .Set(nameof(TuanBuyChanceRecord.UpdateTime), record.UpdateTime);
                return base.FindOneAndUpdate(filter, update, true) != null;
            }
        }

        TuanBuyChanceRecordRepositorySync _syncRepository = null;
        TuanBuyChanceRecordRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new TuanBuyChanceRecordRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }


        #region 同步方法

        /// <summary>
        /// 同步获取用户购买记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public TuanBuyChanceRecord GetTuanBuyChanceRecordSync(long mallId, long activityId, long userId)
        {
            return SyncRepository.GetTuanBuyChanceRecordSync(mallId, activityId, userId);
        }

        /// <summary>
        /// 同步更新购买记录
        /// </summary>
        /// <param name="record"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public bool UpdateBuyChanceRecordSync(TuanBuyChanceRecord record, int count)
        {
            return SyncRepository.UpdateBuyChanceRecordSync(record, count);
        }

        #endregion

        /// <summary>
        /// 异步获取用户购买机会记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<TuanBuyChanceRecord> GetTuanBuyChanceRecord(long mallId, long userId, long activityId)
        {
            var filter = Filter.Eq(t => t.MallId, mallId)
                  & Filter.Eq(t => t.UserId, userId)
                  & Filter.Eq(t => t.ActivityId, activityId);
            return await base.GetAsync(filter);
        }


        /// <summary>
        /// 更新记录
        /// </summary>
        /// <param name="record"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public Task UpdateBuyChanceRecord(TuanBuyChanceRecord record, int count)
        {
            var filter = Filter.Eq(t => t.MallId, record.MallId)
                             & Filter.Eq(t => t.UserId, record.UserId)
                             & Filter.Eq(t => t.ActivityId, record.ActivityId);
            var update = Update.Set(nameof(TuanBuyChanceRecord.MallId), record.MallId)
                .Set(nameof(TuanBuyChanceRecord.ActivityId), record.ActivityId)
                .Set(nameof(TuanBuyChanceRecord.UserId), record.UserId)
                .Inc(nameof(TuanBuyChanceRecord.TotalCount), count)
                .Set(nameof(TuanBuyChanceRecord.CreateTime), record.CreateTime)
                .Set(nameof(TuanBuyChanceRecord.UpdateTime), record.UpdateTime);
            return base.FindOneAndUpdateAsync(filter, update, true);
        }
    }
}
