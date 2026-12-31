using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;

namespace Mc.CardVoucher.RefreshData.MallMerge.Service
{
    /// <summary>ID 闭区间 [StartId, EndId]。</summary>
    public class TableRange
    {
        public string StartId { get; set; }

        public string EndId { get; set; }
    }

    /// <summary>MallMerge 配置段。</summary>
    public class MallMergeOptions
    {
        /// <summary>源商场 ID 列表（至少 1 个；两个源商场合并到同一目标时填两个）。</summary>
        public List<long> SourceMallIds { get; set; } = new List<long>();

        public long TargetMallId { get; set; }

        public int PageSize { get; set; } = 2000;

        /// <summary>同时执行的处理单元上限；&lt;=0 表示不限（全部并行）。</summary>
        public int MaxDegreeOfParallelism { get; set; }

        public string TargetMallName { get; set; }

        public string TargetMallLogo { get; set; }

        public string CheckpointFile { get; set; } = "mallmerge-checkpoint.json";

        /// <summary>CardVoucherInfo 系批内券 ID 的更新并发数；Doris 两轮每个 ID 顺序写冷热表。&lt;=1 即串行。</summary>
        public int CardVoucherInfoUpdateConcurrency { get; set; } = 3;

        /// <summary>UserGetCouponRecord 批内分片并发 updateMany 的片数；&lt;=1 即单条。改后重启生效。</summary>
        public int UserGetCouponRecordUpdateConcurrency { get; set; } = 8;

        /// <summary>需要迁移的表名（忽略大小写）；为空表示 AllTables 全部（不含由父表驱动的 CouponLifeCycle / CouponRule）。</summary>
        public List<string> Tables { get; set; } = new List<string>();

        /// <summary>表名 -> ID 闭区间列表。</summary>
        public Dictionary<string, List<TableRange>> TableRanges { get; set; } = new Dictionary<string, List<TableRange>>();

        /// <summary>分批执行：按顺序跑，每批结束后等待人工确认再开始下一批。为空则按 Tables/AllTables 一次跑完。</summary>
        public List<MallMergeBatch> Batches { get; set; } = new List<MallMergeBatch>();
    }

    /// <summary>一个批次：名称（仅日志用）+ 该批要跑的表。</summary>
    public class MallMergeBatch
    {
        public string Name { get; set; }

        public List<string> Tables { get; set; } = new List<string>();
    }

    /// <summary>三个目标库 + Doris 的连接串与 Mongo 库名。</summary>
    public class DatabaseConnections
    {
        public string Coupon { get; set; }

        public string CouponExt { get; set; }

        public string CouponCenter { get; set; }

        /// <summary>Doris（MySQL 协议，CardVoucherInfo 的 OperatorMallID / JoinMallIDList 两轮只读查询源）。</summary>
        public string Doris { get; set; }

        /// <summary>三个 Mongo 库名（appsettings 必填）。</summary>
        public string DbCoupon { get; set; }

        public string DbCouponExt { get; set; }

        public string DbCouponCenter { get; set; }
    }

    /// <summary>从运行目录的 appsettings.json 读取配置（Newtonsoft 容忍注释）。</summary>
    public static class AppSettingsLoader
    {
        public static (MallMergeOptions Options, DatabaseConnections Connections) Load()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            var root = JObject.Parse(File.ReadAllText(path));

            var options = root["MallMerge"]?.ToObject<MallMergeOptions>() ?? new MallMergeOptions();
            var conn = new DatabaseConnections
            {
                Coupon = root.Value<string>("MongoDB_MP_Coupon"),
                CouponExt = root.Value<string>("MongoDB_MP_Coupon_Ext"),
                CouponCenter = root.Value<string>("MongoDB_CouponCenter"),
                Doris = root.Value<string>("Coupon_DorisDB"),
                DbCoupon = root.Value<string>("MongoDB_MP_Coupon_DBName"),
                DbCouponExt = root.Value<string>("MongoDB_MP_Coupon_Ext_DBName"),
                DbCouponCenter = root.Value<string>("MongoDB_CouponCenter_DBName")
            };
            if (string.IsNullOrWhiteSpace(conn.DbCoupon) || string.IsNullOrWhiteSpace(conn.DbCouponExt)
                || string.IsNullOrWhiteSpace(conn.DbCouponCenter))
                throw new ArgumentException(
                    "appsettings.json 缺少 Mongo 库名配置：MongoDB_MP_Coupon_DBName / MongoDB_MP_Coupon_Ext_DBName / MongoDB_CouponCenter_DBName");
            return (options, conn);
        }
    }
}
