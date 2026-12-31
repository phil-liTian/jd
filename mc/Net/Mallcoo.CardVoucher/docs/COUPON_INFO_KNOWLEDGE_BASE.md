# 券明细与多存储领域知识库

> 本文档是「券明细与多存储」业务域的权威知识源。本域是**多存储横向机制的 Owner**：MongoDB 主库（V2 口径）、Elasticsearch 查询库、Doris 分析库、隐藏节点（Hidden）、冷表归档（Keep）、隐私数据控制的机制说明均以本文档为准，其他域 KB（发券、核销、导出等）引用本域时以本文为单一来源。

---

## §0 目录索引表

| 章节 | 内容 | 定位 |
|------|------|--------|
| §1 | 业务背景与核心概念 | 初次接手本域、理清券明细/多存储概念 |
| §1.5 | 架构概览（mermaid 多存储数据流） | 理解写入/查询/归档全链路 |
| §2 | 核心流程与状态机（UseCouponState/ReceiveState/State/CouponChangeType） | 理解券状态流转与写入方 |
| §2.5 | 物理路径速查 | 快速定位文件 |
| §3 | 代码入口索引 | 定位读写入口 |
| §4 | 表与字段入口索引（CardVoucherInfo 逐字段） | 改实体/加字段/查数据 |
| §5 | 流程/组件/任务/MQ 入口索引 | 定时任务与查询链路排查 |
| §6 | 核心业务规则与隐性约束 | 改代码前扫的 AI 易错点 |
| §7 | 常见易忽略条件与验证路径 | 联调与排查时使用 |
| §8 | 关联文档 | 跨域协作 |
| §9 | 覆盖度与待补充项 | 确认本文盲区 |

---

## §1 业务背景与核心概念

### 1.1 核心概念

| 业务概念 | 主称谓 | 说明 | 实现别名 |
|---------|--------|------|---------|
| 用户领取到的券实例 | 券明细 | 用户维度的一张券，区别于券模板 | CardVoucherInfo、Info |
| 新版明细附属表 | V2 表 | 券附属信息（金额/折扣/适用商户等模板快照）存于 CouponAffiliateV2 | CAV2ID 指向 |
| 旧版明细附属表 | V1 表 | 已废弃（【裁定】2026-09-15 用户确认：券明细写入与查询已全部走 V2，V1 已废弃，无需双写兼容） | CouponAffiliate |
| 历史归档表 | 冷表 | 定时脚本约将两年前的历史券切割到 Keep 库；查询老数据需跨冷热表 | Keep（目录/实体后缀 `_Keep`） |
| 公司级券平台 | 券中心 | 独立 Mongo 库 CouponCenter，存券模板、发放明细冗余 | CouponCenter |
| 隐私数据控制 | 隐私控制 | 后台列表/导出按敏感字段配置脱敏 | PrivacyData |
| 券生命周期 | 生命周期 | 每次领取/核销/过期/撤销等变更记录 | CouponLifeCycle |

### 1.2 多存储分工（本域 Owner 的横向机制）

| 存储 | 库/索引 | 用途 | 读写路径 |
|------|--------|------|---------|
| MongoDB 主库 | `Coupon_Ext` 库（连接键 `MongoDB_MP_Coupon_Ext`） | 券明细权威写入源，事务性状态变更 | `Ext_CardVoucherBaseRepositoryAsync_Mongo` |
| MongoDB 隐藏节点 | `MongoDB_MP_Coupon_Ext_Hidden` 连接 | 导出任务大批量拉取（走 hidden 节点不拖累主从） | `Ext_CardVoucherBaseRepositoryAsync_Mongo_Hidden` |
| 券中心库 | `CouponCenter` 库（连接键 `MongoDB_CouponCenter`） | 券模板 / CouponAffiliateV2 附属表 | `CouponCenterRepositoryAsync_Mongo` |
| Elasticsearch | 连接键 `ESDB_MP`（线上已切独立卡券集群） | 后台券明细列表查询（主查询库） | `CardVoucherBaseRepositoryAsync_ES` |
| Doris | `Coupon_DorisDB` 连接，库 `Coupon_Ext`，表名=实体名小写（如 `cardvoucherinfo`） | 后台券明细列表查询（切换目标）/ 猫管家核销导出 / TS 物理删除 | `CardVoucherInfoRepository_Doris` |
| 冷表（Keep） | Keep 库 | 两年前历史券归档 | `*_KeepRepositoryAsync` |

**ES/Doris 切换机制**：`CouponDbSwitchService` 每次查询时读取 SwitchConfig 表（开关名 `es_doris`，状态 `elasticsearch`/`doris`），未配置默认走 ES。这是线上出现 Doris 报错时「切回 ES」的逃生通道。

### 1.3 不包含（域边界）

- 券模板配置 → 券模板域
- 发券执行流程 → 发券域（但「明细落库」的最终一步属于本域，见 §2.1）
- 核销逻辑 → 核销域（核销引起的状态变更入口在本域 §2.2 有索引）
- 导出任务编排 → 导出域（导出查询走本域 `CouponDbSwitchService`）
- 转赠业务流程 → 独立域文档 `docs/COUPON_DONATION_KNOWLEDGE_BASE.md`（转赠三接口、有效期/续期、对外手机号规则以该文为权威源；本文仅保留转赠记录表的存储与列表数据入口）

---

## §1.5 架构概览

```mermaid
graph LR
    subgraph 写入路径
        A[发券域 SendCouponService] -->|Add 插入| B[(MongoDB Coupon_Ext<br/>CardVoucherInfo)]
        A -->|同步冗余| C[(MongoDB CouponCenter<br/>CouponAffiliateV2)]
        B -.同步.-> D[(Elasticsearch ESDB_MP<br/>cardvoucherinfo)]
        B -.同步.-> E[(Doris Coupon_Ext<br/>cardvoucherinfo)]
    end

    subgraph 查询路径
        F[MP 后台 券明细列表<br/>CardVoucherController] --> G[CouponDbSwitchService]
        G -->|开关 es_doris| D
        G -->|开关 es_doris| E
        H[ClientApp C端 我的券包<br/>MyCouponController] --> I[Mc.Coupon.API<br/>GetMyCouponListAsync]
        I --> B
        J[导出任务 TaskService<br/>CardVoucherInfoListService] -->|大批量| K[(Mongo Hidden 隐藏节点)]
    end

    subgraph 归档与清理
        B -->|定时脚本 约2年前| L[(Keep 冷表库)]
        M[TS 废弃券任务<br/>SendAbandonedTaskService] -->|DeleteByIDs 物理删除| E
        N[TS 券过期任务<br/>CouponExpiredTask] -->|UseState→Expire| B
    end

    G2[隐私控制 PrivacyDataBusiness] -.脱敏字段.-> F
```

---

## §2 核心流程与状态机

### 2.1 写入路径（发券→明细落库）

1. 发券域调用 `Mc.Coupon.API.Repository.CardVoucherInfoRepositoryAsync.Add()` 将 `CardVoucherInfo` 插入 MongoDB `Coupon_Ext` 库（WriteConcern.Acknowledged）。
2. 附属信息写入券中心库 `CouponAffiliateV2RepositoryAsync.Add()`，券明细表通过 `CAV2ID` 字段指向该附属记录（`CouponAffiliateV2RepositoryAsync.GetPageList()` 按 CAV2ID 集合取展示列）。
3. **V1（CouponAffiliate）写入已去除**（提交 a70552a8f，`CouponAffiliateRepositoryAsync` 类已被注释废弃）。
4. 券码回填：发券时 VCode 为 null 的券由 `CardVoucherInfoService.VcodeUpdate()`（调 `CardVoucherInfoRepositoryAsync.GetVcodeIsNull()` 取前 50 条）从 UniqueCode 服务取码后 `SetVCode()` 回填，同时写 PlatformVCode/CenterVCode/BatchNO。
5. ES/Doris 由外部同步链路从 Mongo 同步（本仓不含同步任务代码，待补充，见 §9）。

### 2.2 状态机（以代码为准）

**UseCouponState（券使用状态，`Mc.CardVoucher.Enum/Basic/UseCouponState.cs`）**：

| code | 枚举 | 含义 |
|------|------|------|
| 0 | None | 占位（防序列化报错） |
| 1 | Used | 已使用 |
| 2 | Expire | 已过期 |
| 3 | Normal | 未使用 |
| 4 | Donation | 转赠 |
| 5 | GroupbuyCancel | 领取撤销（券作废） |
| 6 | Abandoned | 废弃（发券要求全部成功但部分失败时，成功部分置为废弃，随后物理删除） |

**ReceiveState（领取状态，`Basic/ReceiveState.cs`）**：0 None 占位 / 1 Receive 已领取 / 2 NotReceive 未领取。转移：`CardVoucherInfoRepositoryAsync.ReceiveByVCode()` 按 VCode 批量 NotReceive→Receive 并写 ReceiveTime；`UpdateReceiveState()` 支持双向回退（filter 里同时校验当前值防重复切换）。

**State（通用状态，`Enum/State.cs`）**：0 None / 1 Deleted 删除 / 2 Freezed 冻结 / 3 Normal 正常。转移：`SingleFreezeAndThaw()` 冻结/解冻（State 字段级，不动 UseState）；`CouponGetCancelUpdateState()` 作废时变更 State。列表查询默认 `State != Deleted`（ES 用 MustNot、Doris 用 `!=`，见 §6.3）。

**状态字段关系**：UseState 表达券生命周期主状态；ReceiveState 表达「券是否被领取」（主动发券直接 Receive，投放后用户手动领的先 NotReceive）；State 是记录级状态（删除/冻结）。三者正交，核销 filter 同时要求三者合法（`Use()`：State=Normal && ReceiveState=Receive && UseState=Normal 且未过期）。

**状态转移图**：

```mermaid
stateDiagram-v2
    [*] --> Normal_未使用: 发券落库 UseState=Normal
    Normal_未使用 --> Used_已使用: 核销 CardVoucherInfoRepositoryAsync.Use()
    Used_已使用 --> Normal_未使用: 撤销核销 CancelUse()
    Normal_未使用 --> Expire_已过期: 过期任务 ExpiredCoupon() 或读时兜底 GetExpireState()
    Used_已使用 --> Expire_已过期: 读时兜底判定
    Normal_未使用 --> Donation_转赠: 转赠
    Normal_未使用 --> GroupbuyCancel_已作废: 手动作废 UpdateByCouponInvalid()
    Normal_未使用 --> Abandoned_废弃: 发券部分失败
    Abandoned_废弃 --> [*]: TS 任务物理删除 Doris/Mongo
    note right of Expire_已过期: 过期是"软状态"：查询时 HandleCouponHelper.HandleCoupon() 会把 UseState=Normal 且 OverdueTime<=now 的券即时改判为 Expire，不依赖定时任务刷库
```

**CouponLifeCycle 变更类型**（`Basic/CouponChangeType.cs`）：1 领取 / 2 核销 / 3 过期 / 4 撤销核销 / 5 退券 / 6 冻结 / 7 删除 / 8 转赠 / 9 恢复 / 10 合并。每次券状态变更由 Mc.Coupon.API 侧服务（UseCouponService/DonationService/FreezeAndThawService 等）写一条 CouponLifeCycle 记录，后台「券生命周期」页面经 `CouponAPIClient.GetListByIDOrVCodeAsync()` 透出。

### 2.2.1 各状态写入方速查

| 目标状态 | 写入方 | 前置条件（filter） |
|---------|--------|------------------|
| Used | `CardVoucherInfoRepositoryAsync.Use()` | State=Normal && ReceiveState=Receive && UseState=Normal && 未过期；FindOneAndUpdate 原子更新 |
| Normal（撤销核销） | `CancelUse()` | UseState=Used && State=Normal && ReceiveState=Receive |
| Expire | `CardVoucherInfoRepositoryAsync.ExpiredCoupon()`（MP 侧过期任务版） | State=Normal && ReceiveState=Receive && UseState=Normal && OverdueTime<=目标时间 |
| GroupbuyCancel | `UpdateByCouponInvalid()`（手动作废） | VCode in 列表 && MallID 匹配 |
| Donation | `Donation()` | 券归属用户变更 |
| 物理删除 | `Abandoned()`（Mongo DeleteManyAsync）+ TS `SendAbandonedTaskService`（Doris DeleteByIDs） | 发券部分成功废弃流程触发 |
| Expire（读时改判） | `HandleCouponHelper.HandleCoupon()` → `CouponBusiness.GetExpireState()` | 仅 UseState=Normal 且 OverdueTime<=now 时改判，不落库 |

### 2.3 查询路径（列表→ES/Doris）

1. MP 后台三个入口（商场层 `CardVoucherController.VoucherDetailsListView()`、集团层 `GroupCouponInfoController.VoucherDetailsListView()`、商户层 `ShopCouponController`）先经 `CouponInfoPublic.HandleSearchWhere()` 统一处理时间补尾（End 时间统一加 23:59:59）、分号拆分多值、模板编号转 ID。
2. `CardVoucherInfoService.GetPageList()/GetPageWithOutPageNumber()` 转发 `CouponDbSwitchService`（**不再查 Mongo 主库列表**——代码注释明确：数据量太大 Mongo 读不出来）。
3. `CouponDbSwitchService.GetConfigByEsDoris()` 读 SwitchConfig 决定走 ES `CardVoucherInfoRepositoryAsync_ES` 还是 Doris `CardVoucherInfoRepository_Doris`，两边 GetSelectWhere 语义逐条对齐（ES 用 TermQuery/keyword 字段，Doris 用参数化 SQL）。
4. 无页码分页（上一页/下一页）用 ID 游标（PrevPage: `ID > PageID order asc`，NextPage: `ID < PageID order desc`），ES 端 trackTotalHits=false。
5. 导出：先 `GetSelectWhereJson()` 把查询条件序列化存任务表，再由 TaskService 的 `CardVoucherInfoListService`（IExportService）分批 `GetExportList(queryString, limit, searchAfterID)` 拉取，Doris 分支把 JSON 反序列化回 `VoucherDetailsListViewNoNumber`。

### 2.4 归档路径（冷表切割）

- 定时脚本（仓外）约将两年前的券明细从 Mongo 主表切割到 Keep 表。【裁定】来源：用户补充 2026-09-15。
- 仓内 Keep 目录仅含 `SendCouponNoticeTask_Keep`、`OperatingLog_Keep`、`CouponExpiredNoticeTask_Keep` 三个实体的仓储；**券明细的 Keep 仓储不在本仓**（脚本侧），但切割事实已被转赠列表 bug 证实（见 §6.2）。
- TS 侧 `CouponExpiredTask` 处理过期后删除 `CouponExpireTask` 任务数据；`SendAbandonedTaskService.AbandonedCoupon()` 把发券部分失败的成功券从 Doris（原先 ES）物理删除。

---

## §2.5 物理路径速查

| 目录/文件 | 作用 |
|-----------|------|
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Info/` | 券明细主仓储（Mongo）、ES 仓储、Hidden 仓储 |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/DorisDB/` | MP 侧 Doris 查询仓储 |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Keep/` | 冷表（_Keep 实体）仓储 |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/CouponCenter/` | 券中心库仓储（CouponAffiliateV2、CouponDonationInfo 等） |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Util/` | HandleCouponHelper（UseState 读时兜底） |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Info/` | CardVoucherInfo、CouponLifeCycle、CardVoucherInfo_history 实体 |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/Keep/` | 冷表实体（*_Keep） |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Entity/CouponCenter/` | CouponAffiliateV2 等券中心实体 |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Enum/Basic/` | UseCouponState、ReceiveState、CouponChangeType 等枚举 |
| `source/Mc.CardVoucher.Shared/Mc.CardVoucher.Repository/` | 多存储基础仓储（Mongo/MongoHidden/ElasticSearch/Ado/Common） |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/` | 商场层/集团层明细列表 Controller |
| `source/Mc.CardVoucher.MP/Mc.CardVoucher.TaskService/Export/` | 导出任务执行体（CardVoucherInfoListService） |
| `source/Mc.CardVoucher.TS/Mc.CardVoucher.TS.Repository/DorisDB/` | TS 侧 Doris 仓储（物理删除） |
| `source/Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite/Areas/API/Controllers/` | C端券包查询入口 |

---

## §3 代码入口索引

| # | 入口 | 文件（source/ 相对） | 说明 |
|---|------|---------------------|------|
| 1 | `CardVoucherInfoRepositoryAsync`（MP） | Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Info/CardVoucherInfoRepository.cs | 后台/任务用 Mongo 仓储：SetVCode、过期查询与刷状态、按 VCode/ID 查、作废、适用商场变更 |
| 2 | `CardVoucherInfoRepositoryAsync_ES`（MP） | 同目录 CardVoucherInfoRepository_ES.cs | ES 查询仓储：分页/无页码分页/导出/猫管家核销导出，GetSelectWhere 拼接全部列表条件 |
| 3 | `CardVoucherInfoRepository_Doris`（MP） | Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/DorisDB/CardVoucherInfoRepository_Doris.cs | Doris 查询仓储，与 ES 仓储方法一一对应（Dapper + 参数化 SQL） |
| 4 | `CardVoucherInfoRepositoryAsync_Hidden`（MP） | Mc.CardVoucher.MP/Mc.CardVoucher.MP.Repository/Info/CardVoucherInfoRepository_Hidden.cs | 隐藏节点分页/计数（导出专用） |
| 5 | `CardVoucherInfoRepositoryAsync`（Coupon.API） | Mc.Coupon.API/Mc.Coupon.API.Repository/Record/CardVoucherInfoRepository.cs | 写入与状态变更主仓储：Add、ReceiveByVCode、Use（核销）、CancelUse、Donation、Merge、Abandoned 等 |
| 6 | `CardVoucherInfoService` | Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Basic/CardVoucherInfoService.cs | 明细列表服务（转发 CouponDbSwitchService）、VCode 回填服务 |
| 7 | `CouponDbSwitchService` | Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Info/CouponDbSwitchService.cs | ES/Doris 查询切换器（本域核心机制） |
| 8 | `PrivacyDataBusiness` | Mc.CardVoucher.MP/Mc.CardVoucher.MP.Business/PrivacyDataBusiness.cs | 隐私脱敏（Mobile/Name/NickName/VCode 等）与权限检查 |
| 9 | `CardVoucherController` / `GroupCouponInfoController` / `ShopCouponController` | Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Controllers/（Areas/API/Controllers/） | 商场层/集团层/商户层券明细列表与导出入口 |
| 10 | `CouponLifeController` + `CouponLifeService` | Mc.CardVoucher.MP/Mc.CardVoucher.MP.WebSite/Areas/API/Controllers/ + MP.Service/Info/ | 券生命周期列表（透传 Coupon.API） |
| 11 | `MyCouponController` / `CouponInfoController` | Mc.CardVoucher.ClientApp/Mc.CardVoucher.ClientApp.WebSite/Areas/API/Controllers/ | C端我的券包/券详情（透传 Coupon.API） |
| 12 | `CouponDonationService` | Mc.CardVoucher.MP/Mc.CardVoucher.MP.Service/Info/CouponDonationService.cs | 转赠列表/导出（冷表切割约束的证据入口） |
| 13 | `SendAbandonedTaskService` | Mc.CardVoucher.TS/Mc.CardVoucher.TS.Service/TaskR/SendAbandonedTaskService.cs | 废弃券从 Doris 物理删除任务 |
| 14 | `CardVoucherInfoListService` | Mc.CardVoucher.MP/Mc.CardVoucher.TaskService/Export/CardVoucherInfoListService.cs | 券明细导出任务执行体（IExportService） |
| 15 | `HandleCouponHelper` / `CardVoucherInfoEsUtil` / `CardVoucherInfoDorisUtil` | MP.Repository/Util/、Shared/Mc.CardVoucher.Repository/Common/ | UseState 过期兜底与 ES/Doris 使用状态条件拼接（三处共享语义） |

---

## §4 表与字段入口索引

### 4.1 MongoDB `Coupon_Ext.cardvoucherinfo`（主表，实体 `CardVoucherInfo`）

> 改动注意：`[BsonIgnoreExtraElements]`，旧文档缺新字段不报错；所有 DateTime 用 `DateTimeKind.Local` 存 BSON；ES/Doris 同步依赖字段名（Doris 表列名=实体属性名，SQL 由 `AdoTypeHelper.GetTableName()` 反射小写生成），**加字段需同步 ES mapping 和 Doris 表结构，否则查询报列不存在**。

**标识与归属**

| 字段 | 类型 | 语义 | 改动注意 |
|------|------|------|---------|
| ID | long | 券明细主键（BsonId，雪花/自增），查询分页游标 | 无页码分页依赖 ID 单调 |
| PlatformID | long | 券模块（猫酷券平台）的券 ID | |
| CardVoucherRuleID | long | 券模块模板 ID（BsonElement 名 CVRID） | 模板域冗余，模板删除后仍保留 |
| CouponCenterRuleID | long | 券中心模板 ID | 后台「券模板ID」搜索条件实际匹配此列（非 CVRID），易混淆 |
| GroupID / GroupRuleID | long | 集团券有值 | 集团层列表过滤 GroupID+LevelType |
| MallID / MallName | long/string | 领取/所属商场 | 商场层列表主过滤条件 |
| ShopID / ShopRuleID | long | 商户券有值；ShopRuleID 仅商户赠与商场的券有值 | |
| LevelType / CreateLevelType / PutInLevelType | enum | 券所属层级 / 层级创建类别（OneSelf/Distribution）/ 投放主体类型 | BlevelType 组合搜索（商场券/集团分配/商户券）依赖前两者组合 |
| JoinMallIDList | List\<long\> | 可核销商场 ID 集合 | Doris 用 `ARRAY_CONTAINS(JoinMallIDList, id)` 逐个 or；Mongo 用数组 Contains |

**用户信息（敏感，展示前必须过 PrivacyDataBusiness 脱敏）**

| 字段 | 类型 | 语义 | 改动注意 |
|------|------|------|---------|
| OriginalUID | long | 转赠前原用户 ID | 转赠后 UserID 已换人，追溯赠出方用此列 |
| UserID | long | 当前持券用户 | 用户合并时由 `Merge()` 批量迁移 |
| UserName | string | 用户名 | |
| NickName | string | 昵称 | ES/Doris 查询要 `.keyword` 后缀 |
| CardNo | string | 会员号 | |
| Mobile | string | 手机号 | 列表/导出脱敏入口 `PrivacyDataBusiness.ReplaceMobile()`；老数据可能为空，列表展示空时以 "--- 兜底 |

**状态与时间字段**

| 字段 | 类型 | 语义 | 改动注意 |
|------|------|------|---------|
| ReceiveState | enum | 领取状态（§2.2） | |
| UseState | enum | 使用状态（§2.2） | 过期为软状态，见 §6.5 |
| State | enum | 记录级状态（§2.2） | 列表默认排除 Deleted |
| DelTime | DateTime | 删除时间 | 与 State=Deleted 配套 |
| EnableTime | DateTime | 启用时间（此前不可用） | 搜索条件补 23:59:59 尾 |
| OverdueTime | DateTime | 过期时间 | 「未使用」查询必须带 `> now`；ES 存 UTC |
| ReceiveTime | DateTime | 领取时间 | |
| CreateTime / UpdateTime | DateTime | 创建/最后修改 | ES 时间查询格式 `yyyy-MM-ddTHH:mm:ss.000Z`（UTC） |
| OperatorTime | DateTime | 核销时间 | 猫管家核销导出的排序/过滤主字段 |

**券码字段**

| 字段 | 类型 | 语义 | 改动注意 |
|------|------|------|---------|
| VCode | string | 核销用券码 | 老数据可能为 BsonNull（异步回填）；`GetListByVCodeListForMpUse()` 显式走主库（PrimaryPreferred）防核销后立查读从库不见 |
| PlatformVCode | string | 券平台自己的码 | `SetVCode()` 与 VCode 同值写入 |
| CenterVCode | string | 券中心生成的全局唯一码 | `CouponBusiness.GetCenterVCode()` 由 VCode 推导 |

**核销信息字段**

| 字段 | 类型 | 语义 | 改动注意 |
|------|------|------|---------|
| Verification | enum | 核销方：1 不用核销 / 2 商场 / 3 商家 | |
| VerificationSource | enum | 核销来源：1 猫管家 / 2 后台 / 3 口令 / 4 系统 / 6 开放平台 | 列表搜索条件之一 |
| OperatorShopID / OperatorShopName | long/string | 核销商户 | OperatorMallOrShopIDList 搜索两者取 or |
| OperatorMallID / OperatorMallName | long/string | 核销商场 | |
| OperatorID / OperatorName | long/string | 核销人；开放平台渠道时存开发者 ID/名称 | 语义随渠道漂移，勿假设是内部员工 |
| ShopCompenScale | double | 核销商户补差比例（75.0=75%） | |
| IsShopCompenScaleSet | bool | 比例是否已设置 | **老数据兼容**：>0 或 true 按比例；0 且 false 按金额补贴（老数据无此字段） |
| POSID / TradeSerialNo / OrderNo / OrderAmount / ThirdOperator | — | 第三方核销传入 | 订单类字段仅第三方核销有值 |

**渠道追踪字段（四级渠道 + 投放）**

| 字段 | 语义 |
|------|------|
| ThirdPartyID / ThirdPartyName | 一级渠道（发券方） |
| ThirdPartyItemID（TPIID） | 二级渠道（如奖励计划 ID） |
| BussinessID | 三级渠道（事务 ID，发券幂等键之一：`CheckSend()` 用 UserID+TraceID+MallID 查重） |
| TraceID | 四级渠道（追踪 ID） |
| PutInChannelID（PICID）/ ChannelNo | 渠道分类 / 渠道编号 |
| PutInCouponManageID（PICMID） | 投放 ID |
| BatchNO | 券码批次（VcodeUpdate 按批生成） |
| EntranceVoucherInfo | 场次券专用（场次信息 JSON） |

**其他字段**

| 字段 | 类型 | 语义 | 改动注意 |
|------|------|------|---------|
| Type | enum | 券类型（CardVoucherType） | |
| Name | string | 券名称 | 列表组合搜索字段之一（Mobile/VCode/Name 三者 or） |
| IsThirdVCode | bool? | 是否第三方券（可空） | `VcodeUpdate()` 据此跳过第三方码 |
| OPType | enum | 领取平台（CouponChangePlatformV2） | |
| CancelCount | long | 撤销核销次数 | `UpdateCancelCount()` 维护 |
| PlatformType | int | 券平台类别：1 猫酷券 / 6 云闪付（`UseByConsole()` 限定 6） | 统计须 `PlatformType==1`，见 §6.7 |
| VerifiRuleVersionID | long | 核销方版本 ID | 列表回显核销规则（`GetVerifiRuleListByVersionIDs()`） |
| SendShopID / SendType | long/enum | 发券方（仅主动发券有；SendType 默认 None） | |
| IsCompensation / IsCompenScale | bool | 补差配置 | |
| IsDonation | bool | 是否支持转赠 | ES/Doris 搜索条件之一 |
| IsExpireMsg | bool | 是否开启过期提醒 | |
| CAV2ID | long | 券附属信息 V2 表 ID（指向 CouponAffiliateV2） | **AI 易错点**：老数据/切割后可能为 0 或查无对应，取附属信息必须判空 |
| CAV2IDHis | List\<long\> | 附属信息历史 ID 集合 | `UpdateCAV2ID()` 换版本时保留历史 |
| WXCardID / WXReceiveState / IsExistWX | — | 微信卡券遗留 | **已标 Obsolete，勿再用** |

### 4.2 关联表

| 表 | 库 | 实体 | 说明 |
|----|----|------|------|
| CouponAffiliateV2 | CouponCenter | `Entity/CouponCenter/CouponAffiliateV2.cs` | 券附属信息 V2（金额、折扣、适用商户 PartTimeList/DPTList、ApplyChannelList 等），UniqueID 做数据聚合标识；`CouponAffiliateV2RepositoryAsync.GetPageList()` 提供列表展示列 |
| CouponAffiliate（V1） | CouponCenter | CouponAffiliateRepository.cs（已注释） | **已废弃**，写入已去除（a70552a8f） |
| CouponLifeCycle | Coupon_Ext | `Entity/Info/CouponLifeCycle.cs` | 生命周期流水（BsonId 为 ObjectId string），CouponChangeType 枚举见 §2.2 |
| CouponDonationInfo | Coupon_Ext | CouponDonationInfoRepository.cs | 转赠记录（含 Bestow/Accept 双方信息） |
| CardVoucherInfo_history | Coupon_Ext（MallMerge 使用） | Entity/Info/CardVoucherInfo_history.cs | 券明细冷表，继承 CardVoucherInfo；商场合并的冷热表更新与检查点规则见 `docs/MALL_MERGE_KNOWLEDGE_BASE.md` |
| *_Keep（SendCouponNoticeTask_Keep 等） | Keep 库 | Entity/Keep/ | 冷表实体（任务类；券明细冷表在仓外脚本） |
| SwitchConfig | Coupon_Ext | SwitchConfigRepository | `es_doris` 开关（本域核心配置） |

---

## §5 流程/组件/任务/MQ 入口索引

| 类型 | 名称 | 位置 | 说明 |
|------|------|------|------|
| 任务 | VcodeUpdate | `CardVoucherInfoService.VcodeUpdate()`（TS/任务宿主调用） | 取 VCode 为 null 的前 50 条，向 UniqueCode 服务取码回填（batchNo 一次生成减少变更次数） |
| 任务 | 券过期 | TS `Mc.CardVoucher.TS.Service/Expired/CouponExpiredTask.cs` + MP `CardVoucherInfoRepositoryAsync.GetExpiredCouponByIDs()/ExpiredCoupon()` | 将 `Normal+已到 OverdueTime` 的券刷为 Expire，写 CouponLifeCycle |
| 任务 | 废弃券物理删除 | TS `SendAbandonedTaskService.AbandonedCoupon()` | 发券部分失败的成功券，从 Doris `DeleteByIDs()` 删除（曾走 ES，注释保留 ES 删除路径） |
| 任务 | 导出 | MP.TaskService `Export/CardVoucherInfoListService.cs`（IExportService） | 按 UserExportTask 队列分批拉取（Hidden Mongo 或 ES/Doris searchAfter 游标） |
| 组件 | CouponDbSwitchService | MP.Service/Info/ | ES↔Doris 查询切换（SwitchConfig，默认 ES） |
| 组件 | HandleCouponHelper | MP.Repository/Util/ | UseState 过期软状态兜底（读出后改判） |
| 组件 | CouponInfoPublic.HandleSearchWhere() | MP.WebSite/ControllerPublic/ | 三个列表入口共用的查询条件预处理（时间补尾、分号拆分、编号转 ID） |
| 透传接口 | GetMyCouponListAsync / GetInfoGroupAsync | ClientApp → Mc.Coupon.API Client V1 | C端券包/券详情（实际查询在 Mc.Coupon.API 服务内） |
| 透传接口 | GetListByIDOrVCodeAsync | MP CouponLifeService → Coupon.API | 生命周期列表 |
| 服务 | 适用商场变更 | `CardVoucherInfoRepositoryAsync.UpdateJoinMallIDList()` + `GetIDsByCVRIDs()` | 模板适用商场调整后回刷存量券的 JoinMallIDList |
| 服务 | 刷数据工具核销 | `CardVoucherInfoRepositoryAsync.UseByConsole()` | 云闪付（PlatformType=6）数据修复专用（OperatorName 固定"云闪付"） |
| 组件 | RepositoryContainerExtensions | Mc.CardVoucher.TS/Mc.CardVoucher.TS.Repository/ | TS 侧仓储 DI：按类名后缀（Doris/Repository_ES/...）扫描注册 + 注册 `LongListTypeHandler` |
| 入口 | 集团归属（相关部分） | MP.WebSite Controllers/GroupBelongController.cs、GroupPICMController.cs | 集团归属/投放与明细的 GroupID 口径来源（不深扫，见 §9） |
| MQ | — | — | 本域未见直接 MQ 消费入口；状态变更通知由 TS 的 UseStateNotify 体系处理（属核销/通知域），待补充确认 |

---

## §6 核心业务规则与隐性约束

1. **【V2 口径裁定】券明细附属信息只认 V2**。【裁定】2026-09-15 用户确认：写入与查询已全部走 CouponAffiliateV2，V1 表已废弃，改代码不需考虑 V1/V2 双写兼容。证据：`CouponAffiliateRepositoryAsync` 类体已整体注释（CouponAffiliateRepository.cs），提交 a70552a8f「去掉CouponAffiliate表写入」。**AI 易错点**：`CardVoucherInfo.CAV2ID()` 为 0 的老券取不到附属信息，展示层须容忍 null（`CouponDonationService.GetPageListResponseHandle()` 的判空写法）。
2. **冷表切割导致跨表丢数**。【裁定】定时脚本约将两年前的券切割到 Keep 表（用户补充 2026-09-15）。证据：提交 36aa14fee「防止转赠记录对应的券明细数据被切割到冷表导致获取不到数据报错」——`CouponDonationService.GetPageListResponseHandle()` 里券被切割后 couponList 查不到对应券，代码已改为 coupon 为 null 时不取附属。**AI 易错点**：任何「按 ID 回查券明细」的老数据场景都可能因切割拿到空集合，必须判空而非假设存在。
3. **ES/Doris 查询语义必须三处对齐**。`CardVoucherInfoRepositoryAsync_ES.GetSelectWhere()`、`CardVoucherInfoRepository_Doris.GetSelectWhere()`、以及 UseState 条件 `CardVoucherInfoEsUtil.GetUseStateFilter()` / `CardVoucherInfoDorisUtil.GetUseStateFilter()`：给 ES/Doris 加同一查询条件时两边都要改（ES 字符串字段要加 `.keyword` 后缀，Doris 时间直接传本地时间而 ES 要 `ToUniversalTime()`+`yyyy-MM-ddTHH:mm:ss.000Z`）。历史上 Doris 分页 bug、导出列值 bug、集团层搜索报错多次（Git 弱信号，均在此仓储修复）。另外无任何条件时强制补 `CreateTime >= now-10天`（needTimeRange 机制）——**AI 易错点**：不带条件的新查询若忘走此机制会全表扫。
4. **隐私控制是查询/导出双通道**。`PrivacyDataBusiness.CheckMobile/CheckNickName/CheckCouponVCode()` 等按 `DataPermissionType.Query/Export` 分别读 `IsSensitiveFieldQuery/IsSensitiveFieldExport` 开关 + `SensitiveFieldNameList` 字段名单（注意是 CMS 用户配置，券码字段名为 "CouponCode"）。列表入口（`CardVoucherController.VoucherDetailsListView()`、`GroupCouponInfoController.VoucherDetailsListView()`、`CouponDonationService.GetPageListResponseHandle()`）逐一调用 ReplaceMobile 等；`CheckCouponVCode` 还控制列表是否展示明文券码（`GetVCodeShow()`）。**新增任何含手机号/券码的后台接口必须接入**（字段语义扫描结论）。
5. **过期状态三重实现**：a) 查询条件展开（EsUtil/DorisUtil）；b) 读出后兜底（HandleCouponHelper）；c) 定时刷库（ExpiredCoupon）。判「未使用」必须同时带 `OverdueTime > now`（三处实现均如此），只判 `UseState==Normal` 会把已过期券当可用。核销 `CardVoucherInfoRepositoryAsync.Use()` 的 filter 也带此约束——**AI 易错点**：写新查询时最容易漏 OverdueTime。
6. **Mongo 多库分布**：`Ext_CardVoucherBaseRepositoryAsync_Mongo` → `Coupon_Ext` 库（连接 `MongoDB_MP_Coupon_Ext`）；`CardVoucherBaseRepository_Mongo` → `MongoDB_MP_Coupon`；券中心仓储 → `CouponCenter` 库；结算 → `MongoDB_MP_CouponSettlement`；Hidden 另有独立连接。**连接键与库名不同名**（如 `MongoDB_MP_Coupon_Ext` 与 `MongoDB_MP_Coupon` 在 test 环境同址不同生产库），新建仓储必须选对基类（字段语义扫描结论：`CardVoucherInfoRepositoryAsync` 挂在 Coupon_Ext 而非 Coupon）。
7. **PlatformType 过滤防串库**。`GetCountByCVRID()` 注释明确「不能加 MallID，是索引命中问题」且必须 `PlatformType == 1`（猫酷券）——统计模板发券量时漏 PlatformType 会把他平台券计入（字段语义扫描结论）。
8. **C端即将过期券的数量与字段截断**：`MyCouponController.GetAboutToExpireCoupon()` 把 PageSize=999 强制改 100（历史 bug：某用户券太多接口超时），且单张券 `JoinShopList` 截取前 5 个商户防响应过大。改 C 端券包接口时不可移除这两处保护。
9. **列表入口强制商场/集团归属（越权防护）**：`CardVoucherInfoService.GetPageWithOutPageNumber()` 开头校验 `MallID<=0 && GroupID<=0` 直接拒绝；集团层查询条件固定 `GroupID + LevelType=Group`（ES/Doris 两边一致，曾出集团层搜索报错的修复点）。绕过 Service 直接调仓储会丢掉此防护。
10. **`-1` 哨兵值语义**：按编号/券码换 ID 时查不到会置 `-1`（如 `CouponDonationService.GetPageListParamConvert()` 里 `GetIDByVCode()` 返回 0 时置 -1；`HandleSearchWhere()` 里 RuleNo 转 ID 同理），查询条件仍拼接 `-1` 使结果为空集而不是查全量——**AI 易错点**：见到「ID == -1」分支不要当 bug 改掉。
11. **Doris 数组列与类型映射**：`JoinMallIDList`（List\<long\>）在 Doris 是 ARRAY 列，查询用 `ARRAY_CONTAINS(JoinMallIDList, id)` 逐元素 or；Dapper 写侧靠 `LongListTypeHandler`（List\<long\> ↔ JSON 字符串）。Doris 分页用 `order by ID desc limit {skip},{pageSize}`（MySQL 方言）；导出游标用 `ID < {searchAfterID}`。另外 Doris 版 `GetUseDetailList()` 只 select 指定列（曾因导出列值 bug 收窄列集）。
12. **ES 侧字符串与时间约定**：Term/Terms 查询字符串字段一律加 `.keyword` 后缀（`CardVoucherBaseRepositoryAsync_ES._keyword`）；时间范围转 UTC 后用 `_dateTimeFormat`（"yyyy-MM-ddTHH:mm:ss.000Z"）格式化；无页码分页 count 与 list 分两次请求（`trackTotalHits:false` 只在 list 上关闭）。
13. **转赠域规则已独立成文**：转赠三接口、1 个月有效期与发起即续期、DonationState 状态机、对外手机号规则见 `docs/COUPON_DONATION_KNOWLEDGE_BASE.md`（本文不再重复）。

---

## §7 常见易忽略条件与验证路径

1. **查询条件序列化格式随开关变化**：`CouponDbSwitchService.GetSelectWhereJson()` 在 ES 分支返回 ES QueryContainer 的序列化 JSON（存入 UserExportTask 后由导出任务用 `GetJsonToSelectWhere()` 还原）；Doris 分支返回 `JsonConvert.SerializeObject(param)`（DTO 自身，导出任务再反序列化）。**排查导出任务查不到数/报错时先确认当时开关状态**——同一任务表里两种格式并存，靠生成时的开关解释。
2. **Mongo 查询模板**（test 环境，`Coupon_Ext` 库）：
   ```js
   // 查某用户未使用且未过期的券（与 GetFilterByExpired 等价）
   db.cardvoucherinfo.find({UserID: <uid>, State: 3, ReceiveState: 1, UseState: 3, OverdueTime: {$gt: new Date()}}, {ID:1, Name:1, VCode:1, CAV2ID:1})
   ```
3. **ES 查询模板**（`ESDB_MP` 索引 cardvoucherinfo，字符串字段须加 `.keyword`）：
   ```json
   POST cardvoucherinfo/_search
   {"query":{"bool":{"filter":[{"term":{"MallID":<mallId>}}],
     "must_not":[{"term":{"State":1}}]}}, "size":10, "sort":[{"ID":"desc"}]}
   ```
4. **Doris 查询模板**（`Coupon_DorisDB`）：
   ```sql
   SELECT COUNT(*) FROM `cardvoucherinfo` WHERE MallID = ? AND State != 1
     AND (UseState = 3 AND OverdueTime > NOW());
   -- JoinMallIDList 为数组列：
   SELECT ID FROM `cardvoucherinfo` WHERE ARRAY_CONTAINS(JoinMallIDList, <mallId>);
   ```
5. **构建验证**：`dotnet build source/Mc.CardVoucher.MP.sln`（本域主解决方案；Shared 仓库为传递依赖）。本地可运行、验证靠 test 环境（用户补充）。
6. **开关/配置位置**：`MongoDB_MP_Coupon_Ext` / `ESDB_MP` / `Coupon_DorisDB` 均在 appsettings*.json（test 见 `Mc.CardVoucher.MP.WebSite/appsettings.test.json`）；ES/Doris 开关在 Mongo `Coupon_Ext.SwitchConfig`（TypeName=`es_doris`），可用 `CouponDbSwitchService.UpdateConfig()` 或直接改库切换。
7. **导出限流**：`CouponDonationService.RequestExport()` 里同一用户 `search_minute` 分钟内重复相同条件提交会被 `UserExportTaskService.GetByTimeSlot()` 拦截——排查「导出无反应」先查限流命中。
8. **转赠列表券码查券**：`CouponDonationService.GetPageListParamConvert()` 按 VCode 反查 CouponID 时查不到返回 0 会被改成 -1（空结果哨兵，见 §6.10），测试时传不存在的券码应得空列表而非报错。
9. **SwitchConfig 开关查询模板**（Mongo，test 环境）：
   ```js
   // 查当前 ES/Doris 开关（TypeName=es_doris，SwitchState: "elasticsearch"|"doris"）
   db.SwitchConfig.find({TypeName: "es_doris"})
   ```
10. **核销后立查走主库**：`GetListByVCodeListForMpUse()` 注释明确「后台券核销会在核销后立刻查询」，读 `ReadPreference.PrimaryPreferred`；类似「写后立读」的新场景应沿用该选项防从库延迟。

---

## §8 关联文档

| 域 | 文档 | 接口关系 |
|----|------|---------|
| 券模板域 | `docs/COUPON_TEMPLATE_KNOWLEDGE_BASE.md` | 模板决定明细结构（CardVoucherRuleID→CAV2ID 附属快照）；模板变更通过 RuleChangeNotifyTask 影响存量券 |
| 发券域 | `docs/COUPON_SEND_KNOWLEDGE_BASE.md` | 发券产生券明细写入（§2.1 路径）；废弃券回写 SendAbandonedTask |
| 核销域 | `docs/COUPON_VERIFICATION_KNOWLEDGE_BASE.md` | 核销变更明细状态（`CardVoucherInfoRepositoryAsync.Use()`），本域提供状态机权威定义 |
| 导出域 | （导出任务编排 KB） | 导出查询经本域 `CouponDbSwitchService`；多存储机制以本文为权威源 |
| 遗留 | — | `Mc.CardVoucher.Service` 与 `*.HostWins` 已废弃，不作活跃入口 |

---

## §9 覆盖度与待补充项

**已确认覆盖**：券明细实体与状态机、多存储（Mongo 主库/Hidden/CouponCenter/ES/Doris/Keep）分工与切换、ES↔Doris 查询条件对齐、隐私控制、写入与 VCode 回填、过期三重机制、TS 废弃/过期任务、C 端查询入口、集团/商场/商户三层列表入口。

**待补充（未见代码证据，不臆断）**：

1. Mongo→ES / Mongo→Doris 的**同步链路不在本仓**（同步任务、延迟指标、失败补偿均未找到），排查「ES/Doris 数据缺失/滞后」需先确认该外部链路。
2. 券明细**冷表 Keep 仓储与切割脚本**在仓外，Keep 库名、切割批量、是否删源数据未验证。
3. `CardVoucherInfo_history` 已确认是 MallMerge 使用的券明细冷表；日常归档写入方及其与 Keep 切割脚本的关系仍未追到，不按名称推断它是 `CAV2IDHis` 附属快照。
4. 本域是否存在 MQ 消费入口未发现直接证据（TS UseStateNotify 体系归通知域），如后续发现请回填 §5。
5. ES 独立卡券集群的生产连接串与切换记录（Git 弱信号「4 个服务同时切」）不在 test 配置中，生产配置为 Apollo 下发，未在仓内。

**Git 弱信号处理说明**：

- ✅ 冷表切割丢数（36aa14fee）→ §6.2，代码证实。
- ✅ V1→V2 切换（2a96edcf7 等）→ §6.1，代码+用户裁定证实。
- ✅ Doris 出错热点（分页/导出列值/集团层搜索）→ §6.3 记录为约束（具体修复 diff 未逐一展开，属历史修复不需要复述）。
- ✅ 隐私控制（60dbdce63~35d72b58b 系列）→ §6.4。
- ✅ ES 独立集群切换 → §1.2 记录事实，连接细节待补充（见上）。
- ✅ C 端 999→100 / 商户截 5 个 → §6.8（代码为 100/5，弱信号里「80张」与代码不符，以代码为准记 100）。
- ✅ 物理作废券任务删除 Doris 数据 → §2.4 / §5。
- ❌ 未发现「券明细列表适用商场搜索 doris 报错」的具体修复提交，仅按仓储多次修复事实记录约束（§6.3），不伪造细节。

**数据库 catalog 证据（2026-09-15，test 环境）**：

- test MySQL（8.0.43）的 `coupon_ext` 库存在 `cardvoucherinfo` / `couponaffiliate` / 各任务表——判定为迁移前遗留（活跃仓储全部为 `*_Mongo` 基类，appsettings 无 MySQL 连接），勿当活跃入口。
- 【消歧】Doris 的库名也叫 `Coupon_Ext`（连接 `Coupon_DorisDB`，test 172.18.3.169:9030），与 MySQL 遗留库 `coupon_ext` 同名不同源——查分析数据走 Doris 的 Coupon_Ext，与 MySQL 无关。
