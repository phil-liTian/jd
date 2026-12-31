using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.RefreshData.MallMerge.Repository;

namespace Mc.CardVoucher.RefreshData.MallMerge.Service
{
    /// <summary>
    /// CouponRule 关联更新：随本批 CardVoucherRule 的 _id 集合（CouponRule.ID == CardVoucherRule.ID），
    /// 更新 CouponRule 中 MallID ∈ 源集合的记录。
    /// </summary>
    public class CouponRuleRelatedUpdater : IRelatedUpdater<CardVoucherRuleRefreshItem>
    {
        private readonly CouponRuleRefreshRepository _repo;

        public CouponRuleRelatedUpdater(CouponRuleRefreshRepository repo)
        {
            _repo = repo;
        }

        public string CheckpointKey => "CouponRule[rel]";

        public Task<ApplyResult> UpdateAsync(List<CardVoucherRuleRefreshItem> batch, MallMergeOptions options)
            => _repo.UpdateMallIdByIdsAsync(batch.Select(x => x.ID).ToList(), options.SourceMallIds, options.TargetMallId);
    }
}
