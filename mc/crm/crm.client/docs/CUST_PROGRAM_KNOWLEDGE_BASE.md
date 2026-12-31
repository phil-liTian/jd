# 客户方案配置 领域知识库（CUST_PROGRAM_KNOWLEDGE_BASE）

> 适用范围：开发、评审或排查「客户方案配置」业务域前先读本 KB。本域属**配置层**（又称交付层），页面在 `src/pages/plan/customer/` 下，对接后端 `/api/clyconfig` 前缀（appconfig-mp，端口 8080）。

## §0 领域定位

- **业务概念**：客户方案（custProgram，表 `d_oc_c_cust_program`）是配置层交付的顶层载体——每个客户方案绑定一个业务适用范围（业务池/项目组，后端 `program_scope`），并自动携带客户数据模型（主模型 + 资料模型）与一组预置业务动作（开卡、资料变更、注销等，决定运营层哪些客户动作可用）。
- **与相邻域的边界**：
  - 忠诚度计划配置（`src/pages/plan/loyalty/`，见 LOYALTY_PROGRAM_KNOWLEDGE_BASE.md）：计划**挂在**客户方案之下，一个客户方案可关联多个忠诚度计划；计划配置不归本域。
  - 运营层客户列表/360（`src/pages/operation/customer/`，另有 KB）：客户**实例**的增删改查走 `/api/clyops` 的 `API_customer_*` 流程触发口，属于运营层；本域只管方案的定义（配置）。
  - 请求封装/登录鉴权机制：见 `docs/REQUEST_AUTH_GUIDE.md`，本 KB 不展开。
- **主称谓约定**（正文统一，首次出现/索引处用括号补实现名）：

| 概念 | 主称谓 | 实现别名 |
|---|---|---|
| 客户方案 | 客户方案 | custProgram、`d_oc_c_cust_program` |
| 业务适用范围 | 业务适用范围 | 业务池/项目组、program_scope |
| 发布 | 发布 | publish |

## §1 领域概览

### §1.1 业务价值

配置人员在此模块创建客户方案：选定业务适用范围（哪个项目/项目组下的项目归本方案管）后，系统自动生成方案 ID、客户主数据模型和预置业务动作；方案经发布后生效，后续修改走「草稿—数据对换发布」的版本循环，保证线上数据始终是已发布版本，编辑中的内容隔离在草稿里。

### §1.2 页面清单

| 页面 | 文件 | 说明 |
|---|---|---|
| 方案列表 | `src/pages/plan/customer/list.vue` | 查询/新增入口、发布、启用/禁用、跳查看/编辑 |
| 方案编辑/详情 | `src/pages/plan/customer/edit.vue` | 基础信息（名称/描述/业务适用范围）+ 客户数据模型展示 + 业务动作启停；view/edit 双模式由 URL `mode` 参数区分 |
| 新建方案弹窗 | `src/pages/plan/customer/components/AddBusinessGroupDialog.vue` | 名称/描述 + 业务适用范围选择（内部经 JDProjectSelector 选项目），文件名是历史遗留，实际是「新建客户方案」弹窗 |

### §1.3 核心状态机（前端视角）

客户方案有两个正交状态字段：

**版本状态 `versionStatus`**（草稿状态，来源后端 `VersionStatusEnum`，列表页/编辑页共用同一映射）：

| 值 | 文案 | 说明 |
|---|---|---|
| 10 | 草稿 | 有待发布的草稿（编辑中）；发布按钮仅在此状态可见 |
| 11 | 创建中 | 方案刚创建、表结构初始化中；**不可编辑** |
| 12 | 创建失败 | 异常态 |
| 13 | 创建成功 | （前端映射表含，实际流转见后端） |
| 20/21/22/23 | 待审批/审核中/审核通过/审批不通过 | 后端无审批流，实际很少出现 |
| 40 | 发布中 | 发布进行中；**不可编辑** |
| 41 | 发布失败 | 异常态 |
| 42 | 已发布 | 当前版本已发布上线 |

**启用状态 `bizStatus`**：1=启用（正常），2=禁用。禁用后不允许发布；启用/禁用切换走 `update/status` 接口。

关键交互规则（`src/pages/plan/customer/list.vue` · `canEdit`）：

- 不可编辑黑名单 = `['11', '21', '40']`（创建中、审核中、发布中），**其余状态均可编辑**——即已发布（42）后仍可再次编辑（进入草稿循环）。
- 发布按钮仅当 `versionStatus == 10`（草稿）且 `bizStatus !== 2`（未禁用）时可见。

### §1.5 架构概览

```mermaid
flowchart LR
    subgraph 前端子应用 clyconfig
        list.vue[plan/customer/list.vue 方案列表] --> api[api/customer/index.ts]
        edit.vue[plan/customer/edit.vue 方案编辑/详情] --> api
        addDlg[components/AddBusinessGroupDialog.vue 新建弹窗] --> api
        list.vue -- 路由跳转 progId+mode --> edit.vue
        addDlg -- 创建成功后跳转 --> edit.vue
        addDlg -.模块联邦 remoteApp. --> JDSelector[JDProjectSelector 项目选择器]
        edit.vue -.模块联邦 remoteApp. --> JDSelector
        edit.vue -- window.open VITE_META_URL --> modelDetail[数据模型平台 dbForm 详情页]
    end
    api -- /api/clyconfig/custProgram/* --> appconfig[appconfig-mp :8080<br/>CustProgramService 等]
    api -- /api/clyconfig/tenantInfo/get --> appconfig
    appconfig -- d_oc_c_cust_program / _version --> db[(配置库)]
    appconfig -- program_scope 业务适用范围 --> db
```

## §2 核心业务流程

### §2.1 列表查询

入口：`src/pages/plan/customer/list.vue` · `getList`。搜索条件：客户方案ID（绑定 `progNo`）、方案名称（`progName`，多语言对象，展示用 `getLocalesKey()` 取当前语言）、草稿状态（`versionStatus`）、启用状态（`bizStatus`）。入参额外带 `pageIndex/pageSize/langCode`，POST `/custProgram/list`；成功后取 `res.data.data` 与 `res.data.totalCount` 填表。注意页面未显式 `import { getCustProgramList }`——依赖 unplugin-auto-import 的 `dirs: ['src/api/**']` 自动注入（见 §6）。

### §2.2 创建

入口：列表页「新增」按钮 → `AddBusinessGroupDialog`（新建客户方案弹窗）。表单：方案名称/方案描述（`ElInputI18n` 多语言三语 `{zh_CN, zh_HK, en_US}`）、业务适用范围（`poolId`，由共用组件 `src/components/ScopeSelector.vue` 渲染：集团/业务池/项目组/单项目四类范围共用，按当前集团过滤；当前下拉列表中出现重名主数据时展示「名称（ID：xxx）」消歧，仅重名项附 ID，保存的 `scopeName` 仍写纯名称）。提交前 `ElMessageBox` 二次确认，文案明确告知：创建后自动生成方案 ID 和主数据模型，状态为草稿。创建成功后 `res.data` **直接是 progId（字符串/数字，非对象）**，延迟 500ms 路由跳转编辑页 `mode: 'edit'`。

### §2.3 编辑

入口：列表页「编辑」或编辑页头部「查看/编辑」切换按钮（`goToEdit`，仅改 URL `mode` 参数）。编辑页 `onMounted` 顺序：`loadTenantInfo()`（租户信息，供模型详情外链拼参）→ `loadSchemeInfo()`（详情，`edit: !isViewMode`）→ `loadCustDataModels()`（客户数据模型，独立请求 + 空结果重试）。保存（`handleSubmit`）校验后 POST `/custProgram/edit`，载荷为 `{...formData, progId}`（含透传字段 `refProgId/refModel/refPoolSource/hadVersion`），成功后回列表页。

### §2.4 发布

入口：列表页「发布」按钮（仅草稿态 + 未禁用可见），`ElMessageBox` 确认后 POST `/custProgram/publish`，载荷 `{progId}`。前端发布是**同步等待**的，成功后刷新列表。后端语义（对齐 `VERSION_MANAGEMENT_CUST.md`）：首次发布走 `publishFromClyProg`；已发布过的方案再编辑会产生草稿，再次发布走 `publishFromCustProgVersion` 的**主表↔版本表数据对换**（草稿内容成为新线上数据，旧线上数据归档为版本快照；动作仅对换 bizStatus）。

### §2.5 启用/禁用

列表页「禁用/启用」按钮，确认后 POST `/custProgram/update/status`，载荷 `{progId, bizStatus: 2|1}`。前端函数名 `updateCustProgram`（易误解为编辑保存，实际是启停开关；编辑保存是 `editCustProgram`）。

### §2.6 业务动作启停

编辑页「管理规则 → 客户业务动作管理」tab，逐行动作「启用/禁用」：POST `/custProgram/upd/actions`，载荷 `{progId, progAction: {actionCode, bizStatus}}`。成功后**只重拉详情刷新动作列表**，不整页重载（避免清空已加载的 models 数据——`handleToggleActionStatus` 内注释明确）。后端对 RELEASE 方案会按需建草稿并把主表 version_status 置回 DRAFT(10)。

### §2.7 客户数据模型查看

编辑页「客户数据模型」区块展示主模型/资料模型（`modelType` 1=主模型 2=资料模型）；「查看详情」经 `openModelDetail` 拼 `VITE_META_URL/model/dbForm/detail?type=view&applicationId=…&tenantId=…&id=<modelId>` 在新标签打开数据模型平台页面（applicationId/tenantId 来自 `tenantInfo/get`）。「客户判重规则」子 tab 当前 `disabled`（暂未开放）。

**就绪轮询契约（2026-09-29 修复后）**：创建方案后分表与数据模型由后端任务**异步**建（基准版实测约 2–3 分钟，共享环境秒级），期间 `POST /custProgram/models` 返回 `ready=false`（`versionStatus=创建中(11)` 即未就绪）。前端必须**按 `ready` 轮询到就绪为止**，不得按「models 为空」重试两三次就放弃——2026-09-29 前正是如此（约 2 秒即永久显示「暂无模型数据」，基准版慢链路必现该假象，刷新可看到数据）。现行实现：2 秒一轮、上限 5 分钟（150 轮）；等待期遮罩文案先「正在加载模型数据…」、几轮后换「模型初始化中…无需刷新」；超时展示内联「重新检查」按钮重启轮询。改动同区块时注意保留这套契约，别退回「N 次空结果即定局」的老逻辑。

## §3 生命周期与按钮可见矩阵

```
创建弹窗 → create → versionStatus=创建中(11)（后端异步建表+建动作）
        → 初始化完成回写草稿(10)
        → 发布 → 已发布(42)（首次发布，versionType: DRAFT→RELEASE）
        → 再次编辑（详情只读预览；保存时后端才建草稿）→ 主表 version_status 回草稿(10)
        → 再次发布 → 数据对换 → 已发布(42)，版本号 v1→v2→v3…
```

列表页操作按钮可见性（`src/pages/plan/customer/list.vue` 模板）：

| 操作 | 可见条件（状态部分） | 权限码 |
|---|---|---|
| 查看 | 始终 | 无 |
| 编辑 | `canEdit`（非 11/21/40） | `cust:program:edit` |
| 发布 | `versionStatus == 10 && bizStatus !== 2` | `cust:program:publish` |
| 禁用 | `bizStatus === 1 && canEdit` | `cust:program:status` |
| 启用 | `bizStatus === 2 && canEdit` | `cust:program:status` |

注意：`checkPermission`（`src/utils/permission.ts`）当前硬编码 `return true`，权限码暂不实际拦截（见 §9 低置信）。

## §4 接口与数据入口索引

全部定义在 `src/api/customer/index.ts`，统一 POST、统一走 `src/utils/request.ts` 封装（响应嵌套 `{m,e,d:{bizCode,msg,data}}`，`bizCode===1` 时拦截器已解包返回 `d`，页面再拿 `res.bizCode/res.data/res.msg`）。本域只用 `/api/clyconfig` 前缀的下列接口；同文件中 `/api/clyops` 前缀的 `API_customer_*` 等属于运营层 KB，不在此展开。

| API 函数 | URL（/api/clyconfig） | 入参要点 | 语义 | 响应要点 |
|---|---|---|---|---|
| `getCustProgramList` | `/custProgram/list` | `pageIndex/pageSize/langCode/progNo/progName/versionStatus/bizStatus` | 方案分页列表 | `data.data` 行含 `id(progId)/progNo/progName(I18n对象)/currentVersion/versionStatus/bizStatus/updator/updateTime` |
| `getCustProgramDetail` | `/custProgram/detail` | `{progId, edit: boolean}` | 方案详情；`edit=true` 表示以编辑意图拉取（后端只读预览，**不建草稿**，未读草稿时返回主表数据） | `data` 含方案全部字段 + `actions[]`（业务动作列表）+ `poolId/poolName/hadVersion` |
| `getCustDataModel` | `/custProgram/models` | `{progId, edit: true}` | 客户数据模型（主/资料模型）查询；创建后初始化是异步的，空结果需重试 | `data.models[]`：`modelName(I18n)/modelCode/modelType(1主模型 2资料模型)/modelId` |
| `createCusProgram` | `/custProgram/create` | `{progName/progDesc: I18nValue, poolId: string}` | 创建方案（后端异步建表+建动作，初始创建中） | **`data` 直接是 progId**，非对象 |
| `editCustProgram` | `/custProgram/edit` | `{...formData, progId}`，含 `refProgId/refModel/refPoolSource/hadVersion` 透传 | 编辑保存；RELEASE 方案后端按需建草稿并置主表回草稿态 | `bizCode===1` 即成功 |
| `publishCustProgram` | `/custProgram/publish` | `{progId}` | 发布（首次发布或数据对换发布） | `bizCode===1` 即成功，列表需重拉看新状态 |
| `updateCustProgram` | `/custProgram/update/status` | `{progId, bizStatus: 1|2}` | 启用/禁用（函数名易误解，不是编辑） | `bizCode===1` 即成功 |
| `updateCustActions` | `/custProgram/upd/actions` | `{progId, progAction: {actionCode, bizStatus}}` | 单个业务动作启停；RELEASE 方案同排建草稿 | `bizCode===1` 后需重拉详情刷新动作列表 |
| `getSelectDataCustActions` | `/custProgram/getSelectData` | 可传查询条件（本仓消费方多传 `{}` 或 `{query}`） | 下拉选择数据；**本域页面自身不消费，主要消费方是忠诚度计划配置（plan/loyalty 多个组件）** | 结构以消费方代码为准【低置信度：本仓未见返回结构定义】 |
| `getTenantInfo` | `/tenantInfo/get` | `{}` | 系统多租户信息（拼模型平台外链用） | `data: {tenantId, applicationId, custBusinessId, loyaltyBusinessId}` |

补充：模型详情外链不走本域 API，直接 `window.open` 拼接 `VITE_META_URL`（生产/开发均为 `https://paascrm.mallcoo.cn/a/model`）+ `/model/dbForm/detail`。

## §5 页面与组件

### §5.1 组件依赖

| 组件/能力 | 来源 | 本域用法 |
|---|---|---|
| `JDProjectSelector` | 模块联邦远程组件 `remoteApp/JDProjectSelector`（基座 legacy remoteEntry，见 `module-federation.config.ts` · `createClyconfigFederationConfig`），`defineAsyncComponent` 异步导入 | 业务适用范围选择：`selector-type="projectGroup"`、`select-mode="single"`，确认回调拿到 `{id, name}` |
| `ElInputI18n` | `src/components/ElInputI18n.vue` | 方案名称/描述的多语言三语输入（弹地球图标展开翻译对话框） |
| `Pagination` | `src/components/Pagination/`（auto-import 组件） | 列表分页 |
| `getLocalesKey()` | `src/i18n/index.ts` | 多语言对象展示取 key（`zh_CN/zh_HK/en_US`），随当前语言切换 |
| `checkPermission` | `src/utils/permission.ts` | 操作按钮权限码校验（当前恒 true，见 §9） |
| 请求/登录/Loading/取消/重试 | `src/utils/request.ts` | 详见 `docs/REQUEST_AUTH_GUIDE.md`，本 KB 不展开 |

> 本域未使用 `groupFilter`/`dateTime`/`formula` 等通用组件（它们在 `src/components/` 下，主要服务忠诚度计划配置域；详见 COMMON_COMPONENTS_GUIDE.md，该文档如未生成则以 `src/components/` 目录为准）。

### §5.2 跨域跳转关系

| 起点 | 终点 | 触发 |
|---|---|---|
| 列表页 | 编辑/详情页（`/plan/customer/edit?progId=&mode=view|edit`） | 查看/编辑按钮（`handleView/handleEdit`） |
| 新建弹窗 | 编辑页（`mode: 'edit'`） | 创建成功后 500ms 延迟跳转（`doCreateProgram`） |
| 编辑页 | 列表页 | 保存成功/取消（`handleClose`） |
| 编辑页 | 数据模型平台（新标签页） | 模型「查看详情」（`openModelDetail`） |
| 忠诚度计划配置域 → 本域 | `getSelectDataCustActions`、`getCustProgramConfigQuery` | 计划配置选择客户方案/读方案动作配置（跨域 API 消费） |

### §5.3 遗留/死代码提示

- `edit.vue` · `getBusinessGroupList`：写死「电商业务组/金融业务组」模拟数据，未被真实渲染路径使用。
- `edit.vue` · `handleBusinessScopeChange`：已废弃空函数（注释「改为使用项目选择器」）。
- `AddBusinessGroupDialog.vue` 文件名是历史遗留（业务组弹窗时代），现职责是新建客户方案；列表页 import 语句仍以 `AddCustomerTypeScheme` 为名引入该组件。

## §6 隐性约束

1. **打开编辑页不会建草稿，首次保存才触发版本行为**。详情接口是只读查询（后端 `getCustProgramDetail`，`edit=true` 仅代表编辑意图）；对已发布方案，首次保存（`editCustProgram`）或动作启停（`updActions`）才由后端按需建草稿并把主表 version_status 回置草稿(10)。前端体现：列表页已发布(42)状态仍可编辑、发布按钮在回草稿(10)后才重新可见。证据：`src/pages/plan/customer/edit.vue` · `loadSchemeInfo`（仅调 detail 不写）；后端 `mc-cly-appconfig/docs/VERSION_MANAGEMENT_CUST.md` · 第四节。改前端交互（如编辑前弹提示）时须保持「查询无副作用」这一契约，勿在 detail 上叠加写操作。

2. **业务适用范围一经发布（`hadVersion`）锁定不可改**。编辑页对 poolId 输入框加 `:disabled="isViewMode || formData.hadVersion"`，并提示「如需修改，请在业务项目组管理功能中修改」；创建时经 JDProjectSelector 单选 projectGroup，选定后不可多选。证据：`src/pages/plan/customer/edit.vue` · `openProjectSelector`（`if (isViewMode.value || formData.hadVersion) return`）与模板 scope-tip。后端对应 program_scope 绑定（变更入口在项目组管理域，非本页）。

3. **多语言字段结构固定为三语对象，展示取 key 但有硬编码例外**。`progName/progDesc` 均为 `{zh_CN, zh_HK, en_US}`，展示用 `getLocalesKey()`；但 `edit.vue` 头部 `schemeInfo.progName?.zh_CN` 硬编码中文 key，切英文/繁体时头部不跟随（已知不一致，改动时勿扩散）。证据：`src/pages/plan/customer/edit.vue` 模板 scheme-name-wrapper；列表页用 `getLocalesKey()` 是正确姿势。

4. **状态比较一律宽松 `==`，改代码禁止改成 `===`**。后端返回的 `versionStatus/bizStatus/actionType` 时而是字符串时而是数字，前端状态映射表的 key 是字符串、bizStatus 表的 key 是数字，现有代码靠 `==` 与 `toString()` 兼容两层。证据：`src/pages/plan/customer/list.vue` · `getStatusInfo`（`statusMap[status.toString()]`）与 `getBizStatusInfo`（数字 key）；`edit.vue` 模板 `row.actionType == 1`、`row.bizStatus === 2` 混用。触碰状态判断时先确认类型再动。

5. **`poolId` 前端强制 String 化，配套 selectedProjectId 强制 Number 化**。详情返回的 `poolId` 可能是数字，表单内部统一 `String(res.data.poolId)`，选择器回显 `Number(...)`；提交时 formData 整体透传。证据：`src/pages/plan/customer/edit.vue` · `loadSchemeInfo`（`formData.poolId = String(res.data.poolId)`）、`handleProjectSelectorConfirm`（`String(project.id)`）；`AddBusinessGroupDialog.vue` · `handleProjectConfirm`。改字段类型需两端同步。

6. **create 响应的 `data` 直接是 progId，且创建后初始化是异步的**。新方案初始为创建中(11)，模型接口 `loadCustDataModels` 空结果时最多重试 2 次（每次间隔 1s）才放弃；跳转编辑页前固定延迟 500ms。证据：`AddBusinessGroupDialog.vue` · `doCreateProgram`（`const progId = res.data`）；`edit.vue` · `loadCustDataModels(retryCount)`。造测试数据或写 e2e 时要预留这个异步窗口。

7. **API 函数依赖 auto-import，删改 `src/api/**` 会静默破坏页面**。`list.vue` 显式 import 了 `updateCustProgram/publishCustProgram` 却**未 import `getCustProgramList`**，靠 `unplugin-auto-import` 的 `dirs: ['src/api/**']` 自动注入（`vite.config.ts` · `AutoImport` 配置）。重命名/移动 api/customer/index.ts 里的函数时，既有页面可能不报 import 错而是运行时 undefined。证据：`src/pages/plan/customer/list.vue` · script 头部 import 清单 vs `getList` 内直接调用 `getCustProgramList`。

8. **progId 与 progNo 消歧**：路由与全部写接口的 `progId` 是主键 id（列表行 `row.id`）；`progNo` 是对外展示的方案编号（列表「客户方案ID」列）。搜索框「客户方案ID」绑定的却是 `progNo` 而非 id。证据：`src/pages/plan/customer/list.vue` · `searchForm`（`progNo: ''`，无 progId 查询条件）与 `handleView/handleEdit`（`progId: row.id`）。

9. **拦截器已统一弹错，页面 catch 里再 `ElMessage.error` 会双弹窗**。`request.ts` 响应拦截器对 `bizCode!==1` 已 `ElMessage.error(msg)` 并 reject `{handled:true, msg}`；本域页面 catch 里多处再弹错（如 `edit.vue` · `handleSubmit` 的 catch 无条件弹「修改失败」，不过其参数 error 无 message 时提示为兜底文案）。改造时优先判断 `error.handled` 跳过重复提示。证据：`src/utils/request.ts` · 响应拦截器；`src/pages/plan/customer/edit.vue` · `handleSubmit`。

10. **表单校验两种模式并存，新增表单要选对姿势**。新建弹窗用回调式 `formRef.validate((valid) => ...)` 包 Promise（`AddBusinessGroupDialog.vue` · `handleSubmit`）；编辑页用 await 式 `await basicFormRef.validate()` + try/catch（`edit.vue` · `handleSubmit`）。规则均仅 required 级（名称 blur、poolId change），长度限制靠 `ElInputI18n` 的 `maxlength`（名称 50、描述 500），无自定义 validator。后端契约易错点补充：`progName/progDesc` 提交的是**三语对象而非字符串**（后端多语言表同步），只填中文其余两语留空串即可；`poolId` 提交字符串。证据：`src/pages/plan/customer/components/AddBusinessGroupDialog.vue` · `rules`/`handleSubmit`；`src/pages/plan/customer/edit.vue` · `basicRules`/`handleSubmit`。

## §7 验证路径

- **环境准备**：依赖公司私仓 `repo.mallcoo.cn`，本机无私仓凭据时 `npm install` 会 401——需在 VPN/内网或有凭据环境安装。**依赖安装需内网/凭据，待运行验证**（本 KB 撰写时未做运行时验证，原因：私仓凭据不可用）。
- **本地开发**：`npm run dev`（Vite，端口 8888）。本地 DEV 模式路由守卫跳过登录校验，可直访页面。
- **页面操作路径**：
  1. 访问 `http://localhost:8888/plan/customer/list`（菜单路径：登录 paascrm.mallcoo.cn → 配置层/交付层 → 客户方案管理）。
  2. 查询：输入客户方案ID/名称/状态 → 查询/重置。
  3. 新建：「新增」→ 填名称（三语）→ 选择业务适用范围（JDProjectSelector 单选项目组）→ 创建方案 → 确认二次弹窗 → 观察跳转编辑页、模型区块 loading 后展示（或空重试 2 次后暂无数据）。
  4. 编辑：改名称/描述 → 保存修改 → 应回列表；重新进入确认字段已保存。
  5. 发布：列表选草稿行 → 发布 → 确认 → 状态变已发布；对已发布行再编辑保存，确认发布按钮重新出现（草稿循环）。
  6. 启停：禁用→发布按钮消失；启用→恢复。
  7. 动作启停：编辑页管理规则 tab → 单个动作启用/禁用 → 列表不整页刷新。
  8. 查看：编辑页头部「查看/编辑」切换；模型「查看详情」新标签打开模型平台。
- **类型检查/构建**：`npm run build`（含 vue-tsc 全量类型检查）；`build:product`/`build:test` 不带类型检查，不能替代。
- **静态检查**：`npx eslint src`；样式 `npm run lint:style`。
- **后端联调**：`.env.development` 的 `VITE_API_BASE_URL` 指向测试环境后端；登录态依赖统一登录（本地 DEV 可跳过）。
- 验证发现行为与预期不符时，先查后端版本状态字段口径（versionStatus 是否已回写）再下结论。
- 适用范围四类型（集团/项目组/业务池/单项目）创建后重开页的回显 E2E 用例见 [`TC-业务适用范围类型回显.md`](TC-业务适用范围类型回显.md)；改动「选择业务适用范围」组件或表单初始化回填逻辑时必跑（2026-09-29 集团回显缺陷沉淀，客户方案与忠诚度计划两页共用同一组件）。

## §8 关联文档

| 文档 | 关系 |
|---|---|
| `docs/LOYALTY_PROGRAM_KNOWLEDGE_BASE.md` | 同属配置层：忠诚度计划挂在客户方案下；计划域消费本域的 `getSelectDataCustActions` 等接口（如未生成则以 `src/pages/plan/loyalty/` 代码为准） |
| `docs/REQUEST_AUTH_GUIDE.md` | 本域页面共同依赖的请求封装/登录/权限/路由守卫机制 |
| 后端仓库 `mc-mdcrm/mc-application-cly/mc-cly-appconfig/docs/VERSION_MANAGEMENT_CUST.md` | 本域发布/版本化交互的后端权威依据（延迟建草稿、数据对换发布、draft_lock_key 并发防护） |
| 后端仓库 `mc-mdcrm/.../PROJECT_GROUP_GUIDE.md` | 业务适用范围（program_scope）绑定语义与项目组管理入口 |

## §9 置信度分层

**高**（直接读前端源码确认）：
- 页面结构/按钮可见矩阵/状态文案映射（list.vue、edit.vue）
- 全部 `/api/clyconfig` 接口的 URL、方法、入参结构与页面调用方式（api/customer/index.ts）
- canEdit 黑名单、发布按钮条件、hadVersion 锁定、poolId 类型转换、models 重试、create 响应为裸 progId
- auto-import 依赖、宽松 == 比较、双弹窗风险、死代码清单

**中**（前端源码 + 后端文档交叉推断，未逐行读后端实现）：
- detail `edit=true` 只读不建草稿、发布数据对换后前端状态回显节奏（依据后端版本管理文档推演，未实测全流程）
- 后端表 `d_oc_c_cust_program`/`_version` 与动作版本表的流转细节（以后端文档为准）
- `getSelectData` 的具体返回结构（本域页面不消费，仅从 loyalty 消费方代码反推调用方式）

**低**（标注【低置信度】，使用前需验证）：
- 【低置信度】权限码 `cust:program:create/edit/publish/status` 的实际拦截效果：`checkPermission` 当前硬编码 `return true`，权限体系接入后需重新核对按钮矩阵。
- 【低置信度】versionStatus 中间态（11/12/13/20-23/41）在实际环境的出现频率与回写时机：前端映射表含全套枚举，但后端客户方案无审批流，多数审批态可能永不出现。
- 【低置信度】编辑页头部 `progName?.zh_CN` 硬编码是否属待修缺陷还是有意为之（未查到对应需求记录）。
- 【低置信度】§7 全部运行时验证未执行（依赖安装需内网/凭据）；操作路径基于代码静态推演。

> 本域无用户口述踩坑经验输入（doc-init 调研时用户确认无已知踩坑）；§5.3/§6 中标注的代码怪象（死代码、文件名错位、双弹窗）是静态审读发现，未经运行时复现。

<!-- 生成方式：doc-init 深写 Worker（纵向读入口 + 横向补约束 + 闸门自检），基线：crm.client develop 分支 / 后端 mc-mdcrm VERSION_MANAGEMENT_CUST.md，2026-09 -->
