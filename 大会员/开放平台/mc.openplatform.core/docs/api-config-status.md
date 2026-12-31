# 开放平台 API 配置（ApiConfig）状态说明

> 项目：`mc.openplatform.core` / `mc-open-platform`  
> 创建时间：2026-07-23  
> 数据来源：MongoDB 集合 `ApiConfig`  
> 管理端：`mc-open-platform`（MP 后台接口配置）  
> 运行时：`mc-open-platform` → `ApiConfigService.invoke`（经 `Service_Open2` 的 `apiConfig/invoke` 转发）

---

## 一、背景

开放平台对外 API 的路由、参数映射、内外部 URL 等配置存储在 MongoDB 的 `ApiConfig` 集合中。每条记录代表一个对外接口版本，通过 **`Status`** 字段控制其在配置管理、文档中心、运行时转发中的业务状态。

实体定义见：

- Java：`mc-open-platform/mc-open-model/.../entity/ApiConfig.java`
- .NET：`Mc.OpenPlatform.Entity/Basic/ApiConfig.cs`

---

## 二、Status（数据状态）

| Status | 含义 | 说明 |
|--------|------|------|
| **0** | 待发布 | 新建或编辑中的草稿，未对外启用 |
| **1** | 预发布 | 已发布到预发环境，可用于联调；文档为**预览**状态，文档平台不可见 |
| **2** | 已下架 | 历史版本或主动下线，不再对外提供服务 |
| **3** | 已上线 | 生产环境正式生效；文档推送到文档中心**待审核**列表 |

> 枚举注释来源：`ApiConfigDetailDTO`、`ApiConfigService.updatePublishStatus`（`mc-open-platform`）。

### 2.1 状态变更时的副作用

| 目标 Status | 写入字段 | 其它行为 |
|-------------|----------|----------|
| **1（预发布）** | `PublishTime` = 当前时间 | 自动生成 Markdown 文档（预览模式） |
| **3（已上线）** | 若 `FirstOnlineTime` 为空则写入当前时间 | `HideFlag` 置为 `false`；热更新记录还原真实 `ApiUrl`；同步处理同 URL 关联记录；生成文档（非预览） |

### 2.2 运行时转发规则（`invoke`）

根据 `ApiUrl` 查配置后：

| Status | 行为 |
|--------|------|
| **0** | 拒绝：`SERVICE_STATUS_NOT_PUBLISH`（未发布） |
| **1** | **允许**提供服务（预发布环境联调） |
| **2** | 拒绝：`SERVICE_STATUS_IS_DOWN`（已下架） |
| **3** | **允许**提供服务（生产正式接口） |

当同一 `ApiUrl` 存在多条记录时，仅 **`Status == 1` 或 `Status == 3`** 的记录参与匹配；若同时存在多条有效记录，抛出 `SERVICE_DUPLICATE`。

### 2.3 编辑与删除限制

| 场景 | 限制 |
|------|------|
| **Status == 3（已上线）** | 不允许删除；仅允许编辑：业务类别、使用属性、接口名称、接口描述、注意事项 |
| **被发布过的接口** | 不允许物理删除（需走下架流程） |
| **LimitEditFlag == true** | 原数据禁止编辑，且不可再次发起热更新 |

---

## 三、UseType（使用属性）

| UseType | 含义 |
|---------|------|
| **1** | 标准 |
| **2** | 定制 |

---

## 四、关联状态字段

除 `Status` 外，以下字段共同描述接口配置的完整生命周期：

| 字段 | 类型 | 含义 |
|------|------|------|
| `PublishTime` | DateTime | 进入**预发布**的时间（`Status` 变为 1 时写入） |
| `FirstOnlineTime` | DateTime | **首次上线**时间（`Status` 变为 3 且此前为空时写入） |
| `HideFlag` | bool | 是否在列表中隐藏。热更新副本默认隐藏；上线后当前生效版本为 `false` |
| `LimitEditFlag` | bool | 热更新进行中原数据锁定，禁止编辑与再次热更新 |
| `RefConfigID` | long | 热更新时指向原配置 `_id` |
| `OriginalVersionPath` | string | 热更新时将 `VersionPath` 暂存，上线时还原到 `ApiUrl` |
| `IsDel` | bool | 逻辑删除标记 |
| `DocId` | long | 文档中心关联 ID |

### 4.1 HideFlag 与列表展示

- 列表默认过滤 `HideFlag != true` 的记录，只展示当前生效版本。
- 点击「热更新记录」可查看被隐藏的历史/副本版本。

---

## 五、热更新流程

热更新**不是原地修改**，而是**新增一条** `ApiConfig` 记录：

```
原记录（已上线）
    │  发起热更新
    ▼
原记录：LimitEditFlag = true（锁定）
新记录：Status = 0，HideFlag = true，RefConfigID = 原记录 _id
        ApiUrl 中 VersionPath 替换为 V0（临时版本）
    │  预发布 → 上线
    ▼
新记录：Status = 3，HideFlag = false，ApiUrl 还原真实版本路径
原记录：Status = 2（已下架），HideFlag = true
```

要点：

1. 新建热更新记录初始 `Status = 0`（待发布）。
2. 同一原记录同时只能存在一条进行中的热更新副本。
3. 新记录上线后，原先 `Status == 3` 的同 URL 记录自动变为 `Status == 2` 并隐藏。
4. 删除热更新副本后，原记录 `LimitEditFlag` 恢复为 `false`，可再次编辑。

---

## 六、状态流转示意

```
                    ┌─────────────┐
                    │ 0 待发布     │ ← 新建 / 热更新副本
                    └──────┬──────┘
                           │ 预发布
                           ▼
                    ┌─────────────┐
                    │ 1 预发布     │  PublishTime 写入
                    └──────┬──────┘
                           │ 上线
                           ▼
                    ┌─────────────┐
                    │ 3 已上线     │  FirstOnlineTime 写入（首次）
                    └──────┬──────┘
                           │ 被新版本替换 / 主动下架
                           ▼
                    ┌─────────────┐
                    │ 2 已下架     │  HideFlag = true（常见）
                    └─────────────┘
```

---

## 七、示例对比

以下两条真实配置的业务状态差异：

| 维度 | _id: 267（调整会员等级） | _id: 266（根据手机号获取会员信息【加密】） |
|------|--------------------------|------------------------------------------|
| **Status** | **3 — 已上线** | **1 — 预发布** |
| **对外服务** | 生产环境正式提供 | 预发环境联调，未正式上线 |
| **FirstOnlineTime** | 有（2026-07-22） | 无 |
| **PublishTime** | 有（2026-07-22） | 有（2026-05-20） |
| **UseType** | 2（定制） | 2（定制） |
| **HideFlag** | `false` | 未设置（默认可见） |

**结论**：267 是已上线的生产接口；266 虽已于 2026-05-20 进入预发布，但尚未执行上线（`Status` 仍为 1，且无 `FirstOnlineTime`）。

---

## 八、相关代码索引

| 模块 | 路径 | 职责 |
|------|------|------|
| 实体 | `mc-open-platform/.../entity/ApiConfig.java` | 字段定义 |
| MP 管理 | `mc-open-platform/.../core/mp/.../ApiConfigService.java` | 增删改、发布/下架、热更新 |
| 运行时 | `mc-open-platform/.../core/.../ApiConfigService.java` | `invoke` 按 Status 路由 |
| 仓储 | `mc-open-platform/.../ApiConfigRepository.java` | `updatePublishStatus` 写入时间戳 |
| DTO | `mc-open-platform/.../ApiConfigDetailDTO.java` | Status 枚举注释 |
| .NET 转发 | `Mc.OpenPlatform.ClientApp.WebApi/Controllers/MainController.cs` | 调用 `Service_Open2` 的 `apiConfig/invoke` |

对外 `/Main/{ApiUrl}` 的段数、字符约束与 404 判定见 [main-route-matching.md](./main-route-matching.md)。未命中 `MainController` 路由时，请求不会进入本节的 Status 判断。

---

## 九、ApiParam / BasicData 的 Status

`ApiParam`、`BasicData` 等同集合也有 `Status` 字段（注释为「数据状态」），语义与 `ApiConfig` 一致，随所属接口配置的发布/上线/下架同步维护。排查接口问题时，需同时关注主表与子表的 Status 是否一致。
