namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 通用「无需排序 / 无游标」分页刷数据处理器。
    /// 适用于：<b>维度字段有索引</b>、且实际待迁移量远小于全表的表。
    /// <para>
    /// 逻辑：每轮 <c>find({维度:$in 源列表}).limit(N)</c> 取一批 → 迁移 → 该批维度值变成目标值、不再匹配，
    /// 集合单调收缩，直到取空；全程<b>不排序、不用主键游标</b>，总成本 O(待迁移量)、与全表总量无关。
    /// </para>
    /// <para>
    /// 用法：把各表仓储的对应方法作为委托传进来即可，无需为每张表再写处理器子类：
    /// <code>
    /// new NoSortPagingRefreshProcessor&lt;long, RefreshItem&lt;long&gt;&gt;(
    ///     tableName: nameof(SomeTable),
    ///     countAsync: mallIds => repo.CountByMallIdsAsync(mallIds),
    ///     getBatchAsync: (mallIds, excludeIds, limit) => repo.GetBatchAsync(mallIds, excludeIds, limit),
    ///     updateManyAsync: (ids, srcMallIds, dst) => repo.UpdateMallIdByIdsAsync(ids, srcMallIds, dst),
    ///     keyToString: key => key.ToString(),
    ///     canCount: true);
    /// </code>
    /// 其中 <b>excludeIds</b> 由基类传入（冲突无法迁移的ID集合），仓储需用 <c>Nin</c> 排除以避免死循环。
    /// </para>
    /// </summary>
    /// <typeparam name="TKey">主键类型</typeparam>
    /// <typeparam name="TItem">批记录类型，需继承 RefreshItem&lt;TKey&gt;</typeparam>
    public sealed class NoSortPagingRefreshProcessor<TKey, TItem> : TableRefreshProcessor<TKey, TItem>
        where TItem : RefreshItem<TKey>
    {
        private readonly string _tableName;
        private readonly bool _canCount;
        private readonly Func<IReadOnlyList<long>, Task<long>> _countAsync;
        private readonly Func<IReadOnlyList<long>, IReadOnlyCollection<TKey>, int, Task<List<TItem>>> _getBatchAsync;
        private readonly Func<List<TKey>, IReadOnlyList<long>, long, Task<long>> _updateManyAsync;
        private readonly Func<TKey, string> _keyToString;
        private readonly Func<Task<(string? MinId, string? MaxId)>>? _getIdBoundsAsync;

        /// <summary>
        /// 构造函数：注入本表的差异逻辑
        /// </summary>
        /// <param name="tableName">表名（同时作为检查点键）</param>
        /// <param name="countAsync">统计待迁移总数（无索引统计时可在下面传 canCount=false 并忽略）</param>
        /// <param name="getBatchAsync">取一批：入参(源商场ID列表, 需排除的ID集合, 每批数量)，不排序、无游标</param>
        /// <param name="updateManyAsync">批量迁移：入参(本批ID, 源商场ID列表, 目标商场ID)，返回实际迁移条数</param>
        /// <param name="keyToString">主键转字符串（检查点持久化用）</param>
        /// <param name="canCount">是否可统计总数（false 时进度不显示百分比）</param>
        /// <param name="getIdBoundsAsync">取全表主键上下界（仅区间覆盖校验用；本处理器不拆区间，可省略）</param>
        public NoSortPagingRefreshProcessor(
            string tableName,
            Func<IReadOnlyList<long>, Task<long>> countAsync,
            Func<IReadOnlyList<long>, IReadOnlyCollection<TKey>, int, Task<List<TItem>>> getBatchAsync,
            Func<List<TKey>, IReadOnlyList<long>, long, Task<long>> updateManyAsync,
            Func<TKey, string> keyToString,
            bool canCount = true,
            Func<Task<(string? MinId, string? MaxId)>>? getIdBoundsAsync = null)
        {
            _tableName = tableName;
            _canCount = canCount;
            _countAsync = countAsync;
            _getBatchAsync = getBatchAsync;
            _updateManyAsync = updateManyAsync;
            _keyToString = keyToString;
            _getIdBoundsAsync = getIdBoundsAsync;
        }

        /// <summary>表名</summary>
        public override string TableName => _tableName;

        /// <summary>是否可统计总数</summary>
        protected override bool CanCount => _canCount;

        /// <summary>不使用主键游标（按维度索引分页、每批迁移后集合收缩）</summary>
        protected override bool UsesIdCursor => false;

        protected override Task<long> CountAsync(IReadOnlyList<long> mallIds) => _countAsync(mallIds);

        protected override Task<List<TItem>> GetBatchAsync(IReadOnlyList<long> mallIds, string? lastId, int limit)
            => _getBatchAsync(mallIds, FailedIds, limit);

        protected override Task<long> UpdateManyAsync(List<TKey> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
            => _updateManyAsync(ids, sourceMallIds, targetMallId);

        protected override string KeyToString(TKey key) => _keyToString(key);

        /// <summary>取全表主键上下界（未注入时返回空，本处理器不参与区间拆分）</summary>
        public override Task<(string? MinId, string? MaxId)> GetIdBoundsAsync()
            => _getIdBoundsAsync?.Invoke() ?? Task.FromResult<(string? MinId, string? MaxId)>((null, null));
    }
}
