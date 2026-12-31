using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Mc.CardVoucher.RefreshData.MallMerge.Service;
using Mc.CardVoucher.Repository.Ado.TypeHandle;
using NLog;

namespace Mc.CardVoucher.RefreshData.MallMerge
{
    internal static class Program
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();

        private static async Task Main(string[] args)
        {
            var (options, conn) = AppSettingsLoader.Load();

            // Doris 的 JoinMallIDList 为 ARRAY 列，靠该处理器做 List<long> <-> JSON 映射
            SqlMapper.AddTypeHandler(new LongListTypeHandler());

            if (!Validate(options))
            {
                Console.WriteLine("配置校验失败，程序退出。");
                return;
            }

            var checkpointPath = Path.Combine(AppContext.BaseDirectory, options.CheckpointFile);
            var store = new CheckpointStore(checkpointPath, options.SourceMallIds, options.TargetMallId, options.PageSize);
            var batches = ResolveBatches(options);
            var interactive = !args.Contains("--no-wait");

            for (var i = 0; i < batches.Count; i++)
            {
                var batch = batches[i];
                var processors = BuildProcessors(batch.Tables, conn, options);
                if (processors.Count == 0)
                {
                    Log.Warn($"[{batch.Name}] 没有可执行的表，跳过");
                    continue;
                }

                Log.Info($"=== 第 {i + 1}/{batches.Count} 批 [{batch.Name}] 开始：源商场 [{string.Join(", ", options.SourceMallIds)}] " +
                         $"→ 目标商场 {options.TargetMallId}，PageSize={options.PageSize}，处理单元 {processors.Count} 个，" +
                         $"并发上限 {(options.MaxDegreeOfParallelism > 0 ? options.MaxDegreeOfParallelism.ToString() : "不限")}，" +
                         $"检查点 {checkpointPath} ===");

                using (var gate = new SemaphoreSlim(
                           options.MaxDegreeOfParallelism > 0 ? options.MaxDegreeOfParallelism : processors.Count))
                {
                    await Task.WhenAll(processors.Select(async p =>
                    {
                        await gate.WaitAsync();
                        try
                        {
                            await p.RunAsync(options, store);
                        }
                        finally
                        {
                            gate.Release();
                        }
                    }));
                }

                store.Save();
                PrintSummary(store);
                Log.Info($"=== 第 {i + 1}/{batches.Count} 批 [{batch.Name}] 结束 ===");

                if (!interactive || i == batches.Count - 1) continue;

                Console.WriteLine($"\n第 {i + 1} 批 [{batch.Name}] 已完成。确认无误后按回车开始第 {i + 2} 批 " +
                                  $"[{batches[i + 1].Name}]；按 Ctrl+C 中止（进度已保存，重跑从断点继续）。");
                Console.ReadLine();
            }

            Log.Info("=== MallMerge 全部结束 ===");

            if (interactive)
            {
                Console.WriteLine("按回车键退出...");
                Console.ReadLine();
            }
        }

        private static bool Validate(MallMergeOptions options)
        {
            var sources = options.SourceMallIds;
            if (sources == null || sources.Count == 0)
            {
                Console.WriteLine("[错误] SourceMallIds 至少配置 1 个源商场");
                return false;
            }
            if (sources.Any(x => x <= 0) || options.TargetMallId <= 0)
            {
                Console.WriteLine("[错误] SourceMallIds/TargetMallId 必须 > 0");
                return false;
            }
            if (sources.Any(x => x == options.TargetMallId))
            {
                Console.WriteLine("[错误] SourceMallIds 不能包含 TargetMallId");
                return false;
            }
            if (sources.Distinct().Count() != sources.Count)
            {
                Console.WriteLine("[错误] SourceMallIds 存在重复");
                return false;
            }
            if (options.PageSize <= 0)
            {
                Console.WriteLine("[错误] PageSize 必须 > 0");
                return false;
            }
            return true;
        }

        private static List<string> ResolveTables(MallMergeOptions options)
        {
            var configured = options.Tables?.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (configured == null || configured.Count == 0)
                return ProcessorFactory.AllTables.ToList();

            var result = new List<string>();
            foreach (var t in configured)
            {
                var name = ProcessorFactory.Resolve(t);
                if (name != null)
                    result.Add(name);
                else
                    Log.Warn($"未知表名已忽略：{t}");
            }
            return result;
        }

        /// <summary>分批：配置了 Batches 用配置；否则整份当作一批（旧行为）。</summary>
        private static List<MallMergeBatch> ResolveBatches(MallMergeOptions options)
        {
            if (options.Batches != null && options.Batches.Count > 0)
            {
                foreach (var b in options.Batches)
                {
                    if (string.IsNullOrWhiteSpace(b.Name)) b.Name = "未命名批次";
                    b.Tables = b.Tables?.Where(x => !string.IsNullOrWhiteSpace(x)).ToList() ?? new List<string>();
                }
                return options.Batches;
            }

            return new List<MallMergeBatch>
            {
                new MallMergeBatch { Name = "全部", Tables = ResolveTables(options) }
            };
        }

        /// <summary>把一批表名解析成处理器（未知表名忽略、关联表提示后忽略）。</summary>
        private static List<ITableRefreshProcessor> BuildProcessors(List<string> tableNames, DatabaseConnections conn,
            MallMergeOptions options)
        {
            var processors = new List<ITableRefreshProcessor>();
            foreach (var t in tableNames)
            {
                var table = ProcessorFactory.Resolve(t);
                if (table == null)
                {
                    Log.Warn($"未知表名已忽略：{t}");
                    continue;
                }
                if (ProcessorFactory.RelatedOnlyTables.Contains(table))
                {
                    Log.Warn($"{table} 由父表驱动，忽略其独立配置项");
                    continue;
                }

                List<TableRange> ranges = null;
                var useRange = !ProcessorFactory.NoRangeTables.Contains(table)
                               && options.TableRanges.TryGetValue(table, out ranges)
                               && ranges != null && ranges.Count > 0;
                if (useRange)
                {
                    foreach (var range in ranges)
                        processors.Add(ProcessorFactory.Create(table, range.StartId, range.EndId, conn, options));
                }
                else
                {
                    processors.Add(ProcessorFactory.Create(table, null, null, conn, options));
                }
            }
            return processors;
        }

        private static void PrintSummary(CheckpointStore store)
        {
            Console.WriteLine();
            Console.WriteLine("================ MallMerge 汇总 ================");
            foreach (var kv in store.Snapshot())
            {
                var c = kv.Value;
                Console.WriteLine($"{kv.Key,-48} {c.Status,-14} 已扫描 {c.Processed,-10} 已迁移 {c.Updated,-10} 失败 {c.FailedCount}");
            }
            Console.WriteLine("================================================");
        }
    }
}
