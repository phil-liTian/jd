# 数值账户运营 领域知识库（VALUE_ACCOUNT_OPERATION_KNOWLEDGE_BASE）

> 覆盖范围：数值账户配置（账户列表/手动调整）、账户变动查询、发放规则配置（积分发放多步配置）、数值体系值定义（到期规则/余额顺延规则）。
> 不包含：层级账户运营（`src/pages/operation/level/`）、权益运营（`src/pages/operation/equity/`）、忠诚度计划配置里的数值体系挂载 Tab（`src/pages/plan/loyalty/`）、公共组件机制（groupFilter/dateTime 见通用组件 Guide）。
> 后端术语口径以 mc-mdcrm 仓库 `mc-application-cly/docs/VALUE_ACCOUNT_KNOWLEDGE_BASE.md` 为准：**账户存量叫「余额」、操作量叫「数额」，禁止说「金额」**。

---

## §0 快速定位

| 我要做什么 | 入口 |
|---|---|
| 查/改账户列表页（筛选、冻结/解冻、导出） | `src/pages/operation/account/acustom/list.vue` |
| 手动调整（发放/扣减/冻结） | `src/pages/operation/account/acustom/adjust.vue` |
| 查/改账户变动流水、明细详情、溯源、更正发放 | `src/pages/operation/account/change/list.vue` |
| 发放规则列表（上线/禁用/删除） | `src/pages/operation/account/rule/list.vue` + `rule/grantTabs/grantTable.vue` |
| 发放规则新增/编辑（多子规则 + 积分计算多步） | `rule/add.vue` / `rule/edit.vue` → `rule/ruleConfig/index.vue` → `ruleConfig/ruleMoreRule/integral/*` |
| 过期时间默认规则（新建/编辑/列表） | `value/list.vue`（Tab 2）+ `value/add.vue` / `value/edit.vue` → `value/ruleConfig/index.vue` |
| 余额自动延期规则 | `value/list.vue`（Tab 3）+ `value/balanceAutoExtendAdd.vue` / `balanceAutoExtendEdit.vue` → `value/balanceAutoExtendRuleConfig/index.vue` |
| 业务动作规则（撤销扣减过期处理） | `value/expireTabs/bizActionRule.vue` |
| 账户基本信息（只读） | `value/expireTabs/basicinfo.vue` |
| 加接口/改接口 | `src/api/operation/account.ts`（全部走 `/api/clyops` 前缀） |

**页面 URL 规则**：路由由 `src/pages/` 目录自动生成（unplugin-vue-router），页内跳转统一用 `router.push({ path: '/operation/account/...' })` 硬编码路径 + query 传参（`accountId` / `id` / `type=view|edit` / `tab`）。

---

## §1 领域定义

### 1.1 业务概念

- **数值账户（值账户）**：按「忠诚度计划 → 数值账户体系」两级挂载的数值型账户（积分、里程、成长值等），页面顶部「账户树」级联选择器锁定当前操作的体系。同一术语页面里混用「值账户」「数值账户」两种叫法（route title 用「值账户」，按钮/提示用「数值账户」），属实现别名，不是两个概念。
- **账户四余额**：总余额（totalValue/totalBalance）、可用余额（availableValue/availableBalance）、冻结余额（frozenValue/frozenBalance）、待生效余额（pendingValue/pendingBalance）。列表页字段名后缀 `Value`，手动调整匹配接口返回后缀 `Balance`，是同一组概念的两套实现别名。
- **发放规则**：配置「用户行为触发时机 → 满足条件 → 计算积分数额」的运营规则。规则 DSL 由后端消费，前端负责把多步表单组装成 `vgcCondition.filters / ruleList[].vgrCaDsl` 结构。
- **手动调整**：运营人员对单个账户直接发放（plus）/扣减（reduce）/冻结（freeze）数额，需先「匹配账户」锁定账户主键。
- **变动流水**：账户每笔变动的记录（发放/扣减/生效/撤销/冻解/重算/过期/延期），含变动前后四个余额快照。
- **积分溯源**：发放类明细「去向追踪」、扣减类明细「来源溯源」——一笔发放后续被哪些扣减/过期/冲抵消耗（`settlementRecords`），以及本笔发放剩余可用/冻结/待生效余额。冻结/解冻明细显示「冻结积分的构成与去向」（`frozenComposition`：本笔冻结涉及哪些发放批次、各批次冻结/已解冻/仍冻结/被借扣数额，粗口径）而非空列表（2026-09-16）。
- **到期规则（过期时间默认规则）**：发放的积分未显式设置过期时间时按此默认规则过期（`vecExpireTimeDsl`：`PERMANENT_EFFECT` 永不过期 / `RELATIVE` 相对时间过期）。
- **余额顺延（余额自动延期）**：账户余额发生过期时，满足条件则按规则自动延期（`vpcPostponeTimeDsl`），实现别名叫 postpone，页面文案叫「延期」，主称谓统一叫「余额顺延」。
- **业务动作规则**：动作级行为开关配置，当前页面只配「撤销扣减」一项——撤销扣减时积分已过期的处理方式（直接过期 `DIRECT_EXPIRE` / 延长有效期 `EXTEND_VALIDITY` + 天数）。

### 1.2 前缀速查（接口字段词根）

- `vgc*`：发放规则主配置（vgcTitle / vgcCondition / vgcRuleCalculate / vgcScopeType）
- `vgr*`：发放规则子规则（vgrTitle / vgrRank / vgrCaDsl / vgrEffectiveTime）
- `vec*`：过期默认规则（vecTitle / vecCondition / vecExpireTimeDsl）
- `vpc*`：余额顺延规则（vpcTitle / vpcCondition / vpcPostponeTimeDsl）
- `*Map` 后缀：多语言字段（`{zh_CN, zh_HK, en_US}`），读取用 `getLocalesKey()`，组件用 `el-input-i18n`

---

## §1.5 架构概览

```mermaid
flowchart LR
    subgraph 页面层 src/pages/operation/account/
        index[index.vue 空壳跳转]
        accountTree[components/accountTree.vue 账户树级联]
        subgraph 账户与流水
            acustomList[acustom/list.vue 值账户列表]
            acustomAdjust[acustom/adjust.vue 手动调整]
            changeList[change/list.vue 变动明细]
        end
        subgraph 发放规则 rule/
            ruleList[list.vue 规则列表]
            grantTable[grantTabs/grantTable.vue 规则表格]
            ruleAddEdit[add.vue / edit.vue]
            ruleConfig[ruleConfig/index.vue 规则配置容器]
            ruleBasic[ruleBasic.vue 基本信息]
            ruleTiming[ruleTiming.vue 触发时机+适用项目]
            ruleFilter[ruleFilter.vue 全局条件]
            ruleMoreRule[ruleMoreRule/index.vue 多子规则]
            integral[integral/* 积分计算多步]
        end
        subgraph 值定义 value/
            valueList[list.vue 四 Tab 容器]
            bizActionRule[expireTabs/bizActionRule.vue 动作规则]
            expireTable[expireTabs/expireTable.vue 到期规则表]
            balanceAutoExtendTable[expireTabs/balanceAutoExtendTable.vue 顺延规则表]
            basicinfo[expireTabs/basicinfo.vue 基本信息]
            valueAddEdit[add.vue / edit.vue]
            valueRuleConfig[ruleConfig/* 到期规则配置]
            balanceRuleConfig[balanceAutoExtendRuleConfig/* 顺延规则配置]
        end
    end
    subgraph 状态层
        stores[src/stores/index.ts global store]
    end
    subgraph API层
        apiFile[src/api/operation/account.ts]
    end
    subgraph 后端
        clyops[/api/clyops appopsconfig-mp 8085/]
        flowTrigger[/mp/flow/trigger/API_* 流程触发口 appops/]
    end

    accountTree -->|loyaltyProgramValueAccountTree 缓存| stores
    acustomList & acustomAdjust & changeList --> accountTree
    ruleList --> grantTable --> accountTree
    ruleAddEdit --> ruleConfig
    ruleConfig --> ruleBasic & ruleTiming & ruleFilter & ruleMoreRule
    ruleMoreRule --> integral
    valueList --> bizActionRule & expireTable & balanceAutoExtendTable & basicinfo
    valueList --> accountTree
    valueAddEdit --> valueRuleConfig
    balanceAutoExtendTable -.新建/编辑.-> balanceRuleConfig
    页面层 --> apiFile
    stores --> apiFile
    apiFile --> clyops
    apiFile --> flowTrigger
```

关键分层事实：
- 账户树（`components/accountTree.vue`）是所有列表页的公共头部，通过 `emit('change-account', {...账户, progId})` 向下传上下文；各页自己再从 store 树里反查父级（忠诚度计划 ID），见 `acustom/list.vue · changeAccount`。
- 发放规则与到期/顺延规则共用「ruleBasic + ruleFilter + ruleTime」三件套结构，但目录各自独立、代码是复制粘贴关系（跨文件复制粘贴技术债之一），不是共享组件。
- 积分计算（integral）是全仓提交最热的目录之一（42 次提交），承担规则 DSL 组装的核心逻辑。

---

## §2 核心流程

### 2.1 发放规则配置多步流程（ruleMoreRule / integral）

发起：`rule/grantTabs/grantTable.vue · addRule` → 跳 `/operation/account/rule/add?accountId=<体系ID>`。

1. **选账户**：`rule/add.vue` 挂 `accountTree`，选中后以 `:key="checkAccount.id"` 强制重建 `ruleConfig/index.vue`。
2. **ruleBasic**：规则名称（多语言 `el-input-i18n`）+ 生效时间（必填）+ 失效时间 + 描述。生效/失效用 `@/components/dateTime` 组件（`ruleConfig/ruleBasic.vue · exportParam` 里校验失效不早于生效）。
3. **ruleTiming**：选触发时机（单时机）+ 适用项目（`vgcScopeType`：1=项目选择 / 3=应用于全部；项目选择器是微前端远程组件 `remoteApp/JDProjectSelector`，确认回调取 `x.businessId`）。**切换时机会弹确认并清空下方条件与子规则**（`ruleTiming.vue · changeTrigger` → `ruleConfig/index.vue · changeTrigger` 里 `clear: true` 置空 `vgcCondition`/`ruleList`）。
4. **时机联动加载主体特征**：`ruleConfig/index.vue · initClyMateSubjectProperty` 依次调 store 的 `getTriggerInfoByAccountList`（时机列表）与 `getSubjectProperty`（该计划+时机的主体特征字段 `propertyFields`），`loadProperty` 置 true 后才渲染 ruleFilter / ruleMoreRule，且以 `:key="triggerId"` 随时机切换重建。
5. **ruleFilter（全局适用条件）**：groupFilter 组件产出 filters 数组，先满足才进子规则判断。
6. **ruleMoreRule（多子规则）**：左侧子规则列表（增/删/切换），头部选「多子规则计算逻辑」`vgcRuleCalculate`（1=按优先级 / 2=取最大值 / 3=取最小值）。**切换子规则前会把当前编辑中的子规则参数（`getSelectParam` 采集）回写到列表项**，再 `ruleKey++` 重建右侧表单——切换即保存草稿态数据。每个子规则 = 名称 + 权重（vgrRank）+ morerulefilter（子规则条件）+ integral（积分计算）+ ruleTime（积分有效期 vgrEffectiveTime/vgrExpireTime DSL）。
7. **integral 积分计算（`ruleMoreRule/integral/index.vue`）三模式**：
   - **兑换比例必填且大于 0（2026-09-15 测试反馈修复）**：简单模式「每 X 元 = Y 积分」与阶梯分组模式的金额（numerator）、积分（denominator）都必须为大于 0 的数值——为 0 无业务意义且金额为 0 会使比例公式除零。前端在 `integral/index.vue`、`step2.vue` 的保存出口拦截（中文提示「基础兑换比例的金额/积分必须为大于 0 的数值！」），后端 `ValueGrantConfigService` 保存入口同步拒绝（防直调绕过）。
   - **积分倍率与固定值模式必填且大于 0（2026-09-15 横查修复）**：`step3.vue` 倍率必须 >0（负倍率会产生负积分，零倍率会被默默丢弃且报错文案误导，已改为校验失败明确弹错）；`integral.vue` 固定值模式发放积分数额必须 >0（空输入会被钝成 0）；后端 `ValueGrantConfigService` 同步校验 RATIO 模式 ratio 与 FIXED 模式基数。
   - **比例计算模式（pointCalcType=1）**：三步——①选基数数值字段 `baseFqn`（仅 fieldType 3/4/5/6/11 即整型/长整/浮点/双精度/Decimal 的特征字段）；②基础兑换比例（简单模式「每 X 元 = Y 积分」，或阶梯分组模式 `step2.vue`——按指标分组配多档比例，复用 groupFilterItem）；③积分倍率 `step3.vue`（满足条件叠加 ratio 倍率，groupFilterItem 产条件）。产出 `rules: [积分倍率rule, 兑换比例rule]` + `expressions`（2026-09-14 修复后公式：比例 `INTNUM(DIVIDE(CONVERTDOUBLE(<baseFqn>),CONVERTINT(numerator)))`、结果 `rate * denominator * ratio`；numerator=每 X 元，denominator=Y 积分）。
   - **函数计算模式（pointCalcType=2）**：`integral.vue` 的 formula 公式编辑器（函数字典 `integral/common.ts · funcOpts`：ABS/CEIL/FLOOR/LOG/POW），产出单一 calculation 表达式，`baseFqn` 固定 `'1'`。
   - **固定值（pointCalcType=3）**：直接给定数额。
8. **组装提交**（`ruleConfig/index.vue · getRuleParams`）：accountParam（progId/progNo/accountSettingId）+ basicParam + timingParam + `vgcCondition: { filters }` + `ruleList` + `vgcRuleCalculate`，按 `route.query.id` 有无走 create（保存草稿）/ save（更新）双分支，或 savePublish（保存并发布，红色按钮）。
9. **列表操作**：草稿态（versionStatus=0）可「上线」（publish）；已上线可禁用/启用（enableStatus 0=启用 1=禁用，注意 0/1 语义与直觉相反）；删除直接调 delete。

### 2.2 账户变动查询流程

1. `change/list.vue` 挂账户树；从 `acustom/list.vue · handleViewDetail` 跳入时带 `vaAccountDbId`（账户主键，**进入时的初始锁定**，2026-10-19 修复：此前是永久隐藏固定过滤条件，清空筛选后按其他条件查询被 `account_id` 限定永远搜不到结果）+ `accountTid`（首查回填筛选框，仅首次生效 `queryInitialized`）。锁定解除时机：`searchForm.accountTid` 偏离 URL 进入值 / 切换体系 / 点重置（`lockedAccountId` ref，单向解除不恢复）。
2. 筛选：账户三 ID / 项目（`API_business_scope_project_list`，mode=`VALUE_ACCOUNT`）/ 业务动作 / 状态 / 变动方式（API/RULE/MANUAL，后端枚举 ChangeMethodEnum 三值：API=外部接口、RULE=规则计算、MANUAL=后台手动调整积分流程专用打标）/ 变更发生时间段。
3. `fetchList` 调 `API_va_account_txn_history_page`（该请求 `returnOrg: true`，页面手工解 `res.d.bizCode`）。
4. **详情弹窗双 Tab**：
   - 「变更详情」：基本信息 / 账户变动（变动前后四余额快照）/ 业务与规则（触发时机、触发规则ID、关联订单号）。**仅 `transType=ISSUE`（发放）显示「更正」链接**。
   - 「追溯信息」：`API_value_bonus_tracing`（transId=明细id）→ 表1 `changeRecords`（明细变更记录）+ 表2 `settlementRecords`（积分溯源）。发放类动作（ISSUE/EFFECTIVE/REVOKE_ISSUE/RECALC）显示「去向追踪」+ 剩余三余额；扣减类（DEDUCT/REVOKE_DEDUCT）显示「来源溯源」；冻结类（FREEZE/UNFREEZE）不显示表2，改为显示表3「冻结积分的构成与去向」（`frozenComposition` 构成行 + 标题右侧四个汇总 frozenTotal/frozenUnfrozenTotal/frozenRemainTotal/frozenOffsetTotal；构成表列：来源发放变更记录ID/业务类型/时间、冻结数额、已解冻数额——「仍冻结数额/关联批次被借扣数额/状态」三列 2026-09-16 按测试反馈从页面下线，字段仍在响应中，需恢复加列即可，2026-09-16）；其余动作不显示表2。
5. **更正发放明细**（`handleSubmitChangeIssue`）：三项可选变更（发放值 transAmount / 生效时间 effectiveTime / 失效时间 expireTime，勾选式），至少勾一项，更正备注必填，失效时间必须晚于生效时间；**原批次当前生效时间已早于当前时间时禁止修改生效时间（2026-09-21 口径，取代 09-16 版“新选时间不能为过去”）**：勾选框禁用+灰字提示「生效时间已过，不可修改」，提交时同口径兜底拦截（与后端 240807 一致）；待生效未到点时可任意修改日期（含改到过去 = 立即生效），不再禁选过去日期**；**勾选了变更项必须填变更后值（2026-09-16）**：勾「变更发放值」未填值 / 勾时间项被清空时提交拦截提示「请填写变更后的发放值（生效/失效时间）」（此前直接放行，被后端参数校验以内部字段名兜底报错）；未勾「变更发放值」不传 transAmount，后端契约同步放宽为「保持原发放值」（2026-09-16 mc-mdcrm 侧，三项全空才返回 240808）；调 `API_va_recalculate_update`（originalTransId=原明细id）。**已知缺口**：更正提交失败（响应 d.bizCode≠1）仅在 console 打印，弹窗不关闭也无用户提示（2026-09-16 浏览器验收实测，存量行为未修）。
6. 导出：复用列表接口 `?output=excel` + `window.open` 直开。

### 2.3 手动调整流程

1. `acustom/list.vue` 顶部「手动调整」按钮（仅 `actionList` 含 plus/reduce/freeze 任一启用的动作时显示，`API_va_setting_config_query` 控制）跳 `adjust?progId&vaSettingId`。
2. `adjust.vue`：输入账户ID/OwnerID/OwnerTid 任一 → 「匹配账户」`API_va_account_match` 回显账户四余额与状态 → 填操作类型（下拉按启用动作过滤）/ 调整值（正整数）/ 变更业务类型（MANUAL_ADJUST/ACTIVITY/SYSTEM）/ 发放时间 / 所属项目（必填，`API_business_scope_project_list`）→ 提交 `API_va_account_manual_adjust`（带 `vaAccountDbId`=匹配到的主键）。
3. 未匹配账户时提交按钮前置拦截（`handleSubmit` 先查 `matchedAccount`）。

### 2.4 到期规则 / 余额顺延规则流程（同构）

列表（`value/list.vue` Tab2/Tab3）→ 新建/编辑跳独立页面（`value/add.vue`、`edit.vue` 或 `balanceAutoExtendAdd/Edit.vue`，query 带 `accountId`/`id`/`type`）→ 三件套 ruleBasic + ruleFilter + ruleTime（此处 ruleTime 产出的是 `vecExpireTimeDsl` / `vpcPostponeTimeDsl` 本身：`PERMANENT_EFFECT` 或 `RELATIVE` + defines）→ 保存草稿 / 保存并发布 / 重置（仅草稿态可重置，`versionStatus != 0` 时禁用）。edit 页按 `type=edit` 走 `postValueExpireConfigEdit`（取可编辑数据），`type=view` 走 `getById`。

---

## §3 实体关系

- **忠诚度计划 1—N 数值账户体系**：账户树两级（`loyaltyProgram/valueAccountTree` 返回父=计划、children=体系；store 过滤 `x.children.length` 为 0 的计划）。
- **数值账户体系 1—N 发放规则**（`valueGrantConfig/*`，请求都带 `accountSettingId`+`progId`）。
- **数值账户体系 1—N 到期规则 / 余额顺延规则**（`valueExpireConfig/*`、`valuePostponeConfig/*`，同构 CRUD：page/create/save/savePublish/publish/enable/delete/resetConfig/getById/edit）。
- **发放规则 1—N 子规则**（`ruleList[]`，每条含 vgrCaDsl DSL、权重、独立有效期）。
- **账户 1—N 变动明细**（流水主键 `id`，`vaAccountDbId` 是账户主键外键，`accountTid` 是对外账户号）。
- **变动明细 1—N 溯源记录**（`settlementRecords`，`relatedTransId` 指向被冲抵/退回的关联明细）。
- **业务动作规则**：体系级单条配置（actionCode=`revoke_deduct`），ruleConfig 字段存 JSON 字符串 `{expiredHandleType, extendDays}`。

---

## §4 接口与数据入口索引（src/api/operation/account.ts，前缀 `/api/clyops`）

### 4.1 基础元数据（appopsconfig-mp）

| 导出函数 | URL | 语义 |
|---|---|---|
| `postClyMateSubjectProperty` | `/ClyMate/getProgramSubjectProperty` | 查计划的主体特征字段（规则条件/基数字段的数据源） |
| `postClyMateSubjectPropertyComparison` | `/ClyMate/getSubjectPropertyComparison` | 查主体特征比较符 |
| `postClyMateGetMetricsParam` | `/ClyMate/getMetricsParam` | 查指标接口出入参定义 |
| `postLoyaltyProgramValueAccountTree` | `/loyaltyProgram/valueAccountTree` | 可选数值账户树（计划→体系两级） |
| `postLoyaltyProgramValueAccountSettingDetail` | `/loyaltyProgram/valueAccountSettingDetail` | 数值账户体系配置详情（基本信息 Tab） |
| `postLoyaltyProgramProgramPool` | `/loyaltyProgram/programPool` | 计划的业务池信息（取 poolId 给项目选择器） |
| `postGetTriggerInfoByAccount` | `/loyaltyTrigger/getTriggerInfoByAccount` | 按 progId+账户查可用触发时机（规则 bizRuleCode 固定 `bizrule.offl_cly.loyalty.value_account_plus`） |
| `postValueActionRuleConfigList` | `/valueActionRuleConfig/list` | 业务动作规则查询 |
| `postValueActionRuleConfigSaveOrUpdate` | `/valueActionRuleConfig/saveOrUpdate` | 业务动作规则保存（revoke_deduct 过期处理） |

### 4.2 规则配置 CRUD（三组同构：发放 grant / 到期 expire / 顺延 postpone）

| 组 | 端点前缀 | 操作集 |
|---|---|---|
| 发放规则 | `/valueGrantConfig/*` | page / create / save / delete / getById / edit / publish / savePublish / resetConfig / enable |
| 到期规则 | `/valueExpireConfig/*` | 同上十件套 |
| 余额顺延 | `/valuePostponeConfig/*` | 同上十件套（savePublish 导出名拼写为 `postValuePostponeConfigsavePublish`，小写 s 是存量拼写，勿"顺手修复"破坏调用方） |

### 4.3 流程触发口（`/mp/flow/trigger/API_*`，走 appops 流程引擎）

| 导出函数 | triggerCode | 语义 |
|---|---|---|
| `postValueAccountSettingList` | `API_va_setting_list` | 值账户下拉列表 |
| `postValueAccountPage` | `API_va_account_page` | 分页查询值账户列表（`returnOrg: true`；`?output=excel` 导出复用） |
| `postValueAccountFreeze` / `postValueAccountUnfreeze` | `API_va_account_freeze` / `API_va_account_unfreeze` | 冻结/解冻账户 |
| `postValueAccountManualAdjust` | `API_va_account_manual_adjust` | 手动调整积分（发放/扣减/冻结） |
| `postValueAccountMatch` | `API_va_account_match` | 匹配账户信息（手动调整前置） |
| `postValueAccountTnHistoryPage` | `API_va_account_txn_history_page` | 分页查询账户变更明细（`returnOrg: true`；导出复用） |
| `postValueAccountRecalculateUpdate` | `API_va_recalculate_update` | 更正发放明细（重算更新） |
| `postValueBonusTracing` | `API_value_bonus_tracing` | 积分溯源（明细变更记录 + 溯源记录 + 剩余余额） |
| `postVaSettingConfigQuery` | `API_va_setting_config_query` | 数值账户配置查询（含 actionList 动作启用状态 + accountSettingList） |
| `postBusinessScopeProjectList` | `API_business_scope_project_list` | 业务适用范围项目列表（mode: `VALUE_ACCOUNT`） |

**响应契约**：`{m, e, d: {bizCode, msg, data}}` 嵌套。默认拦截器（`src/utils/request.ts`）解包返回 `d`（`bizCode===1` 时）；`returnOrg: true` 的两个分页口返回整个信封，页面手工判 `res.d.bizCode`——**同域两种消费方式并存**，新增接口先确认走哪种。`m ∈ {1001,1002,1003}` 触发登出跳转。**注意（2026-09-04）**：returnOrg 请求拦截器不弹错，页面 else 分支必须自己 `ElMessage.error(res?.d?.msg)`，否则业务失败被静默吞成空列表——`acustom/list.vue` · `fetchList` 已补，新增 returnOrg 消费方必须同样处理。

### 4.4 global store 缓存（src/stores/index.ts）

| state / action | 缓存键 | 说明 |
|---|---|---|
| `loyaltyProgramValueAccountTree` / `setLoyaltyProgramValueAccountTree` | 有数据即返回 | 账户树；`rule/list.vue`、`value/list.vue` 的 `onBeforeMount` 会**置空重置**强制重新拉取 |
| `triggerInfoByAccountObj` / `getTriggerInfoByAccountList` | `progId+accountId+accountType+bizRuleCode` | 账户可用时机列表 |
| `subjectPropertyObj` / `getSubjectProperty` | `progId+triggerId+triggerTypeList+accountId+accountType` | 计划+时机主体特征；同时写入单例 `subjectTriggerProperty`（多页面直接引用，见 §6） |
| `programPoolObj` / `getProgramPool` | `progId`（模板串写法有 bug，见 §6） | 业务池 poolId |

---

## §5 关键代码位置

| 关注点 | 位置 |
|---|---|
| 账户树初始化 / 上次选择恢复（localStorage） | `components/accountTree.vue · initLoyaltyProgramList`（`@/utils/lastSelection` 的 `SelectionKey.VALUE_ACCOUNT`） |
| 列表筛选/导出参数组装（字段对齐后端） | `acustom/list.vue · buildListParams` |
| 手动调整动作开关 | `acustom/list.vue · loadProgramConfigOptions`、`acustom/adjust.vue · loadProgramConfigOptions`（actionList enabled→actionCode Set） |
| 变动值正负号/颜色规则 | `change/list.vue · formatChangeValue / changeValueClass`（发放/生效/撤销扣减=+绿；扣减/撤销发放=-红；冻解=黑） |
| 溯源类型字典 | `change/list.vue · traceTypeLabel`（ISSUE_OFFSET 发放冲抵、REVOKE_DEDUCT_RETURN 撤销扣减退回、FREEZE 冻结 等 13 项；正负号与颜色由 traceType 按 TRACE_CONSUME_TYPES/TRACE_RETURN_TYPES 清单判定） |
| 发放/扣减类动作判定 | `change/list.vue · isIssueLikeAction / isDeductLikeAction`（ISSUE_LIKE_ACTIONS 含 RECALC） |
| 规则 DSL 组装 | `ruleConfig/index.vue · getRuleParams`（vgcCondition.filters）+ `ruleMoreRule/index.vue · getSelectParam`（vgrCaDsl.filters[0] 的 rules/expressions） |
| 兑换公式动态生成 | `ruleMoreRule/integral/index.vue · exportParam`（`DIVIDE(CONVERTDOUBLE(baseFqn),CONVERTINT(numerator))`，result 表达式同步重生成——2026-09-14 修复时必须覆盖两条表达式，否则重存旧规则会把修复前的旧 result 公式带回去） |
| 阶梯分组比例 | `ruleMoreRule/integral/step2.vue`（groupFilterItem 产 condition + numerator/denominator actions） |
| 倍率规则 | `ruleMoreRule/integral/step3.vue · exportParam`（ratio action + conditions 过滤空值） |
| 函数计算公式字典 | `ruleMoreRule/integral/common.ts · funcOpts` |
| 版本状态字典 | `src/scripts/staticData.ts · STATUS_OPTIONS1 / STATUS_TYPES`（0草稿…7已失效） |
| 数据类型字典 | `src/scripts/staticData.ts · DATA_TYPES`（1-12：String/Boolean/Integer/Long/Float/Double/Byte/Short/DateTime/Date/Decimal/Enum；Enum 传接口转 String） |
| 过期 DSL 展示 | `expireTabs/expireTable.vue · getExpireTimeDsl`（`@/components/dateTime/datetimeJs · getShowTime`） |

---

## §6 隐性约束

1. **子规则切换即回写**：`ruleMoreRule/index.vue · selectRule` 在切换左侧子规则前，必须先用 `getSelectParam()` 把当前编辑中的子规则参数（名称/权重/DSL/有效期）回写到原列表项，再切换并 `ruleKey++` 重建表单。**漏掉回写 = 切一下子规则就丢未保存的编辑**。同理 `exportParam` 对「当前选中项」走 `getSelectParam`、其余项直接透传。任何改子规则数据流的 PR 都要保这两处。
2. **规则 DSL 契约（后端消费）**：`vgrCaDsl.filters[0]` 结构是 `{operator:'AND', filter:[...], rules:[...], expressions:[...]}`——`rules` 顺序固定 `[积分倍率rule, 兑换比例rule]`（比例模式），`expressions` 里变量名（numerator/denominator/ratio/rate/result）是后端公式引擎约定，不可改名。`baseFqn` 在函数模式固定 `'1'`、固定值模式取 integral 组件值。后端规则引擎细节见 mc-mdcrm `VALUE_ACCOUNT_KNOWLEDGE_BASE.md`（发放防重是单据/规则粒度等）。【已证实（2026-09-09）：三块还原判据——③积分倍率渲染自 `rules[0].rule`（step3）、②基础兑换比例与简单/阶梯模式还原判据读 `rules[1].rule[0]`（`integral/index.vue · init`，conditions 非空=阶梯）。**任何改写 DSL 的操作（后端转换、数据导入、验证回放）都必须保留 `rules = [积分倍率, 兑换比例]` 两块顶层结构**：2026-09-09 验证回放曾用重建 payload（两块合并为一块）覆盖共享库数据，③区块白屏、②回退为默认 1:1，从已发布 v1 的 DSL 原貌恢复才修复】【量纲已修复（2026-09-14）：之前表达式的 numerator/denominator 量纲与页面文案相反——页面「每 X 元 = Y 积分」把 X 存 numerator、Y 存 denominator，而旧公式按 `金额÷denominator × numerator` 算（每 denominator 元给 numerator 积分），10元按「每10元1积分」配好了却实发 50 分（规则 136-3 实踩：10÷1×10×0.5=50，而这个积分规则期望 10÷10×1×0.5=0.5 尚至 1）。已改公式为 `金额÷numerator × denominator × ratio`，与页面语义对齐，测试环境重放 10 元发 1 分验证通过。**存量比例模式规则带的全是旧公式，必须逐条重存发布才会生效新公式**（保存时两条表达式都重生成，无需改数值）。但注意：旧公式下已错发的积分不回滚冲账】
3. **groupFilter/dateTime 组件产出即契约**：全局条件（`ruleFilter.vue`）与子规则条件（`morerulefilter.vue`）、阶梯/倍率条件（`step2/step3.vue`）全部由 `@/components/groupFilter/*` 产出 `{fqn, dataType, operator, values, (subjectType=3 时 name/path/outputParam/targets)}` 结构；空条件行会被 `step3.vue · exportParam` 过滤（operator ∈ EMPTY/NOT_EMPTY/IS_TRUE/IS_FALSE 或 values 非空）。时间是 DSL（`mode: PERMANENT_EFFECT | RELATIVE` + defines），由 `@/components/dateTime` 产出。改这些公共组件会**同时影响层级/权益运营域**，先读通用组件 Guide。
4. **账户树缓存是单例，消费方却在 onBeforeMount 清空**：`rule/list.vue` 与 `value/list.vue` 的 `onBeforeMount` 里 `globalStore.loyaltyProgramValueAccountTree = {}` 强制 accountTree 重新拉数据（配置层新建体系后运营层要立即可见）。但 `grantTable.vue`、`expireTable.vue` 在模块顶层做了 `const accountTreeList = globalStore.loyaltyProgramValueAccountTree`（非响应式拷贝，且实际未用于渲染）——**新增依赖树数据的代码不要模仿这种顶层快照写法**。此外 `stores/index.ts · getSubjectProperty` 把结果同时写缓存键和单例 `subjectTriggerProperty`，多个页面（ruleConfig/index、ruleFilter、integral、step2/step3、morerulefilter）直接引用该单例——**时机切换的 key 是 queryCode 字符串拼接**，`accountId[1] || 0` 用的是索引取值（依赖参数顺序），`getProgramPool` 的 queryCode 是 `` `${param.progId} || 0}` ``（模板串 bug，永远不同键但恰好无害）；改 store 时这些拼接键的行为必须保持。
5. **两套余额字段名并存**：列表/流水接口用 `totalValue/availableValue/frozenValue/pendingValue`（`acustom/list.vue` 表格列、`change/list.vue` 的 afterXxx），匹配接口（`API_va_account_match`）返回 `totalBalance/availableBalance/frozenBalance/pendingBalance`（`adjust.vue · matchedAccount`）。同一概念两组词根，**新增展示时先核对该接口实际返回**，不要想当然复用另一组。
6. **enableStatus 0/1 反直觉**：规则启用状态 `enableStatus===0` 是「启用」、`1` 是「禁用」（`grantTable.vue`/`expireTable.vue` 的 tag 与按钮 v-if 均按此写）；而 `versionStatus` 才是草稿生命周期（0 草稿可上线/重置）。两个状态字段语义独立，review 时最容易看混。
7. **术语红线：余额/数额，禁止「金额」**：本域 UI 文案现存违规混用——`integral/index.vue` 兑换比例输入框单位写死「元」「每 X 元 = Y 积分」（积分基数语境），`step2.vue` 列头「积分比例（每消耗：获得）」也带「元」。后端知识库已明确「积分等数值账户值禁止称金额」。**改到这些文案时顺手改成「数额/积分」，新增文案禁止再引入「金额/元」描述数值账户值**（货币型基数字段除外——基数字段本身可能是消费金额类特征，此时说的是基数字段不是积分）。
8. **变更明细页固定过滤键名错位已修复（2026-10-09，commit b927fb9）**：从账户列表跳转 `change/list.vue`（变更明细）时固定账户条件的请求键长期发 `vaAccountDbId`，而流程 `API_va_account_txn_history_page` 消费的是 `accountId`——过滤被静默吞掉，明细页展示全体系流水（横向排查实踩：全体系 622 条 vs 该户 215 条；MP 触发口对未绑定键静默忽略）。已改为 `accountId`。教训：跳转链接带来的「固定过滤条件」与筛选表单一样属于接口契约，审这类页面必须逐键对照流程 node_mapping（value_type=2 的请求侧键集）。9. **变动值无统一千分位格式化（已知缺陷，记录勿扩大）**：`change/list.vue` 的变动值（`allowedAmount`/`transAmount`）、余额快照（`balanceAfter` 等）与 `acustom/list.vue` 的余额列均直接输出原始数值，本仓无统一千分位/精度格式化工具。大数额展示不友好，属已登记的已知缺陷；修复时应全局统一（formatter 层），不要单点手写 toLocaleString 造成第三套格式。
10. **URL 进入的账户锁定必须是可解除的初始上下文（2026-10-19，commit c81ef24）**：变更明细页曾把 URL 的 `vaAccountDbId` 当永久隐藏固定条件（模块级 const）携带在每次查询，用户清空筛选后按 OwnerID/其他账户TID 查询仍被 `account_id` 限定，与用户条件求交集返回空（实测 total=0 而库里 owner=36 实有 33 条），且界面完全不可见、重置也不清。连带两个后端语义：① `API_va_account_txn_history_page` 的 `accountId` 优先级压过 `accountTid`（后端 `resolveAccountId` 先看 accountId，传了它 accountTid 参数被忽略，输入其他账户TID 仍返回原账户流水）；② 账户主键是体系分表内自增 ID，切体系后跨体系撞号会错误过滤。已改为 `lockedAccountId` ref 初始锁定 + 三时机单向解除（账户ID筛选偏离 URL 值 / 切体系 / 重置）。教训：**跳转带入的隐藏过滤条件必须与用户可见筛选联动可解除，或干脆回填到可见筛选框由它承载**；后端多参数同义（accountId/accountTid 二选一）时前端不要同时常驻发其中一个。
9. **积分计算回显判据是 `pointCalcType` 而非 DSL 是否存在（2026-09-09 缺陷修复）**：固定值模式（3）保存时**不回写比例计算 DSL**（库中 `vgrCaDsl=''`），函数模式（2）同样可能无 DSL。`integral/index.vue · init` 曾以 `if (vgrCaDsl)` 作为是否回显的总开关，导致固定值规则重开编辑时被误显为比例模式、数值来源空白并被「请选择数值来源」校验拦截；现改为**先按存储的 `pointCalcType` 点亮模式页签**，DSL 存在才回填比例/函数细节，DSL 缺失时数值来源字段（`baseFqn`）仍单独回显。同类隐患：`integral.vue` 函数模式读公式已做 DSL 缺失防御。验证方法：自建固定值配置（接口 `valueGrantConfig/create + publish`）→ 查看页确认显示「满足条件 固定发放 N 积分」。改这段初始化逻辑时，三种模式都必须用无 DSL 的 fixture 回归一遍。

补充（2026-09-17 测试反馈修复）：`baseFqn` 字段在三种模式下**语义不同构**——比例模式存数值来源字段编码（如 `biztrigger.…:order_amount`）、函数模式固定 `'1'`、固定值模式存发放数值。比例模式规则切到「固定值」页签（或新规则 `baseFqn` 为 undefined）时，`integral.vue · init` 直接回显原值，曾把字段编码渲染进「满足条件 固定发放 X 积分」摘要文案且数字输入框显示为空；现 `init` 对 `baseFqn` 做数值钳制（非数值一律回退默认 1），合法数值不受影响。
10. **「当前忠诚度计划暂未配置可用的触发时机」报错归因（2026-09-23）**：`rule/ruleConfig/ruleTiming.vue` 初始化拉取时机列表为空时报此错——**真实含义是该计划未绑定任何可用的触发时机（`getTriggerInfoByAccount` 返回空列表），不是用户漏填必填项**；先核对忠诚度计划配置层的时机绑定数据。层级/权益域同款文案与归因（层级域 KB §6.5），三域已于 2026-09-23 统一为该引导文案（commit d762b2b）。同一提交还给发放规则页补齐了与后端契约对齐的前端校验：规则名称必填≤255、规则描述≤512、生效时间必填、触发时机未选与项目空选提交阻断（编排层 `ruleConfig/index.vue` 对 timing 块校验失败返回做空保护）、子规则名称≤255。

补充（2026-10-13 测试反馈修复）：同一页面会话内**先打开规则页查为空、再去计划侧配好时机后回到本页（SPA 不刷新），仍持续报该错误**——`getTriggerInfoByAccountList` 曾把空数组也写进 `triggerInfoByAccountObj` 缓存（空数组为真值，后续命中永不重查）；现改为**空结果不缓存**，配好时机后重进页面自动恢复，层级/权益域共享同一 store 函数同步受益。验证配方：mock `getTriggerInfoByAccount` 首返空、次返 1 条 → 规则列表页（空）→ 新建规则页（修复后有第 2 次请求且下拉拿到时机；修复前无请求仍空）。
11. **手动调整的动作开关来自配置**:操作类型下拉（发放/扣减/冻结）逐项受 `API_va_setting_config_query` 的 actionList（enabled→actionCode）控制（`adjust.vue` 模板 v-if），入口按钮在列表页也按同一数据判定。**后端动作配置禁用后前端是隐藏而非禁用**——测试「按钮为什么不见」先查该接口。同理「冻结/解冻」按钮按行状态（accountStatus）二选一显示。
12. **`/api/clyops/loyaltyProgram/programScope` 是新路径，旧 `programPool` 已 404（2026-09-09 对齐）**：后端随 business_pool→program_scope 表正名将接口改名（响应结构不变，`poolId/refPoolSource/poolScopeOption`）。前端唯一调用点是 `stores/index.ts · getProgramPool`（`src/api/operation/account.ts · postLoyaltyProgramProgramPool`），曾滞留旧路径——发放规则编辑/新建页 `ruleTiming.vue · onMounted` 的 await 链（`getTriggerInfoByAccountList → getProgramPool → init`）在该接口 404 后**整条中断，触发时机以下的所有区块白屏不渲染**。教训：后端接口路径**改名必须双向对账**；这类 await 串联初始化在任一环节 404（axios HTTP 层直接 reject）都会静默阻断后续渲染。
13. **打开编辑页本身有写库副作用（打开即建草稿）**：编辑页入口调的是 `valueGrantConfig/edit`（不是只读的 `getById`）——后端在无草稿版本时会把发布态规则复制一份建草稿版本并返回；已有草稿则原样返回。由此两个坑：①排查时**打开编辑页会改库的（新建草稿行/刷时间戳）**，“只看不动”不成立；②对比库记录归因前先核对 `creater`/`updater`——2026-09-09 验证期间曾因测试同学在同一环境同步保存规则，新出现的行一度被误判为是自己验证动作造成的污染。「查看」页（`type=view`）走 `getById`，是纯读路径，验证优先用它。
14. **发放规则规则详情接口不回多语言 Map，前端四处必须兜底（2026-10-16 一批修复）**：`valueGrantConfig/edit`/`getById` 只回 `vgcTitle/vgcDesc/vgrTitle` 单值，`*Map` 恒为 null——`ruleBasic.vue`、`ruleMoreRule/index.vue` 初始化时做「Map 为空或缺当前语言键则回落单值」的归一化；`leftnav.vue` 卡片标题按 `vgrTitle` 字符串/对象双形态读取。另三处同批修复：①`ruleTiming.vue` 时机字典为空但已存时机时，下拉补「未知时机(ID:x)」占位项避免裸渲 ID；②`accountTree.vue` URL 参数命中时判「父↔子同体折叠」必须用对象引用相等（`parent === child`），不能用 id 等值——计划与体系两张表 id 会撞号（如 progId=3/accountSettingId=3），撞号折叠成单段路径级联框回显「请选择」；③`grantTable.vue` 操作列固定 `width` 而非 `min-width`（`min-width` 组合下列表被压缩无横向滚动，固定操作列盖住右侧内容列），「最后修改」按 `updator/updateTime` 判空拼接，`accountTree` 切换体系时同步更新 `currentPlan`（否则计划ID 标签不刷新）。
15. **`vaAccountDbId` 与 `accountTid` 是两个键**：从账户列表跳变动明细带的是 DB 主键 `vaAccountDbId`（固定过滤、不可清除），`accountTid` 是对外账户号（可改的筛选条件）。手动调整提交带的 `vaAccountDbId` 来自「匹配账户」结果的 `id`。混淆两者会导致查不到数据或调整错账户——后端知识库对 tid 语义有详细说明（账户号 tid ≠ DB id）。

---

## §7 验证路径

1. **安装**：`npm install`——依赖公司私仓 `repo.mallcoo.cn`，本机无私仓凭据时 401，需 VPN/内网或凭据。
2. **本地开发**：`npm run dev`（Vite，端口 8888；DEV 模式路由守卫跳过登录校验，可直访页面）。后端连 `.env.development` 的 `VITE_API_BASE_URL` 指向的测试环境。
3. **页面流验证**（改发放规则相关必做）：
   - 账户树切换 → 列表/表格 `:key` 重建、查询参数随 progId/vaSettingId 联动；
   - 发放规则新建：选时机（确认弹窗清空联动）→ 全局条件 → 加两个子规则 → 切换子规则验证未保存内容不丢 → 比例/函数/固定值三模式各保存一次草稿 → 编辑回显（重点验证阶梯模式还原：`condition.conditions.length` 判据）→ 上线 → 列表状态刷新；
   - 手动调整：匹配账户 → 提交 → 变动明细页出现对应 ISSUE/DEDUCT/FREEZE 流水 → 溯源 Tab 有 settlementRecords；
   - 发放类明细「更正」：勾选变更项 → 提交 → 列表出现 RECALC 流水，溯源显示重算退回/代扣。
4. **构建**：`npm run build`（含 vue-tsc 类型检查；本域 `common.ts` 存在历史遗留 `store.state` 引用式写法但为字符串内代码未执行，不触发编译错误——改动该文件时注意）。类型不过可临时用 `npm run build:test` 对照定位，但交付前必须过全量 build。
5. **静态检查**：`npx eslint src`。

---

## §8 关联文档

| 文档 | 关系 |
|---|---|
| 层级账户运营 KB（`docs/` 同级，operation/level） | 同构姊妹域（树/时机/条件组件同源，对照参考） |
| 权益运营 KB（operation/equity） | 同层运营域 |
| 客户运营与 360 KB（operation/customer） | 客户侧入口，账户 Owner（客户）的上下页 |
| 忠诚度计划配置 KB（plan/loyalty） | 数值体系的创建侧（配置层）；本域消费其产出的体系/时机/特征定义 |
| 通用业务组件 Guide（`@/components/`：groupFilter / dateTime / formula） | 条件 DSL、时间 DSL、公式编辑器的实现与产出契约 |
| 请求与登录鉴权 Guide（`src/utils/request.ts`） | `{m,e,d}` 嵌套契约、returnOrg 分流、登出跳转 |
| 后端 mc-mdcrm `mc-application-cly/docs/VALUE_ACCOUNT_KNOWLEDGE_BASE.md` | 发放扣减冻解、余额/数额术语、账户号 tid 语义、发放幂等粒度（**术语口径权威源**） |
| 后端 mc-mdcrm 主体特征/指标映射 Guide（appconfig 的 SUBJECT_METRICS_MAPPING / BIZ_TRIGGER_METRICS_MAPPING） | `/ClyMate/*` 三个元数据接口背后的数据模型 |

---

## §9 置信度分层

### 高置信（读源码直接确认）
- §4 全部接口清单与 URL（逐行读自 `src/api/operation/account.ts`）
- 账户树缓存/清空机制、`getSubjectProperty` 单例与拼接键（`src/stores/index.ts`）
- 发放规则三件套 + 多子规则 + integral 三模式的组装流（`rule/ruleConfig/**` 全目录）
- 变动明细筛选/详情/溯源/更正的字段与流程（`change/list.vue` 全文）
- 手动调整的动作开关与提交流程（`acustom/adjust.vue`）
- enableStatus/versionStatus 语义、STATUS_OPTIONS1、DATA_TYPES 字典（`staticData.ts`）
- 两套余额字段名并存、变动值无千分位（表格列定义直接证据）

### 中置信
- 三组规则 CRUD「十件套」端点行为等价（读自 api 文件注释与调用方，未逐个调后端验证）
- `getProgramPool` 模板串 bug 的「恰好无害」判断（逻辑推断：键永不相等→每次真实请求，无错误结果，仅无缓存收益）
- `common.ts · transInfo/getshowname` 中 `store.state` 引用是遗留死代码（无 import、无调用方，推断自旧 Vuex 迁移 Pinia 残留）

### 低置信（标注待验证）
- §6.2 中 DSL `rules` 顺序、表达式变量名与后端公式引擎的完整契约边界（前端侧确认了产出结构，后端消费端未逐条核对；以 mc-mdcrm VALUE_ACCOUNT_KNOWLEDGE_BASE 与规则引擎 RULE_ENGINE_OVERVIEW 为准）
- `API_va_account_page` / `API_va_account_txn_history_page` 的 `?output=excel` 导出在后端的全量参数支持范围（前端透传所有筛选参数，后端是否全量支持未验证）
- 页面标题「值账户」与「数值账户」混用是否有产品层命名定稿意图（未找到命名裁定记录，按实现别名处理）

### 缺少用户经验输入
- 本域无用户确认的踩坑记录。§6.8（千分位）是代码证据层面的已知缺陷登记，非用户反馈。

<!-- 由 doc-init 深写 Worker 生成：数值账户运营域 · 基于 develop 分支源码静态阅读 · 2026-09 -->
