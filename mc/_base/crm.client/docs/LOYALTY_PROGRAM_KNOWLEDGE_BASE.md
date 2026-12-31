# 忠诚度计划配置（配置层/交付层）领域知识库

> 业务域：忠诚度计划的创建、编辑全流程——基本信息、主特征（主体特征）、数值账户体系挂载、层级体系挂载、权益方案挂载、时机配置、授权绑定、分层方式。
> 板块归属：配置层（又称交付层），页面在 `src/pages/plan/` 下，对接后端 `/api/clyconfig`（appconfig-mp，端口 8080）。
> 本域是全仓改动最频繁的核心域（TimingChanceTab.vue 26 次提交、NumberAccountTab.vue 24 次、AddMainFeatureDialog.vue 23 次），改出 bug 风险最高。

## §0 文档定位

- 读者：要在本域开发新功能、改既有交互、排查「保存不生效 / 数据不显示 / 状态异常」类问题的 AI Agent 与研发。
本章要点：§2（版本双态）与 §6（隐性约束）——本域 80% 的疑难问题源于「草稿/正式两套接口 + 两套 ID 空间」，不理解这一点改任何 Tab 都会踩坑。
- 后端机制权威源：`mc-mdcrm/mc-application-cly/mc-cly-appconfig/docs/VERSION_MANAGEMENT_LOYALTY.md`（DRAFT/RELEASE 生命周期）。本文 §2/§6 是其前端视角提炼，冲突时以后端文档为准。

## §1 业务全景与术语

### 1.1 主称谓表

| 概念 | 主称谓 | 实现别名 | 说明 |
|---|---|---|---|
| 忠诚度计划 | 忠诚度计划 | loyaltyProgram、prog | 顶层容器，列表页搜索字段叫「计划 ID/计划名称」（`progNo`/`progName`） |
| 主特征 | 主特征（主体特征） | mainFeature、subjectFeature、subjectProperty | 挂在计划下的主体模型属性/衍生属性/主体指标三类特征 |
| 时机 | 时机 | timing、trigger、bizTrigger | 计划触发的业务时机（时机选择 + 可用账户/层级 + 业务场景） |
| 数值账户体系 | 数值账户体系 | valueAccount（VA） | 计划下挂的数值账户（积分/里程类），账户号 `accountNo` |
| 层级体系 | 层级体系 | tierSetting、level | 计划下挂的等级体系，体系号 `tierNo`，含层级显示名称 `displayName` |
| 权益方案 | 权益方案（权益体系） | benefitConfig、benefit | 计划下挂的权益体系，含授权主体绑定与分层方式两个子配置 |
| 业务适用范围 | 业务适用范围 | poolId、poolSource、scope | 「同忠诚度计划(1)/自定义(2)」二选一；子配置还有 scopeList（树形勾选） |
| 业务主体 | 业务主体 | refId、refPoolSource | 计划的数据模型(refPoolSource=2)或客户方案(refPoolSource=1)，创建后不可改 |

### 1.2 业务角色与边界

- 本域做「配置/交付」：搭建一个忠诚度计划 = 建计划壳 → 挂数值账户 → 挂层级体系 → 挂权益方案 → 配主特征与时机 → 发布。
- 不做「运营」：规则配置（发放/升级/过期规则）、交易记录、客户 360 查询在 `src/pages/operation/*`（另有 4 个运营层 KB）。
- 不含客户方案配置（`src/pages/plan/customer/`，另有 CUST_PROGRAM_KNOWLEDGE_BASE）。
- 公共组件（ElInputI18n、Pagination、JDProjectSelector 微前端项目选择器）机制见 COMMON_COMPONENTS_GUIDE，本文只引用。

### 1.5 架构概览

```mermaid
flowchart TD
    subgraph 列表页
        list["list.vue<br/>(路由 /plan/loyalty/list)"]
        addDialog["AddLoyalDialog.vue<br/>新建计划弹窗"]
    end
    subgraph 编辑页["edit.vue (路由 /plan/loyalty/edit?progId&mode)"]
        basic["BasicInfoTab.vue<br/>基础信息"]
        levelTab["LevelSystemTab.vue<br/>层级体系"]
        numTab["NumberAccountTab.vue<br/>数值账户"]
        eqTab["EquityManageTab.vue<br/>权益体系"]
        timingTab["TimingChanceTab.vue<br/>时机管理"]
        addNum["AddNumberDialog.vue"]
        addEq["AddEquityDialog.vue"]
        addMain["AddMainFeatureDialog.vue<br/>(1864行,全仓最大)"]
        addTiming["AddTimingDialog.vue"]
        subT["tabs/BasicInfoTab.vue<br/>+ AuthorizationBindingTab.vue<br/>+ LayerMethodTab.vue"]
    end
    list --> addDialog
    list -->|"router.push edit"| editRoot
    editRoot["edit.vue"]
    editRoot --> basic & levelTab & numTab & eqTab & timingTab
    numTab --> addNum
    eqTab --> addEq & subT
    timingTab --> addMain & addTiming
    subgraph API["src/api/loyalty/index.ts + timing.ts (/api/clyconfig)"]
        apiProg["loyaltyProgram/*<br/>计划 CRUD/发布"]
        apiVA["valueAccountSetting/*<br/>数值账户"]
        apiTier["tierSetting/*<br/>层级体系"]
        apiBenefit["benefitConfig/*<br/>权益+主体+分层"]
        apiSubject["subjectProperty/*<br/>主体特征"]
        apiTrigger["bizTriggerSetting/*<br/>+ bizTriggerProperty/*<br/>+ bizTriggerMetricsMapping/*"]
        apiModel["model/* + field/*<br/>模型字段/指标/比较符"]
    end
    basic & addDialog --> apiProg
    levelTab --> apiTier
    numTab --> apiVA
    eqTab & subT --> apiBenefit
    addMain --> apiSubject & apiModel
    timingTab & addTiming --> apiTrigger & apiModel
    API --> be["后端 appconfig-mp :8080<br/>(mc-cly-appconfig)"]
```

要点：

- 列表→编辑靠路由跳转（query 带 `progId` + `mode=view|edit`），**所有子组件从 `route.query.progId` 取计划 ID**。
- 编辑页 Tab 是懒加载：首次挂载只有 basic，每次 `tab-change` 调对应组件 `defineExpose` 的 `loadData` 重新拉取（`edit.vue · handleTabChange`）。
- 每个子域组件内部再按 `isViewMode` 二选一调「正式接口/草稿接口」（详见 §2）。

## §2 核心流程与状态机

### 2.1 创建→配置→发布全流程

1. **新建计划壳**：列表页 `handleCreate` → `AddLoyalDialog.vue`。填计划名称（多语言）、描述、选业务主体（数据模型 `getModelList` / 客户方案 `getSelectDataCustActions`）。
   - 业务主体=数据模型时业务适用范围强制「自定义选择」，`poolId` 必填；=客户方案时可选「保持相同(1)/自定义(2)」，且必须是客户方案范围的**子集**（后端校验）。
   - 提交 `LoyaltyProgramCreate`（`AddLoyalDialog.vue · doCreateProgram`），成功后 **500ms 延迟** `router.push` 跳编辑页（`mode=edit`）。
2. **配置各 Tab**：编辑页五个 Tab 依次配置。每个 Tab 的保存都是**独立请求**（无整页统一保存），保存成功后各自重新拉列表。
3. **发布**：列表页对 `versionStatus==10`（草稿）且未禁用的计划点发布 → `publishLoyaltyProgram`。发布是后端异步流程（会触发表结构初始化任务），前端发布后仅刷新列表，状态经 创建中(11)/发布中(40) 等中间态。
4. **发布后再编辑**：进入编辑页调 `draftXxx` 系列接口。**后端在首次写操作时才建草稿版本**（`findOrCreateDraftVersion`），并把全量子配置快照进版本表——此后子配置 ID 全部换成版本表新 ID（详见 §6.3）。

### 2.2 状态枚举（真实值，读自 `list.vue · getStatusInfo`）

**versionStatus（草稿/版本状态，搜索下拉与表格 tag 共用）**：

| 值 | 文案 | 前端行为 |
|---|---|---|
| 10 | 草稿 | 可编辑、可发布 |
| 11 | 创建中 | 不可编辑（`canEdit` 黑名单） |
| 12 | 创建失败 | 可编辑 |
| 13 | 创建成功 | 可编辑（仅枚举有，列表筛选项未列出） |
| 20 | 待审批 | 不可编辑 |
| 21 | 审核中 | 不可编辑 |
| 22 | 审核通过 | 不可编辑 |
| 23 | 审批不通过 | 可编辑（退回重改） |
| 40 | 发布中 | 不可编辑 |
| 41 | 发布失败 | 可编辑 |
| 42 | 已发布 | 可编辑（进入即编辑草稿副本） |

**bizStatus（启用状态）**：`1` 启用 / `2` 禁用；禁用的计划不可发布（发布按钮条件 `bizStatus !== 2`）。

**versionType（后端字段，前端消费）**：`1`=DRAFT（从未发布过）、`2`=RELEASE（发布过）。`AddMainFeatureDialog.vue · isReadonlyMode` 用 `basicData.versionType === 2 && isEditMode` 判断「已发布计划的特征选择只读」。

**canEdit 规则**（`list.vue · canEdit`）：versionStatus ∈ {11, 21, 40} 不可编辑，其余均可。

### 2.3 查看态 vs 编辑态的前端双路由模式

`edit.vue · isViewMode = route.query.mode === 'view'`。**每个 Tab/弹窗的所有查询接口都按它分流**：

| 数据 | 查看态（正式） | 编辑态（草稿） |
|---|---|---|
| 计划详情 | `getLoyaltyProgramDetail` | `getLoyaltyProgramdraftDetail` |
| 数值账户列表/详情 | `getVAlist` / `getVADetail` | `draftListVASetting` / `draftDetailVASetting` |
| 层级体系列表/详情 | `listTierSetting` / `detailTierSetting` | `draftListTierSetting` / `draftDetailTierSetting` |
| 权益方案列表 | `listBenefit` | `draftListBenefit` |
| 授权主体 / 分层属性 | `listSubjectBenefit` / `listLayerBenefit` | `draftListSubjectBenefit` / `draftListLayerBenefit` |
| 主体特征列表 | `getSubjectList` | `getSubjectDraftList` |
| 时机列表 / 时机特征 / 指标映射 | `getbusinesslist` / `getBizTPropertyList` / `getBizTMetricsMappingList` | `getbusinessdraftList` / `getBizTPropertyDraftList` / `getBizTMetricsMappingDraftList` |
| 可用范围树 | `getLoyaltyScopeTree` | `getDraftScopeTree` |

页面右上「查看/编辑」切换按钮会改 query，`edit.vue · watch(isViewMode)` 重新加载详情与当前 Tab——**接口、数据、ID 空间三者同时切换**。

### 2.4 权限点

列表页操作按钮挂权限码（`src/utils/permission · checkPermission`）：`loyalty:program:create`（新增）、`loyalty:program:edit`（编辑）、`loyalty:program:publish`（发布）、`loyalty:program:status`（启用/禁用）。

## §3 页面与组件地图

| 文件（项目根起） | 行数 | 职责 |
|---|---|---|
| `src/pages/plan/loyalty/list.vue` | 359 | 列表页：搜索（progNo/progName/versionStatus/bizStatus）、发布、启用/禁用、跳转查看/编辑 |
| `src/pages/plan/loyalty/edit.vue` | 464 | 编辑页容器：头部信息 + 五个 Tab 的挂载、切换刷新、查看/编辑模式切换 |
| `src/pages/plan/loyalty/components/AddLoyalDialog.vue` | 633 | 新建计划弹窗：多语言名称/描述、业务主体选择、业务适用范围（含子集约束提示） |
| `src/pages/plan/loyalty/components/BasicInfoTab.vue` | 429 | 计划基础信息 Tab：名称/描述/业务主体（只读回显）/业务适用范围，保存走 `updateLoyaltyProgram` |
| `src/pages/plan/loyalty/components/LevelSystemTab.vue` | 1036 | 层级体系 Tab：左列表右详情（体系基础配置 + 生命周期/层级变动业务动作管理）、新建体系弹窗 |
| `src/pages/plan/loyalty/components/NumberAccountTab.vue` | 1194 | 数值账户 Tab：左列表右详情（账户基础配置 + 生命周期/交易业务动作管理）、更多设置（精度/舍入/扣除优先级/负值） |
| `src/pages/plan/loyalty/components/AddNumberDialog.vue` | 641 | 新建数值账户弹窗 |
| `src/pages/plan/loyalty/components/EquityManageTab.vue` | 823 | 权益体系 Tab：左列表右三子 Tab（方案基本信息/授权主体绑定/分层方式） |
| `src/pages/plan/loyalty/components/AddEquityDialog.vue` | 456 | 新建权益方案弹窗 |
| `src/pages/plan/loyalty/components/tabs/BasicInfoTab.vue` | 354 | 权益方案基本信息（注意与主 BasicInfoTab 同名不同物） |
| `src/pages/plan/loyalty/components/tabs/AuthorizationBindingTab.vue` | 796 | 权益授权主体绑定：关联主体选择 + 授权规则（1 完全授权/2 按权益类型） |
| `src/pages/plan/loyalty/components/tabs/LayerMethodTab.vue` | 511 | 权益分层方式：分层属性列表（仅枚举字段可加，发布后不可删） |
| `src/pages/plan/loyalty/components/TimingChanceTab.vue` | 1850 | 时机管理 Tab：子 Tab「主体特征」（表格 CRUD）+「时机特征」（左时机列表右详情：时机基本设置/时机特征/主体指标参数映射） |
| `src/pages/plan/loyalty/components/AddMainFeatureDialog.vue` | 1864 | 添加/编辑主体特征弹窗（全仓最大）：特征选择（模型属性树/指标）、指标参数映射（按时机/统一设置）、可用范围树、组件选择（比较符/选择器） |
| `src/pages/plan/loyalty/components/AddTimingDialog.vue` | 584 | 新建时机弹窗：时机选择 + 可用账户/层级树 + 业务场景 |

命名陷阱：`tabs/BasicInfoTab.vue`（权益方案基本信息）与 `components/BasicInfoTab.vue`（计划基础信息）同名；`NumberAccountTab.vue` 内大量变量沿用 `levelSystemForm/handleLevelSearch/getLevelSystemList/handleEditLevelSystem`（从 LevelSystemTab 复制未改名，详见 §6.8）。

## §4 接口与数据入口索引

全部 API 集中在 `src/api/loyalty/index.ts`（534 行）与 `src/api/loyalty/timing.ts`（311 行），统一前缀 `/api/clyconfig`，全部 POST。另有跨域引用 `src/api/customer/index.ts · getSelectDataCustActions`（`/custProgram/getSelectData`，客户方案下拉）。

### 4.1 忠诚度计划主体（api/loyalty/index.ts）

| 函数 | URL | 语义 |
|---|---|---|
| `LoyaltyProgramCreate` | `/loyaltyProgram/create` | 新建计划（草稿态） |
| `updateLoyaltyProgram` | `/loyaltyProgram/update` | 编辑计划基本信息 |
| `getLoyaltyProgramList` | `/loyaltyProgram/list` | 计划列表（分页） |
| `getLoyaltyProgramDetail` | `/loyaltyProgram/detail` | 正式详情（查看态） |
| `getLoyaltyProgramdraftDetail` | `/loyaltyProgram/draftDetail` | 草稿详情（编辑态） |
| `publishLoyaltyProgram` | `/loyaltyProgram/publish` | 发布计划 |
| `toggleStatusLoyaltyProgram` | `/loyaltyProgram/toggleStatus` | 启用/禁用计划 |

### 4.2 数值账户体系（api/loyalty/index.ts）

| 函数 | URL | 语义 |
|---|---|---|
| `createVASetting` / `updateVASetting` | `/valueAccountSetting/create` `/update` | 新建/保存数值账户（AddNumberDialog.vue、NumberAccountTab.vue） |
| `getVAlist` / `draftListVASetting` | `/valueAccountSetting/list` `/draftList` | 正式/草稿账户列表 |
| `getVADetail` / `draftDetailVASetting` | `/valueAccountSetting/detail` `/draftDetail` | 正式/草稿账户详情 |
| `toggleStatusVASetting` | `/valueAccountSetting/toggleStatus` | 账户启用/禁用 |
| `toggleActiconSetting` | `/valueAccountSetting/toggleActionStatus` | 业务动作启用/禁用（注意参数是 `subProgId`+`actionCode`） |
| `cycleActionVASetting` / `draftcleActionVASetting` | `/valueAccountSetting/listLifecycleAction` `/draftListLifecycleAction` | 生命周期业务动作列表 |
| `transactionVASetting` / `drafttransactionVASetting` | `/valueAccountSetting/listTransactionAction` `/draftListTransactionAction` | 交易业务动作列表 |

### 4.3 层级体系（api/loyalty/index.ts）

| 函数 | URL | 语义 |
|---|---|---|
| `createTierSetting` / `updateTierSetting` | `/tierSetting/create` `/update` | 新建/保存层级体系 |
| `listTierSetting` / `draftListTierSetting` | `/tierSetting/list` `/draftList` | 正式/草稿体系列表 |
| `detailTierSetting` / `draftDetailTierSetting` | `/tierSetting/detail` `/draftDetail` | 正式/草稿体系详情 |
| `toggleStatusTierSetting` | `/tierSetting/toggleStatus` | 体系启用/禁用 |
| `cycleActionTierSetting` / `draftcycleActionTierSetting` | `/tierSetting/listLifecycleAction` `/draftListLifecycleAction` | 生命周期业务动作 |
| `changeActionTierSetting` / `draftchangeActionTierSetting` | `/tierSetting/listChangeAction` `/draftListChangeAction` | 层级变动业务动作 |
| `toggleActionStatusclick` | `/tierSetting/toggleActionStatus` | 业务动作启用/禁用 |

### 4.4 权益方案/主体/分层（api/loyalty/index.ts）

| 函数 | URL | 语义 |
|---|---|---|
| `createBenefit` / `updateBenefit` | `/benefitConfig/create` `/update` | 新建/保存权益方案 |
| `listBenefit` / `draftListBenefit` | `/benefitConfig/list` `/draftList` | 正式/草稿权益列表 |
| `toggleStatusBenefit` | `/benefitConfig/toggleStatus` | 权益方案启用/禁用 |
| `listSubjectBenefit` / `draftListSubjectBenefit` | `/benefitConfig/subject/list` `/subject/draftList` | 授权主体列表 |
| `createSubjectBenefit` / `updateSubjectBenefit` | `/benefitConfig/subject/create` `/subject/update` | 新建/编辑授权主体 |
| `listRelationsSubjectBenefit` | `/benefitConfig/subject/listRelations` | 可选关联主体下拉 |
| `listLayerBenefit` / `draftListLayerBenefit` | `/benefitConfig/layer/list` `/layer/draftList` | 分层属性列表 |
| `createLayerBenefit` / `updateLayerBenefit` / `deleteLayerBenefit` | `/benefitConfig/layer/create` `/layer/update` `/layer/delete` | 分层属性增/改/删（删除仅草稿期可用） |
| `listRelationsLayerBenefit` | `/benefitConfig/layer/listAttributes` | 可选分层属性（后端只回枚举型字段，前端再过滤 `fieldType===12`） |

### 4.5 主体特征与时机（api/loyalty/timing.ts）

| 函数 | URL | 语义 |
|---|---|---|
| `createSubject` / `updateSubject` | `/subjectProperty/create` `/update` | 添加/编辑主特征（AddMainFeatureDialog.vue） |
| `getSubjectList` / `getSubjectDraftList` | `/subjectProperty/list` `/draftList` | 主特征列表 |
| `toggleSubject` | `/subjectProperty/toggleStatus` | 主特征启用/禁用 |
| `createBizSetting` / `updateBizSetting` | `/bizTriggerSetting/create` `/update` | 新建/保存时机（保存时传 `scopeList`+`sceneList`） |
| `getbusinesslist` / `getbusinessdraftList` | `/bizTriggerSetting/list` `/draftList` | 时机列表 |
| `toggleBizSetting` | `/bizTriggerSetting/toggleStatus` | 时机启用/禁用 |
| `getbusinessTrigger` | `/businessTrigger/getActiveTriggers` | 有效时机下拉（时机选择用） |
| `getBusinessScenesList` | `/businessScene/getBusinessScenes` | 业务场景开关列表（按 triggerId） |
| `getBizTPropertyList` / `getBizTPropertyDraftList` | `/bizTriggerProperty/list` `/draftList` | 时机特征列表 |
| `updateBizTProperty` / `toggleBizTProperty` | `/bizTriggerProperty/update` `/toggleStatus` | 时机特征保存（比较符/选择器）/启停 |
| `getBizTMetricsMappingList` / `getBizTMetricsMappingDraftList` | `/bizTriggerMetricsMapping/list` `/draftList` | 主体指标参数映射列表 |
| `updateBizTMetricsMapping` | `/bizTriggerMetricsMapping/update` | 保存指标参数映射（`mappingList`） |
| `getBizTMetricsParams` | `/bizTriggerMetricsMapping/getMetricsParams` | 时机指标映射数据——**当前无任何调用方**（组件实际用的是 `/model/queryMetricsParams`），疑似旧接口遗留，重构时可评估下线 |
| `getLoyaltyScopeTree` / `getDraftScopeTree` | `/loyaltyProgram/scopeTree` `/draftScopeTree` | 可用范围树：正式表 ID / 版本表 ID（两套 ID 空间，勿混用，见 §6.4） |

### 4.6 模型/指标/比较符（api/loyalty/timing.ts）

| 函数 | URL | 语义 |
|---|---|---|
| `getModelList` | `/model/getList` | 数据模型下拉（新建计划业务主体、新建权益弹窗） |
| `getProgramModels` | `/model/queryProgramModels` | 计划业务主体的关联模型 |
| `getModelFields` | `/model/queryModelFields` | 模型字段树（主表字段 + 关联表懒加载均用它，传 `modelId` 可查关联表自身） |
| `getProgramMetrics` | `/model/queryProgramMetrics` | 主体指标树（type=3 特征用） |
| `getModelMetadata` | `/model/queryModelMetadata` | 模型元数据 |
| `getMetricsParams` | `/model/queryMetricsParams` | 指标参数映射（返回 `metricsParamList`+`paramMappingList`；代码注释标注「本地联调临时地址」遗留） |
| `getcomparisonList` | `/field/comparison/list` | 按值类型取比较符列表（常量比较组件选项） |

## §5 关键数据结构

### 5.1 多语言三语结构 I18nValue

所有名称/描述类字段都是 `{zh_CN, zh_HK, en_US}` 对象（组件 `ElInputI18n` 编辑），读取用 `getLocalesKey()`（`src/i18n`）。**必填校验只查 `zh_CN` 非空**（各 Tab 的 validator），繁/英可空。提交与回显都要整体传对象，不能传字符串。

### 5.2 范围树与 scopeList（本域最核心的数据结构）

- 树接口返回 `{id, name, type, children}`；前端 `transformTreeData` 改写为节点 id = **`${type}-${refId}` 复合字符串**（如 `2-63`、`3-105`）。
- 勾选后保存时把复合 id `split('-')` 解析回 `{type, refId}`，且用 `parts.slice(1).join('-')` 防负数 refId（`TimingChanceTab.vue · saveLevelSystem`）。
- **refId=-901 是「所有值账户」组节点的全选哨兵值**：提交时 `collapseAllValueAccountsToGroup` 把组下全部子账户收敛为单个 `{type:2, refId:-901}`；回显时 `buildEchoCheckedKeys` 反向展开为组节点勾选（el-tree 父子联动自动勾后代，含新建账户）。改树勾选逻辑必须同时维护提交与回显两侧。
- 主体特征的可用范围（`scopeIds`→`scopeList`）同理，但用 `getEffectiveNodeIds` 做「父选中则排除子」去重（`AddMainFeatureDialog.vue`）。

### 5.3 数值账户扣除优先级（valueDeductionRules）

前端字段 `{field: 'expireTime'|'issueTime', order: 'earlier'|'later', ruleType, rulePriority, rank}`；提交时映射为后端 `{ruleType: 1 过期时间/2 发发时间, rulePriority: 1 更早/2 更晚, rank: 序号}`（`AddNumberDialog.vue · handleSubmit`、`NumberAccountTab.vue · getRuleTypeByField`）。只有两个可选字段，全部选完后「+添加条件」置灰。

### 5.4 值类型字典（1-12）

`1字符串 2布尔 3整型 4长整型 5浮点型 6双精度浮点型 7字节 8短整型 9日期时间 10日期 11高精度小数 12枚举`。比较符选项按值类型从 `getcomparisonList({fieldType})` 拉取。

### 5.5 响应契约

`src/utils/request.ts` 响应拦截器已拆包：`{m,e,d:{bizCode,msg,data}}` 中 `bizCode===1` 时返回 `d`（即组件拿到的 `response` 就是 `{bizCode,msg,data}`），失败时弹错并 `reject({handled:true, msg})`。因此组件里 `response.bizCode===1` 在成功路径恒真、else 分支多为死代码；catch 里要判 `error?.handled` 防止重复弹错（范例：`AddMainFeatureDialog.vue · handleSubmit`）。`m∈{1001,1002,1003}` 为登录态失效，非 DEV 环境自动跳登录页。

## §6 隐性约束与重构注意

### 6.1 progId 依赖链：必须先有计划壳

所有 Tab 组件的请求参数都取 `route.query.progId`。创建流程是「先建计划拿 progId → 跳编辑页再配子项」，**不存在脱离计划的子配置页面**。新建弹窗（AddNumberDialog/AddTimingDialog/AddEquityDialog）提交时也带 `progId: route.query.progId`。改任何 Tab 的请求逻辑时，progId 漏传 = 后端直接空查询/报错。
代码证据：`NumberAccountTab.vue · getLevelSystemList`、`TimingChanceTab.vue · loadMainFeatureData`、`AddEquityDialog.vue · handleSubmit`。

### 6.2 保存后「刷新列表 + 同步选中行」不是可选项，是版本机制的生死线

后端在计划已发布（RELEASE）且无草稿时，**首次写操作才创建草稿**，`copyToVersion` 会把子配置复制出**全新 ID**（版本表主键）。此后前端若还持有旧 ID（正式表 ID 或上一版草稿 ID）发起 update/toggle，后端 `WHERE id=旧ID AND prog_version_id=新草稿` 查不到记录 → **操作静默失败或 404**（后端文档 Bug 3/6/7）。因此本域所有写操作成功后都重新拉列表：
- `NumberAccountTab.vue · saveLevelSystem` 保存后 `await getLevelSystemList()`；
- `EquityManageTab.vue · handleSaveBasicInfo` 保存后除刷新列表外还专门用新行数据**回填 `selectedLevelSystem`**，防止「再点编辑回显旧数据」。
**重构约束**：任何新增的保存/启停动作，成功回调必须「刷新列表 + 丢弃当前选中行或用新行替换」，禁止只改本地 `row.bizStatus` 了事（部分旧代码有 `row.bizStatus = newStatus` 的乐观更新，列表刷新才是兜底）。

### 6.3 「打开即变草稿」是后端雷区，前端无感知

后端 `draftXxx` 查询接口一旦误调 `findOrCreateDraftVersion`（写方法），用户仅点「编辑」就会把已发布计划变成草稿态。前端无法防御，但**排查口令**要记住：用户反馈「我没改任何东西，状态从已发布变成草稿了」→ 不是前端 bug，转后端 `VERSION_MANAGEMENT_LOYALTY.md` Bug 5/7 对照（历史上数值账户 `draftDetail` 出过该问题）。前端侧相关症状：第一次点子配置「编辑」报「草稿版本不存在」，刷新列表后 ID 变了、再点才正常——同样是后端查询内建草稿导致，勿在前端修。

### 6.4 scopeTree/draftScopeTree 两套 ID 空间，树与列表必须同源

- 查看态用 `scopeTree`（正式表 ID），编辑态用 `draftScopeTree`（版本表 ID）。**已发布计划的草稿里新建的数值账户/层级体系，只有 draftScopeTree 可见**——用户在草稿里建了账户却在该树里看不到，先确认前端是否用错树接口（`TimingChanceTab.vue · loadTreeData`、`AddMainFeatureDialog.vue · loadTreeData` 都按 `isViewMode` 分流，改的时候别删这个三元）。
- 版本表与正式表 ID 是**独立自增的两套空间**，存在数值碰撞可能（同一个 63 两边含义不同），所以绝不能在草稿编辑页混用 `scopeTree` 的节点勾选。

### 6.4-1 「业务适用范围统一设置」开关（scopeUnified，2026-09-17 新增）

- **契约**：计划创建/编辑请求新增 `scopeUnified`（`UNIFIED`=统一设置 / `INDEPENDENT`=子体系各自设置，默认）；计划列表/详情/草稿详情、子体系（层级/数值账户/权益）列表与详情响应均回传。
- **计划侧**：创建弹窗 `AddLoyalDialog.vue` 与编辑页基础信息 `components/BasicInfoTab.vue` 各有一个独立开关（不是范围类型里的第五个选项），禁用条件与适用范围控件相同（`isViewMode || hadVersion`）。
- **子体系侧**：计划为 UNIFIED 时，层级/数值账户/权益的创建弹窗与编辑面板的「业务适用范围」配置区**整块隐藏**，创建/保存一律强制按「同忠诚度计划」提交（不带 `poolId/scopeType`）。判断一律走 `src/utils/scope.ts · isScopeUnified()`：**字段取不到按未开启处理**（后端未发版期间的全部兼容兜底都靠它），不得按 truthy 判断或直接报错。
- **联动传递链**：`edit.vue formData.scopeUnified`（详情拷贝循环自动带入）→ 各 Tab `planScopeUnified` computed → 创建弹窗再加 prop（`scopeUnifiedPlan` / `planScopeUnified`）。新增子体系 Tab 时照此模式接线。
- **集团参数联动**：同批改造让全部业务请求统一附加集团 ID（`groupId`），实现见 `docs/REQUEST_AUTH_GUIDE.md` 的「集团参数（groupId）」节。**「无集团就不给数据」硬门禁暂缓**（`GROUP_ID_REQUIRED=false`，框架接好集团寻址后置回 true，恢复路径见 mc-mdcrm 待办登记）。范围选择器口径（2026-09-18 补充，2026-09-29 产品改口为统一展示真实集团名）：集团型范围自动使用当前集团，目标控件为禁用输入框并统一回显当前集团的真实名称（不再下拉选择；集团列表中解析不到当前集团时暂显「当前集团」兜底；未定位到集团时回退全集团手动下拉防绑错。编辑页表单数据异步到位的场景靠监听范围类型变化补载集团名解析，否则只剩兜底显示——2026-09-29 修复）；项目组/业务池/单项目下拉按当前集团本地过滤；「保持相同」选项文案已更名**「同客户方案」**（词表：客户方案 > 忠诚度计划 > 子体系，全仓禁用「客户计划」叫法）。
- **范围联动语义（2026-09-18 产品裁定，前端只需知道后端已保证）**：客户方案改范围时，旗下「同客户方案」计划自动跟随（存在已发布跟随计划则后端整体拒绝）；草稿计划改范围时，「同计划」子体系自动刷新、自定义子体系不动（统一设置则全部拉回）。前端无感知逻辑，但排查"子体系范围自己变了"时先想到这条联动，勿误判为脏数据。

### 6.5 hadVersion 锁死业务适用范围（poolSource）

`formData.hadVersion`（后端返回，表示计划已发布过）为 true 时：计划基础信息的 `poolScopeOption/poolId`、数值账户与层级体系及权益的 `poolSource` 全部禁改——三个 Tab 的 `handlePoolSourceChange` 开头直接 `return`，模板 `:disabled="isViewMode || formData.hadVersion"`。
代码证据：`NumberAccountTab.vue · handlePoolSourceChange`、`LevelSystemTab.vue · handlePoolSourceChange`、`components/BasicInfoTab.vue` 模板。重构时若新增子配置，同样要挂这个禁改条件，否则后端会拒绝或产生脏数据。

### 6.6 值类型字典与树三件套的多处重复（改动易漏）

- `valueTypeMap`（1-12 值类型中文名）在 `AddMainFeatureDialog.vue` 与 `TimingChanceTab.vue` 逐字重复；`LayerMethodTab.vue · mapFieldTypeToTypeName` 是第三个变体（switch 实现）。改字典（如新增类型 13）必须三处同步，漏一处就显示「未知类型」。
- `transformTreeData / getAllNodeIds / loadTreeData` 树加载三件套在 `AddMainFeatureDialog.vue`、`TimingChanceTab.vue`、`AddTimingDialog.vue` 三处重复。注意三处 `transformTreeData` **实现并不完全一致**（AddMainFeatureDialog 版把 id 转 String 且保留 `originalId`？——实为 `id: String(item.id)`；TimingChanceTab 版是 `id: \`${item.type}-${item.id}\`` 复合键）。合并重构前必须先确认各处树接口的 id 语义差异，**不能盲抽公共函数**。

### 6.7 AddMainFeatureDialog 的 rules 固化缺陷（缺陷候选，标低置信）

`AddMainFeatureDialog.vue · rules` 用 `required: !isReadonlyMode.value` 在 setup 时一次性求值——`isReadonlyMode`（`isViewMode || (versionType===2 && isEditMode)`）是 computed，但 rules 对象创建后 `required` 布尔值已固化，后续 readonly 状态变化不会让校验规则跟随。实际影响待验证（弹窗通常按 mode 整体打开，运行时切换场景少），修法是把 required 改为函数式 validator。【低置信度缺陷候选】

### 6.8 NumberAccountTab 的复制遗留命名

`NumberAccountTab.vue` 大量符号沿用源组件：`levelSystemForm`（实为账户表单）、`handleLevelSearch`、`getLevelSystemList`、`handleEditLevelSystem`、`levelSystemRules`、`lifecycleActions` 注释写着「层级变动动作」实为账户交易动作。**读代码时极易误导**（搜「level」会命中数值账户文件）。重构改名时注意 `saveLevelSystem`/`cancelEditLevelSystem` 与模板绑定要整体改，漏一个就白屏。

### 6.9 Tab 懒加载实为「每次切换都刷新」

`edit.vue · loadedTabs` Set 标记已加载，但 `handleTabChange` 并不用它做去重——每次切换都调子组件 `loadData`。这是有意为之（配合草稿/正式切换保证新鲜度）还是残留，未有用户确认；**新增 Tab 时照抄现有模式（暴露 `loadData` 并在每次 tab-change 重拉）即可，不要自作聪明改成只加载一次**，否则发布后再查看会读到旧数据。

### 6.10 基础信息保存即跳走

`components/BasicInfoTab.vue · saveBasicInfo` 成功后 `router.push('/plan/loyalty/list')`——保存基础信息会**离开编辑页回列表**，不是原地刷新。这是现有产品行为；改成交互（如原地刷新头部信息）属产品决策，需用户拍板。

### 6.11 后端双套草稿/正式接口的前端分流清单

给本域新增任何子配置功能时，**必须同时提供正式与草稿两套查询**（见 §2.3 表），并在写操作成功后刷新。漏掉 draft 版本 = 已发布计划编辑页空白/报错。参照 `LevelSystemTab.vue` 的 `getLevelSystemList`（if isViewMode … else …）模式。

### 6.12 其他小坑

- **remoteMethod 假过滤**：`AddLoyalDialog.vue · remoteMethod` 与 `EquityManageTab.vue · remoteMethod` 里 filter 结果赋给了局部变量后从未回写 `businessSubjectOptions`，远程搜索实际无效果（下拉显示全量）。【低置信度缺陷候选，影响小】
- **`AddTimingDialog.vue` 的选择器实例 `selectorInstances` 是硬编码 mock**（`selector1`~`selector4`），时机特征弹窗里的「选择器」下拉同样是 mock 选项——接线到真实后端前不要当可用能力宣传。
- **`LayerMethodTab.vue` 声明了 `route.params.progId`** 但实际请求全部用 `route.query.progId`（编辑页是 query 传参）——前者是无用代码，删改时别被误导。
- **`LevelSystemTab.vue` 的 `levelSystemForm.tierDesc` 初始值写了 `zh_US`**（应为 `en_US`），被接口数据覆盖前提交会丢英文位。
- **空状态双格式兼容**：`TimingChanceTab.vue · loadTimingFeatureData/loadSubjectIndicatorData` 对 `res.data` 是数组还是分页对象做了双格式防御，新写类似列表加载建议照抄。
- **请求统一走 `src/utils/request.ts`**（全局 loading、取消、重试、拆包契约），禁止在组件里直接 axios。
- **global store 与本域无关**：`src/stores/index.ts` 的 global store（数值账户树/层级树/时机属性/等级/业务池缓存）**只被运营层页面（`src/pages/operation/*`）和公共组件消费，plan/loyalty 全域未引用**（全目录 grep 验证）。但注意其缓存**无失效机制**（`setLoyaltyProgramValueAccountTree` 等「有数据就跳过」）——本域新建数值账户/层级体系后，运营层页面的下拉要整页刷新才可见，属跨域已知限制，排查「运营页面看不到新账户」先想到这里。

### 6.13 重构注意（汇总）

1. 值类型字典、树三件套的合并是最高优先技术债，但合并前必须核对三处实现差异（§6.6）。
2. NumberAccountTab 改名（§6.8）建议单独一个纯改名 MR，不动逻辑。
3. 两处同名 BasicInfoTab 建议其一改名（如 `BenefitBasicInfoTab`）。
4. 超大组件拆分（AddMainFeatureDialog 1864 行、TimingChanceTab 1850 行）是本域最大改动风险源——拆分时保持「props/editData 传入 → populate 填充 → submit 组参数」的既有骨架，特别是 `isPopulatingEditData` 防重入标志（`AddMainFeatureDialog.vue · populateEditData`）与「watch(dialogVisible) + watch(editData) 双路径打开弹窗」的防重复设计。

## §7 验证路径

前置：`npm install` 依赖公司私仓 `repo.mallcoo.cn`，无 VPN/凭据时 401——需内网环境或配置凭据后安装（本地已装过 node_modules 则跳过）。

1. **启动**：`npm run dev`（Vite，端口 8888；本地 DEV 模式路由守卫跳过登录校验）。后端连测试环境 appconfig-mp（`.env.development` 的 `VITE_API_BASE_URL`），或本地起后端 `mc-cly-appconfig-mp-host`（8080）。
2. **页面操作流**（最小冒烟）：
   - 进「忠诚度计划」列表（`/plan/loyalty/list`）→ 查询/重置/分页。
   - 新增：弹窗内切「数据模型/客户方案」两类业务主体，验证数据模型时强制自定义范围+必选项目业务池；创建成功自动跳编辑页。
   - 编辑页依次过五个 Tab：基础信息（保存后回列表，重新进入验证回显）；层级体系（新建体系→编辑→业务动作启停）；数值账户（新建→改精度/舍入/扣除优先级→保存→启停动作）；权益体系（新建→基本信息保存→授权主体绑定→分层方式加枚举属性）；时机管理（加主体特征：模型属性/主体指标两路、指标参数映射两种模式；加时机→勾可用账户树→开业务场景→保存）。
   - 列表页发布草稿计划 → 观察状态流转（创建中/发布中/已发布）→ 对已发布计划点编辑进草稿态，验证各 Tab 仍可读（draftXxx 接口）。
   - 右上「查看/编辑」切换：验证接口切换（Network 面板 list 与 draftList 交替）与数据刷新。
3. **构建**：`npm run build`（含 vue-tsc 类型检查，TS 报错即阻断）；快速构建 `npm run build:product`。
4. **静态检查**：`npx eslint src`；`npm run lint:style`。
5. **后端交叉验证**：草稿/版本行为（建草稿、ID 变化、发布覆盖）以 `mc-mdcrm` 的 `VERSION_MANAGEMENT_LOYALTY.md` 为准，前端问题先排除后端版本分支再定位。
6. **适用范围四类型回显 E2E**：给测试同事的四类型（集团/项目组/业务池/单项目）创建后重开页核对用例见 [`TC-业务适用范围类型回显.md`](TC-业务适用范围类型回显.md)；改动「选择业务适用范围」组件或表单初始化回填逻辑时必跑（2026-09-29 集团回显缺陷沉淀）。

## §8 关联文档

| 文档 | 关系 |
|---|---|
| `docs/CUST_PROGRAM_KNOWLEDGE_BASE.md` | 客户方案配置域 KB；业务主体=客户方案时的下拉数据源（`getSelectDataCustActions`）与「范围子集」约束的上游 |
| `docs/`（数值账户运营 / 层级账户运营 / 权益运营 / 客户运营与 360 四个运营层 KB） | 本域配置的资产在运营层的消费侧；global store 缓存的消费方 |
| `docs/REQUEST_AUTH_GUIDE.md` | 请求封装、响应契约 `{m,e,d}`、登录态与权限码机制的权威源 |
| `docs/COMMON_COMPONENTS_GUIDE.md` | ElInputI18n、Pagination、JDProjectSelector（模块联邦 remoteApp）等公共组件机制 |
| `mc-mdcrm/mc-application-cly/mc-cly-appconfig/docs/VERSION_MANAGEMENT_LOYALTY.md` | 后端 DRAFT/RELEASE 生命周期权威源（本文 §2/§6 的依据） |

> 注：本文由 doc-init 批次生成，同批关联文档若尚未落盘，以上路径为规划占位。

## §9 置信度分层

**高置信（逐文件读码验证）**：§1 术语与架构、§2 状态枚举/双路由模式/权限点、§3 组件地图、§4 全部 API 清单、§5 数据结构（scopeList 复合 ID、-901 哨兵、I18nValue、扣除规则映射、响应契约拆包）、§6.1-6.6、§6.8-6.12 的代码证据、§7 命令。

**中置信（读码 + 后端文档交叉，未做运行时验证）**：§6.2/6.3 的「ID 变化→静默失败」因果链（逻辑来自后端文档 Bug 3/5/6/7，前端行为与之对齐但未实测复现）；§6.4 draftScopeTree 的 ID 空间隔离（后端 Bug 8 修复方案描述 + 前端分流代码佐证）；§6.9 「每次切换都刷新」是否有意为之。

**低置信（缺陷候选/待用户确认）**：§6.7 rules 固化缺陷（未复现）；§6.12 remoteMethod 假过滤（未实测搜索行为）；时机特征「选择器」下拉为 mock（`AddTimingDialog.vue · selectorInstances`、`TimingChanceTab.vue · selectorInstances` 均硬编码，是否有真实数据源待确认）；§9 本条目所列均建议改动前先实测。

**缺少用户经验输入**：用户确认本域无已知踩坑史（doc-init 访谈，2026-09）。§6 中的坑均为读码与后端文档推导，未经用户实战确认。

<!-- 该文档由 doc-init 深写生成（忠诚度计划配置域）· 基线提交 f5932aa · 阅读前先看 §2 与 §6 -->
