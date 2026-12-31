namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 表刷数据处理器（每张表各自独立处理自己的逻辑；大表可按ID区间拆分为多个处理单元）
    /// </summary>
    public interface ITableRefreshProcessor
    {
        /// <summary>
        /// 表名
        /// </summary>
        string TableName { get; }

        /// <summary>
        /// 检查点键（未拆区间时等于表名；拆区间时为 表名[起始ID~结束ID]），用于独立记录分页游标
        /// </summary>
        string CheckpointKey { get; }

        /// <summary>
        /// 设置本处理单元的ID区间（闭区间；null/空表示不限制）
        /// </summary>
        void SetRange(string? startId, string? endId);

        /// <summary>
        /// 取本表全表主键上下界（字符串形式，供区间覆盖校验告警使用；空表为null）
        /// </summary>
        Task<(string? MinId, string? MaxId)> GetIdBoundsAsync();

        /// <summary>
        /// 执行本处理单元的商场迁移刷新
        /// </summary>
        /// <param name="sourceMallIds">源商场ID列表（支持多个源商场合并迁移到同一目标商场）</param>
        /// <param name="targetMallId">目标商场ID</param>
        /// <param name="pageSize">每批数量</param>
        /// <param name="store">检查点</param>
        Task RunAsync(IReadOnlyList<long> sourceMallIds, long targetMallId, int pageSize, CheckpointStore store);
    }
}
