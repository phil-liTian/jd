# URL 直连（Deep Link）参数契约

> 面向用户中心（UC）等外部系统：通过 URL 参数直接打开元数据 CRM 指定体系/计划的配置页面。
> 通用实现见 `src/utils/routeParams.ts`；本文是参数契约的唯一权威源，页面接入或参数变更须同步更新本文。

## 1. 通用约定

- **入口基地址**：
  - 测试环境：`https://paascrm.mallcoo.cn/a/clyconfig`
  - 基准版环境：`https://paascrm-base.mallcoo.net/a/clyconfig`
- 所有参数均为可选 query 参数，拼接在对应页面路径后。
- **选择优先级**：URL 参数 > 浏览器记忆的上次选择 > 默认首个项。
- 参数未命中（ID 不存在或不在 progId 限定范围内）时页面不报错，提示「未找到…，已展示默认体系」并回退默认。
- 页面内手动切换体系/页签后，当前选择会**自动回写到 URL**（`router.replace`，不污染浏览历史）——用户复制地址即可分享直达链接。
- 登录态：外部系统跳转后无登录态时由基座统一跳登录页，登录成功回跳原地址（callbackUrl 机制），参数不丢失。

## 2. 通用参数表

| 参数 | 含义 | 取值 | 说明 |
|------|------|------|------|
| `progId` | 忠诚度计划 ID | 数字 | 两级体系树的父级 ID，可单独用于限定子体系搜索范围 |
| `tierSettingId` | 层级体系 ID | 数字 | 支持传数据库 ID 或业务编号（tier_no），用于层级域页面 |
| `accountSettingId` | 数值账户体系 ID | 数字 | 用于数值账户域页面 |
| `benefitSettingId` | 权益体系 ID | 数字 | 用于权益域页面 |
| `tab` | 页内页签名 | 各页 `el-tab-pane` 的 name | 不在页面白名单内则忽略，见 §3 |
| `mode` | 查看或编辑 | `view` / `edit` | 交付层编辑页（忠诚度计划/客户方案）使用 |
| `lang` | 语言 | `zh-CN` / `zh-HK` / `en_US` | 全局路由守卫处理（`src/router/index.ts`） |

兼容旧参数：`accountId`（站内既有跳转使用）在层级/数值账户域仍可使用，等价于对应的标准参数；外部接入请一律使用标准参数。

## 3. 支持直连的页面与参数矩阵

### 交付层（配置）

| 页面 | 路径 | 支持参数 | 示例 |
|------|------|----------|------|
| 忠诚度计划编辑 | `/plan/loyalty/edit` | `progId`（可缺省，可仅凭 `tierSettingId` 反查补齐）+ `mode` + `tab`（`basic`/`level`/`account`/`equity`/`timing`，默认 `basic`）+ **`tierSettingId`（子体系 ID 直达：自动开层级体系页签并直接打开该子体系编辑/查看面板）** | `/a/clyconfig/plan/loyalty/edit?tierSettingId=122&mode=edit&lang=zh-CN` |
| 客户方案编辑 | `/plan/customer/edit` | `progId` + `mode` + `tab`（`basic`/`rules`，默认 `basic`） | `/a/clyconfig/plan/customer/edit?progId=132&mode=view&tab=rules&lang=zh-CN` |

### 运营层

| 页面 | 路径 | 支持参数 | 说明 |
|------|------|----------|------|
| 层级体系设置 | `/operation/level/setting` | `tierSettingId` + `progId`（限定）+ `tab`（`levelSetting`/`basicInfo`） | 页面头部级联直选指定体系 |
| 层级变更记录 | `/operation/level/changelist` | `tierSettingId`（+可选 `tierAccountId`/`tierAccountTid` 过滤账户） | 层级树组件直选 |
| 层级账户列表 | `/operation/level/customlist` | `tierSettingId` | 层级树组件直选 |
| 保级/降级进度查询 | `/operation/level/retentionprogress` | `tierSettingId` | 层级树组件直选 |
| 层级规则管理 | `/operation/level/rule/list`、`/operation/level/rule/edit` | `tierSettingId` | 层级树组件直选 |
| 层级体系编辑 | `/operation/level/edit` | **`tierSettingId`（可单单携带子体系 ID 直达，`progId` 与体系名称自动反查补齐并回写 URL）** | `plan/loyalty/edit` 的层级体系页签编辑同一子体系；本页面向等级/卡样设置 |
| 数值账户配置列表 | `/operation/account/value/list`、`/operation/account/value/edit`、`/operation/account/value/add` | `accountSettingId`（+既有 `tab` 页内页签） | 数值账户树组件直选 |
| 发放规则列表/编辑 | `/operation/account/rule/list`、`/operation/account/rule/edit`、`/operation/account/rule/add` | `accountSettingId` | 数值账户树组件直选 |
| 账户变更明细 | `/operation/account/change/list` | `accountSettingId`（+既有 `accountTid` 过滤；站内跳转另带 `vaAccountDbId` 作为进入时的初始账户锁定，用户改动筛选/切体系/重置后自动解除） | 数值账户树组件直选 |
| 手动调整 | `/operation/account/acustom/list`、`/operation/account/acustom/adjust` | `accountSettingId` | 数值账户树组件直选 |
| 权益类型配置 | `/operation/equity/list` | `benefitSettingId` + `progId`（限定） | 页面头部级联直选 |
| 客户列表 | `/operation/customer/list` | `progId`（既有能力，客户方案预选） | — |
| 客户详情 | `/operation/customer/detail` | `customerId` + `progId`（既有能力） | — |

> 层级树组件（`operation/level/components/accountTree.vue`）与数值账户树组件（`operation/account/components/accountTree.vue`）为公共组件，上表「树组件直选」页面的参数能力由组件统一提供。

## 4. 草稿与正式两个 ID 口径（编辑/查看 mode 下子体系 ID 不同）

配置层表（层级/数值/权益体系）存在**正式行与草稿行两套 ID**：查看模式（`mode=view`或草案不存在时的查看详情接口）用正式 ID；编辑模式（`mode=edit`）下列表/详情的行 ID 是草稿 ID（如正式体系 122 的草稿行是 660）。

- 外部系统（用户中心）持有的体系 ID 一般是**正式 ID**（来自体系树或标准接口）。
- 前端已做自动换算：直连参数按体系 ID **或编号（tierNo 等）** 匹配，体系编号跨两个口径一致；草稿列表行不命中正式 ID 时再经体系树把正式 ID 换成编号匹配草稿行，故正式 ID、草稿 ID、编号三者均可作为直连参数。
- 分享编辑面板链接时 URL 里的 `tierSettingId` 可能被回写为草稿 ID（如 `?tierSettingId=660`），仍可正常打开。

## 5. 实现要点（研发向）

- 通用工具：`src/utils/routeParams.ts`
  - `getQueryValue(query, ...aliases)`：按别名顺序取首个非空参数（如层级树先取 `tierSettingId` 再取兼容旧参 `accountId`）。
  - `resolveTreeSelection(tree, childIdOrNo, parentIdOrNo?)`：两级树定位，同时匹配节点 `id` 与 `no`（业务编号），支持 progId 限定范围。
  - `resolveTabFromQuery(query, validTabs, fallback)`：页签白名单校验。
  - `syncSelectionToQuery(router, route, patch)`：选择变化后回写 URL（保留其他参数、删除空值）。
- 接入新页面四步：树数据加载后先 `getQueryValue` 取参 → `resolveTreeSelection` 定位 → 命中则直接选中（优先级最高），未命中提示回退 → 变更回调里 `syncSelectionToQuery` 回写；带页签的页面初始化时 `resolveTabFromQuery`。
- 上次选择记忆（`src/utils/lastSelection.ts`）优先级让位于 URL 参数，二者不冲突。
- 本地验证记录：2026-09-28 本机 dev（8888）实测通过——层级设置 122 直达/tab/无效 ID 回退、忠诚度编辑 tab=level 直达与切换回写、客户方案 tab=rules、数值树 accountSettingId=136 与旧参 accountId=136、层级树 changelist 122、权益 77。
- 本地验收踩坑：注入 Cookie 前的登录会话只能登一次、取两枚——第二次登录会顶掉第一次的会话，用旧会话的 mp_session 注入后所有接口报 m:1002「请先登录MP后台」并触发基座跳登录页（2026-09-28 实踩）。正确顺序：单次 curl 登录，从同一响应头里同时取 mp_session 与 login_param，再注入 localhost 与 paascrm 两个域；`cookie-set` 时只传值，勿把「名=值」整串当值传。
