# UPDATE: GetXtdActList 入参调整，增加排除一级/二级分类集合

**变更日期：** 2026-08-18
**变更人员：** xiongyongchen
**需求来源：** 星天地活动列表查询需求调整
**影响范围：** 星天地活动列表查询接口（GetXtdActList）

---

## 一、变更背景

星天地活动列表查询接口（`GetXtdActList`）需要支持「排除分类」能力：调用方可传入排除的一级分类集合与二级分类集合，查询时若存在排除项，需先从结果中排除这些分类的活动，再进行其它筛选，以满足特定场景下隐藏部分分类活动的业务诉求。

---

## 二、变更内容

### 2.1 新增内容

- `GetXtdActListRequest` 新增两个字段：
  - `ExcludeCategoryIDList`：排除一级分类ID集合
  - `ExcludeSubCategoryIDList`：排除二级分类ID集合

### 2.2 修改内容

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service.ContractModel/Activity/GetXtdActListRequest.cs`

**修改位置：** `CategoryID` / `SubCategoryID` 之后，新增排除分类字段

**修改前：**
```csharp
/// <summary>
/// 一级分类ID
/// </summary>
public long? CategoryID { get; set; }

/// <summary>
/// 二级分类ID
/// </summary>
public long? SubCategoryID { get; set; }

/// <summary>
/// 开始时间（可为空）
/// </summary>
public DateTime? StartTime { get; set; }
```

**修改后：**
```csharp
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

/// <summary>
/// 排除二级分类ID集合（查询时先排除这些分类）
/// </summary>
public List<long> ExcludeSubCategoryIDList { get; set; }

/// <summary>
/// 开始时间（可为空）
/// </summary>
public DateTime? StartTime { get; set; }
```

**修改原因：** 在请求模型上暴露排除分类集合入参。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Repository/PromotionRepo.cs`

**修改位置：** `GetXtdActList` 方法签名及过滤条件构造（约 1220 行起）

**修改前：**
```csharp
public async Task<List<Promotion>> GetXtdActList(long mallId, long? categoryID, long? subCategoryID, string actSelLabel, string actLabel, DateTime? startTime, DateTime? endTime, int sort = 0, int pageIndex = 1, int pageSize = 10)
{
    var filter = Filter.And(Filter.Eq(x => x.MallID, mallId),
                           Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                           Filter.Eq(x => x.Status, Status.Normal));

    if (categoryID.HasValue && categoryID.Value > 0)
    {
        filter = Filter.And(filter, Filter.Eq(x => x.CategoryID, categoryID.Value));
    }
    if (subCategoryID.HasValue && subCategoryID.Value > 0)
    {
        filter = Filter.And(filter, Filter.Eq(x => x.SubCategoryID, subCategoryID.Value));
    }
    ...
```

**修改后：**
```csharp
public async Task<List<Promotion>> GetXtdActList(long mallId, long? categoryID, long? subCategoryID, List<long> excludeCategoryIDList, List<long> excludeSubCategoryIDList, string actSelLabel, string actLabel, DateTime? startTime, DateTime? endTime, int sort = 0, int pageIndex = 1, int pageSize = 10)
{
    var filter = Filter.And(Filter.Eq(x => x.MallID, mallId),
                           Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                           Filter.Eq(x => x.Status, Status.Normal));

    // 先排除一级分类集合
    if (excludeCategoryIDList != null && excludeCategoryIDList.Count > 0)
    {
        filter = Filter.And(filter, Filter.Where(x => !x.CategoryID.HasValue || !excludeCategoryIDList.Contains(x.CategoryID.Value)));
    }
    // 先排除二级分类集合
    if (excludeSubCategoryIDList != null && excludeSubCategoryIDList.Count > 0)
    {
        filter = Filter.And(filter, Filter.Where(x => !x.SubCategoryID.HasValue || !excludeSubCategoryIDList.Contains(x.SubCategoryID.Value)));
    }

    if (categoryID.HasValue && categoryID.Value > 0)
    {
        filter = Filter.And(filter, Filter.Eq(x => x.CategoryID, categoryID.Value));
    }
    if (subCategoryID.HasValue && subCategoryID.Value > 0)
    {
        filter = Filter.And(filter, Filter.Eq(x => x.SubCategoryID, subCategoryID.Value));
    }
    ...
```

**修改原因：** 在仓储层先按排除集合剔除对应分类的活动，再叠加正向分类、标签、时间等筛选。`CategoryID` / `SubCategoryID` 为可空类型，排除条件对空值予以保留（`!HasValue` 短路），避免误删未设置分类的活动。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActInfoService.cs`

**修改位置：** `GetXtdActList` 方法缓存键构造及仓储调用（约 346 行起）

**修改前：**
```csharp
var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache($"{request.MallID}_{request.CategoryID}_{request.SubCategoryID}_{request.ActSelLabel}_{request.ActLabel}_{request.StartTime}_{request.EndTime}_{request.Sort}_{request.PageIndex}_{request.PageSize}_XtdActList", async () =>
{
    return await promotionRepo.GetXtdActList(
        mallId: request.MallID,
        categoryID: request.CategoryID,
        subCategoryID: request.SubCategoryID,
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

**修改原因：** 将排除集合透传至仓储层；同时将排除集合拼入缓存键，避免不同排除条件复用同一缓存导致返回错误结果。缓存键构造抽为局部变量，规避 C# 字符串插值中三元表达式因 `:` 被解析为格式符导致的编译错误。

---

### 2.3 删除内容

- 无

---

## 三、影响分析

### 3.1 受影响模块

- **星天地活动列表查询接口：** 入参新增两个可选字段，查询条件增加排除分类逻辑
- **本地缓存：** 缓存键纳入排除集合，避免缓存串数据

### 3.2 兼容性

- [x] 向后兼容（新增字段均为可选，不传时行为与改动前一致）
- [ ] 需要数据迁移
- [ ] 需要配置更新
- [x] 需要前端配合修改（如需使用排除能力，前端需传入对应集合）
- [ ] 需要通知其他系统

### 3.3 风险点

1. **排除与正向分类同时传入：** 当 `ExcludeCategoryIDList` 与 `CategoryID` 同时传入时，若 `CategoryID` 落在排除集合内，结果为空，属业务侧自行约束，逻辑上无歧义。
2. **缓存键膨胀：** 排除集合较大时缓存键变长，但量级可控，30 秒短缓存下可接受。

---

## 四、测试要点

### 4.1 功能测试

- [ ] 不传排除集合时，结果与改动前一致
- [ ] 传入排除一级分类集合，结果中不含对应一级分类活动
- [ ] 传入排除二级分类集合，结果中不含对应二级分类活动
- [ ] 排除集合与正向分类、标签、时间筛选叠加后结果正确
- [ ] 排除集合为空集合或 null 时行为一致

### 4.2 回归测试

- [ ] 星天地活动列表分页、排序正常
- [ ] 同一商场不同排除条件缓存不串数据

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

- [ ] 不传排除集合时列表正常
- [ ] 传入排除集合时列表正确剔除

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
- 仓储方法：`PromotionRepo.GetXtdActList`

---

## 八、变更历史

| 版本 | 日期 | 修改人 | 修改内容 |
|------|------|--------|----------|
| v1.0 | 2026-08-18 | xiongyongchen | 初始版本：新增排除一级/二级分类集合入参 |
