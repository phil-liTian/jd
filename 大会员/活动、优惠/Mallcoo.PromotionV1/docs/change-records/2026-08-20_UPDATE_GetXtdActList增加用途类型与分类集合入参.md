# UPDATE: GetXtdActList 增加用途类型与一/二级分类集合入参

**变更日期：** 2026-08-20
**变更人员：** xiongyongchen
**需求来源：** 星天地活动列表查询需求调整
**影响范围：** 星天地活动列表查询接口（GetXtdActList）

---

## 一、变更背景

星天地活动列表查询接口（`GetXtdActList`）原仅支持按 `UsedForType = Activity`（活动）固定查询，且一/二级分类仅支持单值筛选、筛选标签仅用于入参筛选而未在响应中返回。业务侧需要：
1. 支持切换查询「活动」或「优惠」数据；
2. 支持按一/二级分类**集合**筛选（命中集合内任一分类即返回）；
3. 响应中返回活动筛选标签列表（与活动特色标签 `ActLabels` 同格式），供前端展示；
4. 报名人数、支付类型与金额、积分仅在查询「活动」时计算返回；查询「优惠」时不处理这些字段（场次查询亦跳过），避免无意义开销。

因此新增 `UsedForType`（用途类型）、`CategoryIDList`（一级分类ID集合）、`SubCategoryIDList`（二级分类ID集合）三个入参，并在响应项中新增 `ActSelLabels` 字段。

---

## 二、变更内容

### 2.1 新增内容

- `GetXtdActListRequest` 新增三个字段：
  - `UsedForType`：用途类型，1-活动（默认），2-优惠
  - `CategoryIDList`：一级分类ID集合（命中集合内任一分类）
  - `SubCategoryIDList`：二级分类ID集合（命中集合内任一分类）
- `GetXtdActListItem` 响应项新增字段：
  - `ActSelLabels`：活动筛选标签（`List<string>`，与 `ActLabels` 同格式，按 `Sort` 倒序取 `Title`）
- `PromotionRepo.GetXtdActList` 仓储方法新增同名参数，过滤条件支持用途类型切换与分类集合命中。
- `ActInfoService.GetXtdActList` 响应处理按用途类型分支：活动才计算报名人数、支付类型/金额/积分并查询场次；优惠跳过这些处理。

### 2.2 修改内容

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service.ContractModel/Activity/GetXtdActListRequest.cs`

**修改位置：** `ActLabel` 之后新增 `UsedForType`；`CategoryID` / `SubCategoryID` 之后新增 `CategoryIDList` / `SubCategoryIDList`

**修改前：**
```csharp
/// <summary>
/// 活动标签
/// </summary>
public string ActLabel { get; set; }

/// <summary>
/// 一级分类ID
/// </summary>
public long? CategoryID { get; set; }

/// <summary>
/// 二级分类ID
/// </summary>
public long? SubCategoryID { get; set; }

/// <summary>
/// 排除一级分类ID集合（查询时先排除这些分类）
/// </summary>
public List<long> ExcludeCategoryIDList { get; set; }
```

**修改后：**
```csharp
/// <summary>
/// 活动标签
/// </summary>
public string ActLabel { get; set; }

/// <summary>
/// 用途类型：1-活动（默认），2-优惠
/// </summary>
public int UsedForType { get; set; } = 1;

/// <summary>
/// 一级分类ID
/// </summary>
public long? CategoryID { get; set; }

/// <summary>
/// 二级分类ID
/// </summary>
public long? SubCategoryID { get; set; }

/// <summary>
/// 一级分类ID集合（查询时命中集合内任一分类）
/// </summary>
public List<long> CategoryIDList { get; set; }

/// <summary>
/// 二级分类ID集合（查询时命中集合内任一分类）
/// </summary>
public List<long> SubCategoryIDList { get; set; }

/// <summary>
/// 排除一级分类ID集合（查询时先排除这些分类）
/// </summary>
public List<long> ExcludeCategoryIDList { get; set; }
```

**修改原因：** 在请求模型上暴露用途类型与分类集合入参；`UsedForType` 默认 1，保持历史调用方行为不变。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Repository/PromotionRepo.cs`

**修改位置：** `GetXtdActList` 方法签名及过滤条件构造（约 1222 行起）

**修改前：**
```csharp
public async Task<List<Promotion>> GetXtdActList(long mallId, long? categoryID, long? subCategoryID, List<long> excludeCategoryIDList, List<long> excludeSubCategoryIDList, string actSelLabel, string actLabel, DateTime? startTime, DateTime? endTime, int sort = 0, int pageIndex = 1, int pageSize = 10)
{
    var filter = Filter.And(Filter.Eq(x => x.MallID, mallId),
                           Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                           Filter.Eq(x => x.Status, Status.Normal));
    ...
    if (categoryID.HasValue && categoryID.Value > 0)
    {
        filter = Filter.And(filter, Filter.Eq(x => x.CategoryID, categoryID.Value));
    }
    if (subCategoryID.HasValue && subCategoryID.Value > 0)
    {
        filter = Filter.And(filter, Filter.Eq(x => x.SubCategoryID, subCategoryID.Value));
    }
```

**修改后：**
```csharp
public async Task<List<Promotion>> GetXtdActList(long mallId, long? categoryID, long? subCategoryID, List<long> excludeCategoryIDList, List<long> excludeSubCategoryIDList, string actSelLabel, string actLabel, DateTime? startTime, DateTime? endTime, int usedForType = 1, List<long> categoryIdList = null, List<long> subCategoryIdList = null, int sort = 0, int pageIndex = 1, int pageSize = 10)
{
    // 用途类型：1-活动（默认），2-优惠；非 1/2 取值归一到活动
    var promotionUsedForType = usedForType == 2 ? PromotionUsedForType.Promotion : PromotionUsedForType.Activity;

    var filter = Filter.And(Filter.Eq(x => x.MallID, mallId),
                           Filter.Eq(x => x.UsedForType, promotionUsedForType),
                           Filter.Eq(x => x.Status, Status.Normal));
    ...
    if (categoryID.HasValue && categoryID.Value > 0)
    {
        filter = Filter.And(filter, Filter.Eq(x => x.CategoryID, categoryID.Value));
    }
    if (subCategoryID.HasValue && subCategoryID.Value > 0)
    {
        filter = Filter.And(filter, Filter.Eq(x => x.SubCategoryID, subCategoryID.Value));
    }
    // 一级分类ID集合（命中集合内任一分类）
    if (categoryIdList != null && categoryIdList.Count > 0)
    {
        filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
    }
    // 二级分类ID集合（命中集合内任一分类）
    if (subCategoryIdList != null && subCategoryIdList.Count > 0)
    {
        filter = Filter.And(filter, Filter.Where(x => x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value)));
    }
```

**修改原因：**
1. `UsedForType` 由硬编码 `Activity` 改为按入参映射 `PromotionUsedForType` 枚举（1→Activity，2→Promotion），非 1/2 取值归一到活动，保证默认行为与历史一致。
2. 新增分类集合命中条件，使用 `HasValue && Contains` 模式，仅命中非空且在集合内的分类，与既有 `GetUserCardTypePromotionList` / `GetPromotionFilter` 的写法保持一致。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActInfoService.cs`

**修改位置：** `GetXtdActList` 方法缓存键构造及仓储调用（约 346 行起）

**修改前：**
```csharp
var excludeCategoryKey = request.ExcludeCategoryIDList != null && request.ExcludeCategoryIDList.Count > 0 ? string.Join("_", request.ExcludeCategoryIDList) : "";
var excludeSubCategoryKey = request.ExcludeSubCategoryIDList != null && request.ExcludeSubCategoryIDList.Count > 0 ? string.Join("_", request.ExcludeSubCategoryIDList) : "";
var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache($"{request.MallID}_{request.CategoryID}_{request.SubCategoryID}_{excludeCategoryKey}_{excludeSubCategoryKey}_{request.ActSelLabel}_{request.ActLabel}_{request.StartTime}_{request.EndTime}_{request.Sort}_{request.PageIndex}_{request.PageSize}_XtdActList", async () =>
{
    return await promotionRepo.GetXtdActList(
        mallId: request.MallID,
        categoryID: request.CategoryID,
        subCategoryID: request.SubCategoryID,
        excludeCategoryIDList: request.ExcludeCategoryIDList,
        excludeSubCategoryIDList: request.ExcludeSubCategoryIDList,
        actSelLabel: request.ActSelLabel,
        actLabel: request.ActLabel,
        startTime: request.StartTime,
        endTime: request.EndTime,
        sort: request.Sort,
        pageIndex: request.PageIndex,
        pageSize: request.PageSize
    );
}, seconds: 30);
```

**修改后：**
```csharp
var excludeCategoryKey = request.ExcludeCategoryIDList != null && request.ExcludeCategoryIDList.Count > 0 ? string.Join("_", request.ExcludeCategoryIDList) : "";
var excludeSubCategoryKey = request.ExcludeSubCategoryIDList != null && request.ExcludeSubCategoryIDList.Count > 0 ? string.Join("_", request.ExcludeSubCategoryIDList) : "";
var categoryKey = request.CategoryIDList != null && request.CategoryIDList.Count > 0 ? string.Join("_", request.CategoryIDList) : "";
var subCategoryKey = request.SubCategoryIDList != null && request.SubCategoryIDList.Count > 0 ? string.Join("_", request.SubCategoryIDList) : "";
var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache($"{request.MallID}_{request.UsedForType}_{request.CategoryID}_{request.SubCategoryID}_{categoryKey}_{subCategoryKey}_{excludeCategoryKey}_{excludeSubCategoryKey}_{request.ActSelLabel}_{request.ActLabel}_{request.StartTime}_{request.EndTime}_{request.Sort}_{request.PageIndex}_{request.PageSize}_XtdActList", async () =>
{
    return await promotionRepo.GetXtdActList(
        mallId: request.MallID,
        categoryID: request.CategoryID,
        subCategoryID: request.SubCategoryID,
        excludeCategoryIDList: request.ExcludeCategoryIDList,
        excludeSubCategoryIDList: request.ExcludeSubCategoryIDList,
        actSelLabel: request.ActSelLabel,
        actLabel: request.ActLabel,
        startTime: request.StartTime,
        endTime: request.EndTime,
        usedForType: request.UsedForType,
        categoryIdList: request.CategoryIDList,
        subCategoryIdList: request.SubCategoryIDList,
        sort: request.Sort,
        pageIndex: request.PageIndex,
        pageSize: request.PageSize
    );
}, seconds: 30);
```

**修改原因：** 将用途类型与分类集合透传至仓储层；同时将 `UsedForType`、分类集合拼入缓存键，避免不同用途/分类条件复用同一缓存导致返回错误结果。缓存键构造仍抽为局部变量，规避 C# 字符串插值中三元表达式因 `:` 被解析为格式符导致的编译错误。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service.ContractModel/Activity/GetXtdActListResponse.cs`

**修改位置：** `GetXtdActListItem` 中 `ActLabels` 之后新增 `ActSelLabels`

**修改前：**
```csharp
/// <summary>
/// 活动特色标签
/// </summary>
public List<string> ActLabels { get; set; } = new List<string>();

/// <summary>
/// 活动地址
/// </summary>
public string ActAddress { get; set; }
```

**修改后：**
```csharp
/// <summary>
/// 活动特色标签
/// </summary>
public List<string> ActLabels { get; set; } = new List<string>();

/// <summary>
/// 活动筛选标签
/// </summary>
public List<string> ActSelLabels { get; set; } = new List<string>();

/// <summary>
/// 活动地址
/// </summary>
public string ActAddress { get; set; }
```

**修改原因：** 在响应项中暴露筛选标签列表，与特色标签 `ActLabels` 同格式（`List<string>`），便于前端统一渲染。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActInfoService.cs`（筛选标签填充）

**修改位置：** `GetXtdActList` 循环体内，填充 `ActLabels` 之后新增填充 `ActSelLabels`（约 406 行起）

**修改前：**
```csharp
// 活动特色标签
var labelList = new List<string>();
if (item.SpecialTagList != null && item.SpecialTagList.Count > 0)
{
    labelList = item.SpecialTagList.OrderByDescending(x => x.Sort).Select(o => o.Title).ToList();
}

actItem.ActLabels = labelList;
```

**修改后：**
```csharp
// 活动特色标签
var labelList = new List<string>();
if (item.SpecialTagList != null && item.SpecialTagList.Count > 0)
{
    labelList = item.SpecialTagList.OrderByDescending(x => x.Sort).Select(o => o.Title).ToList();
}

actItem.ActLabels = labelList;

// 活动筛选标签
var selLabelList = new List<string>();
if (item.ActFilterList != null && item.ActFilterList.Count > 0)
{
    selLabelList = item.ActFilterList.OrderByDescending(x => x.Sort).Select(o => o.Title).ToList();
}

actItem.ActSelLabels = selLabelList;
```

**修改原因：** 从 `Promotion.ActFilterList`（筛选项集合）按 `Sort` 倒序取 `Title`，填充到 `ActSelLabels`，与特色标签 `ActLabels`（取自 `SpecialTagList`）处理方式一致。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActInfoService.cs`（响应处理按用途分支）

**修改位置：** `GetXtdActList` 方法场次查询（约 377 行起）与循环体内报名人数/支付字段处理（约 417 行起）

**修改前：**
```csharp
// 获取场次信息（缓存10秒）
var sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_XtdSessionList", async () =>
{
    return await promotionSessionRepo.GetAllSessionListV2(
        mallId: request.MallID,
        promotionIdList: promotionList.Select(o => o.ID).ToList()
    );
}, seconds: 10);

foreach (var item in promotionList)
{
    ...
    // 计算报名人数
    long signCount = 0;
    if (sessionList != null && sessionList.Count > 0)
    {
        ...
    }
    actItem.SignCount = signCount;

    // 支付类型和金额
    actItem.PayType = item.PayType;
    actItem.PayAmount = ...;
    actItem.PayBonus = ...;

    // 活动状态
    ...
}
```

**修改后：**
```csharp
// 活动才需要场次信息用于计算报名人数（缓存10秒）；优惠无需报名人数
var isActivity = request.UsedForType != 2;
List<PromotionSession> sessionList = null;
if (isActivity)
{
    sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_XtdSessionList", async () =>
    {
        return await promotionSessionRepo.GetAllSessionListV2(
            mallId: request.MallID,
            promotionIdList: promotionList.Select(o => o.ID).ToList()
        );
    }, seconds: 10);
}

foreach (var item in promotionList)
{
    ...
    // 报名人数、支付类型与金额、积分仅活动处理；优惠无需处理
    if (isActivity)
    {
        // 计算报名人数
        long signCount = 0;
        if (sessionList != null && sessionList.Count > 0)
        {
            ...
        }
        actItem.SignCount = signCount;

        // 支付类型和金额
        actItem.PayType = item.PayType;
        actItem.PayAmount = ...;
        actItem.PayBonus = ...;
    }

    // 活动状态
    ...
}
```

**修改原因：** 报名人数依赖场次数据，支付类型/金额/积分为活动专属语义；查询优惠时这些字段无意义，故整体跳过，同时跳过场次查询以减少一次 Mongo 读与缓存填充。`isActivity = request.UsedForType != 2`，与仓储层「2 才是优惠」的口径一致，非 2（含默认 1 与非法值）均按活动处理，保证默认行为不变。

---

### 2.3 删除内容

- 无

---

## 三、影响分析

### 3.1 受影响模块

- **星天地活动列表查询接口：** 入参新增三个可选字段，支持按用途类型与分类集合筛选；响应项新增筛选标签列表；优惠查询不再返回报名人数/支付类型/金额/积分
- **本地缓存：** 缓存键纳入用途类型与分类集合，避免缓存串数据

### 3.2 兼容性

- [x] 向后兼容（新增字段均有默认值/可选，不传时行为与改动前一致；`UsedForType` 默认 1，仓储默认 `Activity`）
- [ ] 需要数据迁移
- [ ] 需要配置更新
- [x] 需要前端配合修改（如需使用优惠查询或集合筛选，前端需传入对应参数）
- [ ] 需要通知其他系统

### 3.3 风险点

1. **用途类型非法值：** `UsedForType` 非 1/2 时归一到活动（默认），不会抛异常，行为可预期。
2. **集合与单值同时传入：** `CategoryIDList` 与 `CategoryID` 同时传入时为「且」关系（同时满足），属业务侧自行约束，逻辑上无歧义。
3. **缓存键膨胀：** 分类集合较大时缓存键变长，但量级可控，30 秒短缓存下可接受。

---

## 四、测试要点

### 4.1 功能测试

- [ ] 不传新参数时，结果与改动前一致（默认查活动）
- [ ] 传 `UsedForType=2`，返回优惠数据
- [ ] 传 `UsedForType` 非 1/2，按活动查询
- [ ] 传入 `CategoryIDList`，结果仅含集合内一级分类
- [ ] 传入 `SubCategoryIDList`，结果仅含集合内二级分类
- [ ] 集合筛选与正向单值分类、排除集合、标签、时间筛选叠加后结果正确
- [ ] 集合为空集合或 null 时行为一致
- [ ] 响应中 `ActSelLabels` 正确返回筛选标签，按 Sort 倒序
- [ ] 活动查询：`SignCount` / `PayType` / `PayAmount` / `PayBonus` 正常返回
- [ ] 优惠查询：`SignCount` / `PayType` / `PayAmount` / `PayBonus` 保持默认值（0/枚举默认），场次不查询

### 4.2 回归测试

- [ ] 星天地活动列表分页、排序正常
- [ ] 同一商场不同用途/分类条件缓存不串数据

### 4.3 测试环境

- [x] 开发环境编译通过（`dotnet build` 0 Error）
- [ ] 测试环境测试通过
- [ ] 预发布环境验证

---

## 五、部署说明

### 5.1 部署前准备

- [ ] 备份 MongoDB 数据库
- [ ] 备份配置文件

### 5.2 部署步骤

1. 更新 `Mc.Mall.ClientApp.Service.ContractModel`、`Mc.Mall.ClientApp.Service`、`Mc.Mall.ClientApp.Repository`、`Mc.Mall.ClientApp.API.HostCore` 项目
2. 重启应用程序池
3. 验证 `GetXtdActList` 接口可用

### 5.3 部署后验证

- [ ] 不传新参数时列表正常
- [ ] 传 `UsedForType=2` 返回优惠数据
- [ ] 传分类集合筛选正确

---

## 六、回滚方案

### 6.1 代码回滚

```bash
git revert <commit-hash>
```

### 6.2 数据回滚

无需数据回滚（未变更数据结构）。

### 6.3 配置回滚

无需配置回滚。

---

## 七、相关文档

- 接口位置：`ActivityController.GetXtdActList`
- 请求模型：`GetXtdActListRequest`
- 响应模型：`GetXtdActListItem`（新增 `ActSelLabels`）
- 仓储方法：`PromotionRepo.GetXtdActList`
- 用途枚举：`Mc.Mall.Enum.PromotionUsedForType`（Activity=1, Promotion=2）

---

## 八、变更历史

| 版本 | 日期 | 修改人 | 修改内容 |
|------|------|--------|----------|
| v1.0 | 2026-08-20 | xiongyongchen | 初始版本：新增 UsedForType、CategoryIDList、SubCategoryIDList 入参 |
| v1.1 | 2026-08-20 | xiongyongchen | 响应项新增 ActSelLabels 筛选标签列表 |
| v1.2 | 2026-08-20 | xiongyongchen | 优惠查询跳过报名人数、支付类型/金额/积分及场次查询 |
