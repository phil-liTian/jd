# 权益运营领域知识库（EQUITY_OPERATION_KNOWLEDGE_BASE）

> 适用范围：MP 后台「运营层」权益板块（`src/pages/operation/equity/`）——权益类型配置列表、权益规则管理（额度规则 / 发放规则 / 使用规则）页面的开发、评审与排查。
> 实现别名说明：正文主称谓统一用「权益」；前端目录/路由叫 equity，后端（appopsconfig）叫 benefit，接口前缀 `/api/clyops`。首次出现处标注别名。
> 响应契约：`{m, e, d: {bizCode, msg, data}}` 嵌套，业务层判定 `bizCode === 1`。

---

## §0 快速定位表

| 我想…… | 看哪里 |
|---|---|
| 新增/编辑一个权益（卡片） | `src/pages/operation/equity/list.vue` + `components/AddEquityDialog.vue` |
| 排查权益列表为空 | `list.vue · fetchEquityList / loadTierOptions`（权益体系树 + progId/benefitId 联动） |
| 改三类规则的 Tab 结构 | `rulemanage.vue · configComponents` + `components/RuleTypeTabs.vue · menuItems` |
| 改使用规则表单 | `AddUsageRule.vue` + `AddUsageConfig/ruleBasic|ruleTrigger|ruleFilter|ruleResource.vue` |
| 改发放规则表单 | `AddDistributionRule.vue` + `AddDistributionConfig/ruleBasic|ruleTrigger|ruleFilter|ruleResource.vue` |
| 改配额规则（Owner 额度 + 授权） | `components/EquityQuotaRuleConfig.vue`（1462 行，本域最大组件） |
| 改积分兑换 / 分组折扣 | `AddUsageConfig/PointExchangeRule.vue`、`PointExchangeValue.vue`、`groupSetRule.vue`、`groupSetValue.vue` |
| 加/改接口 | `src/api/operation/equity.ts`（本域唯一 API 文件） |
| 条件 DSL 不生效 | §6.3 规则适用条件（groupFilter + store 缓存） |

---

## §1 业务概述

### 1.1 领域定位

权益运营是「运营层」（clyops）板块之一：运营人员在已交付的权益体系（后端 benefit 体系，配置层由 appconfig 维护）之上，为某个权益（benefitId）+ 忠诚度计划（progId）组合维护三类运行规则：

- **权益额度规则（quota）**：控制 Owner 主体能使用多少次权益，以及把额度授权给关联主体（如家庭成员）共享或单独使用。
- **权益发放规则（grant，页面菜单文案称「发放」，接口名 grant/发放积分）**：定义用户何时（时机触发）或周期性（定时触发）获得权益、发放什么资源（当前仅积分）。
- **权益使用规则（discount）**：定义使用权益时如何判定资格与计算优惠——资格判断 / 买单折扣 / 积分兑换规则 / 兑换值计算四种计算类型。

用户确认的两大板块口径：本域属**运营层**；权益的「定义/挂载」（配置层忠诚度计划里的权益 Tab）不在本 KB 范围。

### 1.2 页面导航结构（路由由 `src/pages/` 目录自动生成）

```
/operation/equity/list          权益类型配置（路由名 equityList）
/operation/equity/rulemanage    权益配置（路由名 ruleManage，规则三 Tab 容器）
/operation/equity/AddUsageRule        使用规则 新增/编辑/查看（query.type=add|edit|view）
/operation/equity/AddDistributionRule 发放规则 新增/编辑/查看（同上）
```

页面间跳转全靠 **route query 传参**（无 Pinia 传递）：

- `list.vue · handleManageRules` → rulemanage，携带 `tid`（benefitId）、`pid`（progId）、`pno`（progNo）、`id`（bocId，权益运营配置主表 id）、`tnm`（体系名）。
- `rulemanage.vue` 按当前 Tab 把上述参数 + `tab`（1/2/3 数字）透传给规则编辑页。
- 规则编辑页 `back()` 原样带回参数返回 rulemanage。
- 三个规则列表组件（`EquityQuotaRuleConfig` 等）通过 props 接收 `prog-id / benefit-id / boc-id / pno / tnm`。

### 1.3 架构概览

```mermaid
flowchart TD
    subgraph 列表页
        list[list.vue<br/>权益类型配置<br/>卡片列表+启用/发布]
        addEq[components/AddEquityDialog.vue<br/>新增/编辑/查看权益]
    end
    subgraph 规则容器
        rm[rulemanage.vue<br/>左侧规则类型 + 右侧动态组件]
        tabs[components/RuleTypeTabs.vue<br/>额度/发放/使用三菜单]
    end
    subgraph 三个规则Tab
        quota[components/EquityQuotaRuleConfig.vue<br/>配额规则：Owner额度+授权规则]
        dist[components/EquityDistributionRuleConfig.vue<br/>发放规则列表]
        usage[components/EquityUsageRuleConfig.vue<br/>使用规则列表]
    end
    subgraph 规则编辑页
        dur[AddDistributionRule.vue<br/>发放规则编辑]
        uur[AddUsageRule.vue<br/>使用规则编辑]
        dc[AddDistributionConfig/<br/>ruleBasic·ruleTrigger<br/>ruleFilter·ruleResource]
        uc[AddUsageConfig/<br/>ruleBasic·ruleTrigger·ruleFilter<br/>ruleResource + 积分兑换4件套]
    end
    api[api/operation/equity.ts<br/>/api/clyops 前缀<br/>4组 CRUD + 树/时机/主体]

    list -->|handleManageRules route.query| rm
    list --- addEq
    rm --- tabs
    rm -->|configComponents 动态渲染| quota & dist & usage
    dist -->|新建/编辑/查看 route.query| dur
    usage -->|新建/编辑/查看 route.query| uur
    dur --- dc
    uur --- uc
    list & addEq & quota & dist & usage & dur & uur --> api
```

关键事实：
- 列表→规则容器→规则编辑页共三级页面，全靠 query 传参；任何一环丢参数（尤其 `tid`/`pid`/`id`）下游直接空转。
- `rulemanage.vue · configComponents` 用 `shallowRef` + `<component :is>` 动态挂三个规则 Tab 组件，`:key="activeTab"` 强制切 Tab 即重挂载（组件内 onMounted 重新拉数据）。

---

## §2 核心流程

### 2.1 权益列表（权益类型配置）

多步页面流（`list.vue`）：

1. **加载权益体系树**（`loadTierOptions`）：调 `getBenefitConfigTree`（`/api/clyops/loyaltyProgram/benefitConfigTree`），得到「忠诚度计划（父）→ 权益体系（子）」两级树；过滤掉无子节点的父级；恢复上次选择（`saveLastSelection/findLastSelectedInTree`，localStorage 持久化，SelectionKey 为 `EQUITY_BENEFIT`），否则默认取第一个有效父级的第一个子级。选中后把子级 id 记为 `selectedTier`（= benefitId），父级 id 记为 `selectedProgId`（= progId）。
2. **查列表**（`fetchEquityList`）：`pageBenefitConfig`（`/benefitOpsConfig/page`），参数 `{pageIndex, pageSize, progId, benefitId, enableStatus, bocTitle, langCode}`；未选体系时直接清空列表。
3. **卡片操作**（均带 `checkPermission` 权限点）：启用/禁用开关（`enableBenefitConfig`）、编辑（先调 `editBenefitConfig` 拉草稿数据再开弹窗）、下拉菜单里删除（`deleteBenefitConfig`）/发布（`publishBenefitConfig`，仅 `versionStatus != 1` 时显示）/查看（`getBenefitConfigById`）。
4. **新增/编辑弹窗**（`AddEquityDialog.vue`）：多语言名称/副标题（ElInputI18n，zh_CN/zh_HK/en_US）、展示期限（永久=1 / 自定义时间段=2，结束时间被 `normalizeExpireTime` 强制 23:59:59）、排序权重、会员等级适用范围（仅当体系配置了分层方式时显示，见 §6.4）、图标上传、详情文本。新增提交走 `createBenefitConfig`；编辑模式按钮为 保存（`saveBenefitConfig`）/保存并发布（`savePublishBenefitConfig`）/重置（`resetBenefitConfig`）。

版本状态枚举（`list.vue · getStatusText`，规则页同样使用）：0 草稿 / 1 已发布 / 2 发布失败 / 3 待审核 / 4 审核中 / 5 审核成功 / 6 审核失败 / 7 已发布(无草稿)。

### 2.2 权益规则管理容器（rulemanage）

1. onMounted 从 `route.query` 同步 `tid/pid/pno/tnm/id`；`tab` 参数支持数字（1/2/3）或字符串 key（equity-quota/equity-distribution/equity-usage）双形式映射。
2. 左侧 `RuleTypeTabs`（`menuItems`）：权益额度规则 / 权益发放规则 / 权益使用规则；右侧动态组件接收 props。
3. 返回按钮固定 `router.push({ name: 'equityList' })`。

### 2.3 配额规则（权益额度规则，EquityQuotaRuleConfig）

单配置（非列表）模式，状态机由三个 ref 控制（`isConfigExist / isInSettingMode / isInEditMode`）：

1. **查询**（`fetchBenefitQuotaConfig`，`/benefitQuotaConfig/query`）：接口 data 为 null 表示从未配置 → 显示「设置」按钮；有配置则回显 Owner 额度（`bocPeriod` 1 统一额度 / 2 分层额度（UI disabled）/ 3 不限制；`bocPeriodType` 周期 1 年~6 永久；`bocPeriodValue` 次数）。
2. **首次设置**：`handleSubmitSetting` → `createBenefitQuotaConfig`（整包提交 `benefitQuotaConfigs` 授权数组）。
3. **已有配置编辑**：「去修改」→ 先调 `editBenefitQuotaConfig`（草稿态拉取，回填 Owner 配置 + `benefitQuotaConfigList`）→ `isInEditMode`，按钮变为 取消/重置/保存并发布（`savePublishBenefitQuotaConfig`）/保存草稿（`saveBenefitQuotaConfig`）。
4. **授权规则（额度授权）**：表格行 + 弹窗维护。关联主体下拉来自 `getBenefitSubjectList`（`/benefitConfig/subject/list`，`pageSize: 999` 拉全量），选项 label 为 `关联表名-业务语义（metaCode）`；提交字段是 `authModelRelFqn`（主体模型关系全限定名），编辑回显时用 `getMetaCodeByAuthModelRelFqn` 反查。授权模式：1 共享 Owner 额度 / 2 单独设置额度（再选 authPeriod：1 统一 / 2 分层(disabled) / 3 不限制 + 周期 + 次数）。行级启用/禁用走 `enableBenefitQuotaConfig`，删除走 `deleteBenefitQuotaConfig`。

### 2.4 发放规则（权益发放规则）

**列表**（`EquityDistributionRuleConfig.vue`）：`pageBenefitGrantConfig` 分页；筛选：时机下拉（`TriggerInfoByAccount`，`bizRuleCode: 'bizrule.offl_cly.loyalty.benefit_grant'`）、规则状态、名称；列：触发条件（grantBusinessType 1 时机触发 / 2 定时触发）、发放资源（point=积分）、生效时间、版本状态。

**新增/编辑**（`AddDistributionRule.vue`，query.type=add/edit/view）：

1. **ruleBasic**：规则名称（多语言 grantTitleMap）、生效/失效时间（dateTime 组件）；无优先级权重字段（区别于使用规则）。
2. **ruleTrigger**：双 Tab——时机触发（triggerCode 下拉，`bizRuleCode: 'bizrule.offl_cly.loyalty.benefit_grant'`）/ 定时触发（grantBusinessUnit year|month|day + grantBusinessTime 时刻）。
3. **ruleFilter**：规则适用条件（groupFilter，产出 `grantCondition.filters`）。
4. **ruleResource**：资源发放设置——资源类型下拉当前仅「积分」一项（`resourceTypeOptions`），填发放积分值（pointValue → `grantPointResourceDsl`）。**发放积分值必须 >0**（0 发放无意义、负值等于倒扣；前端 `AddDistributionConfig/ruleResource.vue` 保存出口拦截，后端 `BenefitGrantConfigService` 同步拒绝，2026-09-15 横查修复）。**父组件阻断语义（2026-09-15 修复）**：`AddDistributionRule.vue`/`AddUsageRule.vue` 的提交出口 `exportParam` 原来只拦基础信息块，资源块为空被默默跳过落库（会造成规则缺动作配置）；现改为资源块（ruleResource）校验失败同样阻断整个保存。
5. 时机切换时（`changeTrigger`）清空已配 `vgcCondition`/`ruleList` 并重拉主体属性（`globalStore.getSubjectProperty`）。
6. 提交按钮分模式：新增=提交（`createBenefitGrantConfig`）；编辑=重置（`resetBenefitGrantConfig`）/保存并发布（`savePublishBenefitGrantConfig`）/保存草稿（`saveBenefitGrantConfig`）。编辑/查看模式进入页面即调 `editBenefitGrantConfig` / `getBenefitGrantConfigById` 拉草稿。

### 2.5 使用规则（权益使用规则）

**列表**（`EquityUsageRuleConfig.vue`）：同发放列表结构，但筛选/列基于 `discountBusinessTriggerId`（`bizRuleCode: 'bizrule.offl_cly.loyalty.benefit_use'`）、`discountTitle`、`discountActionType`（规则计算类型：1 资格判断 / 2 买单折扣 / 3 积分(值账户)兑换规则 / 4 积分(值账户)兑换值计算）、`discountRank`（权重列，使用规则独有）。

**新增/编辑**（`AddUsageRule.vue` + `AddUsageConfig/`）：

1. **ruleBasic**：名称（discountTitleMap）+ **优先级权重**（discountRank，0-999）+ 生效/失效时间。
2. **ruleTrigger**：仅「选择权益使用场景」单下拉（无定时 Tab），`bizRuleCode: 'bizrule.offl_cly.loyalty.benefit_use'`。
3. **ruleFilter**：产出 `discountCondition.filters`。
4. **ruleResource**（规则计算设置）：按 `discountActionType` 四选一：
   - 1 资格判断：仅提示文案，无表单；
   - 2 买单折扣：折扣比例 % + 单笔最大优惠金额 元（→ `shopDiscountDsl`）。**折扣比例必填且为 1-100、最大优惠金额不得为负**（此前 `rules: FormRules = {}` 空校验，0/负/超 100 均可落库，2026-09-15 横查修复：前端保存出口拦截，后端 `BenefitDiscountConfigService` 同步拒绝）；
   - 3 积分(值账户)兑换规则（`PointExchangeRule.vue`）：单笔最小/最大兑换值、积分部分抵扣最小/最大比例、兑换折扣优惠（NONE/UNIFIED 统一折扣/`groupSetRule.vue` 分组折扣）；
   - 4 积分(值账户)兑换值计算（`PointExchangeValue.vue`）：FIXED 固定值 / GROUP 分组设置（`groupSetValue.vue`）/ EXPRESSION 函数计算模式（`@/components/formula` 公式编辑器）。
5. 提交链路同发放规则，接口换 `benefitDiscountConfig` 组（`createBenefitDiscountConfig` 等）。

### 2.6 三类规则统一的编辑页组装模式

`AddUsageRule.vue` 与 `AddDistributionRule.vue` 是同构的「容器-子组件」模式：

1. 容器持有 `propInfo`（编辑模式接口回填的整包数据）与四个子组件 ref。
2. 子组件各自 `watch(() => props.propInfo, {deep, immediate})` 回填表单，并 `defineExpose({ exportParam })` 导出参数。
3. 容器 `getRuleParams()` 依次调用 `ruleBasicRef.exportParam()`（返回 undefined 则整体阻断提交）→ `ruleTriggerRef.exportParam()` → `ruleFilterRef.exportParam()`（filters 数组，空则不带 `*Condition` 字段）→ `await ruleResourceRef.exportParam()`，展开合并为最终提交体。
4. 顶部按钮用 `debounce(handleClick, 500, {leading:true})` 防重复提交。

---

## §3 关键数据结构（前后端字段对照速查）

| 概念 | 使用规则（discount） | 发放规则（grant） | 配额规则（quota） |
|---|---|---|---|
| 名称 | discountTitle / discountTitleMap | grantTitle / grantTitleMap | —（单配置无名称） |
| 触发时机 | discountBusinessTriggerId | grantBusinessType(1 时机/2 定时) + grantBusinessTriggerId 或 grantBusinessUnit/Time | — |
| 适用条件 | discountCondition.filters | grantCondition.filters | — |
| 资源/计算 | discountActionType(1-4) + shopDiscountDsl / valueExchangeRuleDsl / valueExchangeValueDsl | grantResourceType('point') + grantPointResourceDsl | — |
| 额度 | — | — | bocPeriod/bocPeriodType/bocPeriodValue + benefitQuotaConfigs[].authModelRelFqn/authGrantType/authPeriod/authPeriodType/authPeriodValue |
| 优先级权重 | discountRank | —（无） | — |

- 权益卡片字段前缀 `boc*`（benefit ops config）：`bocTitle(Map)`、`bocSubTitle(Map)`、`bocTimeType`、`bocEffectiveTime/bocExpireTime`、`bocRank`、`bocIco`、`bocContent`、`bocCondition`。
- `accountInfo` 容器构造：`{ id: benefitId, parentId: progId, no: progNo }`（`AddUsageRule.vue · accountInfo`）——id 实为权益体系 ID 而非账户 ID，是历史复用数值账户页面的命名残留（见 §6.6）。

---

## §4 接口与数据入口索引

API 统一定义在 `src/api/operation/equity.ts`，前缀 `const api = '/api/clyops'`（对接 appopsconfig-mp 8085）。共四组 CRUD + 辅助接口：

**权益运营配置（benefitOpsConfig，权益卡片）**
| 函数 | URL | 语义 |
|---|---|---|
| `pageBenefitConfig` | `/benefitOpsConfig/page` | 分页查权益卡片（progId+benefitId 必传） |
| `enableBenefitConfig` | `/benefitOpsConfig/enable` | 启用/禁用权益 |
| `createBenefitConfig` | `/benefitOpsConfig/create` | 新增权益 |
| `editBenefitConfig` | `/benefitOpsConfig/edit` | 编辑模式拉草稿数据 |
| `getBenefitConfigById` | `/benefitOpsConfig/getById` | 查看详情 |
| `deleteBenefitConfig` | `/benefitOpsConfig/delete` | 删除 |
| `publishBenefitConfig` | `/benefitOpsConfig/publish` | 发布 |
| `saveBenefitConfig` | `/benefitOpsConfig/save` | 保存（编辑模式） |
| `savePublishBenefitConfig` | `/benefitOpsConfig/savePublish` | 保存并发布 |
| `resetBenefitConfig` | `/benefitOpsConfig/resetConfig` | 重置 |

**权益额度规则（benefitQuotaConfig）**：`queryBenefitQuotaConfig`（`/query`，判配置是否存在）、`pageBenefitQuotaConfig`（`/page`，授权规则分页）、`create/edit/getById/delete/enable/save/savePublish/publish/resetBenefitQuotaConfig` 同名路径 `/benefitQuotaConfig/*`。

**权益发放规则（benefitGrantConfig）**：`create/edit/getById/delete/page/publish/resetConfig/save/savePublishBenefitGrantConfig`，路径 `/benefitGrantConfig/*`。

**权益使用规则（benefitDiscountConfig）**：`create/edit/getById/delete/enable/page/publish/resetConfig/save/savePublishBenefitDiscountConfig`，路径 `/benefitDiscountConfig/*`（注意：发放/额度有 enable，使用规则 api 文件里同样导出了 `enableBenefitDiscountConfig` 但使用规则列表页未提供启用/禁用操作）。

**辅助接口**
| 函数 | URL | 语义 |
|---|---|---|
| `getBenefitConfigTree` | `/loyaltyProgram/benefitConfigTree` | 权益体系树（忠诚度计划→权益体系两级） |
| `getBenefitLayerList` | `/benefitConfig/layer/list` | 权益方案分层方式（决定「会员等级」范围是否展示） |
| `getFieldEnum` | `/ClyMate/getFieldEnum` | 字段枚举值（会员等级选项） |
| `getBenefitSubjectList` | `/benefitConfig/subject/list` | 权益方案授权主体（关联主体下拉，配置层接口） |
| `TriggerInfoByAccount` | `/loyaltyTrigger/getTriggerInfoByAccount` | 按账户(权益体系)+bizRuleCode 查可用时机 |

**间接数据依赖（经全局 store，`src/stores/index.ts`）**：`globalStore.getSubjectProperty({progId, triggerId, triggerTypeList:[1,2,3], accountId, accountType:3})` → `postClyMateSubjectProperty` 拉主体属性字段（propertyFields），供规则适用条件（groupFilter）与公式/分组组件的 `fieldsdata` 消费；结果缓存在 `subjectPropertyObj`，当前激活项 `subjectTriggerProperty`。

---

## §5 与其他域的边界

- **配置层权益定义（不在此域）**：权益体系（benefitSetting/benefitConfig）、权益挂载到忠诚度计划（plan/loyalty 的 EquityManageTab）属配置层（`/api/clyconfig`），本域只消费其产出的体系树、分层方式、授权主体三份数据。
- **数值/层级账户运营**：本域「发放积分」「积分兑换」最终影响数值账户余额，但页面不触碰账户操作；两域 KB 见 §8。
- **时机（Trigger）**：本域只通过 `TriggerInfoByAccount`（按 accountType=3 + bizRuleCode 过滤）选择时机，不维护时机本身。
- **公共组件机制**（groupFilter/formula/dateTime/ElInputI18n）见 COMMON_COMPONENTS_GUIDE（若项目暂无此 Guide，以其源码 `src/components/` 为准）【低置信度：关联文档存在性未核实】。

---

## §6 隐性约束与陷阱

1. **AddUsageConfig 与 AddDistributionConfig 的同名四件套是「复制粘贴改造」而非复用**（已 diff 证实）：`ruleBasic/ruleFilter/ruleTrigger/ruleResource.vue` 在两个目录各有一份，结构同源但字段前缀（discount* vs grant*）、表单项（使用规则多权重、发放规则触发器多定时 Tab/资源类型选择）已分叉。**改公共逻辑（如 dateTime 绑定、exportParam 阻断语义）必须两边同步改**，只改一边会出现两类规则行为漂移；长期正确方向是抽公共组件（当前项目已知技术债「跨文件复制粘贴」的一部分）。
   证据：`src/pages/operation/equity/AddUsageConfig/ruleBasic.vue · exportParam` 与 `src/pages/operation/equity/AddDistributionConfig/ruleBasic.vue · exportParam` 字段集不同；`AddDistributionConfig/ruleFilter.vue` 注释明写「权益模块使用grantCondition，账户模块使用vgcCondition」。
2. **规则适用条件 DSL 走全局共享缓存 `subjectTriggerProperty`，切时机必须重拉**：条件字段（propertyFields）按 `progId+triggerId+accountId` 缓存在 Pinia global store；容器在时机切换（`changeTrigger`）时重调 `getSubjectProperty` 并用 `:key="triggerId"` 强制重建 ruleFilter/ruleResource（`AddUsageRule.vue · changeTrigger` / `AddDistributionRule.vue · changeTrigger`）。若新增消费 propertyFields 的子组件而不接 `:key`，会拿到旧时机的字段集，条件表达式引用失效。另注意 store 的缓存 key 拼接 `accountId[1] || 0`（`src/stores/index.ts · getSubjectProperty`）取的是字符串第二位字符，属既有实现的近似去重，勿模仿勿依赖。
3. **ruleFilter 导出语义：空条件返回 `[]`，非空返回单元素数组**（`AddUsageConfig/ruleFilter.vue · exportParam`：`filters ? [filters] : []`）；容器据此决定是否带 `discountCondition/grantCondition` 字段。空字符串/空数组的区别会影响后端「无条件」判定，改导出逻辑前先确认后端对缺省 vs 空数组的解析（后端指南见 §8）。
4. **提交阻断：ruleBasic + ruleTrigger（2026-09-23 修订）**：原实现 `getRuleParams()` 仅 `basicParam` 为空时 return，两处 `ruleTrigger.vue · exportParam` 的 validate 是空转（取不到触发时机仍放行）——2026-09-23 commit d762b2b 已修：ruleTrigger 的校验失败会返回 undefined，两个容器 `getRuleParams` 对触发块返回值做空保护并中止提交。当前阻断范围：基础信息块（名称必填≤100、描述≤200、生效时间必填、失效须晚于生效）+ 触发块（时机/定时必填）；条件、资源仍为「可空放行」。新增必填块时不能只改子组件校验，需在容器 `getRuleParams` 一并加阻断，否则保存出残缺规则。
4a. **额度规则「关联主体」下拉首显「无数据」已修复（2026-10-09，commit 4bec9ad）**：`rulemanage.vue` 在自身 `onMounted` 才把路由参数注入 props，而 `EquityQuotaRuleConfig` 的 `onMounted` 早于父级执行——关联主体预载被 `if (props.benefitId)` 静默跳过，首次点开下拉显示「无数据」，再点才补加载。已改为 `watch(() => props.benefitId, immediate)` 就位即拉。教训：**子组件从父级 props 拿入参的预载逻辑，写 `onMounted` 一律会被深链/菜单两路径的挂载时序踩中，统一 `watch(immediate)`**；「无数据」第一反应不再先怀疑业务数据缺失。
5. **额度规则保存的授权周期键名错位已修复（2026-10-09，commit b927fb9）**：`EquityQuotaRuleConfig.vue · handleSubmitSetting` 新建授权规则时条目键曾用 `bocPeriod`（与顶层主体额度模式键同名的局部变量），后端嵌套 DTO 契约是 `authPeriod`——「限制周期基数」（1/2/3）静默不落库、回显回默认值；同文件 save/edit 路径用的就是 `authPeriod`。已统一为 `authPeriod`。后台网关 Jackson 对未知字段静默忽略：任何新带聚合结构的保存请求，**嵌套条目的键也必须逐项与后端嵌套 DTO 而对**，「顶层字段对、嵌套错」不会报错只会丢数据。6. **会员等级（分层）字段是条件渲染**：`AddEquityDialog.vue · showMemberLevel` 仅当 `getBenefitLayerList` 返回非空且取到 `selectedLayerFieldId` 时展示，label 动态取分层字段的 fieldDesc 多语言（`getFieldDescLabel`）。即：分层范围是否展示由**该权益体系在配置层是否定义了分层方式**决定——排查「等级选项不显示」先查 `/benefitConfig/layer/list` 返回，不是前端 bug。
6. **授权主体提交用 FQN、回显用 metaCode 双向转换**：表格存 `authModelRelFqn`，弹窗下拉 value 是 `relation.metaCode`，确认时 `confirmDialog` 正查、编辑时 `getMetaCodeByAuthModelRelFqn` 反查（`components/EquityQuotaRuleConfig.vue`）。新增字段或改下拉数据源时必须保持这条双向映射，否则编辑回显会显示原始 FQN。
7. **配额规则的显示文本被反解析回提交参数**：`EquityQuotaRuleConfig.vue` 把授权额度存成 `quotaSetting` 显示串（如 `"12次/年"`），保存时 `handleSubmitSetting/handleSaveAndPublish/handleSaveDraft` 三处各自用 `split('/')` + 正则解析回 `authPeriodValue/authPeriodType`（含中文周期映射表 永久:6/年:1/季度:2/月:3/周:4/日:5）。**改周期文案或格式必须同步三处解析**，且 `buildSaveData` 与三个保存函数存在同构逻辑四份——目前是已知技术债，漏改一处即静默丢额度值。
8. **列表页查库强依赖体系选择**：`list.vue · fetchEquityList` 在 `selectedProgId` 或 `selectedTier` 为空时直接清空数据不发请求；`loadTierOptions` 默认选中逻辑依赖树数据有效。排查「列表空白」先看体系级联是否选中、`getBenefitConfigTree` 是否 bizCode=1。
9. **`EquityRuleDialog.vue` 是死代码**：全仓库无引用（grep 仅自身文件命中），其「触发条件/发放资源」等字段是 UI 草稿遗留，不代表真实契约。评审或复用前先确认，勿据其字段写对接。
10. **使用规则的 `accountInfo` 命名是数值账户页复用残留**：`{id: benefitId, parentId: progId}`（`AddUsageRule.vue · accountInfo`），且 `accountType: 3` 表示权益维度账户——改造成新页面时勿按字面把 `accountInfo.id` 当账户号使用。
11. **「当前忠诚度计划暂未配置可用的触发时机」报错归因（2026-09-23）**：`AddUsageConfig/ruleTrigger.vue` 与 `AddDistributionConfig/ruleTrigger.vue` 在初始化拉取时机列表为空时报此错——**真实含义是该计划未绑定任何可用的触发时机（`getTriggerInfoByAccount` 返回空列表），不是用户漏填必填项**；先核对忠诚度计划配置层的时机绑定数据，配好后页面自动恢复。层级/数值账户域同款文案与归因（层级域 KB §6.5），三域已于 2026-09-23 统一为该引导文案（commit d762b2b）。补充（2026-10-13）：同一会话内先查为空→配好后回到本页仍报错的缓存特例已修复——`getTriggerInfoByAccountList` 空结果不再写缓存，详见数值账户域 KB §10。

---

## §7 验证路径（改动后如何确认）

1. **环境准备**：`npm run dev`（Vite，端口 8888）。注意 `npm install` 依赖公司私仓 `repo.mallcoo.cn`，本机无私仓凭据时 401——需 VPN/内网或有凭据时安装；当前工作区未装 node_modules 时无法本地起服务。
2. **页面流冒烟**（覆盖主链路）：
   - 权益类型配置页：体系级联默认选中 → 列表渲染 → 新增权益弹窗（多语言名称必填、展示期限切换、分层范围条件显示）→ 提交后列表刷新。
   - 「权益规则管理」→ 三 Tab 切换正常重挂载 → 配额规则 设置→提交→去修改→保存并发布 全状态机 → 发放/使用规则 新建（四子块联动，切换时机后条件/资源块重建）→ 编辑回显（重点：回显后改条件再保存）。
   - 权限：本地 DEV 跳过登录，但 `checkPermission` 权限点（BenefitType* / BenefitQuotarule* / BenefitGrantrule* / BenefitDiscountrule*）在测试环境需账号配置。
3. **后端联调**：本地直连测试环境后端（`.env.development` 的 `VITE_API_BASE_URL`），登录态依赖 `paascrm.mallcoo.cn` 统一登录。
4. **构建门禁**：`npm run build`（含 vue-tsc 类型检查）；`build:product` / `build:test` 不带类型检查，不能替代类型验证。另可 `npx eslint src`、`npm run lint:style`。
5. **写库验证**：前端只看 `bizCode===1` 不够，落库核对在后端仓库侧（后端 BENEFIT_DOMAIN_GUIDE 有分表/版本管理口径，见 §8）。

---

## §8 关联文档

| 文档 | 关系 |
|---|---|
| 后端 `mc-mdcrm/mc-application-cly/mc-cly-appopsconfig/docs/BENEFIT_DOMAIN_GUIDE.md` | 权益域后端权威源：BenefitOpsConfig 系实体、分表（分片键 benefitId）、独立版本管理、`@PartField`、发放规则仅支持 POINT 资源等约束；前端提交字段语义以它为准 |
| `docs/VALUE_ACCOUNT_*`（数值账户运营 KB） | 发放积分/积分兑换最终落数值账户；积分兑换 DSL 与值账户规则同构【低置信度：前端仓 docs/ 当前仅见 MICRO_FRONTEND_GUIDE 与 REQUEST_AUTH_GUIDE，其余 KB 文件名以 doc-init 实际产出为准】 |
| `docs/TIER_OPERATION*`（层级账户运营 KB） | 会员等级/分层语义的兄弟域【同上，待确认文件名】 |
| 忠诚度计划配置 KB（配置层） | 权益体系树、分层方式、授权主体的上游来源 |
| `docs/REQUEST_AUTH_GUIDE.md` | 请求封装、`{m,e,d}` 契约、登录鉴权机制 |
| `docs/MICRO_FRONTEND_GUIDE.md` | clyconfig 子应用与基座集成（部署路径 `/a/clyconfig`） |

---

## §9 置信度分层

**高置信（源码直读，含 diff/交叉验证）**
- 三级页面结构与 query 传参契约（list/rulemanage/AddUsageRule/AddDistributionRule 全文阅读）。
- 三类规则的字段前缀与提交链路（discount*/grant*/quota* 对照）。
- AddUsageConfig vs AddDistributionConfig 四件套为复制分叉（逐文件 diff 证实）。
- §4 全部接口清单（api/operation/equity.ts 全文）。
- §6 各条隐性约束的代码证据（文中已注 文件 · 符号名）。
- EquityRuleDialog.vue 无引用（grep 证实）。

**中置信（单点源码 + 后端指南标题推断，未逐行核后端实现）**
- `accountType: 3` 表示权益维度、`bizRuleCode` 两枚举（benefit_use/benefit_grant）区分使用/发放时机来源——前端多处一致，后端口径未逐行验证。
- 配额规则「编辑接口拉草稿」与版本管理交互细节：后端指南 §5.2 说明 BenefitOpsConfig 独立版本管理，前端 `editBenefitQuotaConfig` 拉草稿行为与之吻合。
- `enableBenefitDiscountConfig` 在使用规则页面未接线（api 导出但页面无调用）。

**低置信（标注待确认）**
- §5/§8 中前端仓其他领域 KB 文件名（VALUE_ACCOUNT/TIER_OPERATION/LOYALTY_PROGRAM/COMMON_COMPONENTS_GUIDE）——docs/ 目录当前仅有两份 Guide，其余为 doc-init 并行产出，导航回填时以实际文件为准。
- 后端对 `*Condition` 缺省 vs 空数组、`benefitQuotaConfigs` 空数组的确切解析差异（§6.3/§6.4 涉及，未到后端源码验证）。
- 用户踩坑经验：用户确认无已知踩坑记录，§9 无用户经验输入；本文全部陷阱为源码静态分析结论，未经真实故障回放验证。

---

<!-- doc-init 生成 · 权益运营域 · 2026-09 · 基线：crm.client develop 分支 / 深写 2 回合（入口页+容器+三Tab组件+双规则链+8子组件+stores+API+后端指南交叉） -->
