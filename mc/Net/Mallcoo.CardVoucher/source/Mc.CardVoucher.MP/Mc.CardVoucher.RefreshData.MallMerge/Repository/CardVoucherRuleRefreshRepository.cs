using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>
    /// 含 JoinMallList / JoinShopList 的表（CardVoucherRule、VerificationRule）共用刷新逻辑：
    /// 命中源商场的关联元素原地改（不区分券层级）；MallID ∈ 源集合 时对父记录的额外更新由子类决定。
    /// </summary>
    public abstract class JoinListRefreshRepositoryBase<TEntity, TItem>
        : RefreshRepositoryBase<TEntity, long, TItem>
        where TEntity : class, IEntity<long>, new()
        where TItem : class, IJoinListRefreshItem
    {
        protected JoinListRefreshRepositoryBase(string connectionString, string dbName)
            : base(connectionString, dbName, KeyKind.Int64)
        {
        }

        protected override ProjectionDefinition<TEntity> FieldsProjection =>
            Builders<TEntity>.Projection
                .Include("_id").Include("MallID").Include("JoinMallList").Include("JoinShopList");

        public override int CountTodo(List<TItem> batch, IReadOnlyList<long> sourceMallIds)
            => batch.Count(x => NeedsUpdate(x, sourceMallIds));

        private static bool NeedsUpdate(TItem x, IReadOnlyList<long> sourceMallIds)
            => sourceMallIds.Contains(x.MallID)
               || (x.JoinMallList != null && x.JoinMallList.Any(m => sourceMallIds.Contains(m.ID)))
               || (x.JoinShopList != null && x.JoinShopList.Any(s => sourceMallIds.Contains(s.MallID)));

        public override async Task<ApplyResult> ApplyBatchAsync(List<TItem> batch, IReadOnlyList<long> sourceMallIds,
            long targetMallId, string targetMallName, string targetMallLogo)
        {
            var result = ApplyResult.Empty;
            foreach (var item in batch)
            {
                if (!NeedsUpdate(item, sourceMallIds)) continue;

                var updates = new List<UpdateDefinition<TEntity>>();

                if (sourceMallIds.Contains(item.MallID))
                    AddMallUpdates(updates, targetMallId, targetMallName, targetMallLogo);

                if (item.JoinMallList != null)
                {
                    var changed = false;
                    foreach (var m in item.JoinMallList.Where(m => sourceMallIds.Contains(m.ID)))
                    {
                        m.ID = targetMallId;
                        if (!string.IsNullOrEmpty(targetMallName)) m.Name = targetMallName;
                        if (!string.IsNullOrEmpty(targetMallLogo)) m.Logo = targetMallLogo;
                        changed = true;
                    }
                    if (changed)
                        // 多源都映射到同一目标后按 ID 去重，避免列表出现重复的关联商场
                        updates.Add(Builders<TEntity>.Update.Set("JoinMallList",
                            item.JoinMallList.GroupBy(m => m.ID).Select(g => g.First()).ToList()));
                }

                if (item.JoinShopList != null)
                {
                    var changed = false;
                    foreach (var s in item.JoinShopList.Where(s => sourceMallIds.Contains(s.MallID)))
                    {
                        s.MallID = targetMallId;
                        changed = true;
                    }
                    if (changed)
                        updates.Add(Builders<TEntity>.Update.Set("JoinShopList", item.JoinShopList));
                }

                if (updates.Count == 0) continue;
                var r = await UpdateOneByIdAsync(item.ID, Builders<TEntity>.Update.Combine(updates));
                result = result.Merge(r);
            }
            return result;
        }

        /// <summary>MallID ∈ 源集合 时对父记录的额外更新（如 MallID / MallName / MallLogo）。</summary>
        protected abstract void AddMallUpdates(List<UpdateDefinition<TEntity>> updates, long targetMallId,
            string targetMallName, string targetMallLogo);
    }

    /// <summary>
    /// CardVoucherRule：MallID ∈ 源集合 时改 MallID+MallName+MallLogo；
    /// 含源的 JoinMallList[].ID/Name/Logo、JoinShopList[].MallID 原地改（不区分券层级）。
    /// </summary>
    public class CardVoucherRuleRefreshRepository
        : JoinListRefreshRepositoryBase<CardVoucherRule, CardVoucherRuleRefreshItem>
    {
        public CardVoucherRuleRefreshRepository(string connectionString, string dbName)
            : base(connectionString, dbName)
        {
        }

        protected override void AddMallUpdates(List<UpdateDefinition<CardVoucherRule>> updates, long targetMallId,
            string targetMallName, string targetMallLogo)
        {
            updates.Add(Builders<CardVoucherRule>.Update.Set("MallID", targetMallId));
            if (!string.IsNullOrEmpty(targetMallName))
                updates.Add(Builders<CardVoucherRule>.Update.Set("MallName", targetMallName));
            if (!string.IsNullOrEmpty(targetMallLogo))
                updates.Add(Builders<CardVoucherRule>.Update.Set("MallLogo", targetMallLogo));
        }
    }

    /// <summary>
    /// VerificationRule：MallID ∈ 源集合 时改 MallID；含源的 JoinMallList[].ID/Name/Logo、JoinShopList[].MallID 原地改。
    /// </summary>
    public class VerificationRuleRefreshRepository
        : JoinListRefreshRepositoryBase<VerificationRule, VerificationRuleRefreshItem>
    {
        public VerificationRuleRefreshRepository(string connectionString, string dbName)
            : base(connectionString, dbName)
        {
        }

        protected override void AddMallUpdates(List<UpdateDefinition<VerificationRule>> updates, long targetMallId,
            string targetMallName, string targetMallLogo)
            => updates.Add(Builders<VerificationRule>.Update.Set("MallID", targetMallId));
    }
}
