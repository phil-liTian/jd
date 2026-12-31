# 通用业务组件机制 Guide（COMMON_COMPONENTS_GUIDE）

## 1. 文档定位

- **机制边界**：覆盖 `src/components/` 下全部通用业务组件（条件过滤器 groupFilter、时间选择 dateTime、公式编辑 formula、分页 Pagination、上传 Upload、多语言输入 EditorI18n / ElInputI18n）+ 配套数据字典（`src/scripts/staticData.ts`、`src/components/dateTime/staticdata.ts`）+ 多语言输入双轨机制。
- **适用领域**：数值账户（发放/过期/延期规则）、层级（升降级/保级规则）、权益（分配/使用规则）、计划（忠诚度计划/客户方案）等规则配置类页面——这些组件产出的数据结构**直接对应后端规则 DSL 契约**，用错组件参数 = 后端规则静默算错。
- **不覆盖**：各业务域私有组件（`src/pages/operation/*/components/` 等域内目录，见各域 KB）；微前端远程组件（JDForm / JDTable 等，见 `MICRO_FRONTEND_GUIDE.md` 与 `.codebuddy/skills/mf-skill/`）。
- **后端契约交叉参考**（只读仓库 mc-mdcrm）：`mc-application-cly/docs/COMMON_DSL_SPECIFICATION.md`（VecConditionDTO 条件 DSL / VecExpireTimeDTO 时间 DSL 规范，含已知坑点清单）。

## 2. 机制定位

规则配置页面的统一数据流：

```
页面加载 → Pinia store getSubjectProperty()（postClyMateSubjectProperty，src/stores/index.ts · useGlobal.getSubjectProperty）
         → 主体特征 propertyFields（含 metaCode/fieldName(langMap)/fieldType/subjectType/availableComparisons）
         → <groupFilter :propertyFields=...> / <formula :fieldsdata=...> 渲染条件/公式编辑
         → 提交时 ref.exportfilter() / exportParam() 导出 DSL JSON
         → 组装进 vgcCondition / vgrEffectiveTime / vgrExpireTime 等字段随 saveOrUpdate 接口落库
         → 后端 convertDslToJvsId 写入 JVS 规则引擎执行
```

关键事实：**字段清单、数据类型、比较符全部来自后端接口**（`postClyMateSubjectProperty` 返回 `availableComparisons`），前端不内置比较符字典；前端组件只负责「按 fieldType 分发值编辑器 + 按 DSL 结构组装导出」。

## 3. 核心入口

| 组件 | 路径 | 产出数据结构 | 被哪些域使用 |
|------|------|--------------|--------------|
| groupFilter 条件过滤器 | `src/components/groupFilter/index.vue` | 条件 DSL：`{operator, filter: [{operator, conditions: [{fqn, dataType, operator, values, ...指标字段}]}]}`（对应后端 `VecConditionDTO.FiltersDTO`） | 数值账户（ruleConfig / value/ruleConfig / value/balanceAutoExtendRuleConfig）、层级（rule/ruleConfig）、权益（AddDistributionConfig / AddUsageConfig） |
| dateTime 时间选择 | `src/components/dateTime/index.vue` | 绝对时间：`"yyyy-MM-dd HH:mm:ss"` 字符串；相对时间：`defines` 数组 `[[{unit, unitValue, value, specifyTime}]]`（对应后端 `VecExpireTimeDTO` 的组成件） | 数值账户（ruleTime 生效/失效时间、value/ruleConfig）、层级、权益规则 |
| formula 公式编辑 | `src/components/formula/index.vue` | `{expression, display, valid, outputType, calcFields, usedVariableCodes}`（对应后端 `VecConditionDTO.ExpressionsDTO.calcExpression + calcFields`） | 数值账户（ruleMoreRule/integral 积分计算公式） |
| Pagination 分页 | `src/components/Pagination/index.vue` | `pagination` 事件 `{page, limit}` | 全部列表页（account/equity/level/plan 各 list） |
| Upload 上传 | `src/components/Upload/index.vue` | `change` 事件 `[{name, url, filePath, file}]` | 各表单图片/文件上传（level/plan/equity 等） |
| ElInputI18n 多语言输入 | `src/components/ElInputI18n.vue` | langMap：`{zh_CN, zh_HK, en_US}` | 计划（BasicInfoTab / AddLoyalDialog 等）、层级（BasicInfoTab）、权益、数值账户表单 |
| EditorI18n 多语言富文本 | `src/components/EditorI18n.vue` | 同上（HTML 内容） | 规则/说明类富文本字段 |
| 静态字典 | `src/scripts/staticData.ts`（DATA_TYPES / STATUS_OPTIONS1 / STATUS_TYPES） | fieldType 数值 ↔ 类型名映射 | groupFilter / formula / 各列表页 |
| 时间字典 | `src/components/dateTime/staticdata.ts` | absoluteDicts / relativeDicts / weekDicts / dayDicts / monthDicts | dateTime 组件内部 |

## 4. 核心组件详解

### 4.1 groupFilter（条件过滤器）— 产出后端条件 DSL

**组件结构**：`index.vue`（条件组层，组间「且/或」）→ `groupFilterItem.vue`（组内条件行）→ `filter/index.vue`（按 `dataType` 分发值编辑器）→ `Stringfilter.vue` / `Longfilter.vue` / `Enumfilter.vue` / `DateTimefilter.vue`。

**Props 契约**（`src/components/groupFilter/index.vue`）：

| prop | 说明 |
|------|------|
| `propFilter` | 回显数据，形如 `{filters: [{operator, filter: [...FilterDTO]}]}`（initFilter 只读 `filters[0]`） |
| `propertyFields` | 主体特征字段清单（**必须由页面预加载**，见隐性依赖） |
| `triggerId` | 时机 ID，透传给指标出入参查询 |
| `isDisabled` | 只读态 |
| `opt.hideGroupTips` | 隐藏顶部「条件组逻辑」提示条 |

**导出方式**：`defineExpose({ exportfilter })`——父组件通过 `groupFilterRef.value.exportfilter()` 取值，**不是 v-model**。返回 `null`（无条件）或：

```json
{
  "operator": "and",
  "filter": [
    {
      "operator": "and",
      "conditions": [
        { "fqn": "customer_132:ref.tid.value_account_58:field.available_balance",
          "dataType": "Decimal", "operator": "GTE", "values": ["100"] },
        { "fqn": "customer_132:ref.tid.value_account_58:field.last_consume_time",
          "dataType": "DateTime", "operator": "GT",
          "values": [{ "mode": "RELATIVE", "type": 1,
                       "defines": [[{ "unit": "day", "unitValue": -30, "value": null, "specifyTime": "00:00:00" }]] }] }
      ]
    }
  ]
}
```

调用方（如 `src/pages/operation/account/rule/ruleConfig/ruleFilter.vue` · `exportParam`）包一层：`return filters ? [filters] : []`——即后端 `vgcCondition` 是 `List<FiltersDTO>`，本组件产出的单个对象是其中一个元素。

**指标条件（subjectType == 3）**：`groupFilterItem.vue` · `changeField/addFilterRow` 调 `postClyMateGetMetricsParam`（`src/api/operation/account.ts`）拉指标出入参，展示「入参映射」UI；导出时条件额外携带 `name / path / outputParam / targets`，且 `targets` 剔除 `paramFQN`（仅界面回显用）：

```json
{ "fqn": "...:metric.xxx", "dataType": "Long", "operator": "GTE", "values": ["1"],
  "name": "<interfaceId>", "path": "<interfaceId>", "outputParam": "<响应参数名>",
  "targets": [{ "inputParam": "xxx", "inputFqn": "yyy", "inputDataType": "String" }] }
```

**值编辑器分发**（`src/components/groupFilter/filter/index.vue` · `temps`）：`DateTime→DateTimefilter`；`String→Stringfilter`；`Long/Integer/Double/Decimal→Longfilter`；`Enum→Enumfilter`。**Boolean / Byte / Short 无对应编辑器**（temps 无键，`<component :is>` 为 undefined 渲染空白）。

**IN/NIN（在集合中）值录入机制**：`Stringfilter/Longfilter/Enumfilter` 都是「逐条输入 → change 事件追加为集合项 → 以标签展示」模式。踩坑（2026-09-15 修复）：`Longfilter.vue` 曾缺失 `changeInput` 处理函数（模板引用了未定义的方法），数值型字段（订单金额/价格等 Decimal、Long、Integer、Double）选「在集合中/不在集合中」后输入的值**静默丢失、values 始终为空**，下游校验把整条条件当空过滤掉，保存时报「xxx 不能为空」（典型复现：数值账户发放规则-积分倍率设定用数值字段 + 在集合中）。修复方式与 Stringfilter 对齐补上 `changeInput`。改这四个值编辑器时，IN/NIN 分支必须实测「输入 → 出现标签 → exportfilter 带出 values」。

**比较符与值类型的取值来源**：全部来自后端。`filter.ts` · `getFilterItem` 用 `propertyFields` 中该字段的 `availableComparisons[0].code` 作默认比较符；`dataType` 由 `fieldType` 经 `fieldEnums` 映射（`Enum` 特殊——注释声明传接口改为 String，但映射表实际输出 `'Enum'`，与后端 DSL 文档 dataType 枚举一致，见「待补充」）。支持的比较符编码（由各值编辑器模板可知）：`EQ / NOT_EQUALS / GT / GTE / LT / LTE / LIKE / NOT_LIKE / IN / NIN / BETWEEN / EMPTY / NOT_EMPTY`。

**与后端 DSL 对应关系**：结构逐字段对齐 `VecConditionDTO.FiltersDTO / FilterDTO / ConditionDTO`（mc-mdcrm `mc-cly-appopsconfig-mp-contract/.../VecConditionDTO.java`，`operator` 契约为小写 `and/or`，前端输出一致）。后端已知坑点在前端的映射：
- 坑点「`FiltersDTO.operator` 无 @NotBlank」→ 前端始终显式输出 `'and'/'or'`，不依赖兜底；
- 坑点「Metric 条件 name 无兜底」→ 前端对 `subjectType==3` 强制带 `name/path/outputParam/targets`（`index.vue` · `exportfilter` 的 `outputParam` 分支）；
- 坑点「DateTime values 为 Map 且 mode=RELATIVE 时走相对时间」→ 即 `DateTimefilter.vue` · `changeTime` 包装的结构，前端是唯一产出方。

### 4.2 dateTime（时间选择）— 产出后端时间 DSL 组成件

**Props 契约**（`src/components/dateTime/index.vue` · `config`）：

| 键 | 取值 | 说明 |
|----|------|------|
| `timeType` | `both`（默认）/ `absolute` / `relative` | 模式 Tab 可见性；规则页常拆开两个单选（见 `ruleTime.vue`） |
| `dateTimeType` | `datetime`（默认）/ `date` / `time` | **`time` 在 `absolute/index.vue` 模板中无对应分支，实际未实现** |
| `isPassTimeSelect` | 默认 `true` | `false` 时禁选过去时间（快捷项过滤 `value >= 0` + `disabledDate`） |
| `isRange` | 默认 `false` | 区间模式（相对时间显示双份表单） |
| `effectiveType` | `''` / `end` | 失效时间场景：默认时刻取 `23:59:59`（相对）；绝对分支 `getDefaultTime` 曾返回 `23:29:59` 疑似笔误，**已于 2026-09-04 修正为 `23:59:59`**（与相对分支对齐） |

**输出结构**（`emit('change-time', ...)`）：
- 绝对时间（`absolute/index.vue` · `exportParam`）：字符串 `"yyyy-MM-dd"` 或 `"yyyy-MM-dd HH:mm:ss"`；
- 相对时间（`relative/index.vue` · `exportParam`）：`[[{unit, unitValue, value, specifyTime}]]`。`unit` 为小写 `day/week/month/year`（与后端 `TimeUnitEnum` 的 unit 值一致）；快捷选项（今天/昨天/本周/过去N天等）来自 `staticdata.ts` · `relativeDicts`；`unitValue` 正为「之后」、负为「之前」；`year` 单位的 `value` 为 `"月~日"` 复合字符串。

**回显识别逻辑**（`index.vue` · `init`）：`propItem` 是字符串 → 绝对；有 `values` 无 `defines` → 绝对；有 `defines` → 相对。

**组装为后端 VecExpireTimeDTO 的范式**（`src/pages/operation/account/rule/ruleConfig/ruleMoreRule/ruleTime.vue` · `exportParam`）：

```json
// ABSOLUTE
{ "mode": "ABSOLUTE", "type": 1, "values": ["2026-12-31 23:59:59"] }
// RELATIVE
{ "mode": "RELATIVE", "type": 1, "defines": [[{ "unit": "month", "unitValue": 3, "value": null, "specifyTime": "23:59:59" }]] }
// 纯模式（无附加字段）
{ "mode": "MEDIATE" } | { "mode": "NONE" } | { "mode": "DEFAULT_EFFECT" } | { "mode": "PERMANENT_EFFECT" }
```

**与后端 DSL 对应关系**：mode 枚举与后端 `ExpireTimeModeEnum` 六值一致；`type` 前端固定写 `1`（DateTime 单时间点）——后端「坑点 1（致命）：type=null 导致时间永不过期」正是前端**没有**踩的坑（组装层始终带 `type: 1`）；`defines` 空校验后端部分 Service 缺失（TierBasicRuleConfig 无校验），前端 `exportParam` 里 RELATIVE 未选时间直接 `return`（undefined），由上层拦截——**新增时间组装代码必须保持「未选时间不产出 DSL」的守卫**。条件值内嵌时间（DateTimefilter）包成 `{mode:'RELATIVE', type:1, defines}`，对应后端条件 DSL 的 DateTime Map 特殊分支。

### 4.3 formula（公式编辑）— 产出后端公式 DSL

**Props 契约**（`src/components/formula/index.vue`）：`modelValue`（存储形态表达式，v-model）、`fieldsdata`（propertyFields，仅数值类型字段）、`triggerId`。

**双形态机制**（`src/components/formula/common.ts` · `codeToDisplay / displayToCode`）：编辑器显示 `[[变量中文名]]`，存储/提交用 metaCode；按 code/label 长度降序替换避免前缀误匹配。

**导出**（`index.vue` · `exportParam`）：`{mode, expression(存储code), display(显示文本), valid(语法校验), outputType(类型推断), calcFields(变量清单，指标变量含 name/path/outputParam/targets), usedVariableCodes}`。语法校验为 `common.ts` · `validateSyntax` 状态机（括号/函数/运算符合法性）。

**与后端 DSL 对应关系**：调用方 `src/pages/operation/account/rule/ruleConfig/ruleMoreRule/integral/integral.vue` · `exportParam` 取 `calcExpression + calcFields` 组装进 `VecConditionDTO.ExpressionsDTO`（回显路径 `expressions.find(x => x.type == 'calculation')`）。后端坑点「ExpressionsDTO.type 无约束，null 兜底 EXPRESSION」——前端回显按 `type == 'calculation'` 查找，**新增写入处必须带 `type: 'calculation'`，否则回显丢失**。

**能力边界**：`common.ts` · `defaultFuncList` 全部注释——**函数能力实际不可用**（仅剩算术 `+ - * / ( )`）；变量列表由 `fieldsdata` 按 `dataType == 1`（主体特征）/ `== 2`（上下文特征）分组，仅数值 fieldType（调用方过滤 `[3,4,5,6,11]`）。

### 4.4 Pagination（分页）

`src/components/Pagination/index.vue`：`v-model:page` / `v-model:limit` + `total`，翻页/改 pageSize 触发 `pagination` 事件 `{page, limit}`。`hide-on-single-page` 单页自动隐藏。列表页标准用法：`@pagination="getList"`。

### 4.5 Upload（上传）— 含测试域名风险

**Props 契约**（`src/components/Upload/index.vue` · `setting`）：`accept`（后缀白名单）、`size`（MB 上限）、`width/height`（精确尺寸）/ `maxWidth/maxHeight`（尺寸上限，图片）、`listType`（`picture-card` 走卡片预览分支）、`limit`、`folder`（上传目录，默认 `sp_mall`）、`fileType`（文件1/视频2）、`autoUpload`（false 时不调接口，只回传 file）。

**输出**：`change` 事件 `[{name, url: res.fullPath, filePath: res.path, file}]`。上传走 `src/utils/img.ts` · `uploadSuccess` → `src/api/upload.ts` · `UpLoad`。

**鉴权契约（2026-09-15 实测修复，上传失败排查必读）**：多媒体上传服务 v3（upload3/upload3-t/upload3-base 根路径，三套域名同一契约与密钥）自服务端加固后强校验鉴权，缺失即报 `{"err":"用户token错误或已过期","code":320}`。实测矩阵：表单字段 `AuthType=3` + 请求头 `SSOCookie: <固定密钥>` 是唯一可用组合（该密钥与 `servicedown` 实例中硬编码的相同，早已随前端包下发）；上传服务口径的 `AuthType=2`（MP 后台认证）只认老 MP（mp/mp-t 域名）的 mp_session（Cookie 头），paascrm 签发的 mp_session 无论放 SSOCookie/Cookie 头、带不带 login_param、还是放 URL 查询参数（`?authtype=2`/`?AuthType=2`，含凭据拼 URL、双 Cookie 等全部组合，2026-09-15 用验证过活跃的会话实测）一律 320——**卡点不在参数放哪，在凭据不被认**（两套用户体系不互认，测试账号在 mp-t 登录直接报用户名或密码错误）。【裁定 2026-09-15 机主】上传鉴权定案走 `AuthType=3` + 密钥方案；上传服务再转述「加 authtype=2（放 URL/表单）」口径时，先索要对方测通的完整请求样例（账号体系、登录态、域名路径），不要据此重开已实测否掉的方案。结论：前端直传上传服务必须走 `AuthType=3` + 密钥（已在 `src/api/upload.ts` `service` 实例与 `src/utils/img.ts` 三处 FormData、`level/edit.vue`、`AddEquityDialog.vue` 两处页面直拼 FormData 落地）。若上传服务后续声明支持 paascrm 会话的 AuthType=2，可切回免密钥方案。另：官方 Java 客户端 `mc-multimedia-upload-client`（0.0.3/0.0.4）的契约佐证：`AuthType=1 C端(_token)/2 MP(mp_session Cookie)/3 SECRET(SSOCookie=密钥)`，SECRET 密钥即上述 UUID；`@shkp/shkp.editor` 依赖内还有 `/UpLoadFiles/PresignedURL` 预签名直传 OSS 链路，但该路径在 upload3/upload3-t/网关均 404，未部署，勿接入。

**基准版上传地址（2026-09-16 实查修复，改 .env 相关必读）**：基准版有专用的上传服务 `https://upload3-base.mallcoo.net`（图片 CDN 为 `i1-base.mallcoo.net`），鉴权契约与密钥同上（已实测上传成功+CORS 放行 paascrm-base 源）。**平台 8248 构建不读仓库的 `.env.base`**——发布时用平台侧「应用配置」（midend 项目 8248 的 `.env.production`，appconfig id 6760，用 `${CM_DOMAIN_MP}`/`${CM_DOMAIN_PAASCRM}` 变量模板按客户解析）覆盖仓库同名文件后按 production 模式构建，改仓库环境文件对平台产物无效；2026-09-16 已在该应用配置补入 `VITE_uploadUrl = https://upload3-base.mallcoo.net` 并发布验证（产物烤入、真机上传走 upload3-base、回图 i1-base）。仓库 `.env.base` 已同步补同值（供热部署 build:base 使用）。改任何基准版环境变量的正确路径：改平台应用配置（`mcd appconfig get/update 6760`）→ 重新发布；仓库 `.env.base` 仅对热部署生效，两边都要改才一致。测试环境（4443）同理：其平台配置（appconfig id 2915）硬编码 paascrm 域名、无 VITE_uploadUrl，上传兜底 upload3-t 对测试环境是正确行为，无需动。

**已知问题（测试域名兜底）**：`src/api/upload.ts` 三个 axios 实例的 `baseURL` 均为 `config.uploadUrl || 'https://upload3-t.mallcoo.cn'`。`src/utils/config.ts` 的取值链是「`window.MallcooAPi.VITE_uploadUrl` → `import.meta.env.VITE_uploadUrl` → 均未定义时 undefined → 命中兜底**；两套基座（paascrm 与基准版）均不注入 `window.MallcooAPi`，上传域名完全由构建时的 `VITE_uploadUrl` 决定——平台构建来自平台应用配置（见上），热部署来自仓库 `.env.base`/`.env.production`，两边未定义才兜底 `upload3-t`（对测试环境是正确值，对基准版是错误值，已修）。修改上传域名问题时须同时核对这条取值链与兜底串。

### 4.6 多语言输入双轨（ElInputI18n / EditorI18n + vue-i18n）

**轨一（真正在用）：业务数据多语言 langMap**。`ElInputI18n.vue` / `EditorI18n.vue` 的 `v-model` 结构固定为 `{zh_CN, zh_HK, en_US}`（组件内 `I18nValue` 接口）；图标角标显示已填语言数；弹窗内可从当前语言一键翻译到其他语言。读取侧统一模式：接口返回的 `fieldName` 等 langMap 字段用 `fieldName[getLocalesKey()]` 渲染（`src/i18n/index.ts` · `getLocalesKey`，localStorage `language` → `zh_CN/zh_HK/en_US`），或全局属性 `$getI18n`（`src/i18n/index.ts` · `$getI18n`，`src/bootstrap.ts` 注册）。查询接口需要按语言过滤时传 `langCode: getLocalesKey()`（例：`src/stores/index.ts` · `setLoyaltyProgramValueAccountTree`）。

**轨二（空转）：vue-i18n UI 文案国际化**。`src/i18n/index.ts` 建了三语言包 + temp 目录 glob 合并，但全仓仅 `src/pages/operation/level/components/BasicInfoTab.vue` 3 处 `$t(...)` 使用（且 key 直接是中文字符串）。**现行做法：新增 UI 文案一律硬编码中文**（本 Guide 覆盖的全部组件模板即如此）。另注意：`getLocales()` 会把 `zh-HK` 强制改写为 `zh-CN`（`src/i18n/index.ts` · `getLocales`）；ElInputI18n / EditorI18n 内部取语言用的是 `route.query.lang`（默认 `zh-CN`），与 vue-i18n 的 localStorage 来源不同轨，微前端场景两者可能不一致。

**翻译链路风险**：两个 i18n 组件的 `translateText` 直连 `${import.meta.env.VITE_local}/api/docs/translate`，且 **Azure 翻译订阅 Key 硬编码在组件源码中**（`EditorI18n.vue` · `translateText` 的 `Ocp-Apim-Subscription-Key`）；仓库 `.env*` 未定义 `VITE_local`，该端点在独立子应用内可能解析为 `undefined/api/docs/translate`。复用组件时须验证宿主是否注入。

### 4.7 静态字典

- `src/scripts/staticData.ts` · `DATA_TYPES`：fieldType 数值 ↔ 类型名（1 String … 12 Enum），groupFilter（`filter.ts` · `fieldEnums`，**两处重复维护**）、formula 共用。
- `src/scripts/staticData.ts` · `STATUS_OPTIONS1 / STATUS_TYPES`：配置状态（草稿/已上线/发布失败…）下拉与颜色。
- `src/components/dateTime/staticdata.ts`：时间快捷字典（absoluteDicts / relativeDicts / weekDicts / dayDicts / monthDicts），仅 dateTime 组件消费。

## 5. 使用约束

1. 【必须】**新增规则条件页面一律用 groupFilter 配套 dateTime，不自造条件编辑器**：值编辑器按 `dataType` 分发（`src/components/groupFilter/filter/index.vue` · `temps`）、比较符来自后端 `availableComparisons`，自造编辑器几乎必然产出不合规 DSL。
2. 【隐性依赖】**页面渲染 groupFilter / formula 前必须先完成 `getSubjectProperty` 加载**（`src/stores/index.ts` · `useGlobal.getSubjectProperty`，调 `postClyMateSubjectProperty`）：字段清单为空时组件不报错，只是下拉无选项、`getFilterItem` 走 `findItem` 为 undefined 分支静默产出空行；且 `filter.ts` · `getFilterItem` 对「无 availableComparisons 的字段」仅 `ElMessage.error('该属性没有操作符！')` 后继续组装。
3. 【禁止】**比较符与值类型不得前端硬编码**：取值来源是后端接口（比较符：`postClyMateSubjectProperty` 返回的 `availableComparisons`；枚举值：`Enumfilter.vue` · `loadEnumData` 调 `getFieldEnum({fieldId})`，`src/api/operation/equity.ts`）；后端扩展字典前端零改动即生效，前端硬编码会静默漏项。
4. 【必须】**时间 DSL 组装必须带 `type: 1` 且 RELATIVE 未选时间不得产出**：后端「`type:null` + `mode=RELATIVE` → 静默永不过期」（COMMON_DSL_SPECIFICATION §3 坑点 1）；范式参照 `ruleTime.vue` · `exportParam`（固定 `type: 1`、`!defines` 直接 return）。
5. 【必须】**多语言字段读写走 langMap 三键结构**：写入用 `ElInputI18n/EditorI18n` 的 v-model；展示用 `字段[getLocalesKey()]` 或 `$getI18n`；查询接口传 `langCode: getLocalesKey()`。禁止只存单一 string 字段后手工切语言。
6. 【禁止】**新增 UI 文案不要接入 vue-i18n**（三语言包空转现状）；现行做法硬编码中文（证据：全仓 `$t` 仅 `src/pages/operation/level/components/BasicInfoTab.vue` 3 处且 key 为中文串）。
7. 【隐性依赖】**Boolean / Byte / Short 类型字段在 groupFilter 无值编辑器**（`src/components/groupFilter/filter/index.vue` · `temps` 无对应键）：后端新增这类主体特征字段时条件行会渲染空白值输入，需先扩编辑器再放字段。
8. 【必须】**指标条件（subjectType==3）导出必须含 `name/path/outputParam/targets`**：后端对 `name` 无兜底，缺失即 JVS 报「指标未定义」（COMMON_DSL_SPECIFICATION §2 坑点 4）；且 `targets` 提交时必须剔除 `paramFQN`（`groupFilterItem.vue` · `exportfilter` 已处理，新代码照抄该映射）。
9. 【隐性依赖】**公式 DSL 写入必须带 `type: 'calculation'`**：回显按 `expressions.find(x => x.type == 'calculation')` 查找（`integral.vue` · `init`），漏带导致编辑时公式丢失；formula 的函数列表当前全部禁用，仅支持 `+ - * / ( )` 算术与 `[[变量]]` 引用，勿在产品文案中承诺函数能力。
10. 【必须】**上传必须带鉴权参数且新增接入点不可绕过**：任何直传多媒体上传服务 v3 的调用必须同时具备「表单字段 `AuthType=3` + `SSOCookie` 密钥头」（见 §4.5 鉴权契约），漏带即 320；当前全仓 5 处调用点已补齐，新增上传入口照抄任一现有实现。同时显式传 `setting.folder` 并核对域名链：默认目录 `sp_mall`（`src/utils/img.ts` · `uploadSuccess`）；域名取值链 `window.MallcooAPi → .env → 兑底 'https://upload3-t.mallcoo.cn'`（`src/api/upload.ts`），.env 未定义 `VITE_uploadUrl`，宿主未注入时生产打测试域名（见 §4.5 已知问题）。
11. 【禁止】**operator 切换后的旧值不得复用**：`groupFilterItem.vue` · `operatorChange` 会清空 `values` 并 `rowKey++` 强制重渲染值编辑器（不同比较符值形态不同，如 BETWEEN 双值 vs EQ 单值），绕过该机制自行改值会产生形态错配的 DSL。
12. 【隐性依赖】**fieldType → 类型名映射存在两份**（`src/scripts/staticData.ts` · `DATA_TYPES` 与 `src/components/groupFilter/filter.ts` · `fieldEnums`）：改类型映射必须两处同步，否则条件 dataType 与公式变量 type 不一致。

## 6. 领域引用

（各业务域 KB 由 doc-init 并行产出，路径以 `docs/` 最终文件为准，此处按域登记锚点；KB 落地后回填文件名）

- 数值账户域：规则配置页锚点 `src/pages/operation/account/`（rule/ruleConfig、value/ruleConfig、value/balanceAutoExtendRuleConfig）
- 层级域：锚点 `src/pages/operation/level/`（rule/ruleConfig、components/）
- 权益域：锚点 `src/pages/operation/equity/`（AddDistributionConfig、AddUsageConfig）
- 忠诚度计划 / 客户方案：锚点 `src/pages/plan/`（loyalty/components、customer）
- 时机（trigger）：以 `subjectTriggerProperty`（计划时机）+ `triggerId` 贯穿上述各域规则页，无独立页面目录
- 后端 DSL 契约：mc-mdcrm `mc-application-cly/docs/COMMON_DSL_SPECIFICATION.md`

## 7. 待补充

- 用户确认无已知踩坑；本 Guide 的「已知问题」均来自代码静态证据，**未做运行时验证**。
- `src/components/dateTime/absolute/index.vue` · `getDefaultTime/getDefaultTimeRange` 曾返回 `23:29:59`（疑似 `23:59:59` 笔误），**已于 2026-09-04 修正**为 `23:59:59` 与相对分支一致；修复前存量数据若已落 `23:29:59` 需关注后端时间 DSL 的实际存储值。
- `dateTimeType: 'time'` 配置项声明未实现（absolute 模板无 `time` 分支）；后端 `TimeUnitEnum` 支持 `quarter/forever`，前端相对时间未开放 quarter 选项。
- `filter.ts` · `fieldEnums` 注释称「Enum 类型传给接口改为 String」但映射实际输出 `'Enum'`：与后端 DSL 文档 dataType 枚举（含 Enum）一致，注释疑似过时，待与后端确认后修订注释。
- 上传测试域名兜底（§4.5）：已实测（2026-09-15）paascrm 基座注入 `VITE_uploadUrl=https://upload3-t.mallcoo.cn`，域名链无问题；遗留项仅剩基准版域名注入未实测（若基准版宿主未注入则兜底仍指 -t）。
- ElInputI18n / EditorI18n 翻译端点（`VITE_local` 未定义 + Azure Key 硬编码）：需验证微前端宿主下端点可达性与密钥治理方案（Key 应迁出到环境配置）。
- vue-i18n 空转（§4.6 轨二）：若后续要做 UI 国际化，需先统一 `route.query.lang` 与 localStorage `language` 双来源。
- 领域引用一节的 KB 文件名待 doc-init 各域 Worker 产出后回填。

<!-- doc-init 深写 Worker 生成：通用业务组件机制 Guide，数据来源为 src/components/ 全量精读 + mc-mdcrm COMMON_DSL_SPECIFICATION.md 交叉核对，生成于 doc-init 会话 -->
