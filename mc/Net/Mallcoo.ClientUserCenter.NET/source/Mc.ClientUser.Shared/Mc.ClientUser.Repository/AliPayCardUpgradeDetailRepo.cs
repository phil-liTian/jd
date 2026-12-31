using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class AliPayCardUpgradeDetailRepo : ClientUserBaseRepository_Mongo<AliPayCardUpgradeDetail, long>
    {
        public Task<List<AliPayCardUpgradeDetail>> GetPendingAsync(List<long> taskIds, int limit)
        {
            return GetListAsync(
                t => taskIds.Contains(t.TaskID)
                    && t.Status == (int)AliPayCardUpgradeDetailStatus.Pending
                    && t.LockState == 0,
                null,
                t => t.ID,
                SortType.Ascending,
                limit,
                0,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        public Task<List<AliPayCardUpgradeDetail>> QueryFailedPageAsync(long taskId, int pageIndex, int pageSize)
        {
            var skip = (Math.Max(pageIndex, 1) - 1) * pageSize;
            return GetListAsync(
                t => t.TaskID == taskId && t.Status == (int)AliPayCardUpgradeDetailStatus.Failed,
                null,
                t => t.ID,
                SortType.Ascending,
                pageSize,
                skip);
        }

        public Task<List<AliPayCardUpgradeDetail>> QueryLockedPageAsync(long taskId, int pageIndex, int pageSize)
        {
            var skip = (Math.Max(pageIndex, 1) - 1) * pageSize;
            return GetListAsync(
                t => t.TaskID == taskId && t.Status == (int)AliPayCardUpgradeDetailStatus.Locked,
                null,
                t => t.ID,
                SortType.Ascending,
                pageSize,
                skip);
        }

        public Task<long> CountInflightAsync(long taskId)
        {
            return CountAsync(t => t.TaskID == taskId
                && (t.Status == (int)AliPayCardUpgradeDetailStatus.Pending || t.Status == (int)AliPayCardUpgradeDetailStatus.Locked),
                readPreference: ReadPreference.PrimaryPreferred);
        }

        public Task<long> CountFailedAsync(long taskId)
        {
            return CountAsync(t => t.TaskID == taskId && t.Status == (int)AliPayCardUpgradeDetailStatus.Failed,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        public Task<long> CountLockedAsync(long taskId)
        {
            return CountAsync(t => t.TaskID == taskId && t.Status == (int)AliPayCardUpgradeDetailStatus.Locked);
        }

        public async Task<HashSet<long>> GetExistingMallCardSnsIdsAsync(long taskId, IReadOnlyCollection<long> mallCardSnsIds)
        {
            if (mallCardSnsIds == null || mallCardSnsIds.Count == 0)
            {
                return new HashSet<long>();
            }

            var ids = mallCardSnsIds.ToList();
            var existing = await GetListAsync(
                t => t.TaskID == taskId && ids.Contains(t.MallCardSNSID),
                includeFieldExp: t => new { t.MallCardSNSID },
                readPreference: ReadPreference.PrimaryPreferred);
            return new HashSet<long>((existing ?? new List<AliPayCardUpgradeDetail>()).Select(t => t.MallCardSNSID));
        }

        /// <summary>
        /// 回收超时未回调的锁定明细。UpdateTime 兜底，避免 StartTime 缺失时永久卡死
        /// </summary>
        public async Task<int> UnlockStaleAsync(DateTime before, int limit)
        {
            var stale = await GetListAsync(
                t => t.Status == (int)AliPayCardUpgradeDetailStatus.Locked
                    && t.UpdateTime < before
                    && (t.StartTime == null || t.StartTime < before),
                null,
                t => t.ID,
                SortType.Ascending,
                limit,
                0,
                readPreference: ReadPreference.PrimaryPreferred);
            if (stale == null || stale.Count == 0)
            {
                return 0;
            }

            return await UnlockByIdsAsync(stale.Select(t => t.ID).ToList(), "锁定超时自动回收");
        }

        /// <summary>
        /// 运营手工解锁锁定明细。detailIds 为空时按任务批量解锁
        /// </summary>
        public async Task<int> UnlockLockedAsync(long taskId, IReadOnlyCollection<long> detailIds, int limit)
        {
            var ids = detailIds == null || detailIds.Count == 0 ? null : detailIds.ToList();
            var locked = await GetListAsync(
                t => t.TaskID == taskId
                    && t.Status == (int)AliPayCardUpgradeDetailStatus.Locked
                    && (ids == null || ids.Contains(t.ID)),
                null,
                t => t.ID,
                SortType.Ascending,
                limit,
                0);
            if (locked == null || locked.Count == 0)
            {
                return 0;
            }

            return await UnlockByIdsAsync(locked.Select(t => t.ID).ToList(), "运营手工解锁");
        }

        private async Task<int> UnlockByIdsAsync(List<long> ids, string reason)
        {
            var result = await UpdateManyAsync(
                t => ids.Contains(t.ID) && t.Status == (int)AliPayCardUpgradeDetailStatus.Locked,
                Builders<AliPayCardUpgradeDetail>.Update
                    .Set(t => t.Status, (int)AliPayCardUpgradeDetailStatus.Pending)
                    .Set(t => t.LockState, 0)
                    .Set(t => t.LastError, reason)
                    .Set(t => t.UpdateTime, DateTime.Now));
            return result == null ? 0 : (int)result.ModifiedCount;
        }
    }
}
