# 请求与登录鉴权机制 Guide

## 1. 文档定位

- **机制边界**：本 Guide 覆盖被全部 6 个业务域（客户方案配置 / 忠诚度计划配置 / 客户运营与 360 / 数值账户运营 / 层级账户运营 / 权益运营）共享的横向基础设施——axios 请求封装、登录 token 管理与统一登录跳转、用户权限加载与校验、路由守卫（含 lang 参数逻辑）、全局状态 store（user + global 缓存桶）。
- **适用模块**：`src/utils/request.ts`、`src/utils/request_auth.ts`、`src/utils/auth.ts`、`src/utils/permission.ts`、`src/utils/config.ts`、`src/router/index.ts`、`src/stores/user.ts`、`src/stores/index.ts`、`src/pages/403.vue`、`src/api/auth.ts`，以及各业务域 `src/api/**` 中对扩展配置项的消费方。
- **不覆盖**：具体业务域 API 定义与页面逻辑（见各业务域 KB）、微前端基座集成（见 `MICRO_FRONTEND_GUIDE.md`）、通用业务组件机制（见 `COMMON_COMPONENTS_GUIDE.md`）。

## 2. 机制定位

一句话：**所有 HTTP 请求统一从 `src/utils/request.ts`（业务请求）或 `src/utils/request_auth.ts`（鉴权类请求）两个封装实例发出，响应按公司嵌套契约 `{m, e, d:{bizCode, msg, data}}` 解析；登录态存 Cookie `mp_session`，未登录跳统一登录页，权限列表首次进页面时加载进 Pinia，路由守卫额外负责 403 死循环防护与 URL `lang` 参数注入。**

两套响应契约并存（对应后端两种服务）：

| 实例 | 文件 | 目标后端 | 契约形态 | 登录失效处理 |
|------|------|----------|----------|--------------|
| `service`（默认导出） | `src/utils/request.ts` | appconfig-mp / appopsconfig-mp / appops（业务接口） | 嵌套：`m`(系统码) + `d:{bizCode,msg,data}`，`bizCode===1` 才算业务成功 | `m∈{1001,1002,1003}` 且非 DEV：清 token + 跳登录（**立即**，不等提示关闭） |
| `request`（默认导出） | `src/utils/request_auth.ts` | 权限中心 `/api/pmsn`（`VITE_PMSN_URL` 域） | 扁平：`m`/`e`/`success`，`m===1 或 success` 即成功，**失败也 resolve**（返回原始 `res`，不 reject） | `m∈{1001,1002,1003}`：先 ElMessage，**等提示关闭后**才清 token 跳登录，且可用 `skipAuthRedirect: true` 关闭跳转 |

## 2-1 集团参数（groupId，2026-09-17 新增）

外层基座（paascrm）是集团级页面：进入任意页面时浏览器地址栏已形如 `.../a/clyconfig/xxx?lang=zh-CN&groupId=3`（路由 history 模式、base `/a/clyconfig`，基座不重写 query）。业务口径：链接里带集团就定位链接中的集团；**没有集团就不给数据**（不跳默认集团、不兜底成全部集团）。

> **门禁暂缓启用（2026-09-17 用户裁定）**：外层框架的集团寻址尚未上线（URL 不注入 groupId），「无集团就拦」会卡死全部业务页面，故 `request.ts` 中门禁由 `GROUP_ID_REQUIRED` 开关控制（当前 `false`＝无集团照常放行不带参；有集团仍照常带参过滤）。框架接好集团寻址后将其置回 `true` 恢复门禁。三个落点：

| 落点 | 代码 | 行为 |
|------|------|------|
| 集团读取 | `src/utils/group.ts · getCurrentGroupId()` | 直接读 `location.search`；非法/缺失返回 null |
| 统一带参 | `src/utils/request.ts` 请求拦截器 `applyGroupIdToConfig` | URL 以 `/api/clyconfig`/`/api/clyops` 开头的业务请求自动附加 `groupId`（GET 拼 params、POST 合并进 JSON 数据体）；**无 groupId 时业务请求直接不发起**（静默 reject `{handled, noGroup, msg}`，console.warn「集团拦截」），页面呈现空态。豁免清单 `GROUP_EXEMPT_URLS`（当前仅 `envConfig/info`）与 `request_auth`（pmsn 登录/权限）不受影响 |
| 导航保持 | `src/router/index.ts · beforeEach` | 与 lang 同模式：以地址栏为准强制同步路由 query 的 `groupId`——站内跳转不重丢集团；地址栏无集团时剔除路由上的残留参数 |

**【禁止】逐页面手写 groupId 传参。** 一切业务请求由拦截器统一附加；需要豁免的非业务请求加进 `GROUP_EXEMPT_URLS`，不要在各页面里自行拼参。

## 3. 核心入口

| 场景 | 入口 | 代码/配置 | 说明 |
|------|------|-----------|------|
| 业务 API 定义 | `src/utils/request.ts` · `service`（default export） | 各 `src/api/**/*.ts` 中 `import request from '@/utils/request'` | 唯一合法业务请求入口；`AGENTS.md` 明令禁止绕开封装直接用 axios |
| 鉴权类 API 定义 | `src/utils/request_auth.ts` · `request`（default export） | 目前仅 `src/api/auth.ts` · `GetPermission` 使用 | 独立 axios 实例：`baseURL=VITE_API_BASE_URL`、`withCredentials: true`、timeout 50s（业务实例无 baseURL、timeout 15s） |
| token 读写 | `src/utils/auth.ts` · `getToken/setToken/removeToken` | Cookie key `mp_session`；`removeToken` 按 `VITE_API_BASE_URL` 域删除 | 登录态由统一登录域（`paascrm.mallcoo.cn/a/passport/login`）写入，本应用只读+失效清除 |
| 登录跳转 | `request.ts` 响应拦截器 / `router/index.ts` · `beforeEach` | `VITE_LOGIN_URL?callbackUrl=<encodeURIComponent(location.href)>`（`.env.*` 定义） | 两处独立实现，均为整页 `location.href` 跳转（非路由跳转） |
| 权限加载 | `src/stores/user.ts` · `loadPermissions` | 调 `GetPermission`，取 `res.d` 数组每项的 **`item.Name`**（大写 N，后端字段）存入 `permissions: string[]` | 失败仅 console.error，permissions 保持空数组 |
| 权限判断 | `src/stores/user.ts` · `hasPermission` / `src/utils/permission.ts` · `checkPermission` | — | **注意：`checkPermission` 当前硬编码 `return true`（临时处理，真实校验逻辑被注释），页面上的权限指令/函数实际不拦截任何东西** |
| 路由守卫 | `src/router/index.ts` · `router.beforeEach` | `to.meta.auth` + `getToken()` + `import.meta.env.DEV` | 详见 §4 约束条目 |
| 403 页面 | `src/pages/403.vue`（route name `forbidden`，`meta.auth:false`） | — | 登录失效/无权限的兜底展示页 |
| 运行时配置 | `src/utils/config.ts` · `config` | 优先读 `window.MallcooAPi.VITE_*`（基座注入），否则读 `import.meta.env.VITE_*` | 微前端基座宿主注入覆盖子应用 .env |
| 全局配置字典缓存 | `src/stores/index.ts` · `useGlobal`（store id `global`） | 数值账户树/层级树/计划时机/账户时机/等级/业务池 | 见 §4 缓存约束 |

### 扩展配置项（调用方在 `src/api/**` 请求 options 里传入）

| 配置项 | 默认 | 作用 | 代码证据 |
|--------|------|------|----------|
| `showLoading` | `true` | 传 `false` 关闭本次请求的全局 loading（轮询、静默刷新、后台预取场景） | `request.ts` · `shouldShowLoading`（另受 `LOADING_EXCLUDE_URLS` 白名单部分匹配控制，当前为空数组） |
| `loadingText` | `''` | 全局 loading 的文案，传给 `ElLoading.service({ text })`；仅首个开启计数器的请求的文案生效 | `request.ts` · `GlobalLoadingManager.open(text)` |
| `cancelPrevious` | `false` | 传 `true` 时取消**同 key**（method+url+params+data 序列化）的上一次未完成请求——搜索联想、快速切换 tab 防旧响应覆盖新响应 | `request.ts` · `RequestCancelManager.addRequest` |
| `retry` | 无 | 网络错误（`ECONNABORTED`/Network Error/HTTP≥500）时的最大重试次数 | `request.ts` · 响应错误拦截器 |
| `retryDelay` | `1000` | 重试间隔毫秒数 | 同上 |
| `returnOrg` | `false` | 传 `true` 时跳过 `{m,d}` 契约解析，**原样返回 `response.data`**（整包含 m/e/d）——需要读 `m`/`e` 或 `d` 以外字段的接口用；现有消费方如 `src/api/operation/account.ts`、`src/api/customer/index.ts` | `request.ts` · 响应拦截器 `if ((response.config as any)?.returnOrg)` |
| `skipAuthRedirect` | `false` | 仅 `request_auth.ts`：传 `true` 阻止 m∈{1001..1003} 时清 token 跳登录（权限查询自身失效时不应把用户踢去登录页死循环） | `src/api/auth.ts` · `GetPermission` |

## 4. 使用约束

**【必须】业务失败 catch 里不要再弹提示。** `request.ts` 响应拦截器在 `bizCode!==1` 时已 `ElMessage.error` 并 `Promise.reject({ handled: true, msg })`——调用方 catch 到的错误对象带 `handled:true` 表示提示已弹过。正确写法参照 `src/pages/plan/loyalty/components/AddMainFeatureDialog.vue`：`if (!error?.handled) { /* 自己的提示 */ }`。直接 `catch { ElMessage.error(...) }` 会双重弹窗。

**【必须】业务成功路径直接拿返回值当 `d` 用。** `bizCode===1` 时拦截器返回 `res.d`（不是 `res.d.data`），即调用方 `const res = await api()` 拿到的已经是内层 `d` 对象；`global` store 里 `resdata.data` 是在 `d` 之内再取业务 data 字段。这与 `request_auth.ts`（返回整包 `res`，需自己判 `res.m === 1`）不同，写 API 时先分清用的哪个实例。

**【禁止】依赖 `src/utils/permission.ts` · `checkPermission` 做真实权限拦截。** 该函数当前 `return true`（注释掉了 `userStore.hasPermission(value)` 的真实逻辑，临时处理）。真实权限判断应使用 `src/stores/user.ts` · `hasPermission`。若恢复启用需同步验证后端权限 `Name` 与前端传值的大小写/拼写一致。

**【禁止】在 DEV 模式下验证登录失效与路由拦截行为。** `router/index.ts` · `beforeEach` 中 `isDev` 为真时：①无 token 也放行（`to.meta.auth && !hasToken && !isDev` 才跳登录）；②`request.ts` 响应拦截器中 `import.meta.env.DEV` 为真时 m∈{1001,1002,1003} **不清 token、不跳转**，只走最后的 `Promise.reject`。即本地 `npm run dev` 下整条登录链路是关闭的，相关改动必须用 test/product 构建验证。

**【禁止】假设 global store 缓存会失效刷新。** `src/stores/index.ts` · `useGlobal` 的六个缓存桶（`loyaltyProgramValueAccountTree`、`loyaltyProgramTierSettingTree`、`subjectPropertyObj`、`triggerInfoByAccountObj`、`queryTierLevelObj`、`programPoolObj`）**一旦写入永不失效**——配置在后端改了，用户不刷新页面永远看到旧树/旧等级/旧时机。需要强一致的场景应绕过 store 直调 API 或自行加失效条件。刷新页面（Pinia 内存态重建）才清空。

**【隐性依赖】防重入参数是模块级变量，并发边界以"参数字符串完全相等"为准。** `src/stores/index.ts` 顶部 `propertyLoadParam` / `tierLevelLoadParam` / `programPoolParam` 是**模块级变量**（不在 store state 里，devtools 不可见）：①相同参数的并发调用，后到的直接 `return`（`getSubjectProperty` / `getProgramPool`）或轮询等待缓存（`getQueryTierLevelList` 最多 4 次 × 500ms，超时后仍会发起新请求）；②不同参数并发时互相覆盖标志位，可能出现重复请求。这是可接受的弱防重入，不要把它当成互斥锁使用。

**【隐性依赖】树缓存的"已加载"判断是 `.length`，state 初值为对象 `{}`。** 精读结论：`setLoyaltyProgramValueAccountTree` / `setLoyaltyProgramTierSettingTree` 的 `if (this.xxx && this.xxx.length)` 判断中 state 初值是**对象** `{}`，`.length` 恒 `undefined`（falsy）；但赋值后存的是**数组**（`resdata.data.filter(...)`），数组的 `.length` 有值。所以实际行为：首次调用（对象）→ 判断假 → 发请求；后续调用（数组且非空）→ 判断真 → 直接 return。**脆弱点**：①若接口返回空数组，`[].length === 0` 为 falsy，每次调用都重新请求（缓存形同虚设，但也无害）；②state 类型声明为 `{}` 却存数组是类型谎言，改动此文件时不要按 state 类型推断行为。这个判断**不区分语言参数**：树接口带 `langCode` 入参，但缓存 key 不含语言——切语言后不刷新页面，树的多语言名称是旧语言的。

**【隐性依赖】lang 参数由路由守卫强制注入 URL，新页面不要自行处理语言同步。** `router/index.ts` · `beforeEach` 末段：URL 无 `lang` 或 `lang` 不合法（`src/i18n` · `validLocales`）时 `next({ ...to, query: {...to.query, lang: currentLang} })` 重定向补参（会触发第二次导航）；URL `lang` 与当前语言不同时写入 `localStorage.language` 但**不立即刷新**，语言在下次路由/应用重渲染时生效。依赖 URL 带 `lang` 的分享链接逻辑（如基座回跳）隐式依赖这个守卫。

**【隐性依赖】路由守卫的 403 死循环防护在权限加载之后。** `beforeEach` 中先 `await userStore.loadPermissions()`（仅 `permissions.length === 0` 时，即整个会话生命周期只加载一次；`loadPermissions` 失败后 permissions 仍为空数组，**下次导航会再次尝试加载**——既是自愈也是重复请求源），然后 `if (to.name === 'forbidden') { next(); return }` 放行 403 页。若把此判空顺序调换或删除，403 页（`meta.auth:false`）不会死循环，但任何依赖权限数据决定跳 403 的逻辑会在权限未加载时误判。

**【必须】`request_auth.ts` 的失败分支不 reject。** 其响应拦截器业务失败（`m!==1` 且非 `success`）时弹 ElMessage 后 **`return res`（resolve）**——调用方 `await` 不会进 catch，必须自己检查 `res.m === 1`（参照 `src/stores/user.ts` · `loadPermissions` 的写法）。只有网络层错误才走 reject。选用规则：权限中心/基座域接口（需 `withCredentials` + 独立 baseURL）用 `request_auth`；一切业务接口用 `request`。新业务 API 误用 `request_auth` 会导致 bizCode 契约解析完全失效。

**【禁止】手动 new axios 实例或 fetch 调后端业务接口。** `AGENTS.md` 代码约定明令；全局 loading/取消/重试/登录失效处理都挂在封装实例的拦截器上，绕开即全部失效。

**【隐性依赖】登录失效的 m 码清单是硬编码 `{1001, 1002, 1003}`，且两个实例处理时机不同。** `request.ts`：**立即** `removeToken()` + `location.href` 跳登录（不弹提示）；`request_auth.ts`：先弹 ElMessage，**等 3s 提示 onClose 后**才清 token 跳转（除非 `skipAuthRedirect`）。若后端登录失效码扩容，两处都要改。

## 5. 领域引用

各业务域 KB 通过以下方式消费本机制（写文件名）：

- `CUSTOMER_PLAN_CONFIG_KB.md`（客户方案配置）：`src/api/customer/index.ts` 等走 `request` 实例，部分接口用 `returnOrg: true` 读原始契约
- `LOYALTY_PLAN_CONFIG_KB.md`（忠诚度计划配置）：`src/api/operation/account.ts`、`src/api/operation/level.ts`；消费 global store 的树/时机/等级缓存桶
- `CUSTOMER_OPERATION_KB.md`（客户运营与 360）：`src/api/customer/index.ts`，catch 需判 `error?.handled`
- `VALUE_ACCOUNT_OPERATION_KB.md`（数值账户运营）：global store `loyaltyProgramValueAccountTree` / `subjectPropertyObj` / `triggerInfoByAccountObj`
- `TIER_ACCOUNT_OPERATION_KB.md`（层级账户运营）：global store `loyaltyProgramTierSettingTree` / `queryTierLevelObj`（含 `tierLevelLoadParam` 轮询防重入）
- `EQUITY_OPERATION_KB.md`（权益运营）：页面大量调用 `checkPermission`（当前恒 true，见 §4）

> 注：以上 KB 文件名以 doc-init 主流程实际产出为准；本 Guide 只声明引用关系。

## 6. 待补充（低置信 / 需运行验证）

- **无用户踩坑输入**：用户确认无已知踩坑经验，§9 类用户经验缺失，待后续补充。
- `LOADING_EXCLUDE_URLS` 为空数组：设计上支持按 URL 部分匹配排除 loading，但当前无任何配置项在用，机制未经验证。
- `cancelManager.cancelAllRequests()` / `getPendingCount()` 已导出但全仓无调用方：设计给路由切换清请求用，实际未接线（疑为预留/半成品），页面切换时旧请求不会被取消。
- `request.ts` 业务实例未设 `baseURL`（被注释）：意味着业务 API 的 url 必须写完整路径或依赖 Vite 代理/微前端同源部署——具体在 DEV 代理与生产 MF 两种模式下的实际解析路径未运行验证。
- `getQueryTierLevelList` 防重入轮询超时后（2s 无缓存）会发起第二个同参数请求，极端情况下可能与第一个请求竞争写缓存；未复现验证。
- `getProgramPool` 的 queryCode 写法 `` `${param.progId} || 0}` `` 疑似笔误（模板字符串里含字面 ` || 0}`），不影响单 progId 场景正确性，但与其他 action 的 key 拼接风格不一致，重构时注意。
- `stores/index.ts` 顶部 `getLocalesKey()` 依赖当前语言生成请求参数，但树缓存 key 不含语言（见 §4），多语言下缓存污染的实际影响面未验证。
- 登录回跳后 `callbackUrl` 的消费方（统一登录页如何还原）在基座侧，本仓库内无代码，未验证。

---

<!-- 本文档由 doc-init 深写 Worker 生成：请求与登录鉴权机制 Guide；源码基线 develop 分支；核心证据：src/utils/request.ts · GlobalLoadingManager/RequestCancelManager/响应拦截器、src/utils/request_auth.ts · 响应拦截器、src/utils/auth.ts · TokenKey、src/utils/permission.ts · checkPermission、src/router/index.ts · beforeEach、src/stores/user.ts · loadPermissions、src/stores/index.ts · useGlobal/propertyLoadParam -->
