using Mc.CatCoupon.Entity;
using Mc.CatCoupon.RefreshData.Repository;

namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 每日发放数量记录表(EDSendCountRecord)刷新处理器。
    /// MallID无索引，走全表主键扫描，无法统计总数。
    /// </summary>
    public class EDSendCountRecordRefreshProcessor : TableRefreshProcessor<string, RefreshItem<string>>
    {
        private readonly EDSendCountRecordRefreshRepository _repository = new EDSendCountRecordRefreshRepository();

        /// <summary>
        /// 表名
        /// </summary>
        public override string TableName => nameof(EDSendCountRecord);

        protected override bool CanCount => false;

        protected override Task<long> CountAsync(IReadOnlyList<long> mallIds) => Task.FromResult(0L);

        protected override Task<List<RefreshItem<string>>> GetBatchAsync(IReadOnlyList<long> mallIds, string? lastId, int limit)
            => _repository.GetBatchAsync(StartId, EndId, lastId, limit);

        protected override Task<long> UpdateManyAsync(List<string> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
            => _repository.UpdateMallIdByIdsAsync(ids, sourceMallIds, targetMallId);

        protected override string KeyToString(string key) => key;

        /// <summary>
        /// 取本表全表主键上下界
        /// </summary>
        public override async Task<(string? MinId, string? MaxId)> GetIdBoundsAsync()
        {
            return (await _repository.GetMinIdStringAsync(), await _repository.GetMaxIdStringAsync());
        }
    }
}
