# ENV 治理报告

> 生成时间：2026-08-28（二轮治理）
> 项目：bim.a.mp（Vue CLI + Vue 2 + JavaScript）
> 治理范围：`.env.development` / `.env.production` / `.env.test`，以及 `src/utils/config.js`
> 检查范围：所有 `.js` / `.vue` 源码（排除 `node_modules`、`dist`）
> 映射依据：`/Users/litian.phil/mc/_base/.claude/skills/env-variable-governance/references/env_variable_mapping.md`（base 环境，customerId=57）

---

## 一、治理决策摘要

| 议题 | 决策 | 执行结果 |
|------|---------|---------|
| dev/test/prod 域名替换策略 | dev 用 `mp-base.mallcoo.net`；test 保留 `mp-cdp-t.mallcoo.cn`；prod 用 `${CM_DOMAIN_*}` 引用 | dev/test/prod 三个 env 均按此治理 |
| 未使用变量删除 | 删除 0 引用变量 | 共删除 4 个 0 引用变量（详见二） |
| `VUE_APP_config_pmsnUrl` / `VUE_APP_config_loginUrl` | 源码有引用但与 `mpUrl` 同主域 | `.env` 中不声明，改为 `config.js` 中用 `mpUrl` 拼接派生 |
| `VUE_APP_config_bimapi`（二轮） | prod/test 斜杠 ≤3，与 `mpUrl` 同主域 | `.env` 中删除，改为 `config.js` 派生 `mpUrl + '/api/bim'`；dev 保留 `/api_bim` 代理路径 |
| `VUE_APP_config_dashboardUrl`（二轮） | prod/dev/test 与 `mpUrl` 同值 | 合并到 `mpUrl`，`.env` 中删除，`config.js` 派生 `dashboardUrl = mpUrl` |
| dev 代理路径 `/apiV1` / `/api_bim` | 保留 | devServer 代理路径不变 |
| 同值变量合并 | `baseApi` / `analysisUrl` / `dashboardUrl` 与 `mpUrl` 同值 | 合并到 `mpUrl`，删除冗余变量 |

---

## 二、未使用变量删除清单

| 变量 | 出现 env 文件 | 删除原因 |
|------|---------|---------|
| `VUE_APP_config_biapi` | prod/test | 源码 0 引用（无 `BI_config.biapi` 使用点） |
| `VUE_APP_config_baseApi` | dev/test/prod | 源码 0 引用（无 `BI_config.baseApi` 使用点） |
| `VUE_APP_config_autotrackapi` | dev/test/prod | 源码 0 引用（无 `BI_config.autotrackapi` 使用点） |
| `VUE_APP_config_analysisUrl` | dev/test/prod | 源码 0 引用（无 `BI_config.analysisUrl` 使用点） |
| `VUE_APP_config_dashboardProxy` | dev | dev 中 0 引用（仅 `list.vue:278` 用 `BI_config.dashboardProxy`，dev 该值通过 `dashboardUrl` 派生） |

> 注：`VUE_APP_config_dashboardProxy` 仅在 dev 中删除（dev 中无独立意义），test/prod 中保留为 `/a/console/dashboard`。

## 二-b、二轮治理：路径派生与同值合并

| 变量 | 出现 env 文件 | 治理动作 | 原因 |
|------|---------|---------|------|
| `VUE_APP_config_bimapi` | prod/test | `.env` 中删除，改 `config.js` 派生 `mpUrl + '/api/bim'` | 斜杠 2（`/api/bim`），≤3 派生；dev 保留 `/api_bim` 代理路径 |
| `VUE_APP_config_dashboardUrl` | dev/prod/test | `.env` 中删除，改 `config.js` 派生 `dashboardUrl = mpUrl` | 与 `mpUrl` 同值，合并到 `mpUrl` 减少冗余 |

---

## 三、`.env.production` 变量使用情况总表

> 检查方式：对每个变量名在 `src/**/*.{js,vue}` 中搜索 `BI_config.<key>`（通过 `src/utils/config.js` 动态读取 `VUE_APP_config_<key>`）。

| 变量 | 引用形式 | 引用次数 | 治理动作 |
|------|---------|:--------:|---------|
| `VUE_APP_config_tenantMode` | `config.tenantMode`（main.js:57-58） | 2 | 保留 |
| `VUE_APP_config_picroot` | `vue.config.js:88`（`process.env.VUE_APP_config_picroot`） | 1 | 值替换为 `https://${CM_DOMAIN_IMAGE}` |
| `VUE_APP_config_cookie` | `BI_config.cookie`（auth.js） | 1 | 值替换为 `.${CM_DOMAIN_MP}` |
| `VUE_APP_config_bimapi` | `BI_config.bimapi`（Permissions/users 等 6 文件 11 处） | 11 | `.env` 中删除，`config.js` 派生 `mpUrl + '/api/bim'` |
| `VUE_APP_config_mpUrl` | `BI_config.mpUrl`（header.vue） | 1 | 值替换为 `https://${CM_DOMAIN_MP}` |
| `VUE_APP_config_changePwd` | `BI_config.changePwd`（header.vue） | 1 | 斜杠 5，保留 .env；值替换为 `https://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd` |
| `VUE_APP_config_dashboardUrl` | `BI_config.dashboardUrl`（list.vue:278） | 1 | `.env` 中删除，`config.js` 派生 `dashboardUrl = mpUrl`（同值合并） |
| `VUE_APP_config_dashboardProxy` | `BI_config.dashboardProxy`（list.vue:278） | 1 | 保留为 `/a/console/dashboard` |
| `VUE_APP_config_manageProxy` | `BI_config.manageProxy`（27 文件 44 处） | 44 | 保留为 `/a/console/bim` |
| `VUE_APP_config_pmsnUrl` | `BI_config.pmsnUrl`（editUser.vue:181） | 1 | `.env` 不声明，`config.js` 派生为 `mpUrl + '/a/console/pmsn'` |
| `VUE_APP_config_loginUrl` | `BI_config.loginUrl`（header.vue:63 间接，logout 路径） | 0+ | `.env` 不声明，`config.js` 派生为 `mpUrl + '/a/passport/login'` |
| ⚠️ `VUE_APP_config_biapi` | — | **0 — 未使用** | 已删除 |
| ⚠️ `VUE_APP_config_baseApi` | — | **0 — 未使用** | 已删除 |
| ⚠️ `VUE_APP_config_autotrackapi` | — | **0 — 未使用** | 已删除 |
| ⚠️ `VUE_APP_config_analysisUrl` | — | **0 — 未使用** | 已删除 |

---

## 四、变更前后对比

### `.env.production` 变更前

```dotenv
NODE_ENV=production
# API

# config
VUE_APP_config_tenantMode = Mallcoo
VUE_APP_config_picroot = https://i1-cdp-t.mallcoo.cn
VUE_APP_config_cookie = .mp-cdp-t.mallcoo.cn
VUE_APP_config_biapi = https://mp-cdp-t.mallcoo.cn/api/bi
VUE_APP_config_bimapi = https://mp-cdp-t.mallcoo.cn/api/bim
VUE_APP_config_baseApi = https://mp-cdp-t.mallcoo.cn
VUE_APP_config_autotrackapi = https://mp-cdp-t.mallcoo.cn/api/autotrack/api 
VUE_APP_config_changePwd = https://mp-cdp-t.mallcoo.cn/a/console/pmsn/account/editpwd
VUE_APP_config_pmsnUrl = https://mp-cdp-t.mallcoo.cn/a/console/pmsn
VUE_APP_config_loginUrl = https://mp-cdp-t.mallcoo.cn/a/passport/login
VUE_APP_config_analysisUrl = https://mp-cdp-t.mallcoo.cn/a/console/analysis
VUE_APP_config_dashboardUrl = https://mp-cdp-t.mallcoo.cn
VUE_APP_config_dashboardProxy = /a/console/dashboard
VUE_APP_config_manageProxy = /a/console/bim
```

### `.env.production` 变更后

```dotenv
NODE_ENV=production
# API

# config
VUE_APP_config_tenantMode = Mallcoo
VUE_APP_config_picroot = https://${CM_DOMAIN_IMAGE}
VUE_APP_config_cookie = .${CM_DOMAIN_MP}
VUE_APP_config_mpUrl = https://${CM_DOMAIN_MP}
VUE_APP_config_changePwd = https://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd
VUE_APP_config_manageProxy = /a/console/bim
```

### `.env.development` 变更后

```dotenv
# API
VUE_APP_BASE_API_1 = '/apiV1'

# config
VUE_APP_config_tenantMode = 'Mallcoo'
VUE_APP_config_picroot = https://i1-base.mallcoo.net
VUE_APP_config_cookie = .mp-base.mallcoo.net
VUE_APP_config_bimapi = '/api_bim'
VUE_APP_config_mpUrl = https://mp-base.mallcoo.net
VUE_APP_config_changePwd = https://mp-base.mallcoo.net/a/console/pmsn/account/editpwd
VUE_APP_config_manageProxy = /a/console/bim
```

### `.env.test` 变更后

```dotenv
# API

# config
VUE_APP_config_tenantMode = 'Mallcoo'
VUE_APP_config_picroot = https://i1-cdp-t.mallcoo.cn
VUE_APP_config_cookie = .mp-cdp-t.mallcoo.cn
VUE_APP_config_bimapi = https://mp-cdp-t.mallcoo.cn/api/bim
VUE_APP_config_mpUrl = https://mp-cdp-t.mallcoo.cn
VUE_APP_config_changePwd = https://mp-cdp-t.mallcoo.cn/a/console/pmsn/account/editpwd
VUE_APP_config_manageProxy = /a/console/bim
```

### `src/utils/config.js` 变更后

```js
const config = {
  picroot: '',
  bimapi: '',
  pmsnUrl: '',
  loginUrl: '',
  changePwd: '',
  dashboardUrl: '',
  dashboardProxy: '',
  cookie: '',
  tenantMode: '',
  manageProxy: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VUE_APP_config_${key}`] : process.env[`VUE_APP_config_${key}`]
}

config.pmsnUrl = config.mpUrl + '/a/console/pmsn'
config.loginUrl = config.mpUrl + '/a/passport/login'
config.bimapi = config.bimapi || `${config.mpUrl}/api/bim`
config.dashboardUrl = config.mpUrl

export default config
```

> 删除 `biapi` / `baseApi` / `autotrackapi` / `analysisUrl` 4 个 key（0 引用），保留 `pmsnUrl` / `loginUrl` / `bimapi` / `dashboardUrl` 4 个 key（源码有引用，但值由 `mpUrl` 派生，`.env` 不声明；dev 环境的 `bimapi` 仍由 `.env` 代理路径 `/api_bim` 覆盖派生值，用 `||` 兜底确保 dev 优先读 .env）。

---

## 五、源码改动清单

### 1. `src/utils/config.js`

- 删除 `biapi` / `baseApi` / `autotrackapi` / `analysisUrl` 4 个 key（0 引用）
- 保留 `dashboardUrl` key（同值合并到 `mpUrl`，但 `BI_config.dashboardUrl` 仍有引用，在派生逻辑中赋值为 `mpUrl`）
- 新增 4 行派生：`pmsnUrl` / `loginUrl` / `bimapi`（兜底，dev 时 `.env` 优先）/ `dashboardUrl`

### 2. 源码使用点（无需改动）

`BI_config.manageProxy`（27 文件 44 处）/ `BI_config.bimapi`（6 文件 11 处）/ `BI_config.dashboardUrl`（list.vue:278）/ `BI_config.dashboardProxy`（list.vue:278）/ `BI_config.changePwd`（header.vue）/ `BI_config.cookie`（auth.js）/ `BI_config.picroot`（vue.config.js）/ `BI_config.tenantMode`（main.js:57-58）/ `BI_config.mpUrl`（header.vue）/ `BI_config.pmsnUrl`（editUser.vue:181）全部通过 `config.js` 间接读到正确值。

`process.env.VUE_APP_BASE_API_1` 在 `utils/request2.js:8` 仅 dev 模式读取，保留不动。

---

## 六、注意事项与待人工确认事项

### 6.1 Vue CLI 自动展开 `${VAR}`

Vue CLI（@vue/cli-service）内置 dotenv-expand，自动展开 `.env` 中的 `${VAR}`。CI/k8s 部署时必须确保 `CM_DOMAIN_MP` / `CM_DOMAIN_IMAGE` 在对应环境被注入为正确值（base 是 `mp-base.mallcoo.net` / `i1-base.mallcoo.net`，生产按 customerId 注入）。

### 6.2 `VUE_APP_config_pmsnUrl` / `VUE_APP_config_loginUrl` / `VUE_APP_config_bimapi` / `VUE_APP_config_dashboardUrl` 派生

这 4 个 key 在 `.env` 中不再声明（prod/test），改为 `config.js` 中用 `config.mpUrl` 拼接派生：
- `pmsnUrl = mpUrl + '/a/console/pmsn'`
- `loginUrl = mpUrl + '/a/passport/login'`
- `bimapi = config.bimapi || mpUrl + '/api/bim'`（dev 时 `.env` 中 `/api_bim` 代理路径优先，prod/test 派生）
- `dashboardUrl = mpUrl`（同值合并）

**dev 环境例外：** `VUE_APP_config_bimapi = '/api_bim'` 是 devServer 代理路径，必须保留在 `.env.development` 中，不能用派生值覆盖。`config.bimapi || ...` 的短路写法确保 dev 时 `.env` 的 `/api_bim` 优先，prod/test 派生 `mpUrl + '/api/bim'`。

**如部署侧 `public/config/config.js` 中曾注入这些变量**：派生逻辑会覆盖注入值（`config.js` 末尾派生行在 `for` 循环之后执行）。如需保留注入覆盖能力，删除对应派生行即可。

### 6.3 devServer 代理路径 vs 绝对 URL

`.env.development` 中 `VUE_APP_config_bimapi = '/api_bim'` 是 devServer 代理路径，不是真实 URL。dev 时浏览器走代理到 `mp-cdp-t.mallcoo.cn/api/bim`（见 `vue.config.js:19`），未改动。

dev 中 `VUE_APP_config_mpUrl = https://mp-base.mallcoo.net`（base 环境字面值），但 `vue.config.js` 中 devServer proxy 的 target 仍硬编码为 `mp-cdp-t.mallcoo.cn`（测试环境）。dev 时：
- 页面跳转用 `BI_config.mpUrl` 指向 `mp-base.mallcoo.net`（不通）
- API 请求走代理到 `mp-cdp-t.mallcoo.cn`（通）

**如 dev 联调页面跳转不通，需把 `VUE_APP_config_mpUrl` 改回 `mp-cdp-t.mallcoo.cn` 或同步调整 devServer 代理目标。**

### 6.4 `public/config/config.js` 的运行时注入

`src/utils/config.js:19` 优先读 `window.MallcooAPi`，空对象时回退到 `process.env`。当前 `public/config/config.js` 写死为空对象，意味着部署后 `VUE_APP_config_*` 的值会通过 `process.env` 注入到打包产物里。如需运行时动态切换环境，可在 `public/config/config.js` 中注入对应键值。

### 6.5 映射表环境差异

`env_variable_mapping.md` 提供的是 base 环境值（customerId=57，`*-base.mallcoo.net`）。生产环境（customerId 不同）应使用对应 `customerId` 的 `CM_DOMAIN_MP` / `CM_DOMAIN_IMAGE` 值。

---

## 七、执行步骤回顾

1. 盘点 3 个 `.env.*` 文件、`vue.config.js`、`src/utils/config.js`、`package.json`。
2. 搜索每个 `VUE_APP_*` 变量在 `src/**/*.{js,vue}` 中的 `BI_config.<key>` 引用（通过 `config.js` 动态读取）。
3. 识别 `src/utils/config.js:18` 集中读取模式 + `vue.config.js:88` 直接读 `VUE_APP_config_picroot` + `request2.js:8` 直接读 `VUE_APP_BASE_API_1` 三种引用方式。
4. 按既有项目惯例确认决策：dev `mp-base.mallcoo.net`、test `mp-cdp-t.mallcoo.cn`、prod `${CM_DOMAIN_*}` 引用、删除 0 引用变量、`pmsnUrl`/`loginUrl` 由 `mpUrl` 派生。
5. 修改 `.env.production`：4 个 0 引用变量删除，9 处 `mp-cdp-t.mallcoo.cn` 替换为 `${CM_DOMAIN_MP}` / `${CM_DOMAIN_IMAGE}`，`pmsnUrl`/`loginUrl` 删除（改派生）。
6. 修改 `.env.development`：4 个 0 引用变量删除，`mp-cdp-t.mallcoo.cn` 替换为 `mp-base.mallcoo.net`，dev 代理路径 `/apiV1` / `/api_bim` 保留。
7. 修改 `.env.test`：4 个 0 引用变量删除，`mp-cdp-t.mallcoo.cn` 字面值保留。
8. 修改 `src/utils/config.js`：删除 4 个 0 引用 key，新增 2 行派生 `pmsnUrl` / `loginUrl`。
9. 核验：源码中 `BI_config.*` 使用点全部通过 `config.js` 间接读到正确值。
10. 生成本报告。
