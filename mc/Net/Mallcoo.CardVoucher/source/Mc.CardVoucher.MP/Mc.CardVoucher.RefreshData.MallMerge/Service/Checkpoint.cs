using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Mc.CardVoucher.RefreshData.MallMerge.Service
{
    public enum TableStatus
    {
        Pending,
        Running,
        Done,
        DoneWithErrors,
        Failed
    }

    public class TableCheckpoint
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public TableStatus Status { get; set; } = TableStatus.Pending;

        public long Total { get; set; }

        public long Processed { get; set; }

        public long Updated { get; set; }

        public long FailedCount { get; set; }

        public string LastId { get; set; }

        public string LastError { get; set; }

        public DateTime? FinishedAt { get; set; }
    }

    public class MallMergeCheckpoint
    {
        public List<long> SourceMallIds { get; set; }

        public long TargetMallId { get; set; }

        public int PageSize { get; set; }

        public DateTime UpdateTime { get; set; } = DateTime.Now;

        public Dictionary<string, TableCheckpoint> Tables { get; set; } = new Dictionary<string, TableCheckpoint>();
    }

    /// <summary>检查点：线程安全、原子替换保存。</summary>
    public class CheckpointStore
    {
        private readonly object _lock = new object();
        private readonly string _file;
        private readonly IReadOnlyList<long> _sources;
        private readonly long _target;
        private readonly int _pageSize;
        private readonly MallMergeCheckpoint _data;

        public CheckpointStore(string file, IReadOnlyList<long> sources, long target, int pageSize)
        {
            _file = file;
            _sources = sources;
            _target = target;
            _pageSize = pageSize;
            _data = Load();
        }

        private MallMergeCheckpoint Load()
        {
            if (File.Exists(_file))
            {
                try
                {
                    var cp = JsonConvert.DeserializeObject<MallMergeCheckpoint>(File.ReadAllText(_file));
                    if (cp != null && SameSources(cp.SourceMallIds, _sources) && cp.TargetMallId == _target)
                        return cp;
                }
                catch
                {
                    // 文件损坏则重建
                }
            }
            return new MallMergeCheckpoint
            {
                SourceMallIds = _sources.ToList(),
                TargetMallId = _target,
                PageSize = _pageSize,
                UpdateTime = DateTime.Now
            };
        }

        /// <summary>源商场集合比较（忽略顺序）；旧检查点缺 SourceMallIds 或与配置不一致 → 整份重置。</summary>
        private static bool SameSources(List<long> a, IReadOnlyList<long> b)
        {
            if (a == null || a.Count != b.Count) return false;
            foreach (var x in b)
                if (!a.Contains(x)) return false;
            return true;
        }

        public TableCheckpoint Get(string key)
        {
            lock (_lock)
                return _data.Tables.TryGetValue(key, out var cp) ? cp : null;
        }

        public void Update(string key, Action<TableCheckpoint> apply)
        {
            lock (_lock)
            {
                if (!_data.Tables.TryGetValue(key, out var cp))
                {
                    cp = new TableCheckpoint();
                    _data.Tables[key] = cp;
                }
                apply(cp);
                _data.UpdateTime = DateTime.Now;
                SaveInternal();
            }
        }

        public void Save()
        {
            lock (_lock) SaveInternal();
        }

        private void SaveInternal()
        {
            var tmp = _file + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(_data, Formatting.Indented));
            File.Move(tmp, _file, true);
        }

        public Dictionary<string, TableCheckpoint> Snapshot()
        {
            lock (_lock) return new Dictionary<string, TableCheckpoint>(_data.Tables);
        }
    }
}
