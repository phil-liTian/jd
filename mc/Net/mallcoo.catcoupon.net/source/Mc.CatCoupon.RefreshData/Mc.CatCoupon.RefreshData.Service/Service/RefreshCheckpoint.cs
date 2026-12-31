using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 任务处理状态
    /// </summary>
    public enum TableStatus
    {
        /// <summary>待处理</summary>
        Pending,

        /// <summary>进行中</summary>
        Running,

        /// <summary>已完成</summary>
        Done,

        /// <summary>已完成（存在失败记录）</summary>
        DoneWithErrors,

        /// <summary>失败</summary>
        Failed
    }

    /// <summary>
    /// 统一的刷数据检查点
    /// </summary>
    public class RefreshCheckpoint
    {
        /// <summary>源商场ID列表</summary>
        public List<long> SourceMallIds { get; set; } = new List<long>();

        /// <summary>目标商场ID</summary>
        public long TargetMallId { get; set; }

        /// <summary>每批数量</summary>
        public int PageSize { get; set; }

        /// <summary>最后更新时间</summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>各表处理进度（key为表名）</summary>
        public Dictionary<string, TableCheckpoint> Tables { get; set; } = new Dictionary<string, TableCheckpoint>();
    }

    /// <summary>
    /// 单表处理进度
    /// </summary>
    public class TableCheckpoint
    {
        /// <summary>状态</summary>
        public TableStatus Status { get; set; } = TableStatus.Pending;

        /// <summary>待处理总数（全表扫描模式下无法统计，为0表示未知）</summary>
        public long Total { get; set; }

        /// <summary>已扫描数量</summary>
        public long Processed { get; set; }

        /// <summary>已迁移数量（商场ID实际被改写的记录数）</summary>
        public long Updated { get; set; }

        /// <summary>上次已处理的最大主键（断点续刷游标）</summary>
        public string? LastId { get; set; }

        /// <summary>失败数量（唯一索引冲突等）</summary>
        public long FailedCount { get; set; }

        /// <summary>最后错误信息</summary>
        public string? LastError { get; set; }

        /// <summary>完成时间</summary>
        public DateTime? FinishedAt { get; set; }
    }

    /// <summary>
    /// 检查点读写器（统一JSON文件，线程安全；支持断点续刷）
    /// </summary>
    public class CheckpointStore
    {
        private readonly object _sync = new object();
        private readonly string _path;
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// 当前检查点数据
        /// </summary>
        public RefreshCheckpoint Data { get; }

        /// <summary>
        /// 构造函数：文件存在且源商场集合/目标商场ID一致则续刷，否则重新开始
        /// </summary>
        public CheckpointStore(string path, IReadOnlyList<long> sourceMallIds, long targetMallId, int pageSize)
        {
            _path = path;
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            _jsonOptions.Converters.Add(new JsonStringEnumConverter());

            if (File.Exists(path))
            {
                try
                {
                    var existing = JsonSerializer.Deserialize<RefreshCheckpoint>(File.ReadAllText(path), _jsonOptions);
                    if (existing != null && existing.TargetMallId == targetMallId && SameMallIds(existing.SourceMallIds, sourceMallIds))
                    {
                        Data = existing;
                        Log.Info("检测到匹配的检查点，断点续刷：{0}", path);
                        return;
                    }
                    Log.Info("检查点源商场[{0}]或目标商场[{1}]与当前配置不一致，将重新开始刷数据", string.Join(",", existing?.SourceMallIds ?? new List<long>()), existing?.TargetMallId);
                }
                catch (Exception ex)
                {
                    Log.Error(ex);
                    Log.Error("检查点文件解析失败，将重新开始刷数据：{0}", path);
                }
            }

            Data = new RefreshCheckpoint
            {
                SourceMallIds = sourceMallIds.ToList(),
                TargetMallId = targetMallId,
                PageSize = pageSize
            };
            Save();
        }

        /// <summary>
        /// 获取或创建指定表的检查点状态
        /// </summary>
        public TableCheckpoint GetOrCreate(string tableName)
        {
            lock (_sync)
            {
                return GetOrCreateLocked(tableName);
            }
        }

        /// <summary>
        /// 线程安全地修改指定表的状态并立即持久化（多处理单元并发时保证读改写一致）
        /// </summary>
        public void Update(string tableName, Action<TableCheckpoint> apply)
        {
            lock (_sync)
            {
                apply(GetOrCreateLocked(tableName));
                SaveLocked();
            }
        }

        /// <summary>
        /// 获取或创建检查点状态（调用方需已持有 _sync 锁）
        /// </summary>
        private TableCheckpoint GetOrCreateLocked(string tableName)
        {
            if (!Data.Tables.TryGetValue(tableName, out var state))
            {
                state = new TableCheckpoint();
                Data.Tables[tableName] = state;
            }
            return state;
        }

        /// <summary>
        /// 保存检查点
        /// </summary>
        public void Save()
        {
            lock (_sync)
            {
                SaveLocked();
            }
        }

        /// <summary>
        /// 保存检查点（调用方需已持有 _sync 锁）。先写临时文件再原子替换，避免写入过程中断导致文件损坏。
        /// </summary>
        private void SaveLocked()
        {
            Data.UpdateTime = DateTime.Now;
            var tmpPath = _path + ".tmp";
            File.WriteAllText(tmpPath, JsonSerializer.Serialize(Data, _jsonOptions));
            File.Move(tmpPath, _path, true);
        }

        /// <summary>
        /// 源商场集合是否一致（与顺序无关）
        /// </summary>
        private static bool SameMallIds(List<long>? existing, IReadOnlyList<long> current)
        {
            if (existing == null || existing.Count != current.Count)
            {
                return false;
            }
            var set = new HashSet<long>(existing);
            return current.All(set.Contains);
        }
    }
}
