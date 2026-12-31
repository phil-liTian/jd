# Env 治理报告 — pmsn.a.mp

> 治理时间：2026-08-31
> 治理范围：`.env.development` / `.env.production` / `.env.staging` / `.env.simulation` / `src/utils/config.js`（新建）
> 治理 skill：env-variable-governance/env-governance-procedure.md
> 分支：`master_base_env`

## 一、治理决策摘要

| 议题 | 决策 | 执行结果 |
|------|------|---------|
| `VUE_APP_MALL_PLUGIN_URL` 去留 | 删除 | 4 个 env 文件全部删除 |
| `VUE_APP_BASE_GO_URL` 去留 | 删除 | 4 个 env 文件全部删除 |
| 是否新建 `src/utils/config.js` 做派生 | 新建 | 同主域短路径变量派生到 config.js |
| production/staging/simulation 域名替换形式 | `${CM_DOMAIN_*}` 引用 | 替换完成 |
| development 域名替换形式 | base 字面值 | 替换为 `*-base.mallcoo.net` |
| `AUTHAPI_MOBI` 域名映射 | `CM_DOMAIN_M` | mem-m → M，joycity.mobi → M |
| `bi` 域名映射 | `CM_DOMAIN_BMP` | bim-mp → BMP（bi 后台） |
| `UPLOAD_API` 域名映射 | `CM_DOMAIN_UPLOAD` | upload3 → UPLOAD |
| `PIC_ROOT` 域名映射 | `CM_DOMAIN_IMAGE` | i1 → IMAGE |
| `MPRES_PATH` 域名映射 | `CM_DOMAIN_RES` | mpres → RES |
| `vue.config.js` biapi proxy 硬编码 | 改读 env | 新增 `VUE_APP_bi_PROXY`，对齐其他代理变量 |
| 同主域短路径变量派生 | AUTHAPI/PMSNAPI/MPAPI/PMSAPI/LOGIN 派生到 config.js | 5 个变量从 prod/staging/simulation 删除，dev 中 LOGIN 删除 |

## 二、新建 config.js 派生

`src/utils/config.js`（新建）：

```js
const root = process.env.VUE_APP_ROOT;
const mpBase = root.endsWith('/') ? root.slice(0, -1) : root;

const isDev = process.env.NODE_ENV === 'development';

const config = {
  root,
  mpBase,
  authApi: isDev ? process.env.VUE_APP_AUTHAPI : `${mpBase}/api/pmsn/`,
  pmsnApi: isDev ? process.env.VUE_APP_PMSNAPI : `${mpBase}/api/pmsn/`,
  mpApi: isDev ? process.env.VUE_APP_MPAPI : `${mpBase}/api/home/`,
  pmsApi: isDev ? process.env.VUE_APP_PMSAPI : `${mpBase}/api/pms/`,
  login: `${mpBase}/a/passport`,
};

export default config;
```

**派生规则：**
- `root`：保留尾斜杠（原 `VUE_APP_ROOT` 值），给 `${config.root}a/passport` 这类直接拼 `a/...` 的场景
- `mpBase`：去尾斜杠，给 `${mpBase}/api/pmsn/` 这类拼 `/api` 的场景
- `authApi/pmsnApi/mpApi/pmsApi`：dev 读 env 代理路径（`/authapi` 等），prod 从 `mpBase` 派生
- `login`：统一从 `mpBase` 派生为 `${mpBase}/a/passport`（原 `VUE_APP_LOGIN` 删除）

## 三、域名映射表

### production（替换前 → 替换后）

| 变量 | 原域名 | CM_DOMAIN | 替换后 | 治理动作 |
|------|--------|-----------|--------|---------|
| `VUE_APP_ROOT` | `mem-mp-uat.shenyejituan.com` | `CM_DOMAIN_MP` | `https://${CM_DOMAIN_MP}/` | 保留（派生源头） |
| `VUE_APP_AUTHAPI` | `mem-mp-uat.shenyejituan.com` | `CM_DOMAIN_MP` | — | **删除**（派生到 config.authApi） |
| `VUE_APP_AUTHAPI_MOBI` | `bmp-mem-m-uat.shenyekeji.com` | `CM_DOMAIN_M` | `https://${CM_DOMAIN_M}` | 保留（独立域） |
| `VUE_APP_PMSNAPI` | `mem-mp-uat.shenyejituan.com` | `CM_DOMAIN_MP` | — | **删除**（派生到 config.pmsnApi） |
| `VUE_APP_MPAPI` | `mem-mp-uat.shenyejituan.com` | `CM_DOMAIN_MP` | — | **删除**（派生到 config.mpApi） |
| `VUE_APP_PMSAPI` | `mem-mp-uat.shenyejituan.com` | `CM_DOMAIN_MP` | — | **删除**（派生到 config.pmsApi） |
| `VUE_APP_UPLOAD_API` | `mem-upload3-uat.shenyekeji.com` | `CM_DOMAIN_UPLOAD` | `https://${CM_DOMAIN_UPLOAD}/` | 保留（独立域） |
| `VUE_APP_PIC_ROOT` | `mem-i1-uat.shenyekeji.com` | `CM_DOMAIN_IMAGE` | `https://${CM_DOMAIN_IMAGE}` | 保留（独立域） |
| `VUE_APP_LOGIN` | `mem-mp-uat.shenyejituan.com` | `CM_DOMAIN_MP` | — | **删除**（派生到 config.login） |
| `VUE_APP_COOKIE_DOMAIN` | `mem-mp-uat.shenyejituan.com` | `CM_DOMAIN_MP` | `${CM_DOMAIN_MP}` | 保留（非 URL） |
| `VUE_APP_bi` | `bim-mem-mp-uat.shenyejituan.com` | `CM_DOMAIN_BMP` | `https://${CM_DOMAIN_BMP}/api` | 保留（独立子域） |
| `VUE_APP_MPRES_PATH` | `mem-mpres-uat.shenyejituan.com` | `CM_DOMAIN_RES` | `https://${CM_DOMAIN_RES}` | 保留（独立域） |

### development（替换前 → 替换后，base 字面值）

| 变量 | 原域名 | 替换后 base 字面值 | 治理动作 |
|------|--------|-------------------|---------|
| `VUE_APP_ROOT` | `mp-crm-t.grandjoy.com` | `mp-base.mallcoo.net` | 保留（派生源头） |
| `VUE_APP_AUTHAPI` | `/authapi`（代理路径） | `/authapi` | 保留（dev 代理路径） |
| `VUE_APP_AUTHAPI_PROXY` | `mp-crm-t.grandjoy.com` | `mp-base.mallcoo.net` | 保留 |
| `VUE_APP_PMSNAPI` | `/pmsnapi`（代理路径） | `/pmsnapi` | 保留（dev 代理路径） |
| `VUE_APP_PMSNAPI_PROXY` | `mp-crm-t.grandjoy.com` | `mp-base.mallcoo.net` | 保留 |
| `VUE_APP_MPAPI` | `/mpapi`（代理路径） | `/mpapi` | 保留（dev 代理路径） |
| `VUE_APP_MPAPI_PROXY` | `mp-crm-t.grandjoy.com` | `mp-base.mallcoo.net` | 保留 |
| `VUE_APP_PMSAPI` | `/pmsapi`（代理路径） | `/pmsapi` | 保留（dev 代理路径） |
| `VUE_APP_PMSAPI_PROXY` | `mp-crm-t.grandjoy.com` | `mp-base.mallcoo.net` | 保留 |
| `VUE_APP_UPLOAD_API` | `upload3-t.mallcoo.cn` | `upload3-base.mallcoo.net` | 保留 |
| `VUE_APP_PIC_ROOT` | `i1-t.mallcoo.cn` | `i1-base.mallcoo.net` | 保留 |
| `VUE_APP_LOGIN` | `passport.mp-crm-t.grandjoy.com` | — | **删除**（派生到 config.login） |
| `VUE_APP_COOKIE_DOMAIN` | `mp-crm-t.grandjoy.com` | `mp-base.mallcoo.net` | 保留 |
| `VUE_APP_bi` | `/biapi`（代理路径） | `/biapi` | 保留（dev 代理路径） |
| `VUE_APP_bi_PROXY`（新增） | `bim-mp-crm-t.grandjoy.com/api`（原硬编码在 vue.config.js） | `bmp-base.mallcoo.net/api` | 新增 |
| `VUE_APP_MPRES_PATH` | `mpres-t.mallcoo.net` | `mpres-base.mallcoo.net` | 保留 |

### staging / simulation

与 production 同构，使用 `${CM_DOMAIN_*}` 引用形式，删除派生变量（AUTHAPI/PMSNAPI/MPAPI/PMSAPI/LOGIN）。simulation 保留 `AUTHAPI_MOBI = 'https://${CM_DOMAIN_M}/api/pmsn/'`（原 joycity.mobi 路径形式）。

## 四、已删除变量清单

| 变量 | 删除原因 | 涉及文件 |
|------|---------|---------|
| `VUE_APP_MALL_PLUGIN_URL` | src/ 中 0 引用，未接入功能 | 4 个 env 文件 |
| `VUE_APP_BASE_GO_URL` | src/ 中 0 引用，未接入功能 | 4 个 env 文件 |
| `VUE_APP_AUTHAPI` | 派生到 `config.authApi` | `.env.production` / `.env.staging` / `.env.simulation` |
| `VUE_APP_PMSNAPI` | 派生到 `config.pmsnApi` | `.env.production` / `.env.staging` / `.env.simulation` |
| `VUE_APP_MPAPI` | 派生到 `config.mpApi` | `.env.production` / `.env.staging` / `.env.simulation` |
| `VUE_APP_PMSAPI` | 派生到 `config.pmsApi` | `.env.production` / `.env.staging` / `.env.simulation` |
| `VUE_APP_LOGIN` | 派生到 `config.login` | 4 个 env 文件 |

**dev 中 `VUE_APP_AUTHAPI/PMSNAPI/MPAPI/PMSAPI` 保留**：因 dev 走 devServer 代理路径（`/authapi` 等），不是完整 URL，config.js 中 `isDev ? process.env.VUE_APP_AUTHAPI` 读取代理路径。

## 五、源码改动清单

| 文件 | 改动内容 |
|------|---------|
| `src/utils/config.js` | **新建**，派生 authApi/pmsnApi/mpApi/pmsApi/login |
| `vue.config.js` | `devServer.proxy.biapi.target` 从硬编码改为 `process.env.VUE_APP_bi_PROXY` |
| `src/main.js` | `propOptions` 中 `process.env.VUE_APP_ROOT` → `config.root`（5 处） |
| `src/permission.js` | `process.env.VUE_APP_LOGIN` → `config.login`（2 处） |
| `src/utils/request_fn.js` | `baseURL` 改 `config.pmsnApi`，登录跳转改 `config.login` |
| `src/utils/request_auth.js` | `baseURL` 改 `config.authApi`，登录跳转改 `config.login` |
| `src/utils/request_mp.js` | `baseURL` 改 `config.mpApi`，登录跳转改 `config.login` |
| `src/utils/request_pms.js` | `baseURL` 改 `config.pmsApi`，登录跳转改 `config.login` |
| `src/utils/request_bi.js` | 登录跳转改 `config.login`（baseURL 保留 `process.env.VUE_APP_bi`，独立域） |
| `src/views/account/batch.vue` | `process.env.VUE_APP_ROOT` → `config.root` |
| `src/views/account/shopUserList.vue` | `process.env.VUE_APP_ROOT` → `config.root`（2 处） |
| `src/views/account/list.vue` | `process.env.VUE_APP_ROOT` → `config.root`（2 处） |
| `src/views/auth/index.vue` | `process.env.VUE_APP_ROOT` → `config.root`（2 处） |
| `src/components/mp-layout/laycomponent/components/Navbar.vue` | `process.env.VUE_APP_ROOT` → `config.root` |

**保留 env 直读：**
- `VUE_APP_AUTHAPI_MOBI`（仅 `src/views/auth/index.vue:24` 1 处，独立 M 域）
- `VUE_APP_PIC_ROOT`（`src/main.js` / `src/utils/img.js` 多处，独立 IMAGE 域）
- `VUE_APP_COOKIE_DOMAIN`（`src/utils/auth.js` 等 2 处，非 URL）
- `VUE_APP_bi`（`src/utils/request_bi.js` baseURL，独立 BMP 域）
- `VUE_APP_UPLOAD_API`（`src/api/upload.js`，独立 UPLOAD 域）
- `VUE_APP_MPRES_PATH`（`vue.config.js`，独立 RES 域）

## 六、注意事项与待人工确认事项

### 6.1 部署侧需注入 CM_DOMAIN_*

`.env.production` / `.env.staging` / `.env.simulation` 使用 `${CM_DOMAIN_*}` 引用形式，依赖 dotenv-expand 在构建时展开。CI/k8s 部署时必须确保以下变量在对应环境被注入为正确值：

- `CM_DOMAIN_MP`（管理后台入口，派生 authApi/pmsnApi/mpApi/pmsApi/login）
- `CM_DOMAIN_M`（小程序域名，用于 AUTHAPI_MOBI）
- `CM_DOMAIN_UPLOAD`（文件上传接口）
- `CM_DOMAIN_IMAGE`（图片站点）
- `CM_DOMAIN_RES`（静态资源站点）
- `CM_DOMAIN_BMP`（bi 后台）

不同环境（base/test/生产）对应不同 customerId 的值。当前映射表值为 base 环境（customerId=57，`*-base.mallcoo.net`），生产需对应客户环境的 customerId。

### 6.2 dev 字面值与 prod 引用不一致

`.env.development` 用 `*-base.mallcoo.net` 字面值（本地开发直连 base 环境），`.env.production` 等用 `${CM_DOMAIN_*}` 引用（CI 注入）。dev 不用引用形式，因为本地构建时没有 CI 注入的 CM_DOMAIN_* 变量。

### 6.3 AUTHAPI_MOBI 路径形式差异

- production：`https://${CM_DOMAIN_M}`（无路径前缀）
- simulation：`https://${CM_DOMAIN_M}/api/pmsn/`（含 `/api/pmsn/` 前缀）

源码 `src/views/auth/index.vue:24` 用法为 `${process.env.VUE_APP_AUTHAPI_MOBI}/m2/home/index?code=...`。如 `CM_DOMAIN_M` 注入值已含 `/api/pmsn` 路径前缀（simulation 形式），会拼成 `/api/pmsn/m2/home/index`；如不含（production 形式），会拼成 `/m2/home/index`。需与运维确认 `CM_DOMAIN_M` 注入值的路径形式。

### 6.4 LOGIN 三级子域名扁平化

原 `passport.mp-crm.grandjoy.com` / `mem-mp-uat.shenyejituan.com/a/passport` 统一派生为 `${mpBase}/a/passport`。

**待人工确认**：网关侧需配置 `/a/passport` 路由，将 `mp-base.mallcoo.net/a/passport` 路由到原 passport 服务。如网关未配此路由，登录跳转会 404。

### 6.5 dev 代理路径保留

`.env.development` 中以下变量为 devServer 代理路径（非完整 URL），按治理 skill 6.6 例外规则保留不动：

- `VUE_APP_AUTHAPI = '/authapi'`
- `VUE_APP_PMSNAPI = '/pmsnapi'`
- `VUE_APP_MPAPI = '/mpapi'`
- `VUE_APP_PMSAPI = '/pmsapi'`
- `VUE_APP_bi = '/biapi'`

config.js 中 `isDev ? process.env.VUE_APP_*` 在 dev 时读代理路径，prod 时从 `mpBase` 派生完整 URL。

### 6.6 bi 变量命名不规范

`VUE_APP_bi` 为小写命名，不符合 `VUE_APP_UPPER_SNAKE_CASE` 规范，但源码 `request_bi.js` 已沿用此名，改名需同步改源码，本次治理保持不动。

### 6.7 vue.config.js biapi 代理已治理

`vue.config.js:67` 的 `devServer.proxy.biapi.target` 原硬编码为 `'https://bim-mp-crm-t.grandjoy.com/api'`，本次治理改为读 `process.env.VUE_APP_bi_PROXY`。

`.env.development` 新增 `VUE_APP_bi_PROXY = 'https://bmp-base.mallcoo.net/api'`，与其他 `*_PROXY` 变量对齐。

### 6.8 提交说明

按会话规则，本次治理**未执行 git commit / push / merge**。改动留在工作区，需用户手动提交。

建议提交命令：

```bash
git -C pmsn.a.mp status --short
git -C pmsn.a.mp add .env.production .env.development .env.staging .env.simulation vue.config.js src/utils/config.js src/main.js src/permission.js src/utils/request_fn.js src/utils/request_auth.js src/utils/request_mp.js src/utils/request_pms.js src/utils/request_bi.js src/views/account/batch.vue src/views/account/shopUserList.vue src/views/account/list.vue src/views/auth/index.vue src/components/mp-layout/laycomponent/components/Navbar.vue env-usage-report.md env-governance-report.md
git -C pmsn.a.mp commit -m "chore(env): 治理 env 变量，派生同主域变量到 config.js，替换域名为 CM_DOMAIN_*"
```
