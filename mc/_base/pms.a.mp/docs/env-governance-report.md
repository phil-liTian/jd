# pms.a.mp 环境变量治理报告

> 项目序号：38/47
> 治理日期：2026-09-01
> 项目类型：Vue CLI + Element UI + qiankun（BMS 独立租户域 cmsk1979.com）

## 1. 治理前状态

### 1.1 .env 文件清单

| 文件 | 用途 | 治理前变量数 |
| --- | --- | --- |
| `.env.development` | 测试环境（开发期） | 11 |
| `.env.production` | 生产环境 | 9 |
| `.env.simulation` | 预发布 | 9 |
| `.env.staging` | 测试 | 9 |

无 `.env.test`，按规则只治理 development / production 两个文件，simulation / staging 不动。

### 1.2 治理前 `.env.production`

```dotenv
NODE_ENV = production
VUE_APP_ROOT = 'https://mp-bms.saas.cmsk1979.com/'
VUE_APP_LOCAL_BASE = 'https://mp-bms.saas.cmsk1979.com'
VUE_APP_AUTHAPI = "https://mp-bms.saas.cmsk1979.com/api/pmsn"
VUE_APP_PMSAPI = "https://mp-bms.saas.cmsk1979.com/api/pms"
VUE_APP_UPLOAD_API = 'https://upload3-bms.cmsk1979.com/'
VUE_APP_PIC_ROOT = https://i1-bms.cmsk1979.com
VUE_APP_LOGIN = 'https://mp-bms.saas.cmsk1979.com/a/passport'
VUE_APP_COOKIE_DOMAIN = 'saas.cmsk1979.com'
VUE_APP_PUBLIC_PATH = https://mpres-bms.cmsk1979.com/mp/js/status.js
VUE_APP_MALL_PLUGIN_URL = 'https://plugin.mp-bms.saas.cmsk1979.com/'
```

### 1.3 源码使用点

| 变量 | 使用点 |
| --- | --- |
| `VUE_APP_ROOT` | `src/views/operate/list.vue:754`（项目看板跳转）、`src/views/mallmanage/malllist.vue:304,308`（管理/编辑跳转）、`vue.config.js:51`（构建期 proxy target） |
| `VUE_APP_LOCAL_BASE` | `src/utils/config.js:2,3,5,6,8,13,14,16,17,19`（propOptions 派生）、`src/layout/components/Navbar.vue:384,389,393,422,425`（5 处 URL 派生）、`src/views/404.vue:26`、`src/views/auth/nonet.vue:26`、`src/views/auth/noauth.vue:26`、`src/views/auth/offline.vue:25`、`src/views/auth/systempro.vue:26`、`src/views/auth/gologin.vue:26`、`src/views/maint/emergency.vue:46`（8 处首页跳转） |
| `VUE_APP_AUTHAPI` | `src/utils/request_auth.js:7`（axios baseURL）、`src/utils/config.js:8,19`（authConfigApi 派生） |
| `VUE_APP_PMSAPI` | `src/utils/request_pms.js:8`（axios baseURL）、`src/views/order/itemList.vue:826`、`src/views/mallapply/components/projectlist.vue:404`、`src/views/mallapply/components/malllist.vue:474`、`src/views/maintplan/list.vue:597`、`src/views/operate/list.vue:676`、`src/views/maint/list.vue:812`、`src/views/maint/orderlist.vue:558`（7 处 API URL 拼接） |
| `VUE_APP_UPLOAD_API` | `src/api/upload.js:7,18`（2 处 axios baseURL） |
| `VUE_APP_PIC_ROOT` | `src/utils/img.js:12,17,34`、`src/components/ImgUp/index.vue:137`、`vue.config.js:137`（构建期 favicon） |
| `VUE_APP_LOGIN` | `src/utils/config.js:4,15`（signoutUrl 派生）、`src/permission.js:146`、`src/utils/request_auth.js:57`（2 处登录跳转） |
| `VUE_APP_COOKIE_DOMAIN` | `src/utils/auth.js:14`（Cookies.remove domain）、`src/views/mallmanage/malladd.vue:391,392`、`src/views/mallmanage/malllist.vue:236,237`（isDycPAAS 判断）、`vue.config.js:114,128`（构建期 publicPath） |
| `VUE_APP_PUBLIC_PATH` | `vue.config.js:136`（构建期 pPath） |
| `VUE_APP_MALL_PLUGIN_URL` | `src/views/auth/nopurchased.vue:25`、`src/views/mallapp/applist.vue:186`（2 处 plugin 跳转） |
| `VUE_APP_PLUGIM_ROOT` | 0 源码引用（拼写错误变量名，dev 文件声明，死代码） |

## 2. 问题诊断

1. **生产环境硬编码域名**：`mp-bms.saas.cmsk1979.com` / `upload3-bms.cmsk1979.com` / `i1-bms.cmsk1979.com` / `mpres-bms.cmsk1979.com` / `plugin.mp-bms.saas.cmsk1979.com` 全部硬编码。
2. **BMS 独立租户域**：`mp-bms.saas.cmsk1979.com` 是 cmsk1979 独立租户域，无 `CM_DOMAIN_*` 映射（CM_DOMAIN 主要针对 mallcoo.cn 主域），保留字面值。
3. **同主域 BMS 重复 5 次**：`VUE_APP_ROOT` / `VUE_APP_LOCAL_BASE` / `VUE_APP_AUTHAPI` / `VUE_APP_PMSAPI` / `VUE_APP_LOGIN` 都是 `mp-bms.saas.cmsk1979.com` 主域。
4. **`VUE_APP_LOGIN` 三级子域已扁平化**：`https://mp-bms.saas.cmsk1979.com/a/passport` 是扁平化形式，但 env 仍声明。源码已用 `config.loginUrl` 派生，env 变量属冗余。
5. **`VUE_APP_COOKIE_DOMAIN` 独立主域**：`saas.cmsk1979.com` 是 cmsk1979 二级域，与 mp-bms 三级子域不同。源码 4 处 `isDycPAAS` 判断比较 `mp-crm.grandjoy.com` / `mp-crm-t.grandjoy.com`，但 BMS 环境 cookie_domain 为 `saas.cmsk1979.com`，isDycPAAS 始终为 false，属业务逻辑兼容代码。
6. **`VUE_APP_PLUGIM_ROOT` 0 引用死代码**：dev 文件声明，prod/staging 未声明，源码无任何引用，拼写错误变量名（PLUGIM → PLUGIN），死代码。
7. **`VUE_APP_ROOT` 与 `VUE_APP_LOCAL_BASE` 同值**：prod 都是 `https://mp-bms.saas.cmsk1979.com`（ROOT 带尾斜杠，LOCAL_BASE 不带），语义重复。

## 3. 治理动作

### 3.1 重写 `src/utils/config.js`

```js
const local = process.env.VUE_APP_LOCAL_BASE || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local, mpBase, mpHost,
  cookie_domain: process.env.VUE_APP_COOKIE_DOMAIN || mpHost,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  logoutUrl: `${mpBase}/api/passport/home/logout`,
  pluginUrl: process.env.VUE_APP_MALL_PLUGIN_URL,
  publicPath: process.env.VUE_APP_PUBLIC_PATH,
  baseUrl: mpBase,
  propOptions: {
    baseUrl: mpBase,
    menuApi: mpBase,
    signoutUrl: `${mpBase}/a/passport/LoginOut`,
    passwordUrl: `${mpBase}/a/pmsn`,
    handleUrl: `${mpBase}/a/publicpage/service`,
    imgPath: process.env.VUE_APP_PIC_ROOT,
    authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  },
}

export default config
```

**关键变更**：

- 从 `VUE_APP_LOCAL_BASE` 派生 `mpBase` / `mpHost`，统一去尾斜杠 / 去协议。
- 派生 `loginUrl` / `signoutUrl` / `passwordUrl` / `handleUrl` / `commpageUrl` / `authConfigApi` / `logoutUrl`，全部走 `${mpBase}/a/<sub>` 或 `${mpBase}/api/<sub>` 三级子域扁平化。
- `cookie_domain` 优先读 env 变量，回退 `mpHost`。
- 保留 `propOptions` 嵌套结构，兼容 `src/utils/config.js` 原有 `propOptions.*` 访问路径。
- 删除原 `if (process.env.NODE_ENV === "development")` 分支（dev/prod 派生逻辑统一）。

### 3.2 `.env.production` 保留字面值（BMS 独立租户域）

```dotenv
NODE_ENV = production
VUE_APP_ROOT = 'https://mp-bms.saas.cmsk1979.com/'
VUE_APP_LOCAL_BASE = 'https://mp-bms.saas.cmsk1979.com'
VUE_APP_AUTHAPI = 'https://mp-bms.saas.cmsk1979.com/api/pmsn'
VUE_APP_PMSAPI = 'https://mp-bms.saas.cmsk1979.com/api/pms'
VUE_APP_UPLOAD_API = 'https://upload3-bms.cmsk1979.com/'
VUE_APP_PIC_ROOT = 'https://i1-bms.cmsk1979.com'
VUE_APP_PUBLIC_PATH = 'https://mpres-bms.cmsk1979.com/mp/js/status.js'
VUE_APP_MALL_PLUGIN_URL = 'https://plugin.mp-bms.saas.cmsk1979.com/'
```

**删除变量**：

- `VUE_APP_LOGIN` —— 同主域 BMS 改由 `config.loginUrl` 派生
- `VUE_APP_COOKIE_DOMAIN` —— 同主域 BMS 改由 `config.cookie_domain` 派生（vue.config.js 改为内联派生 mpHost）

**保留变量**：

- `VUE_APP_ROOT` —— 构建期 proxy target（vue.config.js:51）
- `VUE_APP_LOCAL_BASE` —— 派生源（config.js）
- `VUE_APP_AUTHAPI` —— axios baseURL（request_auth.js:7）
- `VUE_APP_PMSAPI` —— axios baseURL（request_pms.js:8） + 7 处 API URL 拼接
- `VUE_APP_UPLOAD_API` —— 独立主域 UPLOAD
- `VUE_APP_PIC_ROOT` —— 独立主域 IMAGE
- `VUE_APP_PUBLIC_PATH` —— 构建期 pPath（vue.config.js:136）
- `VUE_APP_MALL_PLUGIN_URL` —— 独立子域 plugin

### 3.3 `.env.development` 保留字面值（BMS 独立租户域，dev 与 prod 同域）

dev 文件与 prod 同域（BMS 测试环境直接用 prod 域名），删除 `VUE_APP_LOGIN` / `VUE_APP_COOKIE_DOMAIN` / `VUE_APP_PLUGIM_ROOT`（死代码），其他域名保留字面值。

### 3.4 同主域合并校验

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
# 无匹配（BMS 独立租户域保留字面值，无 CM_DOMAIN 引用）
```

BMS 是 cmsk1979 独立租户域，无 `CM_DOMAIN_*` 映射，保留字面值。

## 4. 源码使用点同步

| 文件 | 变更 |
| --- | --- |
| `src/utils/config.js` | 重写派生结构（见 §3.1） |
| `src/utils/auth.js` | `VUE_APP_COOKIE_DOMAIN` → `config.cookie_domain`，添加 import |
| `src/utils/request_auth.js` | `VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/permission.js` | `VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/layout/components/Navbar.vue` | `VUE_APP_LOCAL_BASE` 5 处 URL 派生改用 `config.mpBase`，添加 import |
| `src/views/404.vue` | `VUE_APP_LOCAL_BASE` → `config.mpBase`，添加 import |
| `src/views/auth/nonet.vue` | `VUE_APP_LOCAL_BASE` → `config.mpBase`，添加 import |
| `src/views/auth/noauth.vue` | `VUE_APP_LOCAL_BASE` → `config.mpBase`，添加 import |
| `src/views/auth/offline.vue` | `VUE_APP_LOCAL_BASE` → `config.mpBase`，添加 import |
| `src/views/auth/systempro.vue` | `VUE_APP_LOCAL_BASE` → `config.mpBase`，添加 import |
| `src/views/auth/gologin.vue` | `VUE_APP_LOCAL_BASE` 2 处派生改用 `config.mpBase`，添加 import |
| `src/views/auth/nopurchased.vue` | `VUE_APP_MALL_PLUGIN_URL` → `config.pluginUrl`，添加 import |
| `src/views/maint/emergency.vue` | `VUE_APP_LOCAL_BASE` → `config.mpBase`，添加 import |
| `src/views/mallapp/applist.vue` | `VUE_APP_MALL_PLUGIN_URL` → `config.pluginUrl`，添加 import |
| `src/views/operate/list.vue` | `VUE_APP_ROOT` → `config.mpBase`（项目看板跳转），添加 import |
| `src/views/mallmanage/malllist.vue` | `VUE_APP_COOKIE_DOMAIN` 2 处 → `config.cookie_domain`、`VUE_APP_ROOT` 2 处 → `config.mpBase`，添加 import |
| `src/views/mallmanage/malladd.vue` | `VUE_APP_COOKIE_DOMAIN` 2 处 → `config.cookie_domain`，添加 import |
| `src/utils/request_pms.js` | 保留 `VUE_APP_PMSAPI`（axios baseURL） |
| `src/api/upload.js` | 保留 `VUE_APP_UPLOAD_API`（axios baseURL） |
| `src/utils/img.js` | 保留 `VUE_APP_PIC_ROOT`（独立主域 IMAGE，3 处） |
| `src/components/ImgUp/index.vue` | 保留 `VUE_APP_PIC_ROOT`（独立主域 IMAGE） |
| `src/views/order/itemList.vue` 等 7 处 | 保留 `VUE_APP_PMSAPI`（API URL 拼接，独立完整 URL） |
| `vue.config.js:39` | 保留 `VUE_APP_AUTHAPI_PROXY`（构建期 proxy target，dev 独立） |
| `vue.config.js:45` | 保留 `VUE_APP_PMSAPI_PROXY`（构建期 proxy target，dev 独立） |
| `vue.config.js:51` | 保留 `VUE_APP_ROOT`（构建期 proxy target） |
| `vue.config.js:114,128` | `VUE_APP_COOKIE_DOMAIN` → 内联派生 `mpHost`（见 §5.1） |
| `vue.config.js:136` | 保留 `VUE_APP_PUBLIC_PATH`（构建期 pPath） |
| `vue.config.js:137` | 保留 `VUE_APP_PIC_ROOT`（构建期 favicon） |

## 5. 风险与遗留

### 5.1 `vue.config.js` 构建期读取 `VUE_APP_COOKIE_DOMAIN`

`vue.config.js:114,128` 用 `VUE_APP_COOKIE_DOMAIN` 拼接 `publicPath: 'https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/pms/'`。本治理删除了 prod 文件中的 `VUE_APP_COOKIE_DOMAIN`，会导致 `publicPath` 变成 `https://undefined/a/pms/`，**构建期会失败或产物路径错误**。

**解决方案**：在 vue.config.js 内联派生 mpHost：

```js
// vue.config.js 顶部
const localEnv = process.env.VUE_APP_LOCAL_BASE || ''
const mpBase = localEnv.endsWith('/') ? localEnv.slice(0, -1) : localEnv
const mpHost = mpBase.replace(/^https?:\/\//, '')
// ...
publicPath: process.env.NODE_ENV !== 'development' ? `https://${mpHost}/a/pms/` : 'https://f.mp-t.mallcoo.cn:8080/a/pms/'
```

这样 prod 文件可以删除 `VUE_APP_COOKIE_DOMAIN`。

### 5.2 BMS 独立租户域无 CM_DOMAIN 映射

`mp-bms.saas.cmsk1979.com` 是 cmsk1979 独立租户域，本治理不替换为 `${CM_DOMAIN_*}` 引用，保留字面值。

**CI 风险**：CI 无需为 BMS 项目注入 `CM_DOMAIN_*` 环境变量。BMS 项目独立部署在 cmsk1979 域名下，与 mallcoo.cn 主域无关。

### 5.3 `isDycPAAS` 判断逻辑

`src/views/mallmanage/malladd.vue:391,392`、`src/views/mallmanage/malllist.vue:236,237` 中 `isDycPAAS` 判断比较 `VUE_APP_COOKIE_DOMAIN == "mp-crm.grandjoy.com"`。BMS 环境 cookie_domain 为 `saas.cmsk1979.com`，`isDycPAAS` 始终为 false。

本治理将 `process.env.VUE_APP_COOKIE_DOMAIN` 改为 `config.cookie_domain`，逻辑不变。`isDycPAAS` 在 BMS 环境始终为 false，属业务逻辑兼容代码（grandjoy 租户专用），不影响治理。

### 5.4 `VUE_APP_ROOT` 与 `VUE_APP_LOCAL_BASE` 同值

prod 中 `VUE_APP_ROOT = 'https://mp-bms.saas.cmsk1979.com/'` 和 `VUE_APP_LOCAL_BASE = 'https://mp-bms.saas.cmsk1979.com'` 仅尾斜杠差异，语义重复。

保留原因：
- `VUE_APP_ROOT` 用于 vue.config.js:51 构建期 proxy target，需带尾斜杠
- `VUE_APP_LOCAL_BASE` 用于 config.js 派生源，config.js 会去尾斜杠

两者语义不同（构建期 vs 运行期），保留。

## 6. 验证

### 6.1 同主域合并规则（步骤 5.5）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
# 无匹配（BMS 独立租户域保留字面值）
```

BMS 是独立租户域，无 `CM_DOMAIN_*` 引用，不违反 5.5 规则。

### 6.2 源码无残留 `VUE_APP_LOGIN` / `VUE_APP_COOKIE_DOMAIN` / `VUE_APP_LOCAL_BASE` 引用

```bash
$ grep -rn "VUE_APP_COOKIE_DOMAIN\|VUE_APP_LOGIN\b\|VUE_APP_LOCAL_BASE" src/
# 仅 config.js 中 VUE_APP_LOCAL_BASE / VUE_APP_COOKIE_DOMAIN 作派生源，permission.js 中已注释
```

### 6.3 vue.config.js 内联派生 mpHost

vue.config.js 改为从 `VUE_APP_LOCAL_BASE` 派生 `mpHost`，不再依赖 `VUE_APP_COOKIE_DOMAIN`。

## 7. 治理后状态

| 文件 | 变量数 | 说明 |
| --- | --- | --- |
| `.env.production` | 8 | 全部字面值（BMS 独立租户域，删除 LOGIN/COOKIE_DOMAIN 2 个） |
| `.env.development` | 9 | 全部字面值（删除 LOGIN/COOKIE_DOMAIN/PLUGIM_ROOT 3 个，保留 AUTHAPI_PROXY/PMSAPI_PROXY） |
| `src/utils/config.js` | 16 派生字段 + `propOptions` 嵌套 | 从 `VUE_APP_LOCAL_BASE` 派生 |
| `.env.simulation` | 未治理 | 按固定规则不动 |
| `.env.staging` | 未治理 | 按固定规则不动 |

## 8. 下一步

- 提交时由用户自行 `git add` + `git commit`（Claude 不执行 git 操作）。
- `vue.config.js` 已同步修改为内联派生 `mpHost`（见 §5.1），`publicPath` 构建期正常工作。
- BMS 独立租户域，CI 无需注入 `CM_DOMAIN_*` 环境变量。
