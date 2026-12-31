namespace Mc.CatCoupon.RefreshData.Service
{
    /// <summary>
    /// 刷数据配置（对应 appsettings.json 的 RefreshData 配置段）
    /// </summary>
    public class RefreshDataOptions
    {
        /// <summary>
        /// 源商场ID列表（支持把多个源商场的数据合并迁移到同一个目标商场）
        /// </summary>
        public List<long> SourceMallIds { get; set; } = new List<long>();

        /// <summary>
        /// 目标商场ID
        /// </summary>
        public long TargetMallId { get; set; }

        /// <summary>
        /// 每批处理数量
        /// </summary>
        public int PageSize { get; set; } = 2000;

        /// <summary>
        /// 检查点文件路径（相对路径基于程序运行目录）
        /// </summary>
        public string CheckpointFile { get; set; } = "refresh-checkpoint.json";

        /// <summary>
        /// 会员卡级ID映射（一行一条）：迁移CatSendCoupon时，把券领取限制里配置的源商场会员卡级ID
        /// 同步替换为目标商场的会员卡级ID；未配置映射的卡级ID保持原值并输出告警。
        /// 用列表逐条声明而非「源商场-&gt;卡级」字典：配置绑定器不支持long键字典（会静默绑成空）。
        /// </summary>
        public List<MemberCardLevelMappingItem> MemberCardLevelMappings { get; set; } = new List<MemberCardLevelMappingItem>();

        /// <summary>
        /// 需要手动拆分ID区间并行处理的表：表名 -> 区间列表。
        /// 未配置的表按整表正常处理。每个区间作为独立处理单元、独立记录分页游标。
        /// </summary>
        public Dictionary<string, List<TableRange>>? TableRanges { get; set; }
    }

    /// <summary>
    /// 会员卡级ID映射配置项（一条对应一个「源商场会员卡级 -> 目标商场会员卡级」的映射）
    /// </summary>
    public class MemberCardLevelMappingItem
    {
        /// <summary>源商场ID</summary>
        public long SourceMallId { get; set; }

        /// <summary>源商场的会员卡级ID</summary>
        public long SourceLevelId { get; set; }

        /// <summary>目标商场的会员卡级ID</summary>
        public long TargetLevelId { get; set; }
    }

    /// <summary>
    /// 表ID区间（闭区间 [StartId, EndId]；ID为ObjectId的表填ObjectId字符串）
    /// </summary>
    public class TableRange
    {
        /// <summary>起始ID（含）</summary>
        public string StartId { get; set; } = string.Empty;

        /// <summary>结束ID（含）</summary>
        public string EndId { get; set; } = string.Empty;
    }
}
