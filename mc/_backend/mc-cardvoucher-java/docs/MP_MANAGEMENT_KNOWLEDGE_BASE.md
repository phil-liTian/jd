# MP 管理端领域知识库

> 业务域：运营/商家后台管理平台（mp 管理端）  
> 模块前缀：`mc-cardvoucher-mp-*`  
> 更新日期：2026-06-30

---

## §1 业务概述

mp 管理端（`mc-cardvoucher-mp-*`）是面向运营和商家的后台管理平台，提供：
- 卡券（CardVoucher）规则的全生命周期配置（新增/编辑/停用/删除）
- MP 入库发券：由后台管理端向指定用户群批量发放券
- 核销与撤销核销
- 数据导出与下载
- 商家券模板赠与商场（门店赠券）
- 渠道管理、配置管理

**mp 是后台管理端，不是小程序端**（用户明确确认）。

### 域边界

| 域 | 职责 | 关系 |
|---|---|---|
| mp 管理端（本域） | 配置规则、发券、核销管理 | 通过 coupon-api 执行实际券操作 |
| clientapp 域 | C 端用户领券/展示 | 消费本域配置的规则 |
| coupon-api 域 | 券核心 RPC 接口 | mp 管理端通过 `CouponClient` 调用 |
| ts 定时任务域 | 定时推送/发送 | MP 发券任务可触发 ts-mpsend |

**重要**：`cardvoucher-service` 已废弃，mp 管理端的券操作**必须通过 coupon-api 调用**，不得直接操作券核心服务。

---

## §2 核心枚举与状态机

### 卡券类型（CardVoucherType）

来源：`mc-cardvoucher-enum/.../enums/Basic/CardVoucherType.java`

| code | 名称 | 描述 |
|------|------|------|
| 0 | None | 无意义（防序列化报错） |
| 1 | Vouchers | 代金券 |
| 2 | DiscountCoupon | 折扣券 |
| 3 | ExchangeVoucher | 兑换券 |
| 4 | Coupon | 优惠券 |
| 5 | ParkingTicket | 停车券 |
| 6 | BuyCoupons | 团购券 |
| 7 | EntranceVoucher | 入场券 |

`SelCVRuleController` 默认展示类型 1/2/3/4/5，多类型以逗号分隔字符串传入，内部解析为 `List<CardVoucherType>`。

### 券激活状态（ActiveStatus）

来源：`mc-cardvoucher-enum/.../enums/Basic/ActiveStatus.java`

| code | 名称 | 描述 |
|------|------|------|
| 1 | Draft | 草稿 |
| 2 | Activated | 已激活 |
| 3 | Disabled | 已停用 |
| 4 | Reject | 已驳回 |

### 审核状态（CheckState）

来源：`mc-cardvoucher-enum/.../enums/Basic/CheckState.java`

| code | 名称 | 描述 |
|------|------|------|
| 1 | Pending | 微信待审核 |
| 2 | Success | 审核成功 |
| 3 | Failure | 审核失败 |
| 4 | DaiTouFang | 待投放 |
| 5 | YiTouFang | 已投放 |
| 6 | WeiGuiXiaJia | 违规下架 |
| 7 | ShenHeZhong | 审核中 |
| 8 | AddWXFailure | 微信新增失败 |
| 9 | UpdateWXFailure | 微信修改失败 |
| 10 | InventoryWXSyncFailure | 微信库存同步失败 |

**注意**：`SelCVRuleController.selViewPub()` 中 `wxCheckState` 固定写死为 `2`（审核成功），`statuName` 固定写死为"审核成功"，这是从 C# 迁移时的历史硬编码，勿以此值做真实状态判断。

### MP 入库发券状态（MPPutInState）

来源：`mc-cardvoucher-enum/.../enums/SendCoupon/MPPutInState.java`

| code | 名称 | 描述 |
|------|------|------|
| 1 | Success | 全部成功 |
| 2 | PartSuccess | 部分成功 |
| 3 | AllFail | 全部失败 |
| 4 | Queue | 排队中 |
| 5 | Ready | 待投放 |
| 6 | HaveInHand | 投放中 |
| 7 | Lock | 锁定（券模板投放失败后进入此状态） |
| 8 | ThirdMPFail | 处理失败 |
| 9 | ThirdMPLoading | 处理中 |
| 10 | ThirdMPWaitLoad | 待处理 |

`Lock(7)` 是新建 BI/营销计划类型发券任务的初始状态（见 `MPPutInCouponController.edit()`）。

### MP 入库发券类型（MpPutInCouponType）

来源：`mc-cardvoucher-enum/.../enums/SendCoupon/MpPutInCouponType.java`

| code | 名称 | 描述 |
|------|------|------|
| 1 | BI | BI 系统触发 |
| 2 | MP | 后台管理端手动发券 |
| 3 | Marketing | 营销计划触发 |

### 后台发券对象（MpSendCouponObject）

来源：`mc-cardvoucher-enum/.../enums/SendCoupon/MpSendCouponObject.java`

| code | 名称 |
|------|------|
| 1 | MemberCard（会员卡级别） |
| 2 | ConsumeMoney（消费金额） |
| 3 | Points（积分） |
| 4 | Custom（自定义） |

### 数据权限类型（DataPermissionType）

来源：`mc-cardvoucher-mp-business/.../DataPermissionType.java`

| value | 名称 |
|-------|------|
| 1 | QUERY（列表查看） |
| 2 | EXPORT（数据导出） |

用于 `PrivacyDataBusiness.replaceMobile()` 判断手机号脱敏策略，查询场景与导出场景脱敏规则不同。

---

## §3 核心流程

### 3.1 卡券规则配置主流程

```mermaid
flowchart LR
    A[前端-新增券模板] -->|POST CardVoucher/cardvoucheradd| B[CardVoucherController]
    B -->|XSS 验证 + 越权检查| C[CardVoucherRuleService.add]
    C -->|规则写入 DB| D[券模板已创建]
    D -->|激活后可被领取| E[clientapp 域展示]
```

关键约束：
- `mallID` 必须与 `cvr.getMallID()` 一致，否则返回"商场ID异常，无法新增"
- 提交前调用 `RuleHandle.xssValidate(cvr)` 防止 HTML/JS 注入
- 新增时强制设置 `LevelType=Mall`、`CreateLevelType=OneSelf`

### 3.2 MP 入库发券流程

```mermaid
flowchart LR
    A[后台创建发券任务] -->|GET MPPutInCoupon/Edit| B[MPPutInCouponController]
    B -->|type=BI 或 Marketing| C[mppicService.getMPPutInForThird]
    C --> D[初始状态 Lock=7]
    D -->|加入队列 JoinQueue| E[MPPutInState=Queue]
    E -->|ts-mpsend 定时任务处理| F[投放中 HaveInHand]
    F --> G{结果}
    G -->|成功| H[Success/PartSuccess]
    G -->|失败| I[AllFail/Lock]
```

- `type=MP(2)` 为手动后台发券，`type=BI(1)` 和 `type=Marketing(3)` 由第三方系统触发
- BI/营销计划类型新建时，`putInObject` 强制设置为 `Custom(4)`，`putInState` 初始为 `Lock(7)`

### 3.3 核销与撤销核销流程

**核销**（`CardVoucherController`）：
1. `POST CardVoucher/checkvcode` — 校验券码有效性，通过 `CouponClient.checkVCode()` 调用 coupon-api
2. 判断核销类型：`VerificationType.ShopVerification` 仅允许特定门店核销，`VerificationType.MallVerification` 仅允许商场核销
3. `POST CardVoucher/ShopVerification` 或 `POST CardVoucher/MallVerification` — 执行核销

**撤销核销**（`CancellationController`）：
1. `POST Cancellation/CheckCoupon` — 校验是否可撤销，通过 `CouponClient.cancelVerifiCheck()` 预检
2. `POST Cancellation/ResetCoupon` — 执行撤销，通过 `CouponClient.cancelVerifi()` 调用 coupon-api
3. 撤销渠道固定为 `CouponChangeChannelV2.MP`，平台固定为 `CouponChangePlatformV2.Web`

### 3.4 权限过滤器链

**三层过滤（顺序）**：
```
请求 → CheckLoginFilter(Order=10) → CheckPermissionFilter(Order=15) → CheckApiPermissionFilter(Order=20) → Controller
```

- `CheckLoginFilter`：验证登录态，未登录的页面请求重定向到 Passport，API 请求返回 JSON `{"Code": NotLogin码}`
- `CheckPermissionFilter`：验证页面级功能权限（基于 `PermissionList` 白名单）
- `CheckApiPermissionFilter`：验证 API 级功能权限，无权限返回 HTTP 403 + JSON `{"Code": -199}`

**注意**：三个过滤器文件当前全部被注释掉（文件内容均为 `// ...` 注释），说明权限逻辑在 Java 迁移阶段尚未完全激活，实际鉴权通过 `@CheckPermission` 注解（来自 `mc-mp-user-auth` 框架）实现。

### 3.5 门店赠券流程（ShopBestowal）

入口：`/api/ShopBestowal/`（`ShopBestowalController`，在 `api/controller/` 下）

- `POST BestowalRulePage` — 查询可赠与的券模板列表
- `POST Bestowal` — 确认赠与，支持批量
- `POST BestowalStoreUpdate` — 修改赠与库存

权限要求：`CV_SHOP_COUPON_EDIT`

### 3.6 券码异步导出创建流程

入口：`POST CouponCodeExport/V2/create`（`CouponCodeExportController` → `CouponCodeExportService.create`），权限 `CV_RULE_VCODE_EXPORT`。

入参：`{ruleID, exportCount}`。仅创建任务，不产出文件——Excel 生成为后续阶段（本期只做批量发券生成券码）。

8 步校验（任一失败立即返回，不落库）：
1. `ruleID` 非空、`exportCount` 在 1..1,000,000 之间、当前登录用户有效
2. 券模板存在
3. 券模板已激活（`RuleStatus.Active`）
4. 当前在券模板有效期内
5. 剩余库存 `StoreOverCount ≥ exportCount`
6. 券模板支持券码导出渠道（`isAllSendChannel` 或 `SendChannelList` 含 `CouponChangeChannelV2.CouponCodeExport`）
7. 发放权限：用户节点与券模板 `CardVoucherRuleOrg` 中 `OrgType=Send 且 Selected=true` 的节点有交集
8. 该券模板无在途导出任务（`existsInFlightByRuleID`）

跨库原子创建（`@DSTransactional`，任一步失败整体回滚）：
- `UserExportTask` 占位：`Status=ExportIn`、`ExportTaskType=CouponCodeExport`、`Desc="券码异步导出中"`
- `CouponCodeExportTask`：`TaskStatus=Wait`、`RuleNo`/`NodeID`(=模板 CreateNodeID) 快照

后续由 TS 长任务 `POST Coupon/v1/CouponCodeExport/Handle` 按 RuleNo 批量发券并把占位任务回置 Queue（见 TS 服务知识库）。完整设计以 `docs/superpowers/specs/2026-08-14-coupon-code-export-design.md` 为权威源。

---

## §4 代码入口索引

### Controller 层

| 文件 | 路由前缀 | 主要职责 |
|------|---------|---------|
| `controller/CardVoucherController.java` | `CardVoucher` | 券模板CRUD、核销、投放渠道、第三方券码 |
| `controller/SelCVRuleController.java` | `CVRuleTemp/SelCVRule/` | 选券控件（List/ListView/SelView），供其他模块嵌入 |
| `controller/CancellationController.java` | `Cancellation/` | 撤销核销 CheckCoupon/ResetCoupon/CancelListExport |
| `controller/MPPutInCouponController.java` | `MPPutInCoupon/` | MP 入库发券编辑页、发券详情分页查询 |
| `controller/MPSendCouponController.java` | `MPSendCoupon/` | 后台发券模板详情页面（当前实现为桩代码） |
| `controller/ChannelController.java` | — | 渠道管理 |
| `controller/ExportController.java` | — | 数据导出 |
| `controller/DownloadController.java` | — | 文件下载 |
| `controller/ImportController.java` | — | 数据导入 |
| `controller/ManualController.java` | — | 手动操作（强制作废等） |
| `controller/AuditRuleController.java` | — | 审核规则管理 |
| `controller/GroupBelongController.java` | — | 集团层分配管理 |
| `controller/CouponDonationController.java` | — | 券捐赠/转赠记录 |
| `api/controller/CouponLifeController.java` | `/api/CouponLife/` | 获取券生命周期列表 |
| `api/controller/CouponVerfController.java` | `/api/CouponVerf/` | 券核销分页查询 |
| `api/controller/ConfigController.java` | `/api/Config/` | 商户券审核配置、Switch 开关配置 |
| `api/controller/ShopBestowalController.java` | `/api/ShopBestowal/` | 商家券赠与商场（列表/赠与/库存修改） |
| `api/controller/RuleInfoController.java` | — | 规则信息查询 |
| `api/controller/MPPutInCouponApiController.java` | — | MP 入库 API（外部调用） |
| `controllerpublic/ShopRuleApiController.java` | — | 门店规则 API（公开接口） |

### Service 层

| 文件 | 主要职责 |
|------|---------|
| `mc-cardvoucher-mp-service/.../basic/CardVoucherRuleService.java` | 券模板 CRUD、分页查询、库存操作 |
| `mc-cardvoucher-mp-service/.../basic/CardVoucherInfoService.java` | 券明细查询（个券实例） |
| `mc-cardvoucher-mp-service/.../info/CouponLifeService.java` | 券生命周期记录查询 |
| `mc-cardvoucher-mp-service/.../basic/CouponVerfService.java` | 核销记录分页查询 |
| `mc-cardvoucher-mp-service/.../sendcoupon/MPPutInCouponService.java` | MP 入库发券任务管理 |
| `mc-cardvoucher-mp-service/.../shop/ShopBestowalService.java` | 门店赠券业务逻辑 |
| `mc-cardvoucher-mp-service/.../basic/CouponConfigService.java` | 商场/商户券配置管理 |
| `mc-cardvoucher-mp-service/.../manual/CouponService.java` | 手动操作（强制作废等特殊操作） |
| `mc-cardvoucher-mp-service/.../basic/UserExportTaskService.java` | 导出任务管理（防重复下载、队列插入） |

### 权限相关

| 文件 | 职责 |
|------|------|
| `PermissionList.java` | 所有权限点字符串常量定义 |
| `filter/CheckLoginFilter.java` | 登录验证过滤器（当前已注释，未激活） |
| `filter/CheckPermissionFilter.java` | 页面权限过滤器（当前已注释，未激活） |
| `filter/CheckApiPermissionFilter.java` | API 权限过滤器（当前已注释，未激活） |

权限注解实际使用：`@CheckPermission(PermissionList.XXX)`，来自 `com.jd.mallcoo.mp.user.auth.filters.CheckPermission`。

### 业务工具

| 文件 | 职责 |
|------|------|
| `mc-cardvoucher-mp-business/.../DataPermissionType.java` | 数据权限类型枚举（QUERY/EXPORT） |
| `mc-cardvoucher-mp-business/.../PrivacyDataBusiness.java` | 手机号脱敏处理 |
| `mc-cardvoucher-mp-service/.../dict/DataDictCardVoucher.java` | 全局数据字典（@PostConstruct 初始化） |
| `mc-cardvoucher-mp-service/.../common/RuleHandle.java` | 规则工具（XSS 验证、类型处理、投放判断） |

---

## §5 数据结构要点

### CardVoucherRule（券模板）关键字段

从 `CardVoucherController` 和 `SelCVRuleController` 调用推断：
- `id` — 券模板 ID
- `mallID` — 所属商场 ID
- `groupID` — 集团/分组 ID（0 表示无集团）
- `name` — 券模板名称
- `ruleNo` — 平台规则编号
- `groupRuleNo` — 集团规则编号
- `type` — 卡券类型（对应 `CardVoucherType`）
- `levelType` — 层级类型（Mall 商场级/Shop 商户级）
- `createLevelType` — 创建层级类型（OneSelf 自建）
- `verification` — 核销类型（MallVerification=商场核销/ShopVerification=商户核销）
- `fixedDateEnd` — 券有效期截止时间（`ListView` 中传入当前时间作为过滤条件）
- `state` — 状态（`State.Normal` 正常）

### MPPutInCouponRule（后台发券任务）关键字段

- `mpPutInCouponRuleID` — 发券任务 ID
- `mallID` — 商场 ID
- `title` — 任务标题
- `putInState` — 投放状态（对应 `MPPutInState`）
- `putInObject` — 发券对象类型（对应 `MpSendCouponObject`）
- `thirdType` — 触发来源（对应 `MpPutInCouponType`）
- `thirdCode` — 第三方关联 ID
- `isRightAway` — 是否立即投放

### 导出任务（UserExportTask）关键字段

- `uid` — 操作用户 ID
- `mallID` — 商场 ID
- `queryString` — 查询条件 JSON（用于防重复下载判断）
- `exportTaskType` — 导出类型（`ExportTaskType` 枚举）
- `status` — 任务状态（`ExportTaskStatus`：Queue/ExportIn/ExportSuccess/Failure/Expired）

导出防重机制：`UserExportTaskService.getByTimeSlot()` 检查指定分钟内是否有相同条件的导出任务，有则提示"N分钟内已下载过"。

---

## §6 隐性约束与 AI 易错点

### 约束1：新增 Controller 必须在权限白名单中注册权限点

`PermissionList.java` 是权限点的唯一权威定义。新增功能时若需要权限控制，**必须先在 `PermissionList.java` 中新增常量**，再在 Controller 方法上使用 `@CheckPermission(PermissionList.XXX)`。漏加权限点不会编译报错，但运行时 `@CheckPermission` 将接收到空字符串或 null，导致权限校验逻辑异常。

### 约束2：三个过滤器文件均已注释，实际权限通过注解实现

`CheckLoginFilter`、`CheckPermissionFilter`、`CheckApiPermissionFilter` 三个文件内容**全部注释**，当前并未作为 Spring Bean 注册。**实际权限校验依赖 `@CheckPermission` 注解**（来自 mp-user-auth 框架），不依赖过滤器链。若未来恢复过滤器，会与注解产生双重拦截。

### 约束3：api/ 路径下的 Controller 使用不同的路由前缀

`api/controller/` 下的 Controller（如 `CouponLifeController`、`CouponVerfController`、`ConfigController`、`ShopBestowalController`）路由均带 `/api/` 前缀。`controller/` 下的 Controller 路由不带此前缀。混淆会导致前端请求路径错误。

### 约束4：导出接口有防重复下载机制，不可绕过

所有数据导出接口（券明细导出、第三方券导出、撤销核销导出等）通过 `UserExportTaskService.getByTimeSlot()` 检查 `search_minute`（配置文件参数）分钟内是否已发起相同条件的导出。**测试时需注意等待间隔或清理测试记录**，否则会一直返回"N分钟内已下载过"。

### 约束5：cardvoucher-service 已废弃，禁止直接调用

所有券核心操作（领券/核销/撤销/查询规则）**必须通过 `CouponClient`（coupon-api 的 Feign/Retrofit 客户端）调用**，不得直接依赖 `cardvoucher-service` 包。若引入 `cardvoucher-service` 依赖，会造成服务间耦合和数据不一致。

### 约束6：SelCVRuleController 的 wxCheckState 硬编码为 2

`SelCVRuleController.selViewPub()` 中每条规则的 `wxCheckState` 固定写为 `2`（CheckState.Success），`statuName` 固定写为"审核成功"。这是从 C# 迁移时的历史决策，**不代表规则的真实审核状态**。不要在此字段加业务判断逻辑。

### 约束7：mallID 越权校验不能省略

`CardVoucherController` 的新增（`cardvoucheradd`）和修改（`CardVoucherModify`）接口均有 `mallID != cvr.getMallID()` 的越权检查。**新增同类接口时必须复制此模式**，防止跨商场操作。

### 约束8：手机号必须经 PrivacyDataBusiness 脱敏后再返回

凡是返回含手机号字段的接口（券明细列表、MP 入库发券用户列表），必须调用 `PrivacyDataBusiness.replaceMobile(currentUser, mobile, DataPermissionType.QUERY/EXPORT)` 处理。`QUERY` 和 `EXPORT` 脱敏规则不同，**导出接口使用 EXPORT 类型，查询接口使用 QUERY 类型**，不可混用。

### 约束9：DataDictCardVoucher 是 @PostConstruct 初始化的静态字典

`DataDictCardVoucher` 中的 `CARD_VOUCHER_TYPE_DICT` 等 Map 是 `public static final`，在应用启动时由 `@PostConstruct` 的 `init()` 方法填充。`SelCVRuleController.typeToDic()` 中会先调用 `CARD_VOUCHER_TYPE_DICT.clear()` 再重新填充——这是**线程不安全**操作，并发请求下可能导致字典为空。后续重构时需注意此问题。

### 约束10：门店赠券 Controller 在 api/controller/ 而非 controller/ 下

`ShopBestowalController` 位于 `api/controller/ShopBestowalController.java`（路由 `/api/ShopBestowal/`），不在 `controller/` 目录下。查找或修改赠券功能时不要在 `controller/` 目录搜索。

---

## §7 验证路径

### 路径1：验证权限点已正确注册

1. 在 `PermissionList.java` 中确认对应权限常量存在
2. 在 Controller 方法上确认 `@CheckPermission(PermissionList.XXX)` 注解引用的常量名正确
3. 确认 mp-user-auth 框架正常拦截：调用无权限用户的接口，预期返回权限不足响应

### 路径2：验证 MP 入库发券新建流程

1. `GET /MPPutInCoupon/Edit?type=2&mallID=xxx` — 后台手动发券（type=MP），检查返回 `title="新增后台发券"`
2. `GET /MPPutInCoupon/Edit?type=1&code=xxx&mallID=xxx` — BI 类型，检查 `mppicService.getMPPutInForThird` 被调用，初始 `putInState=Lock(7)`
3. `GET /MPPutInCoupon/InfoListView?mid=xxx&mpputRuleID=xxx&pageIndex=1&pageSize=10` — 查询发券详情，检查手机号已脱敏（非明文显示）

### 路径3：验证撤销核销防越权

1. `POST /Cancellation/CheckCoupon?mallId=xxx&vcode=yyy` — 使用不属于该商场的 vcode，预期返回"卡券和商场不匹配"
2. `POST /Cancellation/ResetCoupon` — 正常撤销，验证 coupon-api `cancelVerifi` 被调用
3. 检查 `CancellationController.cancelListExport` 的导出防重机制：在 `search_minute` 分钟内重复请求相同条件，预期返回"N分钟内已下载过"

### 路径4：验证 SelCVRuleController 类型过滤

1. `GET /CVRuleTemp/SelCVRule/List?mallID=xxx` — 不传 type，默认展示类型 1/2/3/4/5（代金券/折扣券/兑换券/优惠券/停车券）
2. `GET /CVRuleTemp/SelCVRule/List?mallID=xxx&type=1,2` — 传入逗号分隔，只展示代金券和折扣券
3. `POST /CVRuleTemp/SelCVRule/SelView` — 验证通过 `CouponClient.getRules()` 从 coupon-api 获取规则列表，返回结果的 `wxCheckState=2` 固定值

### 路径5：验证商户层数据权限隔离

1. 商场层操作（`CV_COUPON_LIST` 权限）：可访问 `CardVoucher/CardVoucherList`
2. 商户层操作（`CV_SHOP_COUPON_LIST` 权限）：与商场层权限独立
3. 集团层操作（`CV_GROUP_COUPON_LIST` 权限）：与商场层权限独立
4. 敏感数据导出需要额外的 `SensitiveDataExport` 权限点

---

## §8 关联域接口

### coupon-api 调用（通过 CouponClient）

mp 管理端通过 `CouponClient`（`mc-cardvoucher-mp-website` 中注入）调用 coupon-api：

| 方法 | 用途 | 调用方 |
|------|------|--------|
| `couponClient.getRules(GetRulesParam)` | 查询券规则列表 | `SelCVRuleController.selViewPub()` |
| `couponClient.checkVCode(CheckVCodeParam)` | 校验券码 | `CardVoucherController.checkVCode()` |
| `couponClient.cancelVerifiCheck(CancelVerifiParam)` | 撤销核销预检 | `CancellationController.checkCoupon()` |
| `couponClient.cancelVerifi(CancelVerifiParam)` | 执行撤销核销 | `CancellationController.resetCoupon()` |

### ts 定时任务域

MP 入库发券任务加入队列（`JoinQueue`）后，由 ts-mpsend 服务异步处理发券。`MPPutInState` 状态由 Queue → HaveInHand → Success/PartSuccess/AllFail 的推进由定时任务驱动，mp 管理端只做创建和查询，不驱动状态流转。
