# 层级账户运营 领域知识库（TIER_OPERATION_KNOWLEDGE_BASE）

> 板块：运营层（src/pages/operation/level/），对接后端 `/api/clyops`（appopsconfig-mp 8085）。
> 后端领域知识（升降级规则语义、保降级架构）见 mc-mdcrm 仓库 `mc-application-cly/docs/TIER_KNOWLEDGE_BASE.md`，本文只记前端视角。

## §0 快速定位

| 我要做什么 | 去哪里 |
|---|---|
| 查看某层级体系下有哪些等级/开关 | `src/pages/operation/level/setting.vue`（层级体系设置，Tab：层级设置 / 体系基本信息） |
| 增删改等级、插行、卡样、升降级开关 | `src/pages/operation/level/edit.vue`（层级设置编辑） |
| 查询层级账户、手动调级、冻结/解冻 | `src/pages/operation/level/customlist.vue`（层级账户列表） |
| 查询等级变更流水 | `src/pages/operation/level/changelist.vue`（层级变更记录） |
| 查询保级/降级进度与指标达标明细 | `src/pages/operation/level/retentionprogress.vue` |
| 配置基础升降级规则（升级 + 保级/降级） | `src/pages/operation/level/rule/list.vue`（只读）→ `basicRuleEdit.vue`（编辑） |
| 配置特殊升级规则（时机驱动单条规则） | `src/pages/operation/level/rule/list.vue` → `grantTabs/grantTable.vue` → `add.vue`/`edit.vue` + `ruleConfig/` |

### 主称谓表

| 概念 | 主称谓 | 实现别名 |
|---|---|---|
| 层级体系 | 层级体系 | tierSetting、level（路由前缀） |
| 等级 | 等级 | tierLevel、card_level（列名 tlcCardLevel） |
| 升降级规则 | 升降级规则 | levelRule、tierUpgradeConfig |
| 保级规则 | 保级规则（保降级） | retainRule、retention |
| 保级进度 | 保级进度 | retentionprogress |

## §1 领域概述

### 1.1 业务定义

层级账户运营管理「会员等级」全生命周期：等级体系定义（几个等级、名称/卡样/默认级）、升降级与保级规则配置（满足什么条件升级/保级/降级）、账户当前等级的查询与人工干预（手动调级、冻结/解冻）、变更与进度的可观测查询（变更记录、保级进度）。

### 1.2 边界

- **包含**：层级体系设置/编辑、等级列表、层级账户列表（查询/调级/冻解/导出）、变更记录、保级进度、基础升降级规则（basicRule/basicRuleEdit）、特殊升级规则（tierUpgradeConfig 增删改查/上下线/启用禁用）、规则配置四件套（ruleBasic/ruleTiming/ruleFilter/levelRule）+ 保级规则（retainRule）、账户树（accountTree）。
- **不包含**：数值账户运营（VALUE_ACCOUNT_OPERATION KB）、权益运营（EQUITY_OPERATION KB）、忠诚度计划配置层的层级体系挂载 Tab（LevelSystemTab，LOYALTY_PROGRAM KB）、公共组件机制（COMMON_COMPONENTS_GUIDE）。

### 1.3 与配置层（交付层）的关系

「配置层（交付层）」负责层级体系的**创建与挂载**（在忠诚度计划下挂一个层级体系），「运营层」负责已交付层级体系的**日常运营**：改等级、配规则、管账户。运营层所有页面以「忠诚度计划 → 层级体系」两级级联选择器（accountTree）为入口，选中后携带 `progId + tierSettingId` 操作。

### 1.4 核心实体关系

- **层级体系（tierSetting）**：挂在忠诚度计划（progId）下；`basicRuleEdit.vue`（页头 accountTree）与 `setting.vue`（el-cascader tierSettingTree）是两套等价的体系选择 UI。
- **等级（tierLevel / tlc*）**：属于某层级体系；字段 `levelId`（等级配置 ID，身份）、`tlcCardLevel`（序位，Level 1..N）、`tlcTitleMap`（多语言名称）、`tlcIsDefault`、`tlcPhoto`（卡样）。等级可插行（在任意位置前/后插入），序位随之重排。
- **基础升降级规则（tierBasicRuleConfig）**：每个体系一份，分「升级规则」（按目标等级逐级配置）和「保级/降级规则」（按当前等级逐级配置）；草稿/发布双态，`hasDraft` 决定入口按钮显示「设置」还是「继续编辑」。
- **特殊升级规则（tierUpgradeConfig）**：列表多条，每条绑定一个触发时机（tucBusinessTriggerId），含规则基础信息、适用条件、升级动作（阶梯规则）与有效期 DSL。
- **层级账户（tierAccount）**：会员在某体系下的等级持有记录，字段 `tierAccountTid`（对外账户号）、`accountOwnerTid`（客户号）、`tlcCardLevel`（当前等级序位）、`gradeExpireTime`（等级到期时间，空=永久）、`accountStatus`。
- **变更记录（tlc history）**：账户每次等级变化的流水，`changeType`（AUTO/MANUAL/INIT）× `tlcChangeType`（UPGRADE/DOWNGRADE/KEEP/INIT）。
- **保级进度（tierRetentionProgress）**：账户维度的保级指标达标情况，`expectedResult`（KEEP/UPGRADE/DOWNGRADE）、`progressDetail.items`（逐指标 value/targetValue/condition）。

### 1.5 架构概览

```mermaid
flowchart TD
  subgraph 页面层["src/pages/operation/level/"]
    setting["setting.vue<br/>层级体系设置(级联选择)"]
    edit["edit.vue<br/>层级设置编辑(插行/卡样/开关)"]
    customlist["customlist.vue<br/>层级账户列表(调级/冻解)"]
    changelist["changelist.vue<br/>层级变更记录"]
    retention["retentionprogress.vue<br/>保级/降级进度查询"]
    subgraph ruleDir["rule/ 规则管理"]
      rlist["list.vue<br/>基础/特殊规则双Tab入口"]
      basicRule["basicRule.vue<br/>基础规则只读"]
      basicEdit["basicRuleEdit.vue<br/>基础规则编辑"]
      add["add.vue / edit.vue<br/>特殊规则新增/编辑壳"]
      grantTable["grantTabs/grantTable.vue<br/>特殊升级规则列表"]
      subgraph ruleConfig["ruleConfig/ 规则四件套"]
        rc["index.vue 编排"]
        rBasic["ruleBasic.vue 基础信息"]
        rTiming["ruleTiming.vue 触发时机"]
        rFilter["ruleFilter.vue 适用条件"]
        rLevel["levelRule.vue 阶梯升级规则"]
        rRetain["retainRule.vue 保级/降级规则"]
      end
    end
  end
  subgraph 组件层["src/components/ + stores"]
    accountTree["components/accountTree.vue<br/>体系级联选择(写URL query)"]
    groupFilter["components/groupFilter/<br/>条件DSL产出"]
    dateTime["components/dateTime/<br/>时间DSL产出"]
    store["stores/index.ts<br/>globalStore(等级/时机/属性缓存)"]
  end
  api["src/api/operation/level.ts<br/>/api/clyops 前缀 30+ 接口"]

  setting --> accountTree2["tierSettingTree"]
  customlist --> accountTree
  changelist --> accountTree
  retention --> accountTree
  rlist --> accountTree
  basicRule --> rLevel
  basicRule --> rRetain
  basicEdit --> rLevel
  basicEdit --> rRetain
  add --> rc
  edit --> rc
  rlist --> basicRule
  rlist --> grantTable
  rc --> rBasic & rTiming & rFilter & rLevel
  rLevel --> groupFilter & dateTime
  rRetain --> groupFilter & dateTime
  rFilter --> groupFilter
  rLevel & rBasic & grantTable --> store
  页面层 --> api
```

## §2 核心流程

### 2.1 等级设置流程（查看 → 编辑 → 发布）

1. `setting.vue` 加载 `tierSettingTree`（过滤无子节点的计划），恢复 localStorage 上次选择或默认选第一个体系的第一个子节点（`loadTierOptions`，配合 `utils/lastSelection.ts` 的 `SelectionKey.TIER_SETTING`）。
2. `LevelSettingTab.vue` 并行调 `queryTierLevelList`（生效中/已删除 Tab，`bizStatus` 1/3）与 `queryTierLevelDetail`（forEdit:false，取版本状态 `versionStatus`、`tbcAutoUpgrade`/`tbcAutoDegrade` 开关）。
3. 点击「设置/去修改」跳 `edit.vue`（路由 `levelEdit`，query 带 progId/tierSettingId/tierSettingName），调 `queryTierLevelDetail({forEdit:true})` 加载可编辑数据。
4. 编辑操作：
   - 新增层级（尾部 push，id=0 占位）、上方/下方插行（`insertRowAbove/insertRowBelow`，之后 `reorderLevels` 重排序位 1..N）；
   - 删除：接口行（`fromInterface=true`）标记 `isDel=true` 隐藏，新建行直接 splice；**保存时被删行 concat 回列表尾部并带 `del:true` 标记**（`buildSaveParams`，服务端据此做差异删除）；
   - 卡样上传：`api/upload` 的 `UpLoad`，folder=`passcrm`，图片 <2MB；
   - 升降级开关：`tbcAutoUpgrade`/`tbcAutoDegrade`，0/1 落库。
5. 保存：`saveTierLevelConfig`（isPublish 区分草稿/发布），提交的 `tierLevelConfigs` 数组以**当前行序**重算 `tlcCardLevel=index+1`——顺序即序位，插入中间行会重排后续所有等级序位。
6. `BasicInfoTab.vue` 只读展示体系信息（tierSettingDetail），业务适用范围 `poolSource`（1=同忠诚度计划 / 2=自定义项目组，模块联邦 `remoteApp/JDProjectSelector`）。

### 2.2 基础升降级规则配置流程（list → basicRuleEdit）

1. `rule/list.vue`（一级 Tab「基础升降级规则」）选中体系后 `basicRule.vue` 调 `postTierBasicRuleConfigGetByTierSetting` 取正式规则 + `hasDraft`；同时 `globalStore.getQueryTierLevelList` 拉等级列表（缓存）。
2. 只读渲染：升级规则按「升级目标等级」逐级成块（最低等级 index=0 无升级规则）；保级/降级规则按「当前等级」逐级成块（最低等级仅需设等级有效期）。规则条件用 `levelRule.vue`/`retainRule.vue` 以 `isDisabled=true` 渲染。
3. 点「设置/继续编辑」（`hasDraft` 区分）→ `basicRuleEdit.vue`：先拉等级列表，再调 `postTierBasicRuleEdit` 进入编辑模式（返回草稿 id/fromId/versionNo 及 upgradeRules/retentionRules），`mergeRuleIntoLevels` 把规则按 `targetLevelId`/`currentLevelId` 合并进等级块。
4. 编辑页核心机制——**双 Tab 参数暂存**：切 Tab 时（`tabClick`）把当前 Tab 各等级组件的 `exportParam()` 结果收进 `upgradeRuleParam`/`retentionRuleParam`，保存时两个数组一起提交（`postTierBasicRuleConfigSave`/`SavePublish`）。**必须在切 Tab 前收集**，否则另一 Tab 的修改丢失。
5. `levelRule.vue`（特殊规则复用同一组件，ruleType 区分字段名 tucAction/condition）：升级指标多选（tag）+ 指标关系 and/or + 阶梯规则表格（每行：groupFilterItem 条件 + dateTime 相对/永久有效期），`exportParam()` 产出 `{tucAction:{filters:[{operator:'and',rules:[{name,rule}]}]}, tucExpireTimeDsl:[{sortNo,vecExpireTimeDsl:{mode,type:1,defines}}]}`。
6. `retainRule.vue`：保级规则（同 levelRule 结构）+ 降级规则二选一 `downgradeType`：`DIRECT_DOWNGRADE`（选低于当前等级的目标 + 降级后有效期）或 `NEXT_LEVEL_CHECK`（执行下一级保级规则计算）；最低等级只配 `retentionExpireTimeDsl`。
7. 重置：`postTierBasicRuleConfigResetConfig`（丢弃草稿），成功后回列表页。

### 2.3 特殊升级规则配置流程（grantTable → add/edit → ruleConfig）

1. `rule/list.vue`「特殊升级规则」Tab → `grantTable.vue` 分页列表（按规则名称/时机/草稿状态搜索；调 `globalStore.getTriggerInfoByAccountList`，bizRuleCode=`bizrule.offl_cly.loyalty.tier_account_upgrade`；升级目标等级列从 `tucAction.filters[0].rules[0].rule[].actions` 的 `target` 反查等级名）。
2. 新建 → `add.vue`；查看/编辑 → `edit.vue`（type=view/edit，分别调 `postTierUpgradeConfigGetById`/`postTierUpgradeConfigEdit` 拉详情）。两者都只是壳，主体是 `ruleConfig/index.vue`。
3. `ruleConfig/index.vue` 编排四件套：ruleBasic（名称/优先级/生效失效时间/描述）→ ruleTiming（触发时机；**切换时机弹确认并 clear 已配的条件与动作**）→ ruleFilter（适用条件，groupFilter）→ levelRule（阶梯升级规则，ruleType='rule' 时含「目标等级」下拉）。时机切换会触发 `initClyMateSubjectProperty` 重拉指标属性。
4. 保存：`getRuleParams` 合并四件套 exportParam → `postTierUpgradeConfigCreate`（新建）/`Save`（存草稿）/`SavePublish`；重置仅 versionStatus=0（草稿）可用（`postTierUpgradeConfigResetConfig`）。
5. 列表操作：上线（`postTierUpgradeConfigPublish`，仅草稿态显示）、启用/禁用（`postTierUpgradeConfigEnable`，enableStatus 0=启用/1=禁用）、删除（归档，`postTierUpgradeConfigDelete`）。

### 2.4 层级账户运营流程（customlist）

1. accountTree 选中体系 → `loadProgramConfigOptions`（`API_tier_setting_config_query`）取**业务动作开关**（actionList：freeze/unfreeze/adjust），控制操作列按钮显隐——**按钮级权限（checkPermission）与业务动作开关（actionConfig）双闸门**，都开才显示。
2. 查询 `API_tier_account_page`（流程接口）；导出复用查询参数 `window.open('...?output=excel&...')` GET 下载。
3. 手动调整等级（仅 accountStatus=ENABLED）：弹窗选调整项（等级/到期时间/两者），调 `API_tier_account_grade_change`，必填调整原因。
4. 冻结/解冻（`API_tier_account_freeze`/`unfreeze`）：ElMessageBox.prompt 必填原因。
5. 查看变更明细 → 跳 `changelist.vue`（query 带 tierAccountId/tierAccountTid，首次进入回填筛选）。

### 2.5 保级进度查询流程（retentionprogress）

1. 选中体系 → `API_tier_level_list` 拉等级下拉 → `postTierRetentionProgressPage`（注意：直调 REST `/tierRetentionProgress/page` 而非流程接口）。**等级筛选硬契约**：`当前等级`/`到期后等级` 在查询与导出请求体中的键是 `currentTlcId`/`expectedTlcId`，值传**等级配置 `tlcId`**（不是 `tlcCardLevel` 序位）——曾因前端自发 `tlcCardLevel`/`afterExpireLevel` 键导致筛选被后端静默忽略（教训见 §6 第 11 条）。
2. 行内「查看进度」弹窗渲染 `progressDetail`：`conditionRelation`（or=满足任一/and=全部满足）+ 逐指标 `value/targetValue/condition(GTE/GT/LTE/LT/EQ/NEQ)`，前端本地计算达标态与百分比（`isConditionMet`/`calcPercent`）。
3. 导出：POST + `?output=excel`，`responseType:'blob'` + `returnOrg:true`，手动解析 blob（JSON 错误兜底 `err.d.msg`）。

### 2.6 关键枚举（代码真实值）

| 枚举 | 取值（代码来源） |
|---|---|
| 账户状态 accountStatus | `ENABLED` 正常 / `FROZEN` 已冻结 / `UNACTIVATED` 未激活 / `CANCELLED` 已注销（`customlist.vue · accountStatusLabel`） |
| 变更类型 changeType | `AUTO` 自动升降级/保级 / `MANUAL` 手动调整 / `INIT` 开卡（`changelist.vue · getChangeTypeLabel`） |
| 升降级类型 tlcChangeType | `UPGRADE` 升级 / `DOWNGRADE` 降级 / `KEEP` 保级 / `INIT` 开卡（`changelist.vue · getTlcChangeTypeLabel`） |
| 预计结果 expectedResult | `KEEP` 保级 / `UPGRADE` 升级 / `DOWNGRADE` 降级（`retentionprogress.vue · expectedResultLabel`） |
| 草稿状态 versionStatus（特殊规则） | 0 草稿 / 1 已上线 / 2 发布失败 / 3 待审核 / 4 审核中 / 5 审核成功 / 6 审核失败 / 7 已失效（`scripts/staticData.ts · STATUS_OPTIONS1`） |
| 有效期模式 mode | `RELATIVE` 相对时间 / `PERMANENT_EFFECT` 永久（`levelRule.vue`/`retainRule.vue` 模板） |
| 降级处理 downgradeType | `DIRECT_DOWNGRADE` 直接降级 / `NEXT_LEVEL_CHECK` 执行下一级保级规则计算（`retainRule.vue`） |
| 进度条件 condition | `GTE`/`GT`/`LTE`/`LT`/`EQ`/`NEQ`（`retentionprogress.vue · isConditionMet`） |
| 启用状态 enableStatus | 0 启用 / 1 禁用（`grantTable.vue`，注意与直觉相反） |
| 版本状态（LevelSettingTab） | `versionStatus === 42` 时展示「已删除」Tab（含义为存在草稿态的标记，来自接口；具体语义未在代码注释，【低置信度】） |

## §3 页面与组件索引

| 文件 | 职责 |
|---|---|
| `src/pages/operation/level/setting.vue` | 层级体系设置主页（级联选择 + 层级设置/体系基本信息双 Tab） |
| `src/pages/operation/level/edit.vue` | 层级设置编辑（增删/插行/卡样/默认级/升降级开关/保存发布） |
| `src/pages/operation/level/customlist.vue` | 层级账户列表（查询/导出/手动调级/冻解） |
| `src/pages/operation/level/changelist.vue` | 层级变更记录（多维筛选 + 导出） |
| `src/pages/operation/level/retentionprogress.vue` | 保级/降级进度查询（含进度明细弹窗、Excel 导出） |
| `src/pages/operation/level/rule/list.vue` | 层级规则管理（基础升降级规则 / 特殊升级规则双 Tab） |
| `src/pages/operation/level/rule/basicRule.vue` | 基础规则只读视图（含历史记录弹窗） |
| `src/pages/operation/level/rule/basicRuleEdit.vue` | 基础规则编辑（草稿加载/双 Tab 参数收集/保存发布/重置） |
| `src/pages/operation/level/rule/add.vue` | 特殊规则新增壳（accountTree + ruleConfig） |
| `src/pages/operation/level/rule/edit.vue` | 特殊规则编辑/查看壳（type=view/edit 决定数据来源接口） |
| `src/pages/operation/level/rule/grantTabs/grantTable.vue` | 特殊升级规则列表（搜索/上下线/启停/删除） |
| `src/pages/operation/level/rule/ruleConfig/index.vue` | 特殊规则编排壳（四件套组装、保存路由） |
| `src/pages/operation/level/rule/ruleConfig/ruleBasic.vue` | 规则基础信息（名称/权重/生效失效/描述） |
| `src/pages/operation/level/rule/ruleConfig/ruleTiming.vue` | 触发时机选择（切换需确认并清空下游配置） |
| `src/pages/operation/level/rule/ruleConfig/ruleFilter.vue` | 规则适用条件（groupFilter 包装） |
| `src/pages/operation/level/rule/ruleConfig/levelRule.vue` | 阶梯升级规则（指标 tag + and/or + groupFilterItem + dateTime；basicRule 与特殊规则共用） |
| `src/pages/operation/level/rule/ruleConfig/retainRule.vue` | 保级规则 + 降级规则（DIRECT_DOWNGRADE / NEXT_LEVEL_CHECK） |
| `src/pages/operation/level/components/accountTree.vue` | 忠诚度计划→层级体系级联选择（写 URL query.accountId，恢复上次选择） |
| `src/pages/operation/level/components/LevelSettingTab.vue` | 层级设置 Tab（等级列表 + 升降级开关只读 + 历史弹窗） |
| `src/pages/operation/level/components/BasicInfoTab.vue` | 体系基本信息 Tab（只读，含模块联邦项目选择器） |
| `src/pages/operation/level/components/NotificationSettingTab.vue` | 占位空壳（通知设置，未实现） |
| `src/pages/operation/level/components/UpgradeDowngradeSettingTab.vue` | 占位空壳（未实现） |

## §4 接口与数据入口索引

统一在 `src/api/operation/level.ts`，前缀 `/api/clyops`。分两类：**REST 直调**（appopsconfig-mp 自有 controller）与**流程触发**（`/mp/flow/trigger/API_*`，走 FlowGram 流程引擎）。

### 4.1 层级体系与等级配置（REST）

| 函数 | URL | 语义 |
|---|---|---|
| `tierSettingTree` | `/loyaltyProgram/tierSettingTree` | 可选层级体系树（计划→体系两级） |
| `tierSettingDetail` | `/loyaltyProgram/tierSettingDetail` | 层级体系详情（BasicInfoTab 用，含 poolSource/poolId） |
| `saveTierLevelConfig` | `/tierLevelConfig/saveConfig` | 保存等级配置（isPublish 区分草稿/发布；含删除标记） |
| `resetTierLevelConfig` | `/tierLevelConfig/resetConfig` | 重置等级配置 |
| `queryTierLevelList` | `/tierLevelConfig/queryTierLevelList` | 查询等级列表（仅正式数据；bizStatus 过滤生效/删除） |
| `queryHistoryTierLevelList` | `/tierLevelConfig/queryHistoryList` | 历史版本列表（曾发布过的版本） |
| `queryTierLevelDetail` | `/tierLevelConfig/queryDetail` | 等级配置详情（forEdit 区分编辑/查看口径） |

### 4.2 基础升降级规则（REST）

| 函数 | URL | 语义 |
|---|---|---|
| `postTierBasicRuleConfigGetByTierSetting` | `/tierBasicRuleConfig/getByTierSetting` | 查看正式规则（含 hasDraft/versionStatus/upgradeRules/retentionRules） |
| `postTierBasicRuleEdit` | `/tierBasicRuleConfig/edit` | 进入编辑模式（拉取/创建草稿） |
| `postTierBasicRuleConfigSave` | `/tierBasicRuleConfig/save` | 保存草稿 |
| `postTierBasicRuleConfigPublish` | `/tierBasicRuleConfig/publish` | 发布规则 |
| `postTierBasicRuleConfigSavePublish` | `/tierBasicRuleConfig/savePublish` | 保存并发布 |
| `postTierBasicRuleConfigResetConfig` | `/tierBasicRuleConfig/resetConfig` | 放弃修改（丢弃草稿） |
| `postTierBasicRuleHistory` | `/tierBasicRule/history` | 规则修改历史（版本号/状态/修改人/发布时间） |

### 4.3 特殊升级规则（REST）

| 函数 | URL | 语义 |
|---|---|---|
| `postTierUpgradeConfigList` | `/tierUpgradeConfig/page` | 分页查询特殊升级规则 |
| `postTierUpgradeConfigCreate` | `/tierUpgradeConfig/create` | 新建 |
| `postTierUpgradeConfigSave` | `/tierUpgradeConfig/save` | 更新（存草稿） |
| `postTierUpgradeConfigDelete` | `/tierUpgradeConfig/delete` | 删除（归档） |
| `postTierUpgradeConfigGetById` | `/tierUpgradeConfig/getById` | 查看详情 |
| `postTierUpgradeConfigEdit` | `/tierUpgradeConfig/edit` | 获取编辑详情（进入编辑态） |
| `postTierUpgradeConfigPublish` | `/tierUpgradeConfig/publish` | 上线 |
| `postTierUpgradeConfigSavePublish` | `/tierUpgradeConfig/savePublish` | 保存并发布 |
| `postTierUpgradeConfigResetConfig` | `/tierUpgradeConfig/resetConfig` | 重置（仅草稿态） |
| `postTierUpgradeConfigEnable` | `/tierUpgradeConfig/enable` | 启用/禁用 |

### 4.4 账户运营与查询（流程触发 + REST 混合）

| 函数 | URL | 类型 | 语义 |
|---|---|---|---|
| `postTierSettingList` | `/mp/flow/trigger/API_tier_setting_list` | 流程 | 层级体系下拉（当前页面未见消费，可能供他处/预留【低置信度】） |
| `postTierLevelList` | `/mp/flow/trigger/API_tier_level_list` | 流程 | 等级下拉（账户筛选、调级目标选择） |
| `postTierAccountPage` | `/mp/flow/trigger/API_tier_account_page` | 流程 | 分页查询层级账户（支持 `?output=excel` GET 导出） |
| `postTierAccountFreeze` | `/mp/flow/trigger/API_tier_account_freeze` | 流程 | 冻结账户 |
| `postTierAccountUnfreeze` | `/mp/flow/trigger/API_tier_account_unfreeze` | 流程 | 解冻账户 |
| `postTierAccountGradeChange` | `/mp/flow/trigger/API_tier_account_grade_change` | 流程 | 手动调整等级（等级/到期时间/两者） |
| `postTierAccountTlcHistoryPage` | `/mp/flow/trigger/API_tier_account_tlc_history_page` | 流程 | 分页查询等级变更记录（`returnOrg:true` 手动解包 `res.d`；支持 GET excel 导出） |
| `postTierSettingConfigQuery` | `/mp/flow/trigger/API_tier_setting_config_query` | 流程 | 层级体系运营配置（业务动作 freeze/unfreeze/adjust 启用状态） |
| `postTierRetentionProgressPage` | `/tierRetentionProgress/page` | REST | 分页查询保级/降级进度（`returnOrg:true`） |
| `postTierRetentionProgressExport` | `/tierRetentionProgress/page?output=excel` | REST | 导出进度列表（blob 流） |

## §5 数据模型与状态机（前端视角）

### 5.1 等级数据形状（edit.vue · LevelTableItem / queryTierLevelDetail 响应）

```
{ tierLevelConfigs: [{ levelId, tlcCardLevel, tlcTitleMap, tlcIsDefault(0/1), tlcPhoto, creator, updator, createTime, updateTime }],
  tbcAutoUpgrade, tbcAutoDegrade, versionNo, versionStatus, updateTime, updator }
```

保存提交（buildSaveParams）：`{ progId, tierSettingId, versionNo, tbcAutoUpgrade, tbcAutoDegrade, isPublish, tierLevelConfigs:[{ levelID, tlcCardLevel(=index+1), tlcTitle, tlcTitleMap, tlcIsDefault, tlcPhoto, del }] }`。

### 5.2 规则条件 DSL（levelRule/retainRule exportParam 产出）

```
tucAction: { filters: [ { operator: 'and', rules: [ { name: '升级规则'|'保级规则', rule: [
  { sortNo, condition: { operator: 'and'|'or', conditions: [{ fqn, dataType, operator, values, (name/path/outputParam/targets) }] },
    actions: [{ field: 'source'|'target'|'sortNo', value }] } ] } ] ] }
tucExpireTimeDsl: [ { sortNo, vecExpireTimeDsl: { mode: 'RELATIVE'|'PERMANENT_EFFECT', type: 1, defines } } ]
```

保级规则额外字段：`currentLevelId/currentCardLevel/currentLevelTitle`、`downgradeType`、（DIRECT_DOWNGRADE 时）`downgradeTargetLevelId/CardLevel/Title` + `downgradeExpireTimeDsl`、`retentionExpireTimeDsl`。条件 DSL 由 `groupFilterItem.exportfilter()` 产出（`{operator, conditions:[{fqn, dataType, operator, values}]}`，subjectType=3 的接口型指标附 name/path/outputParam/targets），时间 DSL 由 `components/dateTime` 产出——**改这两个公共组件的输出结构等于改前后端契约**。

### 5.3 状态机（前端可见）

- 规则草稿：草稿(0) → 已上线(1)（发布失败/审核态为流转中间态）；上线后不可再编辑（edit 按钮 by versionStatus==0 的重置同理）。
- 账户状态：ENABLED ⇄ FROZEN（冻解互逆）；CANCELLED/UNACTIVATED 为终态/前置态，不可操作。
- hasDraft：体系维度单例草稿，「设置」↔「继续编辑」。

## §6 隐性约束与陷阱

1. **规则条件 DSL 是前后端硬契约，由公共组件产出**：条件 `{operator,conditions:[{fqn,dataType,operator,values}]}` 由 `src/components/groupFilter/groupFilterItem.vue · exportfilter()` 生成，时间 `{mode,type,defines}` 由 `src/components/dateTime/index.vue` 生成；后端规则引擎（JVS）按此结构解析（后端 KB：COMMON_DSL_SPECIFICATION）。改 groupFilter/dateTime 的输出形状会同时破坏层级规则、数值账户、权益等多个域的配置保存——动它们前先全局搜 `exportfilter` 消费方。
2. **等级定位身份是 levelId 不是序位（后端裁定，前端保存时正在踩线）**：后端「禁止用序位定位目标等级」（mc-mdcrm `docs/design/TIER_LEVEL_IDENTITY_RANK_VS_ID.md`——中间插卡级会导致序位重排、按序位定位指错等级）。前端 `edit.vue · buildSaveParams` 提交的 actions 仍以 `value: levelId` 存等级身份（正确），但**列表顺序即序位语义**：`tlcCardLevel = index + 1` 完全由行序推导，插入行（insertRowAbove/insertRowBelow）会静默重排后续所有等级的序位。前端任何「按 Level 数字定位等级」的新代码都违规——必须经 levelId。注意特殊规则 DSL `actions.source/target` 存的是 levelId（后端文档确认），但后端也提示基础升级 DSL 内部仍有存序位的遗留面，前端不要把 `tlcCardLevel` 当稳定身份用。
3. **basicRuleEdit 双 Tab 参数收集时机**：`basicRuleEdit.vue · tabClick` 在切换 Tab 前收集当前 Tab 所有等级组件的 exportParam；若不经过 tabClick 直接保存（理论上保存按钮始终在页面顶部），`upgradeRuleParam`/`retentionRuleParam` 中未访问过的 Tab 用的是加载草稿时的原始值。修改收集逻辑时必须保持「切 Tab 先收集」的时序，否则用户在 A Tab 的修改在 B Tab 保存时丢失。另外组件 refs 挂在对象里（`levelRuleRefs['setLevelRuleRef'+i]`），依赖 v-for 渲染完成后才可 export，删行/加行后索引会变。
4. **globalStore 缓存是页面间共享的**：`stores/index.ts · getQueryTierLevelList` 按参数拼 key 缓存（且**强制过滤 `bizStatus==1`**），`setLoyaltyProgramTierSettingTree` 有值即短路。后果：①在 `edit.vue` 新增/插行保存发布后，其他已加载页面（规则编辑页的等级下拉）仍拿旧缓存，需刷新或清缓存；②`getSubjectProperty` 的 `propertyLoadParam` 防重入是模块级单变量，并发调用不同参数会互相吞；③规则编辑页新发布的等级出现在缓存 key 之外时不会自动失效。改等级后调试规则页若等级列表不对，先怀疑缓存。
5. **触发时机切换会清空下游配置**：`ruleConfig/ruleTiming.vue · changeTrigger` 弹确认后 emit `change-trigger({clear:true})`，`ruleConfig/index.vue · changeTrigger` 直接把 `propInfo.tucCondition`/`tucAction`/`tucExpireTimeDsl` 置 null——编辑既有规则时换时机等于放弃全部已配内容，且这是**直接改 props 对象属性**（非响应式规范用法，但被有意用作清空手段）。规则校验 `tucBusinessTriggerId` 必填，无可用时机会报「触发时机不能为空」——**该报错的真实含义是「该忠诚度计划下没有绑定任何可用于升级规则的触发时机」（`getTriggerInfoByAccount` 返回空列表即触发，add/edit 页打开时即弹，2026-09-23 线上实测归因确认），不是用户漏填必填项**；排查该报错先到忠诚度计划配置层核对时机绑定数据，时机配好后页面自动恢复。文案已优化（2026-09-23，commit d762b2b）；补充（2026-10-13）：同一会话内先查为空→配好后回到本页仍报错的缓存特例已修复——`getTriggerInfoByAccountList` 空结果不再写缓存，详见数值账户域 KB §10。原误导性「触发时机不能为空！」在层级/数值账户/权益三域规则配置页统一改为引导文案「当前忠诚度计划暂未配置可用的触发时机，请先在忠诚度计划的时机配置中添加后再试」。
6. **响应解包双模式**：默认 `request.ts` 拦截器解包到 `res.d`（成功判断 `res.d.bizCode===1`）；`returnOrg:true` 时返回原始 `{m,e,d}` 由页面手动解 `res.d`（changelist/retentionprogress 的流程接口、blob 导出用）。`enableStatus` 语义反转（0=启用 1=禁用）与 `versionStatus=42`（LevelSettingTab 的草稿标记）都是**裸数字魔法值**，新代码必须复用现有映射，禁止再散写。
7. **导出两条路径不通用**：账户列表/变更记录用 `window.open` GET 拼 query（接口为流程 GET + output=excel）；保级进度用 POST blob（REST 接口收 POST，返回流 + JSON 错误兜底）。给新查询加导出前先确认后端接口形态，不能照抄另一条路径。
8. **业务动作开关与权限点双闸门**：`customlist.vue · loadProgramConfigOptions`（`API_tier_setting_config_query` 返回 actionList）控制 freeze/unfreeze/adjust 按钮显隐，与 `checkPermission`（如 `API_tier_account_freeze`）是两道独立闸门；后端开关关闭而权限点存在时按钮不显示——排查「按钮不见了」先查 actionList，再查权限码。
9. **`levelID` 键名契约错位已修复（2026-09-17）**：后端 DTO 于 2026-05-14 把字段从 `levelID` 改名为 `levelId`，前端 `edit.vue · buildSaveParams` 多年未被同步，导致保存时后端把全部已存在等级视为新增——每次保存都重新建行、删除不生效、规则引用校验失效。已改为 `levelId`。同时新增交互强约束（产品 2026-09-17 定）：不允许删除最后一个层级（最后一条行delete按钮直接拒绝）；删除默认等级时自动把默认标记转移给剩余第一个等级；「是否默认」行选中时自动清除其他行的默认标记（最多一个）；新增/插行后若无默认等级自动把第一条置为默认。与后端 `TierLevelConfigService.validateTierLevels` 的三条硬校验（非删除等级 ≥1、默认等级恰好一个、删默认需先转移）一致。
10. **保级/降级进度等级筛选键名错位已修复（2026-10-09，commit a4908e2）**：「当前等级」「到期后等级」下拉原本绑 `TlcCardLevel` 序位、且请求体键名 `tlcCardLevel`/`afterExpireLevel` 是前端自造键（后端 `TierRetentionProgressPageRequest` 契约从未有过这两个字段），Jackson 静默吞掉 → 选了等级筛选仍返回全部数据，测试通过接口轨迹（`current_tlc_id` 列）才暴露。已改为：下拉 `:value` 绑 `item.tlcId`，表单/查询/导出请求体键统一 `currentTlcId`/`expectedTlcId`。教训：新增筛选字段必须先对照后端请求 DTO 逐字段核对，「下拉能选、请求能发」不代表契约对齐——未知键不会报错只会静默失效。
11. **通知设置与升降级联动目前是空壳**：`NotificationSettingTab.vue`/`UpgradeDowngradeSettingTab.vue` 均为占位模板（无内容、无接口调用），setting.vue 实际只挂了层级设置与体系基本信息两个 Tab。升降级开关（tbcAutoUpgrade/tbcAutoDegrade）在 edit.vue 可改、LevelSettingTab 只读展示；后端保降级到期执行依赖该开关 + 保级规则（后端 KB：保降级进度架构设计）。**不要误以为通知设置已实现**。

## §7 验证路径

1. **启动**：`npm run dev`（Vite，端口 8888）。依赖公司私仓 `repo.mallcoo.cn`——本机无私仓凭据时 `npm install` 返回 401，需在 VPN/内网环境或有凭据时安装（见仓库 AGENTS.md）。
2. **页面流验证**（需登录态 + 后端 appopsconfig-mp 8085 可达）：
   - `/operation/level/setting`：选体系 → 等级列表加载、开关回显；「去修改」→ edit 页插行/删行/上传卡样 → 保存并发布 → 返回列表核对序位重排与「已删除」Tab。
   - `/operation/level/rule/list`：基础规则 Tab 查看只渲染；「设置」→ basicRuleEdit 配一条升级阶梯（指标+条件+相对有效期）→ 切到保级 Tab 配降级目标 → 保存并发布 → 返回查看回显。
   - 特殊规则 Tab：新建规则（四件套）→ 保存草稿 → 上线 → 列表启停。
   - `/operation/level/customlist`：查询/手动调级（填原因）/冻结解冻；操作列按钮受动作开关影响。
   - `/operation/level/changelist`、`/operation/level/retentionprogress`：筛选查询、进度弹窗指标计算、Excel 导出。
3. **构建门禁**：`npm run build`（`vue-tsc` + vite build）——TS strict 下改动 level 域文件后必须过全量类型检查。
4. 数据侧断言（若需）：后端流程接口的落库核对参照 mc-mdcrm KB 的写库验收约定（禁止只认 HTTP 成功）。

## §8 关联文档

- `docs/VALUE_ACCOUNT_OPERATION_KNOWLEDGE_BASE.md`（如有）——数值账户运营：同构的 accountTree/规则四件套/groupFilter 消费方。
- `docs/EQUITY_OPERATION_KNOWLEDGE_BASE.md`（如有）——权益运营。
- `docs/CUSTOMER_OPERATION_KNOWLEDGE_BASE.md`（如有）——客户运营（accountOwnerTid 的来源域）。
- `docs/LOYALTY_PROGRAM_KNOWLEDGE_BASE.md`（如有）——忠诚度计划配置层（配置层与运营层边界、LevelSystemTab）。
- `docs/COMMON_COMPONENTS_GUIDE.md`（如有）——groupFilter/dateTime/el-input-i18n 公共组件契约。
- `docs/REQUEST_AUTH_GUIDE.md`（如有）——request.ts 解包/权限/模块联邦机制。
- 后端（只读交叉参考，mc-mdcrm 仓库）：`mc-application-cly/docs/TIER_KNOWLEDGE_BASE.md`（升降级规则、保降级架构、entryPass 排查）；`mc-application-cly/docs/design/TIER_LEVEL_IDENTITY_RANK_VS_ID.md`（等级身份 vs 序位裁定）；`mc-application-cly/docs/COMMON_DSL_SPECIFICATION.md`（条件/时间 DSL 规范）。

## §9 置信度分层

- **高（直接读码验证）**：§2 全部流程、§4 接口清单、§5 数据形状、§6.1/6.3/6.4/6.5/6.6/6.7/6.8（均有代码证据）。
- **中**：§6.2（levelId vs 序位的前端行为已验证，但「基础升级 DSL 内部仍存序位」是后端文档转述，前端无法独立验证）；§2.6 中 versionStatus=42 的业务语义（代码只判等，无注释）。
- **低【低置信度】**：`postTierSettingList` 的消费方（全仓未搜到页面使用，推测为他处预留或历史遗留）；§8 中标注「如有」的关联文档实际文件名（本任务不允许读其他 KB 确认，实际落盘时需按仓库真实文件名修正）。
- **缺少用户经验输入**：本域无用户访谈/踩坑记录，§9 无法列「用户确认的坑」；§6 全部来自代码静态分析，未经运行时复现验证。

---
*生成：doc-init 深写 Worker（层级账户运营域）· 基于代码静态分析（develop 分支）· 未修改 AGENTS.md 及其他文件*
