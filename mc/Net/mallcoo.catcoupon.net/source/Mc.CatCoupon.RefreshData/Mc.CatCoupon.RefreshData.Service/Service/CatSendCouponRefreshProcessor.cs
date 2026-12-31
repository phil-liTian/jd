using Mc.CatCoupon.Entity;
using Mc.CatCoupon.RefreshData.Repository;

namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 发券规则配置表(CatSendCoupon)刷新处理器（按MallID索引查询）
    /// </summary>
    public class CatSendCouponRefreshProcessor : TableRefreshProcessor<long, RefreshItem<long>>
    {
        private readonly CatSendCouponRefreshRepository _repository = new CatSendCouponRefreshRepository();

        /// <summary>
        /// 表名
        /// </summary>
        public override string TableName => nameof(CatSendCoupon);

        /// <summary>
        /// 会员卡级ID映射（源商场ID -&gt; 源卡级ID -&gt; 目标卡级ID）；为空表示不做卡级替换。
        /// 由启动时注入；拆ID区间时每个处理单元都会带上同一份映射。
        /// </summary>
        public Dictionary<long, Dictionary<long, long>>? MemberCardLevelMapping { get; set; }

        protected override Task<long> CountAsync(IReadOnlyList<long> mallIds) => _repository.CountByMallIdsAsync(mallIds, StartId, EndId);

        protected override Task<List<RefreshItem<long>>> GetBatchAsync(IReadOnlyList<long> mallIds, string? lastId, int limit)
            => _repository.GetBatchAsync(mallIds, StartId, EndId, lastId, limit);

        protected override Task<long> UpdateManyAsync(List<long> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
            => _repository.UpdateMallIdByIdsAsync(ids, sourceMallIds, targetMallId, MemberCardLevelMapping);

        protected override string KeyToString(long key) => key.ToString();

        /// <summary>
        /// 取本表全表主键上下界
        /// </summary>
        public override async Task<(string? MinId, string? MaxId)> GetIdBoundsAsync()
        {
            return (await _repository.GetMinIdStringAsync(), await _repository.GetMaxIdStringAsync());
        }
    }
}
