using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>刷数据推进方式。</summary>
    public enum RefreshMode
    {
        /// <summary>按 _id 游标降序分页（适合无 MallID 索引 / 需要区间并行的表）。</summary>
        Cursor = 0,

        /// <summary>按 MallID 索引消费式循环：find({MallID:src}).limit(N) → 更新成 dst → 段收缩（适合大表但命中少、散列的场合）。</summary>
        MallIdIndex = 1
    }

    /// <summary>分页刷新仓储的抽象（供处理器依赖）。</summary>
    public interface IRefreshRepository<TKey, TItem> where TItem : class, IRefreshItem<TKey>
    {
        RefreshMode Mode { get; }

        Task<List<TItem>> GetBatchAsync(IReadOnlyList<long> sourceMallIds, string lastId, string startId, string endId, int pageSize);

        Task<List<TItem>> GetBatchByMallAsync(IReadOnlyList<long> sourceMallIds, int pageSize, IReadOnlyCollection<string> excludedIdStrings);

        int CountTodo(List<TItem> batch, IReadOnlyList<long> sourceMallIds);

        Task<ApplyResult> ApplyBatchAsync(List<TItem> batch, IReadOnlyList<long> sourceMallIds, long targetMallId,
            string targetMallName, string targetMallLogo);

        Task<(string Min, string Max)> GetIdBoundsAsync();
    }


    /// <summary>
    /// 主键在 MongoDB 中的存储形态，决定游标比较时的 BsonValue 转换方式。
    /// </summary>
    public enum KeyKind
    {
        /// <summary>long 数值主键</summary>
        Int64 = 0,

        /// <summary>ObjectId（实体里以 string 承载）</summary>
        ObjectIdString = 1,

        /// <summary>普通字符串主键（如 ThirdPartyVCode 的 MallID+VCode）</summary>
        PlainString = 2
    }

    /// <summary>
    /// 刷数据分页项：至少带主键与 MallID。
    /// </summary>
    public interface IRefreshItem<TKey>
    {
        TKey ID { get; set; }

        long MallID { get; set; }
    }

    /// <summary>
    /// 一批更新的结果。
    /// </summary>
    public class ApplyResult
    {
        public long Updated { get; }

        public long Failed { get; }

        /// <summary>
        /// Mongo 未命中的条数（数据源有、Mongo 主集合无此 _id），**不是失败**。
        /// 典型来源：CardVoucherInfo 的 OperatorMallID 轮从 Doris 查（Doris 合并了历史表），命中行可能不在 Mongo 主集合。
        /// 注：批量更新带 extraFilter 时，存在但不满足过滤的行也会计入，属近似值。
        /// </summary>
        public long Missing { get; }

        public List<string> Errors { get; }

        /// <summary>失败记录的主键（字符串形式），MallID 索引消费模式据此排除，避免死循环。</summary>
        public List<string> FailedIds { get; }

        public static readonly ApplyResult Empty = new ApplyResult(0, 0, null, null);

        public ApplyResult(long updated, long failed, List<string> errors, List<string> failedIds = null,
            long missing = 0)
        {
            Updated = updated;
            Failed = failed;
            Missing = missing;
            Errors = errors ?? new List<string>();
            FailedIds = failedIds ?? new List<string>();
        }

        public static ApplyResult Ok(long updated, long missing = 0) => new ApplyResult(updated, 0, null, null, missing);

        public static ApplyResult Fail(string failedId, string error)
            => new ApplyResult(0, 1, new List<string> { error }, new List<string> { failedId });

        public ApplyResult Merge(ApplyResult other)
        {
            if (other == null) return this;
            return new ApplyResult(Updated + other.Updated, Failed + other.Failed,
                Errors.Concat(other.Errors).ToList(), FailedIds.Concat(other.FailedIds).ToList(),
                Missing + other.Missing);
        }
    }
}
