# 引擎看板设计（Engine Dashboard）

- 日期：2026-08-09
- 作者：zhangzhiyang.28
- 涉及：mc-model-engine-mp（后端）+ mc-model-web（前端）

---

## 1. 目标与非目标

**目标**：为综合受众（业务 / SRE / 算法）提供一块只读引擎大盘，覆盖引擎当前配置、识别流水、模型使用、变更审计、商场覆盖 5 个视角。数据全部基于 MongoDB 现有集合实时聚合，不引入新采集通道，不引入预聚合表。

**非目标**：
- 不做耗时 / 超时 / P95 / P99 等延迟统计（未采集）
- 不做多模型一致性 / 影子命中率（未采集）
- 不做实时 QPS 曲线（依赖埋点，本期不做）
- 不做前端图表下钻到明细订单（超出看板范畴）
- 不做告警 / 通知（超出范畴）

---

## 2. 受众与时效性

- 受众：综合（业务 + SRE + 算法），一块大盘覆盖三类关注点
- 时效：全部实时 `count/aggregate`，无预聚合。后续如遇性能问题，另立预聚合方案

---

## 3. 数据源清单

已核实的 MongoDB 集合与字段（`mc-model-engine-pojo/src/main/java/com/jd/mallcoo/pojo/mongo/model/`）：

| 集合 | 用途 | 关键字段 |
|------|------|----------|
| `model_engine_capability` | 能力域配置 | `code / name / status / field_codes` |
| `model_engine_route` | 路由模板 | `capability_id / fields[modelVersionId,fieldCode] / status` |
| `model_engine_plan` | 方案 | `routes[routeId] / type / status / is_default` |
| `model_engine_version` | 模型版本 | `apiClientType / api_url / rateLimit / valueExtractType / fieldCodes` |
| `model_engine_field` | 业务字段 | `code / name / dataType` |
| `model_engine_subscription` | 商场订阅 | `mall_id / plan_id / status` |
| `model_engine_change_log` | 变更审计 | `entity_type / entity_id / change_type / operator / create_time` |
| `m_recognition_metadata` | 识别主表（每单一条） | `orderNo / mallId / planId / status(1/2/3) / errorCode / capabilitySnapshots / create_time` |
| `m_recognition_metadata_field` | 识别字段表 | `metadata_id / plan_id / route_id / model_version_id / field_code / status(1/3) / error_code / create_time` |

所有查询遵循项目规范：`generateNormalQuery()` 起手带 `biz_status = NORMAL` 过滤软删除。

---

## 4. 后端设计

### 4.1 模块与包路径

**新增位置**：`mc-model-engine-mp`（管理后台扁平结构，符合 `.claude/rules/directory-structure.md`）

```
mp/controller/DashboardController
mp/service/DashboardService
mp/contract/vo/dashboard/
    ├─ ConfigOverviewVo         # ① 配置概览
    ├─ RecognitionStatVo        # ② 识别观测
    ├─ ModelStatVo              # ③ 模型维度
    ├─ ChangeTimelineVo         # ④ 变更时间线
    ├─ MallCoverageVo           # ⑤ 商场覆盖
    └─ 各分区内部结构体（TrendPointVo / TopItemVo / StatusRatioVo 等）
mp/repository/DashboardRepository   # 只读聚合仓储
```

**Repository 定位**：新建 `DashboardRepository`，不直接调 `mongoTemplate`，继承 `BaseRepository<?, ?>`（泛型指到 metadata 主表或独立类，仅使用 `super.count()` / 内部 `aggregate` 方法）。或用组合方式在 `DashboardRepository` 内注入现有各 Repository。

> **决策：走组合**。`DashboardRepository` 不继承单一实体基类，而是聚合各已有 Repository + 一个 `photobonusMongoTemplate` 字段用于跨集合 aggregate，避免"看板 Repository 挂到某个实体上"的错配。同时不违反"Service 不直接用 mongoTemplate"约束（mongoTemplate 只留在 Repository 层）。

### 4.2 接口清单

统一前缀：`/dashboard/xxx`，全部 `POST`（管理后台约定 POST），无入参（②③ 内部固定近 7 天/30 天窗口）。

| 接口 | Vo | 数据源 |
|------|-----|--------|
| `/dashboard/config-overview` | `ConfigOverviewVo` | capability / plan / route / version / field / subscription |
| `/dashboard/recognition-stat` | `RecognitionStatVo` | m_recognition_metadata |
| `/dashboard/model-stat` | `ModelStatVo` | m_recognition_metadata_field + route + version |
| `/dashboard/change-timeline` | `ChangeTimelineVo`（内含 List） | model_engine_change_log |
| `/dashboard/mall-coverage` | `MallCoverageVo` | subscription + m_recognition_metadata + plan |

前端一屏并发拉 5 个接口，任一失败不阻塞其他分区（前端各自 loading）。

### 4.3 各分区 Vo 结构与查询

#### ① ConfigOverviewVo

```java
class ConfigOverviewVo {
    Integer capabilityTotal;
    Integer capabilityOnline;        // status = ONLINE
    Integer planFormalOnline;        // type=FORMAL & status=ONLINE
    Integer planFormalDraft;
    Integer planFormalOffline;
    Integer planShadowTotal;         // type=SHADOW
    Long defaultPlanId;
    String defaultPlanName;
    Integer routeTotal;
    Integer routeOnline;
    Integer routeEmptyFields;        // fields 为空的路由数（数据质量指标）
    Integer versionTotal;
    List<KeyCountVo> versionByApiClientType;  // 按 apiClientType 分组 count
    Integer fieldTotal;
    Integer subscriptionActive;      // status = ACTIVE
}
```

查询：全部 `count(query)` 或 `aggregate group`，无时间过滤。

#### ② RecognitionStatVo

```java
class RecognitionStatVo {
    List<TrendPointVo> trend7d;      // 按天聚合：{date, total, success, partial, failed}
    List<TrendPointVo> trend30d;
    StatusRatioVo statusRatio7d;     // 总量 / 成功数 / 部分成功数 / 失败数
    List<KeyCountVo> errorCodeTop10; // 近 7 天，status=FAILED，按 errorCode 分组
    List<TopItemVo> planTop10;       // 近 7 天，按 planId 分组，关联 plan.name
    List<TopItemVo> capabilityDistribution; // 近 7 天，从 metadata_field join route 得到 capability_id 分组
    BigDecimal defaultPlanCallRatio; // 近 7 天，metadata.mallId not in (subscription.mall_id) 的占比
}
```

时间窗：近 7 天固定按 `create_time >= now-7d`；近 30 天同理。

查询策略：
- 趋势：`aggregate($match date range → $group by dayOfMonth → $project)`
- 能力域分布：先查 metadata 近 7 天的 planId 集合 → 关联 plan.routes.routeId → route.capabilityId 分布。也可从 `metadata_field` 直接按 route_id 聚合后 join。**优先方案**：从 `m_recognition_metadata_field` 直接 group by `route_id` count，再回查 route 表拿 capability_id。

#### ③ ModelStatVo

```java
class ModelStatVo {
    List<ModelUsageVo> topByCalls;   // 近 7 天，metadata_field 按 model_version_id 分组 Top20
    // ModelUsageVo: versionId / versionName / apiClientType / callCount /
    //               failCount / failRatio / errorCodeTop5 / routeRefCount / planRefCount
}
```

字段级失败率：`SUM(status=3) / SUM(*)`。

静态引用关系：
- `routeRefCount` = `route.fields.modelVersionId` 中包含该 versionId 的 route 数
- `planRefCount` = 上述 route 集合被多少 plan 引用（plan.routes.routeId）

#### ④ ChangeTimelineVo

```java
class ChangeTimelineVo {
    List<ChangeItemVo> items;  // 近 50 条，按 create_time DESC
    // ChangeItemVo: entityType / entityTypeDesc / entityId / entityName / changeType / operator / createTime
}
```

`entityName` 需按 entity_type 反查对应实体的 name 字段（capability.name / plan.name / route.name / version.name / field.name），批量查完再 map。

不做前端筛选参数：50 条足以，前端本地过滤。

#### ⑤ MallCoverageVo

```java
class MallCoverageVo {
    Integer subscribedMallCount;      // distinct mall_id, status=ACTIVE
    List<TopItemVo> planCoverageTop10;// 按 plan_id 分组 subscription count
    Integer activeMall7d;             // distinct mallId from metadata WHERE create_time >= now-7d
}
```

### 4.4 错误处理与安全

- 所有接口不抛业务异常场景（纯查询），异常统一交 `GlobalExceptionHandler`
- 无入参无需 `@Validated`
- 不涉及缓存清理、无变更日志（只读）
- 遵循 `error-handling.md`：Service 返回原始 Vo，Controller 只 `BizResultUtil.success` 包裹

### 4.5 性能预估与兜底

现有量级评估（用户口头："当前量不大"，具体数字未定）：
- 配置类：均在千条以下，`count` 毫秒级
- 识别流水：假设日均 10w 单，近 7 天 70w 条 —— MongoDB `count` + `group aggregate` 可接受，秒级返回
- 若单接口超过 3s，Controller 侧不做兜底降级；改进方向记录到 `TODO`，后续加预聚合表

时间窗写死：不做"任意时间范围"入参，减少查询复杂度和缓存空间浪费。

---

## 5. 前端设计（mc-model-web）

### 5.1 路由与页面

- 路径：`/model-engine/dashboard`（或按现有 mc-model-web 路由约定微调）
- 单页视图，不使用 Tab / 子路由

### 5.2 分区布局

**一屏 12 栅格 × 2 行 grid 布局，固定高度不滚动**（要点：用户已明确"不要滚动式布局"）：

```
┌──────── 4 ────────┬──────── 5 ────────┬──── 3 ────┐
│ ① 配置概览        │ ② 识别观测        │ ④ 变更时间线│
│ 卡片矩阵          │ 趋势图+环形+Top榜 │ 时间线列表   │
│                   │                   │             │
├──────── 4 ────────┼──────── 5 ────────┤             │
│ ⑤ 商场覆盖        │ ③ 模型维度        │             │
│ 数字+榜单         │ 柱状图+Top榜      │             │
└───────────────────┴───────────────────┴─────────────┘
```

- 采用 CSS grid：`grid-template-columns: 4fr 5fr 3fr; grid-template-rows: 1fr 1fr;`
- ④ 变更时间线跨 2 行（`grid-row: span 2`）
- 各分区独立 loading / 错误态，不互相阻塞

### 5.3 组件建议

- 图表库沿用项目现有（未确认，需前端在实现阶段确认；候选 ECharts / Chart.js）
- 卡片、TableCard、榜单等复用 mc-model-web 现有组件
- 遵循 `[[tablecard-change-event-required]]`：任何 TableCard 分页必须 `@change=refresh`

### 5.4 首屏刷新

- 页面加载时并发调用 5 个接口
- 提供"手动刷新"按钮（右上角），点击后重新拉取
- 不做自动轮询（避免值班同学盯盘时给 MongoDB 加压；用户可自行刷新）

---

## 6. 目录结构落点

```
mc-model-engine-mp/src/main/java/com/jd/mallcoo/
├── controller/DashboardController.java
├── service/DashboardService.java
├── repository/DashboardRepository.java
├── contract/vo/dashboard/
│   ├── ConfigOverviewVo.java
│   ├── RecognitionStatVo.java
│   ├── ModelStatVo.java
│   ├── ModelUsageVo.java
│   ├── ChangeTimelineVo.java
│   ├── ChangeItemVo.java
│   ├── MallCoverageVo.java
│   ├── TrendPointVo.java
│   ├── TopItemVo.java
│   ├── StatusRatioVo.java
│   ├── KeyCountVo.java
```

前端待前端同学按 mc-model-web 现有约定落点，本 spec 不细化到组件文件。

---

## 7. 测试策略

- 后端：不做单测（项目现状无覆盖测试；见 codegraph blast radius 提示"no covering tests found"）；改由联调时用真实 MongoDB 环境验证 5 个接口返回结构与量级
- 前端：本地 mock 5 个接口返回，验证 grid 布局在 1440 / 1920 分辨率下不出现滚动

---

## 8. 落地顺序

1. 后端：定义 10 个 Vo → `DashboardRepository` → `DashboardService` → `DashboardController`
2. 编译验证：`mvn -T 1C -DskipTests compile`
3. 后端联调：本地 MongoDB / 测试环境跑通 5 个接口
4. 前端：定义 grid 骨架 → 5 个分区组件 → 接入接口 → 手动刷新按钮
5. 端到端联调

---

## 9. 已确认的取舍

- 全实时 count，不预聚合（用户选择）
- 不做 tab / 子路由，一屏分区（用户选择）
- 不做耗时 / 一致性 / 影子命中（数据未采集，用户明确砍掉）
- 时间窗写死 7d/30d，不做入参
- 无缓存，无自动刷新
