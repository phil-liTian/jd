using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanMarketRecordRepository))]
    public class TuanMarketRecordRepository : BaseRepository_Mongo<TuanMarketRecord, long>, ITuanMarketRecordRepository
    {

        class TuanMarketRecordRepositorySync : BaseSyncRepository<TuanMarketRecord, long>
        {
            /// <summary>
            /// 同步回滚营销活动中的团购购买数
            /// </summary>
            /// <param name="groupId"></param>
            public void DecreRecordTuanBuyCountSync(long userId, long tuanId, int count,long activityId)
            {
                if (userId <= 0 || tuanId <= 0 || count <= 0|| activityId<=0)
                    return;
                var filter = Filter.And(Filter.Eq(t => t.UserId, userId),Filter.Eq(t => t.ActivityId, activityId),
                    Filter.ElemMatch<PurchaseRecord>(x=>x.TuanList,p=>p.TuanId== tuanId&&p.Count>= count)
                    );              
                var update = Update.Inc("TuanList.$.Count", -count);
                base.UpdateOne(filter, update);
            }
        }

        TuanMarketRecordRepositorySync _syncRepository = null;
        TuanMarketRecordRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new TuanMarketRecordRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }

        /// <summary>
        /// 同步回滚营销活动中的团购购买数
        /// </summary>
        /// <param name="groupId"></param>
        public void DecreRecordTuanBuyCountSync(long userId, long tuanId, int count, long activityId)
        {
            SyncRepository.DecreRecordTuanBuyCountSync(userId,tuanId,count, activityId);
        }

        public async Task<TuanMarketRecord> GetTuanMarkeRecordByActivityId(long mallId, long userId, long activityId)
        {
            var f = Filter.Where(x => x.MallId == mallId
            && x.UserId == userId && x.ActivityId == activityId);
            var reult = await base.GetAsync(filter: f);
            return reult;
        }
        /// <summary>
        /// 增加营销活动中用户团购购买数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<int> AddRecordTuanCountAsync(long id, long tuanId, int count)
        {
            if (id <= 0 || tuanId <= 0 || count <= 0)
                return 0;
            var filter = Filter.And(Filter.Eq(t => t.ID, id), Filter.ElemMatch<PurchaseRecord>(x => x.TuanList, p => p.TuanId == tuanId));     
            var update = Update.Inc("TuanList.$.Count", count);
            var entity = await base.FindOneAndUpdateAsync(filter, update);
            return entity != null ? 1 : 0;
        }

        private async Task<int> DecreRecordTuanInfoAsync(long id, long tuanId, int count)
        {
            if (id <= 0 || tuanId <= 0 || count <= 0)
                return 0;
            var filter = Filter.And(Filter.Eq(t => t.ID, id), Filter.Eq("TuanList.TuanId", tuanId), Filter.Gte("TuanList.Count", count));
            var update = Update.Inc("TuanList.$.Count", -count);
            var entity = await base.FindOneAndUpdateAsync(filter, update);
            return entity != null ? 1 : 0;
        }

        /// <summary>
        /// 新增营销活动用户购买的团购信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<int> AddRecordTuanInfoAsync(long id, long tuanId, int count)
        {
            if (id <= 0 || tuanId <= 0 || count <= 0)
                return 0;

            var tuanInfo = new PurchaseRecord
            {
                TuanId = tuanId,
                Count = count
            };
            var filter = Filter.And(Filter.Eq(t => t.ID, id));
            var update = Update.AddToSet(nameof(TuanMarketRecord.TuanList), tuanInfo);
            var entity = await base.FindOneAndUpdateAsync(filter, update);
            return entity != null ? 1 : 0;
        }
        /// <summary>
        /// 更改营销活动用户购买信息
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task RecordInsertOrUpdateAsync(TuanMarketRecord record)
        {
            if (record.ID > 0)
            {
                await base.UpdateOneAsync(x => x.ID == record.ID, record, true);
            }
            else
            {
                await base.InsertAsync(record, WriteConcern.Acknowledged);
            }
        }
    }
}
