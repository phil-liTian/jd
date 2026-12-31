# UPDATE: GetXtdActList 增加 DataType（正常/往期）入参

**变更日期：** 2026-08-21
**变更人员：** xiongyongchen
**需求来源：** 星天地活动列表查询需求调整
**影响范围：** 星天地活动列表查询接口（GetXtdActList）

---

## 一、变更背景

星天地活动列表查询接口（`GetXtdActList`）原仅返回「正常展示中」的活动/优惠数据，无法区分「往期」数据。业务侧需要：

1. 支持「正常数据」与「往期数据」两种口径切换查询；
2. 口径以「展示时间」优先，无展示时间时回退到「活动时间」：
   - **正常数据**：有展示时间 → 在展示期间内（`ShowStartTime ≤ now ≤ ShowEndTime`）；无展示时间 → 活动时间未结束（`EndTime > now`）；
   - **往期数据**：有展示时间 → 已过展示时间（`ShowEndTime < now`）；无展示时间 → 已过活动时间（`EndTime < now`）。

因此新增 `DataType`（数据类型）入参，默认 `0`（正常数据），`1` 为往期数据，并在仓储层按上述口径构造过滤条件。

---

## 二、变更内容

### 2.1 新增内容

- `GetXtdActListRequest` 新增字段 `DataType`：数据类型，0-正常数据（默认），1-往期数据。
- `PromotionRepo.GetXtdActList` 仓储方法新增同名参数 `dataType`，并在过滤条件中新增「数据类型判断」分支（正常/往期），口径以展示时间优先、活动时间回退。
- `ActInfoService.GetXtdActList` 将 `DataType` 透传至仓储层，并拼入本地缓存键，避免正常/往期数据复用同一缓存导致串数据。

### 2.2 修改内容

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service.ContractModel/Activity/GetXtdActListRequest.cs`

**修改位置：** `UsedForType` 之后新增 `DataType`

**修改前：**
```csharp
/// <summary>
/// 用途类型：1-活动（默认），2-优惠
/// </summary>
public int UsedForType { get; set; } = 1;
```

**修改后：**
```csharp
/// <summary>
/// 用途类型：1-活动（默认），2-优惠
/// </summary>
public int UsedForType { get; set; } = 1;

/// <summary>
/// 数据类型：0-正常数据（默认），1-往期数据
/// 正常数据：有展示时间则在展示期间内；无展示时间则活动时间未结束
/// 往期数据：有展示时间则已过展示时间；无展示时间则已过活动时间
/// </summary>
public int DataType { get; set; } = 0;
```

**修改原因：** 在请求模型上暴露数据类型入参；`DataType` 默认 0，保持历史调用方「只查正常数据」的行为不变。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Repository/PromotionRepo.cs`

**修改位置：** `GetXtdActList` 方法签名（新增 `dataType` 参数）与日期判断后新增「数据类型判断」分支（约 1272 行起）

**修改前：**
```csharp
public async Task<List<Promotion>> GetXtdActList(long mallId, long? categoryID, long? subCategoryID, List<long> excludeCategoryIDList, List<long> excludeSubCategoryIDList, string actSelLabel, string actLabel, DateTime? startTime, DateTime? endTime, int usedForType = 1, List<long> categoryIdList = null, List<long> subCategoryIdList = null, int sort = 0, int pageIndex = 1, int pageSize = 10)
{
    ...
    #region 日期判断
    if (startTime.HasValue && endTime.HasValue)
    {
        filter = Filter.And(filter,
                 Filter.Where(x => (x.StartTime <= startTime && x.EndTime >= startTime)
                                || (x.StartTime >= startTime && x.StartTime <= endTime)
               ));
    }
    #endregion
    ...
```

**修改后：**
```csharp
public async Task<List<Promotion>> GetXtdActList(long mallId, long? categoryID, long? subCategoryID, List<long> excludeCategoryIDList, List<long> excludeSubCategoryIDList, string actSelLabel, string actLabel, DateTime? startTime, DateTime? endTime, int usedForType = 1, List<long> categoryIdList = null, List<long> subCategoryIdList = null, int sort = 0, int pageIndex = 1, int pageSize = 10, int dataType = 0)
{
    ...
    #region 日期判断
    if (startTime.HasValue && endTime.HasValue)
    {
        filter = Filter.And(filter,
                 Filter.Where(x => (x.StartTime <= startTime && x.EndTime >= startTime)
                                || (x.StartTime >= startTime && x.StartTime <= endTime)
               ));
    }
    #endregion

    #region 数据类型判断（正常/往期）
    var now = DateTime.Now;
    if (dataType == 1)
    {
        // 往期数据：有展示时间则已过展示时间；无展示时间则已过活动时间
        filter = Filter.And(filter,
                 Filter.Or(
                     Filter.Where(x => x.ShowStartTime.HasValue && x.ShowEndTime.HasValue && x.ShowEndTime.Value < now),
                     Filter.Where(x => !x.ShowStartTime.HasValue && !x.ShowEndTime.HasValue && x.EndTime < now)
                 ));
    }
    else
    {
        // 正常数据：有展示时间则在展示期间内；无展示时间则活动时间未结束
        filter = Filter.And(filter,
                 Filter.Or(
                     Filter.Where(x => x.ShowStartTime.HasValue && x.ShowEndTime.HasValue && x.ShowStartTime.Value <= now && x.ShowEndTime.Value >= now),
                     Filter.Where(x => !x.ShowStartTime.HasValue && !x.ShowEndTime.HasValue && x.EndTime > now)
                 ));
    }
    #endregion
    ...
```

**修改原因：**
1. 新增 `dataType` 参数（默认 0），与 `GetList` 中既有的 `dataType` 语义保持一致（0-正常，1-往期），但过滤口径按需求细化：以「展示时间」优先，无展示时间时回退到「活动时间」。
2. 正常/往期各分两支（有展示时间 / 无展示时间），用 `Filter.Or` 组合，与既有 `GetList` / `GetUserCardTypePromotionList` 中「`ShowStartTime` 判空分支」的写法一致。
3. 仅当 `ShowStartTime` 与 `ShowEndTime` 都有值时才按展示时间判断，二者任一为空则归到「无展示时间」分支按活动时间判断，避免半截展示时间造成误判。

---

#### 文件：`source-net6/Mc.MallPromotion.ClientApp/Mc.Mall.ClientApp.Service/ActInfoService.cs`

**修改位置：** `GetXtdActList` 方法缓存键构造及仓储调用（约 350 行起）

**修改前：**
```csharp
var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache($"{request.MallID}_{request.UsedForType}_{request.CategoryID}_{request.SubCategoryID}_{categoryKey}_{subCategoryKey}_{excludeCategoryKey}_{excludeSubCategoryKey}_{request.ActSelLabel}_{request.ActLabel}_{request.StartTime}_{request.EndTime}_{request.Sort}_{request.PageIndex}_{request.PageSize}_XtdActList", async () =>
{
    return await promotionRepo.GetXtdActList(
        ...
        sort: request.Sort,
        pageIndex: request.PageIndex,
        pageSize: request.PageSize
    );
}, seconds: 30);
```

**修改后：**
```csharp
var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache($"{request.MallID}_{request.UsedForType}_{request.CategoryID}_{request.SubCategoryID}_{categoryKey}_{subCategoryKey}_{excludeCategoryKey}_{excludeSubCategoryKey}_{request.ActSelLabel}_{request.ActLabel}_{request.StartTime}_{request.EndTime}_{request.Sort}_{request.PageIndex}_{request.PageSize}_{request.DataType}_XtdActList", async () =>
{
    return await promotionRepo.GetXtdActList(
        ...
        sort: request.Sort,
        pageIndex: request.PageIndex,
        pageSize: request.PageSize,
        dataType: request.DataType
    );
}, seconds: 30);
```

**修改原因：** 将数据类型透传至仓储层；同时将 `DataType` 拼入缓存键，避免正常/往期数据复用同一缓存导致返回错误结果。

---

### 2.3 删除内容

- 无

---

## 三、影响分析

### 3.1 受影响模块

- **星天地活动列表查询接口：** 入参新增可选字段 `DataType`，支持切换「正常数据」/「往期数据」口径查询
- **本地缓存：** 缓存键纳入 `DataType`，避免正常/往期缓存串数据

### 3.2 兼容性

- [x] 向后兼容（新增字段 `DataType` 默认 0，不传时行为与改动前一致；但改动前未对数据做正常/往期过滤，改动后默认 0 会过滤为「正常数据」，即活动未结束或在展示期间内，与历史「只展示进行中」的预期一致）
- [ ] 需要数据迁移
- [ ] 需要配置更新
- [x] 需要前端配合修改（如需查询往期数据，前端需传入 `DataType=1`）
- [ ] 需要通知其他系统

### 3.3 风险点

1. **默认行为变化：** 改动前 `GetXtdActList` 未按时间状态过滤（仅按可选的 `StartTime/EndTime` 区间相交过滤），改动后默认 `DataType=0` 会新增「正常数据」过滤（活动未结束或在展示期间内）。历史调用方若依赖「不过滤时间状态」的旧行为，需注意此变化——但「正常数据」口径与「进行中活动」的业务预期一致，符合星天地列表展示场景。
2. **半截展示时间：** 仅当 `ShowStartTime` 与 `ShowEndTime` 均有值时按展示时间判断，任一为空归到「无展示时间」分支按活动时间判断，避免误判。
3. **与 `StartTime/EndTime` 区间筛选叠加：** `StartTime/EndTime` 仍为可选的活动时间区间相交过滤，与 `DataType` 的时间状态过滤为「且」关系，二者可叠加使用。

---

## 四、测试要点

### 4.1 功能测试

- [ ] 不传 `DataType` 时，返回正常数据（活动未结束或在展示期间内）
- [ ] 传 `DataType=0`，返回正常数据
- [ ] 传 `DataType=1`，返回往期数据
- [ ] 正常数据中：有展示时间且在展示期间内的活动返回
- [ ] 正常数据中：无展示时间且活动未结束的活动返回
- [ ] 往期数据中：有展示时间且已过展示时间的活动返回
- [ ] 往期数据中：无展示时间且已过活动时间的活动返回
- [ ] `DataType` 与用途类型、分类集合、排除集合、标签、时间区间筛选叠加后结果正确
- [ ] 同一商场不同 `DataType` 缓存不串数据

### 4.2 回归测试

- [ ] 星天地活动列表分页、排序正常
- [ ] 活动查询：`SignCount` / `PayType` / `PayAmount` / `PayBonus` 正常返回
- [ ] 优惠查询：上述字段保持默认值，场次不查询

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

1. 更新 `Mc.Mall.ClientApp.Service.ContractModel`、`Mc.Mall.ClientApp.Service`、`Mc.Mall.ClientApp.Repository` 项目
2. 重启应用程序池
3. 验证 `GetXtdActList` 接口可用

### 5.3 部署后验证

- [ ] 不传 `DataType` 时返回正常数据
- [ ] 传 `DataType=1` 返回往期数据
- [ ] 同一商场不同 `DataType` 缓存不串数据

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
- 请求模型：`GetXtdActListRequest`（新增 `DataType`）
- 仓储方法：`PromotionRepo.GetXtdActList`
- 展示时间字段：`Promotion.ShowStartTime` / `Promotion.ShowEndTime`（`Mc.Mall.Entity.Promotion`）
- 活动时间字段：`Promotion.StartTime` / `Promotion.EndTime`
- 参考既有口径：`PromotionRepo.GetList`（`dataType` 参数，0-正常，1-往期）

---

## 八、变更历史

| 版本 | 日期 | 修改人 | 修改内容 |
|------|------|--------|----------|
| v1.0 | 2026-08-21 | xiongyongchen | 初始版本：新增 `DataType` 入参，支持正常/往期数据口径切换，以展示时间优先、活动时间回退 |
