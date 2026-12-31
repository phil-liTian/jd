using Mc.CatCoupon.Entity;
using Mc.CatCoupon.RefreshData.Repository;

namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 发券规则投放管理表(CatPutInCouponManage)刷新处理器。
    /// MallID无索引，走全表主键扫描，无法统计总数。
    /// </summary>
    public class CatPutInCouponManageRefreshProcessor : TableRefreshProcessor<long, RefreshItem<long>>
    {
        private readonly CatPutInCouponManageRefreshRepository _repository = new CatPutInCouponManageRefreshRepository();

        /// <summary>
        /// 表名
        /// </summary>
        public override string TableName => nameof(CatPutInCouponManage);

        protected override bool CanCount => false;

        protected override Task<long> CountAsync(IReadOnlyList<long> mallIds) => Task.FromResult(0L);

        protected override Task<List<RefreshItem<long>>> GetBatchAsync(IReadOnlyList<long> mallIds, string? lastId, int limit)
            => _repository.GetBatchAsync(StartId, EndId, lastId, limit);

        protected override Task<long> UpdateManyAsync(List<long> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
            => _repository.UpdateMallIdByIdsAsync(ids, sourceMallIds, targetMallId);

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
