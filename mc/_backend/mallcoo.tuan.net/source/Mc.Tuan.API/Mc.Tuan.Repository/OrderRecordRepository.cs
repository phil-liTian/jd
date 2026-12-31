using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IOrderRecordRepository))]
    public class OrderRecordRepository : BaseRepository_Mongo<OrderRecord, long>, IOrderRecordRepository
    {

        class OrderRecordRepositorySync: BaseSyncRepository<OrderRecord, long>
        {
            public bool ExistsSync(long userId, long mallId)
            {
                if (userId <= 0 || mallId <= 0)
                    return false;

                var filter = Filter.Eq(t => t.UserID, userId) & Filter.Eq(t => t.MallID, mallId);
                return base.Exists(filter);
            }
            /// <summary>
            /// 增加
            /// </summary>
            /// <param name="record"></param>
            /// <returns></returns>
            public void AddSync(OrderRecord record)
            {
                record.CreateTime = DateTime.Now;
                record.UpdateTime = DateTime.Now;
                base.Insert(record);
            }

            /// <summary>
            /// 修改提醒状态
            /// </summary>
            /// <param name="userId">用户ID</param>
            /// <param name="mallId">商场ID</param>
            /// <param name="isRemind">是否提醒</param>
            /// <returns></returns>
            public void UpdateRemindStatusSync(long userId, long mallId, bool isRemind)
            {
                var filter = Filter.Eq(t => t.UserID, userId) & Filter.Eq(t => t.MallID, mallId);
                var update = Update.Set(t => t.IsRemaind, isRemind)
                                  .Set(t => t.UpdateTime, DateTime.Now);

                base.UpdateOne(filter, update);
            }
        }

        OrderRecordRepositorySync _syncRepository = null;
        OrderRecordRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new OrderRecordRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }

        /// <summary>
        /// 判断记录是否存在
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<bool> ExistsAsync(long userId, long mallId)
        {
            if (userId <= 0 || mallId <= 0)
                return false;
            
            var filter = Filter.Eq(t => t.UserID, userId) & Filter.Eq(t => t.MallID, mallId);
            return await base.ExistsAsync(filter);
        }

        public bool ExistsSync(long userId, long mallId)
        {
            return SyncRepository.ExistsSync(userId, mallId: mallId);
        }

        /// <summary>
        /// 修改提醒状态
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isRemind">是否提醒</param>
        /// <returns></returns>
        public async Task UpdateRemindStatusAsync(long userId, long mallId, bool isRemind)
        {
            var filter = Filter.Eq(t => t.UserID, userId) & Filter.Eq(t => t.MallID, mallId);
            var update = Update.Set(t => t.IsRemaind, isRemind)
                              .Set(t => t.UpdateTime, DateTime.Now);
            
            await base.UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 修改提醒状态
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isRemind">是否提醒</param>
        /// <returns></returns>
        public void UpdateRemindStatusSync(long userId, long mallId, bool isRemind)
        {
            SyncRepository.UpdateRemindStatusSync(userId: userId, mallId: mallId, isRemind: isRemind);
        }

        #region 是否需要提醒
        /// <summary>
        /// 是否需要提醒
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<bool> GetIsNeedRemaind(long userId, long mallId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userId),
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.IsRemaind, true)
                );
            return await base.ExistsAsync(filter);
        }
        #endregion

        /// <summary>
        /// 增加
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task Add(OrderRecord record)
        {
            record.CreateTime = DateTime.Now;
            record.UpdateTime = DateTime.Now;
            await base.InsertAsync(record);
        }

        public void AddSync(OrderRecord record)
        {
            SyncRepository.AddSync(record);
        }
    }
}
