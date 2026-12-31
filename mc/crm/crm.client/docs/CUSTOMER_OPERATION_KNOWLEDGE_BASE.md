# 客户运营与 360 领域知识库（CUSTOMER_OPERATION_KNOWLEDGE_BASE）

> 版本：v1.0（doc-init 深写，基线提交 f5932aa 前后） · 维护约定：本域代码/契约变更后同步更新本文

## §0 文档定位与目录索引

**本文回答的问题**：运营层「客户运营与 360」板块怎么查客户、看客户、操作客户（新增/冻结/解冻/注销/换号/资料变更）；它的接口为什么走流程触发口而不是普通 REST；改这些页面时有哪些隐性约束和已知坑。

**不覆盖**（另有知识库）：客户**方案**配置（plan/customer，见 CUST_PROGRAM KB）、数值/层级账户的规则配置、通用请求机制（见 REQUEST_AUTH_GUIDE）。

**主称谓表**（会话与文档统一使用主称谓）：

| 概念 | 主称谓 | 实现别名 |
|---|---|---|
| 客户 360 | 客户 360 详情 | detail360、`API_customer_detail360` |
| 冻结/解冻 | 冻结/解冻 | freeze / unfreeze |
| 注销 | 注销 | delete、`API_customer_delete`（**语义是注销不是删除**，勿按字面理解成清数据） |
| 换号 | 换号 | changephone、phone_change |

**目录索引**：

| 节 | 内容 |
|---|---|
| §1 | 领域概述 + 架构概览（流程触发口链路） |
| §2 | 核心业务流程（列表→详情→操作弹窗、客户状态枚举与后端状态机对照） |
| §3 | 模块与文件地图 |
| §4 | 接口与数据入口索引（全部 triggerCode 逐个列出） |
| §5 | 关键数据类型 |
| §6 | 隐性约束与已知问题（改代码前优先扫读） |
| §7 | 验证路径 |
| §8 | 关联文档 |
| §9 | 置信度分层 |

---

## §1 领域概述

本域是**运营层**的客户消费入口：运营人员在 MP 后台按客户方案维度查询客户明细，进入客户 360 详情查看基本信息与四类历史记录（换号/冻结解冻/外部绑定/资料变更），并执行六类客户操作（新增、冻结、解冻、注销、换号、资料变更）；同时在 360 详情内以 Tab 形式查看该客户名下的数值账户与层级账户（含变更记录）。

> **新增客户入口按部署形态显隐（2026-10 修正）**：仅基准版（`deployEdition=base`，由 `/api/clyconfig/envConfig/info` 下发）隐藏新增客户入口（客户数据由用户中心统一创建）；常规（测试）环境保留新增客户功能。后端同步：基准版创建不传 `customerTid` 一律拒绝，常规环境不传时系统生成客户号。前端拉取部署形态失败时默认按常规环境处理（按钮显示），宁多显示不藏功能。排查「为什么没有新增按钮」时先确认部署形态，勿当缺陷回滚。

三个产品级要点：

1. **一切以「客户方案」为前提**：列表页顶部必须先选客户方案，所有查询与操作接口都携带方案 ID；方案选择用 localStorage 记忆上次选择，从详情页返回时优先恢复 URL 传入的方案 ID。
2. **操作按钮双闸门**：按钮显隐 = 客户方案的业务动作开关（`API_cust_program_config_query` 返回的 actionList）∩ 前端权限点（`checkPermission`，**当前为临时放行实现**，见 §6）。
3. **接口全部走流程触发口**：`/api/clyops/mp/flow/trigger/API_*`，后端是流程引擎编排的 FlowGram 流程，不是普通 REST Controller——接口新增/改字段在后端要先改流程元数据（trigger 配置），前端契约以后端仓库的「前端接口文档」为准（见 §4）。

### 1.5 架构概览（流程触发口，本域最重要架构特征）

```mermaid
flowchart LR
    subgraph FE["crm.client（微前端子应用 clyconfig，挂载 paascrm.mallcoo.cn/a/clyconfig）"]
        A["list.vue 客户列表<br/>路由 /operation/customer/list"]
        C["detail.vue 客户360详情<br/>路由 /operation/customer/detail"]
        A --> B["request 实例（axios 封装）<br/>src/utils/request.ts"]
        C --> B
        B -- "统一封装：嵌套契约解析/全局loading/取消重试" --> P
    end
    subgraph NET["浏览器与网关层"]
        P["Vite 代理 ^/api → VITE_API_BASE_URL<br/>（= paascrm.mallcoo.cn MP 统一网关）"]
    end
    P --> G["appopsconfig-mp（8085）<br/>承接 /api/clyops 前缀<br/>经 /mp/flow/trigger/API_* 转发"]
    G -- "内部转发流程调用" --> H["appops（8083）<br/>FlowGram 流程引擎（LiteFlow）"]
    H --> I[("共享云 Kingbase<br/>flow_trigger_config 流程元数据<br/>+ d_oc_c_customer_{progId} 客户分表")]
```

链路要点：

- 页面代码里写的相对路径 `/api/clyops/mp/flow/trigger/API_customer_list_page`，经 Vite 代理（`vite.config.ts` 的 `^/api` 规则，指向 `VITE_API_BASE_URL`）到 MP 统一网关，再由 appopsconfig-mp（8085）按 triggerCode 转发给 appops（8083）流程引擎执行。
- **响应是嵌套契约 `{m, e, d:{bizCode, msg, data}}`**：`m` 是系统级码（1001/1002/1003 表示登录失效，非 DEV 环境会清 token 跳登录）；`d.bizCode === 1` 才是业务成功。`request.ts` 响应拦截器默认剥壳返回 `d`，但本域 `getCustomerPage` 单独传了 `returnOrg: true` 原样返回整包，页面里手动判 `res?.d?.bizCode`（双轨，见 §6）。
- 同一 triggerCode 在后端对应一条 FlowGram 流程（`flow_trigger_config` 表），接口行为由流程元数据决定——后端改契约要重新发布流程，前端看到的字段可能随流程版本变化。

---

## §2 核心业务流程

### 2.1 列表页主流程（`src/pages/operation/customer/list.vue`）

```mermaid
sequenceDiagram
    participant U as 运营人员
    participant L as list.vue
    participant BE as 流程触发口
    U->>L: 进入页面
    L->>BE: API_cust_program_list（方案下拉）
    L->>BE: API_cust_program_config_query（动作开关）
    L->>BE: API_customer_list_page（默认方案客户列表，returnOrg）
    U->>L: 切换方案 / 填筛选（客户ID/编号/手机号/创建时间区间/状态）
    L->>BE: API_customer_list_page（pageNum=1 重查）
    U->>L: 点击查看
    L->>L: 跳转 /operation/customer/detail?customerId&progId
    U->>L: 点击冻结/解冻（仅 NORMAL/FROZEN 状态可见）
    L->>BE: API_customer_freeze / API_customer_unfreeze
    L->>L: 乐观更新当前行状态（不重新拉列表，见 §6）
    U->>L: 点击导出
    L->>L: window.open 同 triggerCode + ?output=excel（GET 直下）
```

行为细则：

- **方案切换记忆**：`loadTierOptions` 拉方案下拉后，恢复优先级 = URL 传入 `progId`（从详情页返回）> localStorage 上次选择（`src/utils/lastSelection.ts` · `findLastSelectedOption`）> 下拉第一项；选中后 `saveLastSelection` 回写。
- **空态守卫（2026-09-30 修复，测试判读口径）**：生效客户方案为空时**不发起** `API_customer_list_page` 查询，列表区空态文案区分两种情形——下拉无任何可选项（当前账号对该集团无权限/集团下无方案）时提示「当前集团下暂无可用客户方案，请切换集团或联系管理员开通权限」；有可选项但未选择时提示「请先选择客户方案」。历史缺陷：无集团权限时仍自动发无 progId 查询、后端校验错误原文弹红条吓用户；同批修复覆盖数值/层级体系树为空不再崩溃。
- **列表列语义**：客户ID（后端 DB id）、TID（业务主键 tid，展示在客户编号前）、客户编号 customerNo；当前数据两列值一致，以后端返回为准，前端不做映射。
- **筛选**：客户ID（后端 DB id）、客户编号、手机号（输入时过滤非数字）、创建时间区间（拼 ` 00:00:00` / ` 23:59:59`）、状态枚举；查询时重置 pageNum=1。
- **导出**：不走 request 实例，`window.open('/api/clyops/mp/flow/trigger/API_customer_list_page?output=excel&' + 筛选参数)`，同源请求自动携带 Cookie 登录态；后端按 Excel 流返回直接下载。

### 2.2 详情页主流程（`src/pages/operation/customer/detail.vue`）

```mermaid
flowchart TD
    A[进入详情页] --> B[API_cust_program_config_query<br/>动作开关 + API_customer_detail360 主信息]
    B --> C{当前一级 Tab}
    C -->|客户详情| D[CustomerDetailTab 二级 Tab：<br/>基本信息/换号记录/冻结解冻记录/外部绑定/资料更新记录<br/>后四个 lazy 懒加载]
    C -->|值账户信息| E[ValueAccountTab：<br/>API_value_account_tree 选账户→总览卡片/变更记录]
    C -->|层级账户信息| F[TierAccountTab：<br/>API_tier_account_tree 选体系→账户总览/等级变更记录]
    D --> G[操作弹窗：注销 / 冻结解冻 / 换号 / 修改资料]
    G --> H[成功后 loadCustomerInfo 重载主信息]
```

操作弹窗前置守卫（详情页）：

- 已注销（`CANCELLED`）隐藏全部操作按钮（`isCancelled` computed）。
- 换号与资料变更弹窗打开前过 `checkStatusAllowChange`：`DISALLOWED_CHANGE_STATUSES = ['FROZEN', 'CANCELLED', 'UNACTIVATED']`，命中则提示「客户状态不允许执行资料变更（已冻结/已注销/未激活）」并拦截。这是**前端自查**，后端另有准入校验（后端对 `customerStatus == null` 的准入跨 Service 不一致，见后端 CUSTOMER_KNOWLEDGE_BASE 陷阱 4）。
- 注销是**双层确认**：先弹原因填写弹窗，确认时再弹 `ElMessageBox.confirm`「注销后不能恢复，相关数据会删除或作匿名化处理」。

### 2.3 客户状态枚举（代码真实值 × 后端状态机对照）

前端硬编码于 `list.vue` 筛选下拉与状态 tag 映射：

| code | 前端中文 | tag 颜色 | 后端状态机可执行操作 |
|---|---|---|---|
| `UNACTIVATED` | 未激活 | info | 后端可激活（→NORMAL）；**前端无激活入口**，列表仅显示「查看」 |
| `NORMAL` | 正常 | success | 冻结、注销、资料变更（前端按钮齐全） |
| `FROZEN` | 冻结 | warning | 解冻（前端可见解冻按钮） |
| `CANCELLED` | 已注销 | danger | 终态不可逆，前端隐藏全部操作 |
| `MERGED` | （前端未定义） | danger 兜底 | 后端存在：已合并，禁止注销与状态变更；前端枚举无此项，会显示原始 code 文本【低风险缺口】 |

后端状态机（权威源：mc-mdcrm 后端仓库 `CUSTOMER_KNOWLEDGE_BASE.md` §4.1，前端与其一致）：

```
UNACTIVATED ──activate──→ NORMAL ←──unfreeze── FROZEN
                            │ freeze ↘（双向）↗
                            └─cancel─→ CANCELLED（终态）
```

后端补充规则（前端无感知但影响联调预期）：`biz_status` 不随状态变更恒为 NORMAL(1)；激活不发事件、冻结/解冻发 `CustomerStatusChangedEvent`、注销不发事件。

---

## §3 模块与文件地图

```
src/pages/operation/customer/
├── list.vue                     # 客户列表页（热点文件，17 次提交）：方案下拉/筛选/新增弹窗/导出/冻结解冻
├── detail.vue                    # 客户360详情页：主信息区 + 4 个操作弹窗（注销/冻结解冻/换号/修改资料）+ 一级 Tab
├── types.ts                      # CustomerDetail360 / CustomerProfile / ProfileExtField 类型定义
└── components/
    ├── CustomerDetailTab.vue    # 「客户详情」一级 Tab 容器：二级 Tab 装配（后四个 lazy）
    ├── ValueAccountTab.vue      # 值账户 Tab：账户下拉（三层树）+ 总览卡片 + 变更记录（金额右对齐唯一正确示例）
    ├── TierAccountTab.vue       # 层级账户 Tab：体系下拉（三层树）+ 等级卡片 + 等级变更记录
    └── detail-tabs/
        ├── BasicInfoTab.vue      # 基本信息描述列表（id/编号/手机号/名称/状态/地址/邮箱/标签）
        ├── FreezeRecordTab.vue   # 冻结/解冻记录表
        ├── MobileChangeRecordTab.vue  # 换号记录表
        ├── ExternalBindingTab.vue     # 外部系统绑定表
        └── ProfileUpdateRecordTab.vue # 资料更新记录表 + 变更详情弹窗（逐字段 old/new）
```

配套公共设施：

- `src/api/customer/index.ts` —— 本域全部接口定义（clyconfig 部分与 clyops 流程触发口部分混在同一文件）
- `src/utils/lastSelection.ts` —— 方案/体系选择的 localStorage 记忆
- `src/utils/permission.ts` —— `checkPermission` 权限点（临时放行，见 §6）
- `src/utils/request.ts` —— 请求封装（嵌套契约解析、`returnOrg` 双轨，见 §6）

---

## §4 接口与数据入口索引（流程触发口）

> 以下全部为**流程触发口（非 REST 直调）**：`POST /api/clyops/mp/flow/trigger/{triggerCode}`，经 appopsconfig-mp（8085）转发至 appops（8083）FlowGram 流程引擎。定义文件：`src/api/customer/index.ts`（函数名即页面 import 名）。后端权威契约：mc-mdcrm 仓库 `mc-application-cly/docs/需求文档/元数据CRM客户运营后台/05-运营后台历史需求/前端接口文档.md`（API-01~API-25）。
>
> **操作人字段约定**：`operatorId`/`operatorName` 后端从登录态自动获取，前端一律不传（外部系统调标准接口时才显式传）。

### 4.1 列表页与方案侧

| triggerCode | 语义 | 关键入参 | 页面用途 |
|---|---|---|---|
| `API_customer_list_page` | 客户列表分页查询 | `progId`（必传）+ `customerId`/`customerNo`/`mobile`/`customerStatus`/`createTimeStart`/`createTimeEnd`/`pageNum`/`pageSize` | 列表区；追加 `?output=excel` 走 GET 导出；**本域唯一 `returnOrg: true`** |
| `API_customer_add` | 新增客户 | `progId`/`projectId`/`mobile`/`customerName` 必填，其余资料字段选填 | 新增客户弹窗（`createCustomer`） |
| `API_cust_program_list` | 正式客户方案列表 | 空 body | 列表页顶部方案下拉（取 `data.programList[].custProgId/progName/progNo`） |
| `API_cust_project_list` | 客户方案项目列表 | `progId` | 新增弹窗「来源项目」下拉 |
| `API_cust_program_config_query` | 客户方案配置（含业务动作启停） | `custProgId` | 新增/冻结/解冻（列表页）与冻结/注销/换号/资料变更（详情页）按钮的**第一道闸门**（actionList.enabled → add/freeze/unfreeze/profile_upd/logout） |

### 4.2 客户 360 详情与操作

| triggerCode | 语义 | 关键入参 | 页面用途 |
|---|---|---|---|
| `API_customer_detail360` | 客户 360 详情查询 | `progId` + `customerId`（后端 DB id） | 详情页主信息区 + 基本信息 Tab（`getCustomerDetail360`） |
| `API_customer_freeze` | 客户冻结 | `progId`/`customerId`/`changeReason`（选填） | 列表页冻结按钮 + 详情页冻结弹窗 |
| `API_customer_unfreeze` | 客户解冻 | `progId`/`customerId`/`changeReason`（选填） | 列表页解冻按钮 + 详情页解冻弹窗 |
| `API_customer_delete` | 客户注销（**语义是注销，非删除**） | 详情页传 `custProgId`/`customerId`/`changeReason`；后端接口文档 API-09 定义为 `progId`——字段名不一致，见 §6 | 注销弹窗（`deleteCustomer`，双层确认） |
| `API_customer_changephone` | 换号 | `custProgId`/`customerId`/`newMobile`（**注意：此接口字段名是 custProgId 不是 progId**） | 变更手机号弹窗（`changeCustomerPhone`） |
| `API_customer_profile_change` | 客户资料变更 | `progId`/`customerId`/`profile`（资料对象）/`changeSource: 'BACKEND'`/`remark`/`changeReason` | 修改客户资料弹窗（`updateCustomerProfile`） |

### 4.3 360 详情四个记录 Tab

| triggerCode | 语义 | 关键入参 | 页面用途 |
|---|---|---|---|
| `API_customer_freeze_query` | 冻结解冻记录查询 | `progId`/`customerId`/`pageNum`/`pageSize` | 冻结/解冻记录 Tab（`getFreezeCustomerRecord`，取 `data.records`） |
| `API_customer_phone_change_query` | 换号记录查询 | `progId`/`customerId`/`pageNum`/`pageSize` | 手机号变更记录 Tab（`getPhoneChangeCustomerRecord`） |
| `API_customer_external_binding_list` | 外部系统 ID 绑定列表 | `progId`/`customerId`（无分页） | 外部系统绑定 Tab（取 `data.bindings`） |
| `API_customer_profile_update_query` | 资料更新记录查询 | `progId`/`customerId`/`pageNum`/`pageSize` | 资料更新记录 Tab（取 `data.records`） |
| `API_customer_profile_update_detail` | 资料变更逐字段详情 | `progId`/`historyId`（记录行 id） | 「查看详情」弹窗（取 `data.items`，后端把枚举 code 翻译成中文） |

### 4.4 名下账户 Tab（查询侧，仅展示不动账）

| triggerCode | 语义 | 关键入参 | 页面用途 |
|---|---|---|---|
| `API_value_account_tree` | 数值账户三层树（计划→体系→实例） | `custProgId` + `accountOwnerId`（= customerId） | 值账户 Tab 账户下拉（取 `loyaltyProgList[].settingList[].accountList`） |
| `API_value_account_list` | 值账户实例列表 | `customerId` + `accountSettingId` | 账户总览卡片（四余额：总/可用/冻结/待入账） |
| `API_value_transaction_query` | 值账户变更记录查询 | `loyaltyProgId`/`accountSettingId`/`accountId`/`pageNum`/`pageSize`（三元组从下拉树 meta 映射取） | 账户变更记录子 Tab（取 `data.records/total`） |
| `API_tier_account_tree` | 层级账户三层树 | `custProgId` + `accountOwnerId` | 层级 Tab 体系下拉 |
| `API_tier_account_list` | 层级账户实例列表 | `custProgId`/`customerId`/`tierSettingId` | 层级账户总览卡片（等级/到期时间/账户 tid） |
| `API_tier_change_query` | 层级变更记录查询 | `loyaltyProgId`/`tierSettingId`/`tierAccountId`/`pageNum`/`pageSize` | 等级变更记录子 Tab |

### 4.5 已定义但页面未消费（旧入口，勿扩散使用）

| triggerCode | 状态 |
|---|---|
| `API_value_account_setting_tree` | 已被 `API_value_account_tree`（三层树，含账户实例）取代，`ValueAccountTab.vue` 改用三层树后本入口无页面消费方 |
| `API_tier_setting_tree` | 同上，被 `API_tier_account_tree` 取代 |

### 4.6 与后端「标准接口」契约的关系（勿混淆）

后端仓库 `mc-application-cly/docs/api/openapi.json`（33 个标准接口）是**面向外部/用户中心的网关契约**，命名体系与本域不同：标准接口用 `customerProgId + customerTid`（如 `API_customer_change_phone`、`API_customer_status_change`、`API_customer_get`），本域运营接口用 `progId + customerId`（且换号/注销另有 `custProgId` 变体）。两套 triggerCode 相近但**不是同一接口**（如标准 `API_customer_change_phone` vs 运营 `API_customer_changephone`）——核对本域契约时以后端「前端接口文档.md」为准，**不要拿 openapi.json 直接对账**。

---

## §5 关键数据类型

`src/pages/operation/customer/types.ts`（本域唯一集中类型定义）：

| 类型 | 关键字段 | 说明 |
|---|---|---|
| `CustomerDetail360` | `id`（后端 DB id）/ `tid`（对外业务号）/ `customerNo` / `mobile` / `mobileAreaCode` / `customerStatus(Name)` / `availableActions` / `tags` / `profile` / `profileExtFields` | 详情页主信息；`id` 与 `tid` 双号并存（列表列「客户ID」用 `id`，详情头部「客户ID」显示 `tid`——展示口径不统一，见 §6） |
| `CustomerProfile` | customerName/gender/birthDate/email/address/postalCode/nationality/education/occupation/residenceType | 资料弹窗回填与提交的 profile 对象 |
| `ProfileExtField` | fieldCode/fieldName/fieldType/fieldColumn/fieldValue/isRequired | 扩展字段定义（详情页当前未渲染消费） |

`ValueAccountTab.vue`/`TierAccountTab.vue` 各自内联 interface（AccountItem、ChangeRecord 等），未抽公共类型。

---

## §6 隐性约束与已知问题

### 6.1 【已于 2026-09-04 修复】新增客户弹窗学历枚举与后端不一致

~~曾存在：~~新增弹窗学历下拉提供 `PRIMARY`（小学）/`MIDDLE`（初中）/`HIGH`（高中/中专）等 7 个选项，而后端 `EducationEnum`（mc-mdcrm 仓库 `mc-cly-common/.../enums/EducationEnum.java`）真实值是 `JUNIOR`（初中及以下）/`HIGH_SCHOOL`（高中/中专）/`COLLEGE`/`BACHELOR`/`MASTER`/`DOCTOR`。**已于 2026-09-04 修复**：`list.vue` 学历下拉已改为后端 6 个枚举值（原小学/初中/高中三档合并为初中及以下/高中/中专两档）。`detail.vue` · `editInfoForm` 的修改资料弹窗原本就与后端一致。历史存量：若修复前曾提交过 `PRIMARY`/`MIDDLE`/`HIGH`，后端 `CustProfileChangeItemQueryService` 查询时会原样回显 code 而非中文。

### 6.2 `returnOrg` 双轨响应判断，改代码极易踩错

`src/api/customer/index.ts` · `getCustomerPage` 是本域唯一 `returnOrg: true` 的接口（原样返回整包 `{m,e,d}`），页面里判 `res?.d?.bizCode === 1`（`list.vue` · `fetchCustomerList`）；其余接口经 `request.ts` 响应拦截器剥壳返回 `d`，页面判 `res?.bizCode === 1`。两套判断口径并存，复制代码时看清楚目标接口是否 returnOrg——把 `res.bizCode` 写到 getCustomerPage 的消费方会拿到 undefined 永远走 else 分支，表现为列表永远为空。**注意（2026-09-04）**：returnOrg 请求拦截器不弹错，页面 else 分支必须自己 `ElMessage.error(res?.d?.msg)`，否则业务失败被静默吞成空列表——`list.vue` 已补，新增 returnOrg 消费方必须同样处理（数值账户 `acustom/list.vue` 同日已补）。

### 6.3 列表页冻结/解冻是乐观更新，不回源

`list.vue` · `handleFreezeToggle` 成功后直接本地改 `row.customerStatus`/`row.customerStatusName`，**不重新调 `fetchCustomerList`**；而 `detail.vue` · `submitFreeze` 成功后 `loadCustomerInfo()` 重载。列表页的乐观更新意味着：后端冻结会级联处理名下账户（后端语义），但列表行只改了客户状态字段；如果后端返回成功但实际处理了更多状态（或返回失败但行状态已被误改），列表与真实数据会漂移。改冻结链路时建议统一回源。

### 6.4 权限点当前是临时放行，真正闸门是业务动作开关

`src/utils/permission.ts` · `checkPermission` 直接 `return true`（代码内注释「临时处理」），所有 `checkPermission('API_customer_freeze')` 等权限点**当前形同虚设**；按钮显隐的实际控制来自 `API_cust_program_config_query` 返回的 `actionList`（`list.vue` · `loadProgramConfigOptions`，取 enabled 的 actionCode 存入 `actionConfig`：add/freeze/unfreeze；`detail.vue` 同法：freeze/unfreeze/profile_upd/logout）。新增客户按钮另加一道部署形态闸门：基准版（`deployEdition=base`，见 §1）隐藏。排查「按钮为何不显示」时先查方案的业务动作开关，再查部署形态，最后查权限体系——权限体系恢复后还要过两道闸门。

### 6.5 记录类子 Tab 发分页参数但无分页控件，超 20 条静默丢失

`FreezeRecordTab.vue` · `loadList`、`MobileChangeRecordTab.vue` · `loadList`、`ProfileUpdateRecordTab.vue` · `loadList` 均传 `pageNum=1/pageSize=20` 但模板**没有 el-pagination**，记录超过 20 条时剩余数据静默丢失。`ExternalBindingTab.vue` 后端本身不分页（返回 `data.bindings` 全量）。加需求时先补分页控件。

### 6.6 注销接口字段名前后端疑似不一致【低置信度，待后端验证】

`detail.vue` · `submitCancel` 传 `custProgId`，而后端接口文档 API-09 定义入参为 `progId`（冻结/解冻/资料变更均传 `progId`，与文档一致；换号文档明确是 `custProgId`，前端也一致）。若后端流程实际入参映射只认 `progId`，注销会因分表上下文缺失而失败。验证方式：真实注销一单看后端链路是否成功分表路由。另一套证据（后端标准接口 `API_customer_delete.Request`）用 `customerProgId + customerTid`，与本域运营口不同，不能直接对账。

### 6.7 双号体系：id vs tid，展示口径不统一

运营侧接口用 `customerId`（后端 DB 主键 id）；后端标准接口用 `customerTid`（对外业务号）。前端展示不统一：列表列「客户ID」与 `BasicInfoTab.vue` 显示 `id`，`detail.vue` 头部「客户ID」显示 `tid`，`TierAccountTab.vue` 显示 `tierAccountTid`。排查/对账时先确认上下文用哪套号，勿拿 tid 去查需要 id 的接口。

### 6.8 前端未覆盖 MERGED（已合并）状态

后端状态机含 `MERGED`（禁止注销与状态变更），前端状态枚举（筛选下拉/tag 映射）只有 UNACTIVATED/NORMAL/FROZEN/CANCELLED 四项；MERGED 客户在列表会走 danger tag 兜底显示原始 code 文本，且筛选条件查不到该状态。同号多 tid / 合并场景见后端 CUSTOMER_KNOWLEDGE_BASE。

### 6.9 日期时间展示：直接渲染后端字符串（正确），但勿从别的域复制违规写法

本域全部时间字段（createTime/updateTime/changeTime/bindTime/gradeExpireTime）直接渲染后端返回的 `yyyy-MM-dd HH:mm:ss` 字符串，未做本地格式化——这是正确口径，后端接口文档也约定时间统一 `yyyy-MM-dd HH:mm:ss`。**注意**：相邻板块存在违规写法 `new Date(time).toLocaleString('zh-CN')`（产出 `2026/1/5` 斜杠格式，在 `src/pages/plan/customer/edit.vue` · 时间格式化方法与 `src/pages/plan/loyalty/edit.vue` 同名方法）；本域未发现该写法，从那两处复制代码进本域时必须改掉。`src/pages/operation/level/retentionprogress.vue` 的 `num.toLocaleString()` 数字千分位是另一类用法。

### 6.10 多语言：本域无 langMap 消费，UI 文案硬编码中文

本域响应不含 `langMap` 多语言字段（客户资料为单语），页面也未消费 `langCode`。i18n 装而未用：本域全部 UI 文案硬编码中文；全仓真正用 `$t()` 的只有 `src/pages/operation/level/components/BasicInfoTab.vue`（3 处，层级域的 BasicInfoTab，**不是** customer 域的 `detail-tabs/BasicInfoTab.vue`）——勿把两个同名文件混淆。

### 6.11 新增客户成功不回第一页

`list.vue` · `handleSubmit` 成功后调 `fetchCustomerList()` 但未重置 `tableData.pageNum = 1`；若运营正翻在第 5 页，新客户按创建序多半不在当前页，看起来像「新增没生效」。对照 `handleSearch` 是重置的。

---

## §7 验证路径

### 7.1 本地启动与页面操作流

```bash
npm run dev   # Vite，端口 8888；依赖公司私仓 repo.mallcoo.cn，
              # 无私仓凭据/不在 VPN 时 npm install 会 401——【待运行验证，未在本轮实测】
```

启动后按以下页面流验证（DEV 模式路由守卫跳过登录校验，`src/router/index.ts` 的 `isDev` 分支）：

1. `/operation/customer/list`：顶部方案下拉加载（`API_cust_program_list`）→ 默认方案列表出数（`returnOrg` 链路，看 Network 响应为嵌套 `{m,e,d}`）。
2. 筛选验证：客户ID/编号/手机号/时间区间/状态枚举逐个组合；查询后 pageNum 回 1。
3. 新增客户弹窗：手机号正则 `/^1[3-9]\d{9}$/`、来源项目下拉（`API_cust_project_list`）；**选「小学/初中/高中」提交证明 §6.1 学历缺陷已修复（已并入「初中及以下」「高中/中专」两档）**。基准版形态下新增按钮隐藏，可用环境变量/mock 将 `deployEdition` 置 `base` 验证隐藏。
4. 冻结/解冻：列表行按钮出现条件（NORMAL→冻结，FROZEN→解冻）与方案动作开关；成功后观察列表乐观更新与详情页重载差异。
5. 查看进入 `/operation/customer/detail`：主信息 + 四个记录 Tab（lazy，首次点击才加载）+ 逐字段变更详情弹窗。
6. 值账户/层级账户 Tab：账户下拉三层树→总览卡片→变更记录分页；金额列右对齐与 +/− 着色（参照 `ValueAccountTab.vue` 唯一正确示例）。
7. 返回列表：确认 URL 带 `progId` 且方案下拉恢复同一方案。

### 7.2 后端契约核对方式

- **本域契约权威源**：mc-mdcrm 仓库 `mc-application-cly/docs/需求文档/元数据CRM客户运营后台/05-运营后台历史需求/前端接口文档.md`（API-01~API-25，含 triggerCode/入参/响应/常见错误）。
- **勿用错对账源**：`openapi.json` 是对外标准接口契约（customerTid 系），与本域运营接口不是同一套（见 §4.6）。
- 后端行为验证入口：后端仓库文档 `OPERATIONS_GUIDE.md` 的「调试流程直接打 8083 `/api/invoke/{triggerCode}`」可绕过前端独立验证 trigger 行为；流程不触发时查 `flow_execute_node_log` 的 state/fail_reason。

### 7.3 已验证与未验证声明

- 本轮深写为静态代码审读 + 后端契约交叉核对，**未启动前后端做运行时验证**（npm 私仓 401 阻塞）；§6.1 学历枚举不一致、§6.6 注销字段名不一致均为静态证据，建议按 §7.1 流程实跑确认后再下结论。

---

## §8 关联文档

| 文档 | 关系 |
|---|---|
| `docs/REQUEST_AUTH_GUIDE.md` | 请求封装/嵌套契约/returnOrg/登录态与权限机制（本域请求链路的底层依赖） |
| `docs/MICRO_FRONTEND_GUIDE.md` | 微前端子应用挂载与启动 |
| 后端 mc-mdcrm：`mc-application-cly/docs/CUSTOMER_KNOWLEDGE_BASE.md` | 客户状态机、枚举、同号多 tid、customerStatus 准入陷阱的权威源 |
| 后端 mc-mdcrm：`mc-application-cly/docs/需求文档/元数据CRM客户运营后台/05-运营后台历史需求/前端接口文档.md` | 本域接口契约权威源（API-01~25） |
| 数值账户运营 KB（VALUE_ACCOUNT_OPERATION，待建/另建） | 值账户 Tab 的规则配置侧知识 |
| 层级账户运营 KB（TIER_OPERATION，待建/另建） | 层级 Tab 的规则配置侧知识 |
| 客户方案配置 KB（CUST_PROGRAM，待建/另建） | 方案/项目/业务动作开关的配置侧知识 |

---

## §9 置信度分层

**高置信（静态代码直接读到，含后端枚举/状态机源码或权威文档核对）**：
- 全部文件地图、页面交互流程、状态枚举四值及 tag 映射
- §4 接口清单与入参（前端代码 + 后端接口文档双源核对）
- §6.1 学历枚举不一致（前端两个弹窗互相对照 + 后端 `EducationEnum.java` 源码核实）
- §6.2 returnOrg 双轨、§6.3 乐观更新、§6.4 权限临时放行、§6.5 记录 Tab 无分页、§6.10 多语言现状、§6.11 新增不回首页

**中置信（静态读到但未跑运行时验证）**：
- §1.5 链路图（Vite 代理与后端转发依据 vite.config.ts、后端文档推演，未抓包验证）
- §6.7 双号体系展示口径、§6.8 MERGED 缺口、§6.9 相邻域 toLocaleString 违规写法

**【低置信度】**：
- §6.6 注销接口字段名不一致（前端传 `custProgId` vs 后端文档写 `progId`，后端流程实际入参映射未查）——需实跑注销验证
- §4.5 setting_tree 旧入口「无消费方」结论（基于当前 pages 目录 grep，不排除动态引用）
- §7.1 验证流整体（未实测，npm 私仓 401 阻塞）
- §9 用户踩坑经验：缺少用户经验输入（用户确认无已知踩坑），待后续会话补充

---

<!-- 本文档由 doc-init 深写生成（客户运营与 360 域）；代码引用格式统一为 `文件 · 符号名`；后端交叉参考仓库 /Users/caozhichao.6/IdeaProjects/mc-mdcrm -->
