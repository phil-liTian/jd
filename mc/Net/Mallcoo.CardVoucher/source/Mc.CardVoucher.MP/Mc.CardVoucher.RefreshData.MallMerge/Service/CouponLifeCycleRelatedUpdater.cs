using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.RefreshData.MallMerge.Repository;

namespace Mc.CardVoucher.RefreshData.MallMerge.Service
{
    /// <summary>依附父表批次的关联更新器。</summary>
    public interface IRelatedUpdater<TItem>
    {
        string CheckpointKey { get; }

        Task<ApplyResult> UpdateAsync(List<TItem> batch, MallMergeOptions options);
    }

    /// <summary>
    /// CouponLifeCycle 关联更新：按本批 CardVoucherInfo 的 CouponCenterRuleID + ID 分组，
    /// 查 CouponLifeCycle（CVRID + CVIID）并改 MallID（OperatMallID ∈ 源集合时一并改）。
    /// operatOnly = true 时仅改 OperatMallID(+OperatMallName)，供第二轮（OperatorMallID 轮）使用——
    /// 该轮按操作商场命中，不能据此改 MallID；各轮用独立检查点键，避免计数互相覆盖。
    /// </summary>
    public class CouponLifeCycleRelatedUpdater : IRelatedUpdater<CardVoucherInfoRefreshItem>
    {
        private readonly CouponLifeCycleRefreshRepository _repo;
        private readonly bool _operatOnly;
        private readonly string _checkpointKey;

        public CouponLifeCycleRelatedUpdater(CouponLifeCycleRefreshRepository repo,
            bool operatOnly = false, string checkpointKey = "CouponLifeCycle[rel]")
        {
            _repo = repo;
            _operatOnly = operatOnly;
            _checkpointKey = checkpointKey;
        }

        public string CheckpointKey => _checkpointKey;

        public async Task<ApplyResult> UpdateAsync(List<CardVoucherInfoRefreshItem> batch, MallMergeOptions options)
        {
            var groups = batch
                .Where(x => x.CouponCenterRuleID > 0)
                .GroupBy(x => x.CouponCenterRuleID)
                .Select(g => (CvrId: g.Key, CviIds: g.Select(x => x.ID).ToList()))
                .ToList();

            if (groups.Count == 0) return ApplyResult.Empty;

            return _operatOnly
                ? await _repo.UpdateOperatByCouponsAsync(groups, options.SourceMallIds, options.TargetMallId, options.TargetMallName)
                : await _repo.UpdateByCouponsAsync(groups, options.SourceMallIds, options.TargetMallId, options.TargetMallName);
        }
    }
}
