using Mallcoo.Extensions;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.RefreshData.Repository;
using Mc.CatCoupon.RefreshData.Service;
using Mc.CatCoupon.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.Configuration;

// 初始化 NLog 日志配置（读取同目录 NLog.config）
NLogFactory.Init("NLog.config");

// 读取 appsettings.json 配置
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

// 初始化全局配置与数据库连接
GlobalConfigContainerUtil.Init(configuration.Get<GlobalConfigContainer>()!);
DBConfigHelp.Init();

// 读取刷数据配置
var options = configuration.GetSection("RefreshData").Get<RefreshDataOptions>();
if (options == null)
{
    Log.Error("appsettings.json 缺少 RefreshData 配置段");
    return;
}
if (options.SourceMallIds == null || options.SourceMallIds.Count == 0)
{
    Log.Error("RefreshData.SourceMallIds 必须配置至少一个源商场ID");
    return;
}
if (options.SourceMallIds.Any(id => id <= 0) || options.TargetMallId <= 0)
{
    Log.Error("RefreshData.SourceMallIds / TargetMallId 必须为大于0的商场ID，当前：源[{0}]，目标[{1}]",
        string.Join(",", options.SourceMallIds), options.TargetMallId);
    return;
}
if (options.SourceMallIds.Distinct().Count() != options.SourceMallIds.Count)
{
    Log.Error("RefreshData.SourceMallIds 存在重复的商场ID：{0}", string.Join(",", options.SourceMallIds));
    return;
}
if (options.SourceMallIds.Contains(options.TargetMallId))
{
    Log.Error("源商场ID与目标商场ID相同，无需迁移：{0}", options.TargetMallId);
    return;
}
if (options.PageSize <= 0)
{
    Log.Error("RefreshData.PageSize 必须为大于0的整数");
    return;
}

// 构建会员卡级映射（迁移CatSendCoupon时替换券领取限制里的卡级ID）：源商场ID -> 源卡级ID -> 目标卡级ID
var mappingConfig = options.MemberCardLevelMappings ?? new List<MemberCardLevelMappingItem>();
var memberCardLevelMapping = new Dictionary<long, Dictionary<long, long>>();
foreach (var item in mappingConfig)
{
    if (item.SourceLevelId <= 0 || item.TargetLevelId <= 0)
    {
        Log.Error("RefreshData.MemberCardLevelMappings 中的卡级ID必须为大于0的ID：源商场[{0}]，卡级[{1}] -> 卡级[{2}]",
            item.SourceMallId, item.SourceLevelId, item.TargetLevelId);
        return;
    }
    if (!memberCardLevelMapping.TryGetValue(item.SourceMallId, out var levelMapping))
    {
        levelMapping = new Dictionary<long, long>();
        memberCardLevelMapping[item.SourceMallId] = levelMapping;
    }
    if (!levelMapping.TryAdd(item.SourceLevelId, item.TargetLevelId))
    {
        Log.Error("RefreshData.MemberCardLevelMappings 存在重复映射：源商场[{0}]，卡级[{1}]", item.SourceMallId, item.SourceLevelId);
        return;
    }
}

var checkpointFile = Path.IsPathRooted(options.CheckpointFile)
    ? options.CheckpointFile
    : Path.Combine(AppContext.BaseDirectory, options.CheckpointFile);

Log.Info("开始刷数据：源商场[{0}] -> 目标商场[{1}]，每批[{2}]条，检查点[{3}]",
    string.Join(",", options.SourceMallIds), options.TargetMallId, options.PageSize, checkpointFile);
Log.Info("会员卡级映射：{0}", mappingConfig.Count == 0
    ? "未配置，不替换会员卡级ID"
    : string.Join("；", mappingConfig.Select(m => $"[{m.SourceMallId}]{m.SourceLevelId}->{m.TargetLevelId}")));

var store = new CheckpointStore(checkpointFile, options.SourceMallIds, options.TargetMallId, options.PageSize);

// 5张表各自独立处理自己的逻辑，并行执行；大表可按配置的ID区间拆成多个独立处理单元并行
// CatSendCouponRecord：MallID有索引、待迁移量远小于全表，用通用「无需排序分页」处理器（NoSortPagingRefreshProcessor）
var catSendCouponRecordRepo = new CatSendCouponRecordRefreshRepository();
var baseProcessors = new List<ITableRefreshProcessor>
{
    new CatSendCouponRefreshProcessor { MemberCardLevelMapping = memberCardLevelMapping },
    new CatPutInCouponManageRefreshProcessor(),
    new NoSortPagingRefreshProcessor<long, RefreshItem<long>>(
        tableName: nameof(CatSendCouponRecord),
        countAsync: mallIds => catSendCouponRecordRepo.CountByMallIdsAsync(mallIds),
        getBatchAsync: (mallIds, excludeIds, limit) => catSendCouponRecordRepo.GetBatchAsync(mallIds, excludeIds, limit),
        updateManyAsync: (ids, sourceMallIds, targetMallId) => catSendCouponRecordRepo.UpdateMallIdByIdsAsync(ids, sourceMallIds, targetMallId),
        keyToString: key => key.ToString(),
        canCount: true),
    new CatOperationRecordRefreshProcessor(),
    new EDSendCountRecordRefreshProcessor()
};

// 区间覆盖校验：仅输出 WARNING，不阻断启动。配了区间的表，若全表主键上下界超出区间总范围，
// 超出部分记录会被静默跳过（常见于把测试库区间直接用于生产库），此处显式告警。
if (options.TableRanges != null)
{
    try
    {
        foreach (var bp in baseProcessors)
        {
            if (!options.TableRanges.TryGetValue(bp.TableName, out var ranges) || ranges is not { Count: > 0 })
            {
                continue;
            }

            var (minId, maxId) = await bp.GetIdBoundsAsync();
            if (string.IsNullOrEmpty(minId) || string.IsNullOrEmpty(maxId))
            {
                continue; // 空表
            }

            var (minStart, lowUnbounded) = ResolveLowerBound(ranges);
            var (maxEnd, highUnbounded) = ResolveUpperBound(ranges);

            if (!lowUnbounded && minStart != null && CompareId(minId, minStart) < 0)
            {
                Log.Warn("表[{0}] 区间未覆盖全部数据：全表最小ID[{1}] 小于所有区间的最小StartId[{2}]，小于该ID的记录将被跳过，请按目标库重新划分区间", bp.TableName, minId, minStart);
            }
            if (!highUnbounded && maxEnd != null && CompareId(maxId, maxEnd) > 0)
            {
                Log.Warn("表[{0}] 区间未覆盖全部数据：全表最大ID[{1}] 大于所有区间的最大EndId[{2}]，大于该ID的记录将被跳过，请按目标库重新划分区间", bp.TableName, maxId, maxEnd);
            }
        }
    }
    catch (Exception ex)
    {
        Log.Error(ex);
        Log.Error("区间覆盖校验执行失败，已跳过校验：{0}", ex.Message);
    }
}

var processors = new List<ITableRefreshProcessor>();
foreach (var bp in baseProcessors)
{
    if (options.TableRanges != null
        && options.TableRanges.TryGetValue(bp.TableName, out var ranges)
        && ranges is { Count: > 0 })
    {
        // 无需排序分页的通用处理器是按维度索引收缩处理，本身不支持拆ID区间，忽略其区间配置
        if (bp.GetType().GetConstructor(Type.EmptyTypes) == null)
        {
            Log.Error("表[{0}] 使用「无需排序分页」处理器，不支持拆ID区间，已忽略其区间配置、按整表处理", bp.TableName);
            processors.Add(bp);
            continue;
        }

        // 拆区间：同一处理逻辑，按区间 new 出多个独立处理单元，各自独立记录分页游标
        foreach (var range in ranges)
        {
            var shard = (ITableRefreshProcessor)Activator.CreateInstance(bp.GetType())!;
            shard.SetRange(range.StartId, range.EndId);
            // 会员卡级映射按源商场配置、不随ID区间切分，拆区间后每个处理单元都需要带上
            if (shard is CatSendCouponRefreshProcessor catSendCouponProcessor)
            {
                catSendCouponProcessor.MemberCardLevelMapping = memberCardLevelMapping;
            }
            processors.Add(shard);
            Log.Info("表[{0}]启用区间并行：StartId={1}，EndId={2}", bp.TableName, range.StartId, range.EndId);
        }
    }
    else
    {
        processors.Add(bp);
    }
}

try
{
    await Task.WhenAll(processors.Select(p => p.RunAsync(options.SourceMallIds, options.TargetMallId, options.PageSize, store)));
}
finally
{
    store.Save();
    Log.Info("========== 刷数据汇总 ==========");
    foreach (var table in store.Data.Tables)
    {
        var state = table.Value;
        Log.Info("[{0}] 状态={1}，已扫描 {2}/{3}，已迁移 {4}，失败 {5}{6}",
            table.Key, state.Status, state.Processed, state.Total, state.Updated, state.FailedCount,
            string.IsNullOrEmpty(state.LastError) ? string.Empty : "，错误：" + state.LastError);
    }
    Log.Info("刷数据结束，检查点文件：{0}", checkpointFile);
}

// 双击运行时防止命令行窗口一闪而过；重定向输出或用 --no-wait 参数运行时不暂停。
if (!args.Contains("--no-wait") && !Console.IsInputRedirected)
{
    Console.WriteLine("执行结束，按回车键退出...");
    Console.ReadLine();
}

// 计算所有区间的最小 StartId；任一区间未填 StartId 表示下界不限制
static (string? bound, bool unbounded) ResolveLowerBound(List<TableRange> ranges)
{
    string? min = null;
    foreach (var r in ranges)
    {
        if (string.IsNullOrWhiteSpace(r.StartId)) return (null, true);
        if (min == null || CompareId(r.StartId, min) < 0) min = r.StartId;
    }
    return (min, false);
}

// 计算所有区间的最大 EndId；任一区间未填 EndId 表示上界不限制
static (string? bound, bool unbounded) ResolveUpperBound(List<TableRange> ranges)
{
    string? max = null;
    foreach (var r in ranges)
    {
        if (string.IsNullOrWhiteSpace(r.EndId)) return (null, true);
        if (max == null || CompareId(r.EndId, max) > 0) max = r.EndId;
    }
    return (max, false);
}

// long 主键按数值比较；ObjectId 等字符串主键按序号比较（ObjectId 十六进制字典序与时间序一致）
static int CompareId(string a, string b)
    => long.TryParse(a, out var la) && long.TryParse(b, out var lb) ? la.CompareTo(lb) : string.CompareOrdinal(a, b);
