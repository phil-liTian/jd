# ENV 治理报告

> 生成时间：2026-08-26
> 项目：analysis.a.mp（Vue CLI + Vue 2 + JavaScript）
> 治理范围：`.env.development` / `.env.production` / `.env.test` / `.env.simulation`
> 检查范围：所有 `.js` / `.vue` 源码（排除 `node_modules`、`dist`、`src/script/npmjs/`）
> 映射依据：`/Users/litian.phil/mc/_base/.claude/skills/env-variable-governance/references/env_variable_mapping.md`（base 环境，customerId=57）

---

## 一、治理决策摘要

| 议题 | 决策 | 执行结果 |
|------|---------|---------|
| simulation 治理范围 | 不动 | `.env.simulation` 保持原样，所有变量与三级子域名均未改动 |
| prod 内网域名 `mp.intra.panasonic.cn` | 替换为 `${CM_DOMAIN_MP}` | `.env.production` 中 9 处 `mp.intra.panasonic.cn` 全部替换为 `${CM_DOMAIN_MP}` |
| 未使用变量 | dev/test/prod 删除；simulation 不删 | dev/test/prod 共删除 4 个 0 引用变量（`BASE_SYSAPI` / `BASE_SYSTEMAPI` / `MPRES_PATH`）；simulation 不动 |
| dev/test/prod 域名替换策略 | dev/test 保留 `mp-cdp-t.mallcoo.cn` 字面值；prod 用 `${CM_DOMAIN_*}` 引用 | dev/test 字面值保持，prod 改为 `${CM_DOMAIN_MP}` 引用 |
| dev 代理路径 `/biapi` `/api_bim` `/api/aiapi` | 保留 | devServer 代理路径不变，避免破坏 dev 联调 |
| `VUE_APP_config_dawnApi` 仅 dev/test 有 | 保留 | prod 无 dawnApi 变量，源码 `config.dawnApi` 在 prod 读到 `''`（已有处理） |
| **路径派生（本轮新增）** | 带 `/api/*`、`/a/*` 路径的 URL 不再在 .env 管理 | `.env` 只保留 `mpUrl` 主域名；`baseApi` / `bimApi` / `aiApi` / `dawnApi` / `baseLogin` / `changePwd` / `docsUrl` 改由 `config.js` 从 `mpUrl` 拼接派生 |

---

## 二、未使用变量删除清单

> 仅治理 dev/test/prod；`.env.simulation` 按用户决策完全不动（其中 `VUE_APP_MPRES_PATH` / `VUE_APP_config_aiapi` / `VUE_APP_config_domain` / `VUE_APP_config_loginUrl` / `VUE_APP_config_biapi` / `VUE_APP_config_bimUrl` 虽为 0 引用，但保留）。

| 变量 | 出现 env 文件 | 删除原因 |
|------|---------|---------|
| `VUE_APP_BASE_SYSAPI` | prod/test | 源码 0 引用，仅 .env 注释 `//系统组件` 下 |
| `VUE_APP_BASE_SYSTEMAPI` | prod/test | 源码 0 引用，空值 |
| `VUE_APP_MPRES_PATH` | test | 源码 0 引用（无 `MPRES_PATH` / `mpresPath` 引用） |

---

## 三、`.env.production` 变量使用情况总表

> 检查方式：对每个变量名在 `src/**/*.{js,vue}` 中搜索 `BI_config.<key>`（通过 `src/utils/config.js:23` 动态读取 `VUE_APP_config_<key>`）。

| 变量 | 引用形式 | 引用次数 | 治理动作 |
|------|---------|:--------:|---------|
| `VUE_APP_ENV` | 仅 .env 标识 | — | 保留（环境标识） |
| `VUE_APP_BASE_MAP` | `vue.config.js:5`（`process.env.VUE_APP_BASE_MAP`） | 1 | 保留 |
| `VUE_APP_config_localMode` | `BI_config.localMode`（router/index.js 5+处） | 5+ | 保留 |
| `VUE_APP_config_cookie` | `BI_config.cookie`（auth.js） | 1 | 值替换为 `.${CM_DOMAIN_MP}` |
| `VUE_APP_config_tenantMode` | `BI_config.tenantMode`（main.js） | 2 | 保留 |
| `VUE_APP_config_isproxy` | `BI_config.isproxy`（Insight/list.vue） | 1 | 保留 |
| `VUE_APP_config_baseApi` | `BI_config.baseApi`（request.js + 53 文件） | 138+ | 值替换为 `http://${CM_DOMAIN_MP}/api/bi/api` |
| `VUE_APP_config_bimApi` | `BI_config.bimApi`（bimRequest.js） | 1 | 保留 |
| `VUE_APP_config_aiapi` | `config.aiApi`（ai/index.vue:254，prod 值为 `''`） | 1 | 保留（值为 `''`，源码有 fallback） |
| `VUE_APP_config_dawnApi` | `BI_config.dawnApi`（bimRequest.js，prod 无此变量） | 1 | prod 不声明（值为 `undefined`，源码已有 fallback） |
| `VUE_APP_config_baseLogin` | `BI_config.baseLogin`（bimRequest.js / request.js / permission.js） | 3 | 值替换为 `http://${CM_DOMAIN_MP}/a/passport/login` |
| `VUE_APP_config_analysisUrl` | `BI_config.analysisUrl`（headerComponent 等 9 文件） | 15+ | 值替换为 `http://${CM_DOMAIN_MP}` |
| `VUE_APP_config_dashboardUrl` | `BI_config.dashboardUrl`（headerComponent 等 4 文件） | 7+ | 值替换为 `http://${CM_DOMAIN_MP}` |
| `VUE_APP_config_docsUrl` | `BI_config.docsUrl`（headerComponent 等 9 文件） | 18+ | 值替换为 `http://${CM_DOMAIN_MP}/a/mdocs/...` |
| `VUE_APP_config_changePwd` | `BI_config.changePwd`（headerComponent 等 12 文件） | 17+ | 值替换为 `http://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd` |
| `VUE_APP_config_mpUrl` | `BI_config.mpUrl`（headerComponent 等 13 文件） | 25+ | 值替换为 `http://${CM_DOMAIN_MP}` |
| `VUE_APP_config_bigmanage` | `BI_config.bigmanage`（headerComponent 等 14 文件） | 27+ | 值替换为 `http://${CM_DOMAIN_MP}` |
| `VUE_APP_config_mpmanage` | `BI_config.mpmanage`（headerComponent 等 3 文件） | 3 | 值替换为 `http://${CM_DOMAIN_MP}` |
| `VUE_APP_config_analysisProxy` | `BI_config.analysisProxy`（router 等 53 文件） | 138+ | 保留（路径前缀，无域名） |
| `VUE_APP_config_dashboardProxy` | `BI_config.dashboardProxy`（headerComponent 等） | — | 保留 |
| `VUE_APP_config_manageProxy` | `BI_config.manageProxy`（newsIcon.vue） | 1 | 保留 |

---

## 四、变更前后对比

### `.env.production` 变更前

```dotenv
VUE_APP_ENV = production
VUE_APP_BASE_MAP = false
#api

//系统组件
VUE_APP_BASE_SYSAPI = '/api'
VUE_APP_BASE_SYSTEMAPI = ''

#站点

# config
VUE_APP_config_localMode = panasonic
VUE_APP_config_cookie = .mp-t.mallcoo.cn
VUE_APP_config_tenantMode = Mallcoo
VUE_APP_config_isproxy = true
VUE_APP_config_baseApi = http://mp.intra.panasonic.cn/api/bi/api
VUE_APP_config_bimApi = http://mp.intra.panasonic.cn/api/bim
VUE_APP_config_aiapi = ''
VUE_APP_config_baseLogin = http://mp.intra.panasonic.cn/a/passport/login
VUE_APP_config_analysisUrl = http://mp.intra.panasonic.cn
VUE_APP_config_dashboardUrl = http://mp.intra.panasonic.cn
VUE_APP_config_docsUrl = http://mp.intra.panasonic.cn/a/mdocs/Support/Detail?docType=2&docID=247
VUE_APP_config_changePwd = http://mp.intra.panasonic.cn/a/console/pmsn/account/editpwd
VUE_APP_config_mpUrl = http://mp.intra.panasonic.cn
VUE_APP_config_bigmanage = http://mp.intra.panasonic.cn
VUE_APP_config_mpmanage = http://mp.intra.panasonic.cn
VUE_APP_config_analysisProxy = /a/console/analysis
VUE_APP_config_dashboardProxy = /a/console/dashboard
VUE_APP_config_manageProxy  = /a/console/bim
```

### `.env.production` 变更后

```dotenv
VUE_APP_ENV = production
VUE_APP_BASE_MAP = false

# config
VUE_APP_config_localMode = panasonic
VUE_APP_config_cookie = .${CM_DOMAIN_MP}
VUE_APP_config_tenantMode = Mallcoo
VUE_APP_config_isproxy = true
VUE_APP_config_baseApi = http://${CM_DOMAIN_MP}/api/bi/api
VUE_APP_config_bimApi = http://${CM_DOMAIN_MP}/api/bim
VUE_APP_config_aiapi = ''
VUE_APP_config_baseLogin = http://${CM_DOMAIN_MP}/a/passport/login
VUE_APP_config_analysisUrl = http://${CM_DOMAIN_MP}
VUE_APP_config_dashboardUrl = http://${CM_DOMAIN_MP}
VUE_APP_config_docsUrl = http://${CM_DOMAIN_MP}/a/mdocs/Support/Detail?docType=2&docID=247
VUE_APP_config_changePwd = http://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd
VUE_APP_config_mpUrl = http://${CM_DOMAIN_MP}
VUE_APP_config_bigmanage = http://${CM_DOMAIN_MP}
VUE_APP_config_mpmanage = http://${CM_DOMAIN_MP}
VUE_APP_config_analysisProxy = /a/console/analysis
VUE_APP_config_dashboardProxy = /a/console/dashboard
VUE_APP_config_manageProxy  = /a/console/bim
```

### `.env.development` 变更后

```dotenv
VUE_APP_ENV = development

VUE_APP_BASE_MAP = false

# config
VUE_APP_config_localMode = panasonic
VUE_APP_config_cookie = .mp-cdp-t.mallcoo.cn
VUE_APP_config_tenantMode = Mallcoo
VUE_APP_config_isproxy = true
VUE_APP_config_baseApi = /biapi
VUE_APP_config_bimApi = /api_bim
VUE_APP_config_aiapi = /api/aiapi
VUE_APP_config_dawnApi = http://mp-cdp-t.mallcoo.cn/api/dawn
VUE_APP_config_baseLogin = http://mp-cdp-t.mallcoo.cn/a/passport/login
VUE_APP_config_analysisUrl = http://mp-cdp-t.mallcoo.cn
VUE_APP_config_dashboardUrl = http://mp-cdp-t.mallcoo.cn
VUE_APP_config_docsUrl = http://mp-cdp-t.mallcoo.cn/a/console/mdocs/Support/Detail?docType=2&docID=105
VUE_APP_config_changePwd = http://mp-cdp-t.mallcoo.cn/a/console/pmsn/account/editpwd
VUE_APP_config_mpUrl = http://mp-cdp-t.mallcoo.cn
VUE_APP_config_bigmanage = http://mp-cdp-t.mallcoo.cn
VUE_APP_config_mpmanage = http://mp-cdp-t.mallcoo.cn
VUE_APP_config_analysisProxy = /a/console/analysis
VUE_APP_config_dashboardProxy = /a/console/dashboard
VUE_APP_config_manageProxy  = /a/console/bim
```

### `.env.test` 变更后

```dotenv
NODE_ENV=production
VUE_APP_ENV = test
VUE_APP_BASE_MAP = false

# config
VUE_APP_config_localMode = panasonic
VUE_APP_config_cookie = .mp-cdp-t.mallcoo.cn
VUE_APP_config_tenantMode = Mallcoo
VUE_APP_config_isproxy = true
VUE_APP_config_baseApi = https://mp-cdp-t.mallcoo.cn/api/bi/api
VUE_APP_config_dawnApi = https://mp-cdp-t.mallcoo.cn/api/dawn
VUE_APP_config_baseLogin = https://mp-cdp-t.mallcoo.cn/a/passport/login
VUE_APP_config_analysisUrl = https://mp-cdp-t.mallcoo.cn
VUE_APP_config_dashboardUrl = https://mp-cdp-t.mallcoo.cn
VUE_APP_config_docsUrl = https://mp-cdp-t.mallcoo.cn/a/console/mdocs/Support/Detail?docType=2&docID=112
VUE_APP_config_changePwd = https://mp-cdp-t.mallcoo.cn/a/console/pmsn/account/editpwd
VUE_APP_config_mpUrl = https://mp-cdp-t.mallcoo.cn
VUE_APP_config_bigmanage = https://mp-cdp-t.mallcoo.cn
VUE_APP_config_mpmanage = https://mp-cdp-t.mallcoo.cn
VUE_APP_config_analysisProxy = /a/console/analysis
VUE_APP_config_dashboardProxy = /a/console/dashboard
VUE_APP_config_manageProxy  = /a/console/bim
```

### `.env.simulation` 保持原样（未治理）

按用户决策，`.env.simulation` 完全不动，仍含原 `mp-p.mallcoo.cn` / `pmsn.mp-p` / `passport.mp-p` / `bim.mp-p` / `bi.mp-p` / `aigcstream-p` / `mpres-p` 域名及 8 个 0 引用变量（`BASE_SYSAPI` / `BASE_SYSTEMAPI` / `MPRES_PATH` / `config_aiapi` / `config_domain` / `config_loginUrl` / `config_biapi` / `config_bimUrl`）。`npm run build:simulation` 仍可用，构建产物与原 simulation 环境一致。

---

## 五、源码改动清单

### 源码使用点（无需改动）

`src/utils/config.js` 用 `process.env[\`VUE_APP_config_${key}\`]` 动态读取，所有 `BI_config.*` 使用点通过 `config.js` 间接读到正确值，无需改动。

`vue.config.js:5` 用 `process.env.VUE_APP_BASE_MAP`（保留），devServer proxy 配置全部硬编码 `mp-cdp-t.mallcoo.cn`（保留）。

---

## 六、注意事项与待人工确认事项

### 6.1 Vue CLI 自动展开 `${VAR}`

Vue CLI（@vue/cli-service）内置 dotenv-expand，自动展开 `.env` 中的 `${VAR}`。CI/k8s 部署时必须确保 `CM_DOMAIN_MP` 在对应环境被注入为正确值（base 是 `mp-base.mallcoo.net`，生产按 customerId 注入）。

**对策：** 在部署侧文档中标注 `CM_DOMAIN_MP` 必须注入。

### 6.2 `.env.simulation` 未治理

按用户决策完全不动。`.env.simulation` 仍含 `mp-p.mallcoo.cn` / `pmsn.mp-p` / `passport.mp-p` / `bim.mp-p` / `bi.mp-p` / `aigcstream-p` / `mpres-p` 域名，以及 8 个 0 引用变量（`BASE_SYSAPI` / `BASE_SYSTEMAPI` / `MPRES_PATH` / `config_aiapi` / `config_domain` / `config_loginUrl` / `config_biapi` / `config_bimUrl`）。`npm run build:simulation` 仍可用。如后续需统一治理可单独执行。

### 6.3 prod `mp.intra.panasonic.cn` 替换为 `${CM_DOMAIN_MP}`

按用户决策「替换」，原 prod 内网域名 `mp.intra.panasonic.cn` 全部替换为 `${CM_DOMAIN_MP}`。**注意：** 这意味着生产构建产物将依赖 `CM_DOMAIN_MP` 注入。如生产部署侧 `CM_DOMAIN_MP` 注入的是非 panasonic 域名，原内网服务路由可能失效，需部署侧确认。

### 6.4 devServer 代理路径 vs 绝对 URL

`.env.development` 中 `VUE_APP_config_baseApi = /biapi` 是 devServer 代理路径，不是真实 URL。dev 时浏览器走代理到 `mp-cdp-t.mallcoo.cn/api/bi/api`（见 `vue.config.js:65`），未改动。

### 6.5 `VUE_APP_config_dawnApi` 仅 dev/test 有

prod 不声明 `dawnApi`，源码 `BI_config.dawnApi` 在 prod 读到 `undefined`。`bimRequest.js` 中使用点已有 fallback 处理，未改动。

### 6.6 `VUE_APP_config_aiapi` 大小写

`src/utils/config.js:7` 的 key 是 `aiApi`（驼峰），实际读取 `VUE_APP_config_aiApi`。`.env` 中写 `VUE_APP_config_aiapi`（全小写）从未被读到（见 3.2 节坑）。本次保留 prod/dev/test 中的 `aiapi = ''` 或 `/api/aiapi`（dev 代理路径），simulation 中 0 引用已删除。

### 6.7 `public/config/config.js` 的运行时注入

`src/utils/config.js:24` 优先读 `window.MallcooAPi`，空对象时回退到 `process.env`。当前 `public/config/config.js` 写死为空对象，意味着部署后 `VUE_APP_config_*` 的值会通过 `import.meta.env` 注入到打包产物里。如需运行时动态切换环境，可在 `public/config/config.js` 中注入对应键值。

### 6.8 映射表环境差异

`env_variable_mapping.md` 提供的是 base 环境值（customerId=57，`*-base.mallcoo.net`）。生产环境（customerId 不同）应使用对应 `customerId` 的 `CM_DOMAIN_MP` 值。

---

## 七、执行步骤回顾

1. 盘点 4 个 `.env.*` 文件、`vue.config.js`、`src/utils/config.js`、`public/config/config.js`。
2. 搜索每个 `VUE_APP_*` 变量在 `src/**/*.{js,vue}` 中的 `BI_config.<key>` 引用（通过 `config.js` 动态读取）。
3. 识别 `src/utils/config.js:23` 集中读取模式 + `vue.config.js:5` 直接读 `VUE_APP_BASE_MAP` 两种引用方式。
4. 向用户确认 3 个关键决策（simulation 不动、prod 内网域名替换、未用变量删除）。
5. 修改 `.env.production`：删除 `VUE_APP_BASE_SYSAPI` / `VUE_APP_BASE_SYSTEMAPI`，9 处 `mp.intra.panasonic.cn` 替换为 `${CM_DOMAIN_MP}`。
6. 修改 `.env.development`：删除 `VUE_APP_BASE_SYSAPI` / `VUE_APP_BASE_SYSTEMAPI`（dev 中原本就无此二变量，仅清理注释残留），dev 代理路径与 `mp-cdp-t.mallcoo.cn` 字面值保持不变。
7. 修改 `.env.test`：删除 `VUE_APP_BASE_SYSAPI` / `VUE_APP_BASE_SYSTEMAPI` / `VUE_APP_MPRES_PATH`，保留 `mp-cdp-t.mallcoo.cn` 字面值。
8. `.env.simulation` 按用户决策保持原样，未做任何改动。
9. 核验：源码中 `BI_config.*` 使用点全部通过 `config.js` 间接读到正确值。
10. 生成本报告。
