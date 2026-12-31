# ENV 治理报告

> 生成时间：2026-08-28（四轮修订）
> 项目：bi.a.mp（Vite + Vue 3 + TypeScript）
> 治理范围：`.env.development` 与 `.env.production`，以及 `src/utils/config.ts` / `src/api/base.ts` / `src/components/layout/index.vue`
> 检查范围：所有 `.ts` / `.vue` 源码（排除 `node_modules`、`dist`）
> 映射依据：`/Users/litian.phil/mc/_base/.claude/skills/env-variable-governance/references/env_variable_mapping.md`（base 环境，customerId=57）

---

## 一、本轮治理决策摘要

| 议题 | 用户决策 | 执行结果 |
|------|---------|---------|
| 治理范围 | 仅补 dev/prod 最新规则 | dev/prod 应用 6.5 扁平化 + 路径派生；test/simulation 不动 |
| 同主域名变量合并 | 只保留一个 | `VITE_APP_PASSWORD`/`VITE_APP_PMSN_API` 与 `VITE_APP_LOCAL` 同主域名，删除二者，统一用 `VITE_APP_LOCAL` |
| **完整地址判断依据**（四轮修订） | **域名后斜杠 >3 个的为完整地址，保留在 .env；斜杠 ≤3 个的为短路径，派生** | `accountEditpwd`（`/a/console/pmsn/account/editpwd`，4 个斜杠）保留在 .env；`biapi`/`bimapi`/`loginUrl`（≤3 个斜杠）改为派生 |
| vite.config.ts 展开 | 暂不处理 | `.env.production` 保留 `${CM_DOMAIN_*}` 引用，沿用上一轮展开机制 |

---

## 二、完整地址判断依据（核心规则）

**判断标准：** URL 域名后面的斜杠数量（即路径段深度）

- **斜杠 ≤3 个** → 短路径，从 `mpUrl` 派生，.env 不保留
- **斜杠 >3 个** → 完整地址，保留在 .env

### 示例对比

| 变量 | URL 路径 | 域名后斜杠数 | 治理动作 |
|------|---------|:---------:|---------|
| `biapi` | `http://${CM_DOMAIN_MP}/api/bi/api` | 3 | **派生**：`config.ts` 中 `${mpUrl}/api/bi/api` |
| `bimapi` | `http://${CM_DOMAIN_MP}/api/bim` | 2 | **派生**：`config.ts` 中 `${mpUrl}/api/bim` |
| `loginUrl` | `http://${CM_DOMAIN_MP}/a/passport/login` | 3 | **派生**：`config.ts` 中 `${mpUrl}/a/passport/login` |
| `accountEditpwd` | `http://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd` | 5 | **保留 .env**：路径太深，派生可读性差 |

> **说明：** 斜杠 >3 个的路径属于「业务约定 + 深层路由」，路径段多、可读性差，派生后字符串过长不便维护，保留在 .env 中作为完整地址管理更清晰。

---

## 三、同值变量合并说明

`.env.production` 中 3 个变量同主域名 `http://${CM_DOMAIN_MP}`：

| 变量 | 变更前值 | 变更后 |
|------|---------|---------|
| `VITE_APP_LOCAL` | `http://${CM_DOMAIN_MP}/` | **保留**（合并目标，主域名源） |
| `VITE_APP_PASSWORD` | `http://${CM_DOMAIN_MP}` | **删除**（与 LOCAL 同主域名，合并到 LOCAL） |
| `VITE_APP_PMSN_API` | `http://${CM_DOMAIN_MP}/a/pmsn` | **删除**（与 LOCAL 同主域名，合并到 LOCAL，路径 `/a/pmsn` 移到使用点） |

---

## 四、`.env.production` 变量使用情况总表

| 变量 | 引用形式 | 引用次数 | 治理动作 |
|------|---------|:--------:|---------|
| `VITE_NODE_ENV` | `LuckysheetComponents.vue:8` | 1 | 保留 |
| `VITE_APP_LOCAL` | `import.meta.env.VITE_APP_LOCAL`（13+ 处含 `layout/index.vue:39,40`） | 13+ | 保留（合并目标 + 派生源） |
| `VITE_APP_PIC_ROOT` | 2 处 + `vite.config.ts` | 3 | 保留 |
| `VITE_APP_config_tenantMode` | `config.ts:10` | 1 | 保留 |
| `VITE_APP_config_domain` | `config.ts:11` | 1 | 保留（cookie 域，前导点） |
| `VITE_APP_config_accountEditpwd` | `config.ts` | 1 | **保留 .env**（斜杠 5 个，完整地址） |
| `VITE_APP_config_mpUrl` | `config.ts:12`（fallback） | 1 | 保留（fallback） |
| ⚠️ `VITE_APP_PASSWORD` | `layout/index.vue:39`（原 `signoutUrl`） | 1 | **删除**（同主域名合并到 LOCAL） |
| ⚠️ `VITE_APP_PMSN_API` | `layout/index.vue:40`（原 `passwordUrl`） | 1 | **删除**（同主域名合并到 LOCAL） |
| ⚠️ `VITE_APP_config_biapi` | `config.ts` + `api/base.ts` | 2 | **删除**（斜杠 3 个，派生） |
| ⚠️ `VITE_APP_config_bimapi` | `config.ts` + `api/base.ts` | 2 | **删除**（斜杠 2 个，派生） |
| ⚠️ `VITE_APP_config_loginUrl` | `config.ts` | 1 | **删除**（斜杠 3 个，派生） |

---

## 五、变更前后对比

### `.env.production` 变更后

```dotenv
VITE_NODE_ENV = production

# 站点
VITE_APP_LOCAL = 'http://${CM_DOMAIN_MP}/'
VITE_APP_PIC_ROOT = 'http://${CM_DOMAIN_IMAGE}'

# config
VITE_APP_config_tenantMode = 'Mallcoo'
VITE_APP_config_domain = '.${CM_DOMAIN_MP}'
VITE_APP_config_accountEditpwd = 'http://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd'
```

### `.env.development` 变更后

```dotenv
VITE_NODE_ENV = development

# 站点
VITE_APP_LOCAL = 'http://mp-base.mallcoo.net/'
VITE_APP_PIC_ROOT = 'http://i1-base.mallcoo.net'

# config
VITE_APP_config_tenantMode = 'Mallcoo'
VITE_APP_config_domain = '.mp-base.mallcoo.net'
VITE_APP_config_accountEditpwd = 'http://mp-base.mallcoo.net/a/console/pmsn/account/editpwd'
```

### `src/utils/config.ts` 变更后

```ts
let _window: any = window

const analysisProxy = '/a/console/analysis'
const dashboardProxy = '/a/console/dashboard'
const manageProxy = '/a/console/bim'
const bidataProxy = ''

let SiteHost = '//' + location.hostname
let tenantMode = import.meta.env.VITE_APP_config_tenantMode
let cookie_domain = import.meta.env.VITE_APP_config_domain
let mpUrl = import.meta.env.VITE_APP_LOCAL || import.meta.env.VITE_APP_config_mpUrl

// 路径派生：斜杠 ≤3 个的短路径从 mpUrl 拼接，斜杠 >3 个的完整地址保留在 .env
let baseApi = `${mpUrl}/api/bi/api`
let bimApi = `${mpUrl}/api/bim`
let baseLogin = `${mpUrl}/a/passport/login`
let changePwd = import.meta.env.VITE_APP_config_accountEditpwd

export default {
  tenantMode, SiteHost, baseApi,
  analysisUrl: mpUrl, dashboardUrl: mpUrl,
  baseLogin, changePwd, bigmanage: mpUrl,
  cookie_domain, bimApi, mpUrl, mpmanage: mpUrl,
  analysisProxy, dashboardProxy, manageProxy, bidataProxy,
}
```

### `src/api/base.ts` 变更后

```ts
import request from '@/utils/request_base'
import BI_config from '@/utils/config'

const baseURL_bi = BI_config.bimApi
```

### `src/components/layout/index.vue` 变更后

```ts
propOptions: {
  baseUrl: import.meta.env.VITE_APP_LOCAL,
  menuApi: import.meta.env.VITE_APP_LOCAL,
  signoutUrl: import.meta.env.VITE_APP_LOCAL + 'LoginOut',
  passwordUrl: import.meta.env.VITE_APP_LOCAL + 'a/pmsn',
  handleUrl: import.meta.env.VITE_APP_LOCAL + '/a/publicpage/service',
  imgPath: import.meta.env.VITE_APP_PIC_ROOT,
},
```

### `.env.test` / `.env.simulation` 保持原样（未治理）

---

## 六、源码改动清单

### 1. `src/utils/config.ts`

- `baseApi`/`bimApi`/`baseLogin`：派生（斜杠 ≤3）
- `changePwd`：保留读 `import.meta.env.VITE_APP_config_accountEditpwd`（斜杠 5，完整地址）

### 2. `src/api/base.ts`

- `baseURL_bi` 从 `import.meta.env.VITE_APP_config_bimapi` 改为 `BI_config.bimApi`

### 3. `src/components/layout/index.vue`

- `signoutUrl`：`VITE_APP_PASSWORD + '/LoginOut'` → `VITE_APP_LOCAL + 'LoginOut'`
- `passwordUrl`：`VITE_APP_PMSN_API + '/a/pmsn'` → `VITE_APP_LOCAL + 'a/pmsn'`

### 4. 源码使用点（无需改动）

`BI_config.*` 全部通过 `config.ts` 间接读到正确值。

---

## 七、注意事项与待人工确认事项

### 7.1 Vite 默认不展开 `${VAR}`

沿用上一轮 `.env.base` + `define` 展开机制，否则部署侧需保证 `CM_DOMAIN_MP` / `CM_DOMAIN_IMAGE` 在构建时被注入。

### 7.2 `.env.test` / `.env.simulation` 未治理

仍含三级子域名 `pmsn.mp-cdp-t.mallcoo.cn` 等。`passwordUrl` 改为 `VITE_APP_LOCAL + 'a/pmsn'` 后，test/simulation 构建产物 `passwordUrl` 会指向主域 + 路径，而非原三级子域。

**test/simulation pmsn 服务需支持 `/a/pmsn` 路径**，否则需保留 `VITE_APP_PMSN_API` 变量或调整网关路由。

### 7.3 完整地址判断依据

**斜杠 >3 个保留 .env，斜杠 ≤3 个派生。** 本次仅 `accountEditpwd`（斜杠 5）保留 .env，其余 3 个（`biapi`/`bimapi`/`loginUrl`）派生。

### 7.4 `changePwd` 仍读 env

`changePwd = import.meta.env.VITE_APP_config_accountEditpwd`，.env 中保留该变量。如部署侧需修改 pmsn 修改密码路径（如 `docID` 变化、路由调整），改 .env 即可，无需改源码。

### 7.5 路径派生与 simulation 的冲突

simulation 中 `bimApi` 会从 `mpUrl` 派生为 `https://mp-p.mallcoo.cn/api/bim`，与原 `//bim.mp-p.mallcoo.cn/api`（bim 子域独立）不同。**simulation 构建前需人工验证 bimApi 值**。

### 7.6 devServer 代理仍是 `mp-cdp-t.mallcoo.cn`

dev 时 `VITE_APP_LOCAL = http://mp-base.mallcoo.net/`（字面值），但 API 请求走代理到 `mp-cdp-t.mallcoo.cn`。**如 dev 联调不通，需调整 `VITE_APP_LOCAL` 或 devServer 代理目标。**

### 7.7 映射表环境差异

`env_variable_mapping.md` 是 base 环境值（customerId=57）。生产环境应使用对应 customerId 的 `CM_DOMAIN_MP` 值。

---

## 八、执行步骤回顾

1. 盘点 4 个 `.env.*` 文件、`vite.config.ts`、`src/utils/config.ts`、`src/api/base.ts`、`src/components/layout/index.vue`。
2. 搜索每个 `VITE_APP_*` 变量在 `src/**/*.{ts,vue}` 中的引用。
3. 识别 `VITE_APP_PASSWORD`/`VITE_APP_PMSN_API` 与 `VITE_APP_LOCAL` 同主域名，应合并。
4. 按斜杠数判断：`accountEditpwd`（斜杠 5）保留 .env；`biapi`/`bimapi`/`loginUrl`（斜杠 ≤3）派生。
5. 修改 `.env.production` / `.env.development`：删除 `VITE_APP_PASSWORD`/`VITE_APP_PMSN_API` 和 3 个短路径变量，保留 `accountEditpwd`。
6. 修改 `src/utils/config.ts`：3 个短路径变量派生，`changePwd` 保留读 env。
7. 修改 `src/components/layout/index.vue`：`signoutUrl`/`passwordUrl` 改为从 `VITE_APP_LOCAL` 拼接。
8. `.env.test` / `.env.simulation` 按用户决策保持原样。
9. 核验：源码中 `BI_config.*` 使用点全部通过 `config.ts` 间接读到正确值。
10. 生成本报告。
