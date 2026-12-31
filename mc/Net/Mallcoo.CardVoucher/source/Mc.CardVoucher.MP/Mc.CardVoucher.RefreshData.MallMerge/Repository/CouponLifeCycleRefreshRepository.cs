using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.CardVoucher.Entity;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>
    /// CouponLifeCycle 关联更新仓储：不做自身分页，由 CardVoucherInfo 批次驱动。
    /// 第一轮（MallID 轮）走 <see cref="UpdateByCouponsAsync"/>：按 (CVRID, CVIID 集合) 匹配改 MallID，
    /// OperatMallID 属于源集合的记录同时改 OperatMallID(+OperatMallName)；
    /// 第二轮（OperatorMallID 轮）走 <see cref="UpdateOperatByCouponsAsync"/>：只改 OperatMallID(+OperatMallName)。
    /// </summary>
    public class CouponLifeCycleRefreshRepository : MongoBaseRepository<CouponLifeCycle, string>
    {
        public CouponLifeCycleRefreshRepository(string connectionString, string dbName)
            : base(connectionString, dbName)
        {
        }

        public async Task<ApplyResult> UpdateByCouponsAsync(List<(long CvrId, List<long> CviIds)> groups,
            IReadOnlyList<long> sourceMallIds, long targetMallId, string targetMallName)
        {
            long updated = 0;
            var errors = new List<string>();

            foreach (var group in groups)
            {
                if (group.CviIds == null || group.CviIds.Count == 0) continue;

                var baseFilter = Builders<CouponLifeCycle>.Filter.Eq("CVRID", group.CvrId)
                                 & Builders<CouponLifeCycle>.Filter.In("CVIID", group.CviIds);

                // 操作商场为源：MallID + OperatMallID(+Name) 一起改
                var opUpdate = Builders<CouponLifeCycle>.Update
                    .Set("MallID", targetMallId)
                    .Set("OperatMallID", targetMallId);
                if (!string.IsNullOrEmpty(targetMallName))
                    opUpdate = opUpdate.Set("OperatMallName", targetMallName);
                var opFilter = baseFilter & Builders<CouponLifeCycle>.Filter.In("OperatMallID", sourceMallIds);

                // 操作商场非源：只改 MallID
                var otherUpdate = Builders<CouponLifeCycle>.Update.Set("MallID", targetMallId);
                var otherFilter = baseFilter & Builders<CouponLifeCycle>.Filter.Nin("OperatMallID", sourceMallIds);

                updated += await ExecAsync(opFilter, opUpdate, group.CvrId, errors);
                updated += await ExecAsync(otherFilter, otherUpdate, group.CvrId, errors);
            }

            return new ApplyResult(updated, errors.Count, errors);
        }

        /// <summary>
        /// 仅第二轮使用：只改 OperatMallID(+OperatMallName)，不碰 MallID。
        /// 第二轮父表的 MallID 不属于源集合，复用 UpdateByCouponsAsync 会把 MallID 误改成目标。
        /// </summary>
        public async Task<ApplyResult> UpdateOperatByCouponsAsync(List<(long CvrId, List<long> CviIds)> groups,
            IReadOnlyList<long> sourceMallIds, long targetMallId, string targetMallName)
        {
            long updated = 0;
            var errors = new List<string>();

            foreach (var group in groups)
            {
                if (group.CviIds == null || group.CviIds.Count == 0) continue;

                var filter = Builders<CouponLifeCycle>.Filter.Eq("CVRID", group.CvrId)
                             & Builders<CouponLifeCycle>.Filter.In("CVIID", group.CviIds)
                             & Builders<CouponLifeCycle>.Filter.In("OperatMallID", sourceMallIds);

                var update = Builders<CouponLifeCycle>.Update.Set("OperatMallID", targetMallId);
                if (!string.IsNullOrEmpty(targetMallName))
                    update = update.Set("OperatMallName", targetMallName);

                updated += await ExecAsync(filter, update, group.CvrId, errors);
            }

            return new ApplyResult(updated, errors.Count, errors);
        }

        private async Task<long> ExecAsync(FilterDefinition<CouponLifeCycle> filter,
            UpdateDefinition<CouponLifeCycle> update, long cvrId, List<string> errors)
        {
            try
            {
                var r = await UpdateManyAsync(filter, update, false, WriteConcern.W1);
                return r?.ModifiedCount ?? 0;
            }
            catch (Exception ex) when (MongoErrors.IsDuplicateKey(ex))
            {
                errors.Add($"CVRID={cvrId}: duplicate key");
                return 0;
            }
        }
    }
}
