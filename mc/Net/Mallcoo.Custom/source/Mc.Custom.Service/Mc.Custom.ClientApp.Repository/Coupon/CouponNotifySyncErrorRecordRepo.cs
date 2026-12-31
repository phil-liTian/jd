using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Enum.JMJT;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class CouponNotifySyncErrorRecordRepo<TEntity> : MLong_CustomRepostory<CouponNotifySyncErrorRecord<TEntity>>
        where TEntity : class
    {
        public CouponNotifySyncErrorRecordRepo() : base(collectionName: "CouponNotifySyncErrorRecord") { }

        public async Task Save(CouponNotifySyncErrorRecord<TEntity> entity)
        {
            if (entity.ID == 0)
            {
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
            else
            {
                await UpdateOneAsync(o => o.ID == entity.ID, Update.Set(o => o.TaskGUID, entity.TaskGUID).Set(o => o.ErrorCode, entity.ErrorCode).Set(o => o.ErrorMessage, entity.ErrorMessage).Set(o => o.LastSyncTime, entity.LastSyncTime).Set(o => o.IsRun, false).Inc(o => o.TryCount, 1));
            }
        }

        public async Task SyncComplate(long id)
        {
            await DeleteOneAsync(o => o.ID == id);
        }
        /// <summary>
        /// 分页处理 2000条/次
        /// </summary>
        /// <param name="vCodes"></param>
        /// <param name="notifyTypes"></param>
        /// <returns></returns>
        public async Task SyncComplateManyByVCode(long mallId, List<string> vCodes, List<Enum.Coupon.CouponNotifyType> notifyTypes)
        {
            var filter = Filter.And(Filter.Eq(o => o.MallID, mallId), Filter.In(o => o.NotifyType, notifyTypes.Select(o => o.Description())));
            for (int i = 0; i < vCodes.Count; i += 2000)
            {
                var _filter = Filter.And(filter, Filter.In(o => o.VCode, vCodes));
                await DeleteManyAsync(_filter);
            }
        }

        public async Task<CouponNotifySyncErrorRecord<TEntity>> LockFirstItemByMallId(long mallId, string notifyType, string guid, DateTime time)
        {
            return await FindOneAndUpdateAsync(Filter.Where(o => o.MallID == mallId && o.NotifyType == notifyType && o.IsRun == false && o.LastSyncTime < time), Update.Set(o => o.IsRun, true).Set(o => o.TaskGUID, guid), sort: Sort.Ascending(o => o.LastSyncTime));
        }

        public async Task<CouponNotifySyncErrorRecord<TEntity>> LockFirstStuckItemByMallId(long mallId, string notifyType, string guid, DateTime time)
        {
            return await FindOneAndUpdateAsync(Filter.Where(o => o.MallID == mallId && o.NotifyType == notifyType && o.IsRun == true && o.LastSyncTime < time), Update.Set(o => o.IsRun, true).Set(o => o.TaskGUID, guid), sort: Sort.Ascending(o => o.LastSyncTime));
        }

        public async Task<Tuple<List<CouponNotifySyncErrorRecord<TEntity>>, long>> GetReTryList(int pageIndex, int pageSize, long mallId = 0, int tryCount = 3, int syncIntervalSecond = 5)
        {
            DateTime lastSyncTime = DateTime.Now.AddSeconds(0 - syncIntervalSecond);
            if (mallId > 0)
            {
                return await TupleList(Filter.And(Filter.Eq(o => o.MallID, mallId), Filter.Lt(o => o.LastSyncTime, lastSyncTime)), pageIndex: pageIndex, pageSize: pageSize);
            }
            else
            {
                var filter = Filter.Or(Filter.Exists(o => o.TryCount, false), Filter.And(Filter.Exists(o => o.TryCount, true), Filter.Lt(o => o.TryCount, tryCount)));
                filter = Filter.And(filter, Filter.Lt(o => o.LastSyncTime, lastSyncTime));
                return await TupleList(filter, pageIndex: pageIndex, pageSize: pageSize);
            }
        }
    }
}

