# pmsn-cdp.a.mp 环境变量治理报告

> 项目序号：39/47
> 治理日期：2026-09-01
> 项目类型：Vue CLI + Element UI（qiankun 子应用 pmsn-cdp）

## 1. 治理前状态

### 1.1 .env 文件清单

| 文件 | 用途 | 治理前变量数 |
| --- | --- | --- |
| `.env.development` | 测试环境（开发期） | 8 |
| `.env.production` | 生产环境 | 7 |
| `.env.simulation` | 空 | 0 |
| `.env.staging` | 测试 | 8 |

无 `.env.test`，按规则只治理 development / production 两个文件，simulation / staging 不动。

### 1.2 治理前 `.env.production`

```dotenv
NODE_ENV = production
VUE_APP_local = 'https://mp.mallcoo.cn/'
VUE_APP_VERSION = 1
VUE_APP_UPLOAD_API = 'http://upload3.mallcoo.cn/'
VUE_APP_PIC_ROOT = 'https://i1.mallcoo.cn'
VUE_APP_LOGIN = 'https://mp.mallcoo.cn/a/passport/'
VUE_APP_COOKIE_DOMAIN = 'mp.mallcoo.cn'
VUE_APP_MALL_PLUGIN_URL = 'https://plugin.mp.mallcoo.cn/'
```

### 1.3 源码使用点

| 变量 | 使用点 |
| --- | --- |
| `VUE_APP_local` | `src/layout/components/Navbar.vue:145,148,151,156`（4 处 URL 派生）、`src/layout/components/Sidebar/index.vue:72`（首页跳转）、`src/views/404.vue:22`（首页跳转）、`src/views/auth/shoperror.vue:24`、`src/views/auth/mallerror.vue:24`、`src/views/auth/nopurchased.vue:24`、`src/views/auth/noauth.vue:24`、`src/views/auth/nonet.vue:24`（5 处首页跳转）、`src/views/account/list.vue:332,433`（2 处导出 URL）、`src/views/account/batch.vue:234,348`（siteHost + 导出 URL）、`vue.config.js:40`（构建期 proxy target） |
| `VUE_APP_LOGIN` | `src/permission.js:111,122`（2 处登录跳转）、`src/utils/request_auth.js:60`、`src/utils/request_fn.js:60`、`src/utils/request_mp.js:57`、`src/utils/request_pms.js:57`（4 处 401 跳转）、`src/views/auth/gologin.vue:24`（登录跳转） |
| `VUE_APP_COOKIE_DOMAIN` | `src/utils/auth.js:14`（Cookies.remove domain） |
| `VUE_APP_UPLOAD_API` | `src/api/upload.js:6,13`（axios baseURL） |
| `VUE_APP_PIC_ROOT` | `src/utils/img.js:12,17,32,77`（4 处图片路径） |
| `VUE_APP_MALL_PLUGIN_URL` | 0 源码引用（dev/staging 声明，prod 声明，源码无任何引用，保留 env 兼容 CI 注入） |
| `VUE_APP_BIM` | `src/views/account/list.vue:269`（权限管理跳转） |
| `VUE_APP_VERSION` | `src/views/account/info.vue:95`（版本号显示） |

## 2. 问题诊断

1. **生产环境硬编码域名**：`mp.mallcoo.cn` / `upload3.mallcoo.cn` / `i1.mallcoo.cn` / `plugin.mp.mallcoo.cn` 全部硬编码。
2. **同主域 mallcoo.cn 重复 5 次**：`VUE_APP_local` / `VUE_APP_LOGIN` / `VUE_APP_COOKIE_DOMAIN` / `VUE_APP_BIM` 都是 `mp.mallcoo.cn` 主域。
3. **`VUE_APP_LOGIN` 三级子域已扁平化**：`https://mp.mallcoo.cn/a/passport/` 是扁平化形式，但 env 仍声明。源码 5 处 401 跳转 + 1 处 gologin.vue 都手拼 `${VUE_APP_LOGIN}/login`，env 变量属冗余。
4. **`VUE_APP_COOKIE_DOMAIN` 同主域**：`mp.mallcoo.cn` 与 `VUE_APP_local` 主域一致，可由 mpHost 派生。
5. **`VUE_APP_BIM` 同主域 + 路径派生**：`http://mp.mallcoo.cn/a/console/bim` 是 `${mpBase}/a/console/bim` 派生形式，可由 config 派生。
6. **`VUE_APP_MALL_PLUGIN_URL` 0 引用**：源码无任何引用，但 env 文件声明，可能是基座 window 注入或未来兼容，保留 env 不动。
7. **`VUE_APP_VERSION` 业务常量**：版本号显示，保留 env 不动。

## 3. 治理动作

### 3.1 新建 `src/utils/config.js`

```js
const local = process.env.VUE_APP_local || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local, mpBase, mpHost,
  cookie_domain: process.env.VUE_APP_COOKIE_DOMAIN || mpHost,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  pluginUrl: process.env.VUE_APP_MALL_PLUGIN_URL,
  bimUrl: process.env.VUE_APP_BIM,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/loginOut`,
  passwordUrl: `${mpBase}/a/pmsn-cdp/account/editpwd`,
  accountInfoUrl: `${mpBase}/a/pmsn-cdp/account/info`,
  logoutUrl: `${mpBase}/api/passport/home/logout`,
  baseUrl: mpBase,
  propOptions: {
    baseUrl: mpBase,
    signoutUrl: `${mpBase}/a/passport/loginOut`,
    passwordUrl: `${mpBase}/a/pmsn-cdp/account/editpwd`,
    imgPath: process.env.VUE_APP_PIC_ROOT,
  },
}

export default config
```

**关键变更**：

- 从 `VUE_APP_local` 派生 `mpBase` / `mpHost`，统一去尾斜杠 / 去协议。
- 派生 `loginUrl` / `signoutUrl` / `passwordUrl` / `accountInfoUrl` / `logoutUrl`，全部走 `${mpBase}/a/<sub>` 或 `${mpBase}/api/<sub>` 三级子域扁平化。
- `cookie_domain` 优先读 env 变量，回退 `mpHost`。
- 保留 `propOptions` 嵌套结构，兼容可能的外部访问路径。
- `bimUrl` 保留 env 注入（prod 已替换为 `${CM_DOMAIN_MP}/a/console/bim`）。

### 3.2 `.env.production` 替换为 `${CM_DOMAIN_*}` 引用

```dotenv
NODE_ENV = production
VUE_APP_local = 'https://${CM_DOMAIN_MP}/'
VUE_APP_VERSION = 1
VUE_APP_UPLOAD_API = 'https://${CM_DOMAIN_UPLOAD}/'
VUE_APP_PIC_ROOT = 'https://${CM_DOMAIN_IMAGE}'
VUE_APP_MALL_PLUGIN_URL = 'https://plugin.${CM_DOMAIN_MP}/'
VUE_APP_BIM = 'https://${CM_DOMAIN_MP}/a/console/bim'
```

**删除变量**：

- `VUE_APP_LOGIN` —— 同主域改由 `config.loginUrl` 派生
- `VUE_APP_COOKIE_DOMAIN` —— 同主域改由 `config.cookie_domain` 派生（回退 `mpHost`）

**保留变量**：

- `VUE_APP_local` —— 派生源（config.js）
- `VUE_APP_VERSION` —— 业务常量（版本号显示）
- `VUE_APP_UPLOAD_API` —— 独立主域 UPLOAD
- `VUE_APP_PIC_ROOT` —— 独立主域 IMAGE
- `VUE_APP_MALL_PLUGIN_URL` —— 独立子域 plugin（保留 env 兼容基座注入，源码 0 引用）
- `VUE_APP_BIM` —— 同主域派生路径（env 已替换为 `${CM_DOMAIN_MP}/a/console/bim`）

### 3.3 `.env.development` 替换为 `*-base.mallcoo.net` 字面值

```dotenv
VUE_APP_local = 'http://mp-base.mallcoo.net/'
VUE_APP_VERSION = 1
VUE_APP_UPLOAD_API = 'http://upload-base.mallcoo.net/'
VUE_APP_PIC_ROOT = 'http://image-base.mallcoo.net'
VUE_APP_MALL_PLUGIN_URL = 'http://plugin-mp-base.mallcoo.net/'
VUE_APP_BIM = 'http://mp-base.mallcoo.net/a/console/bim'
```

dev 文件删除 `VUE_APP_LOGIN` / `VUE_APP_COOKIE_DOMAIN`（改由 config 派生）。

### 3.4 同主域合并校验

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_IMAGE}
```

`CM_DOMAIN_MP` 出现 3 次（VUE_APP_local 派生源 + VUE_APP_BIM 派生路径 + VUE_APP_MALL_PLUGIN_URL 独立子域），满足 5.5 同主域强制规则。

## 4. 源码使用点同步

| 文件 | 变更 |
| --- | --- |
| `src/utils/config.js` | 新建派生结构（见 §3.1） |
| `src/utils/auth.js` | `VUE_APP_COOKIE_DOMAIN` → `config.cookie_domain`，添加 import |
| `src/utils/request_auth.js` | `VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/utils/request_fn.js` | `VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/utils/request_mp.js` | `VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/utils/request_pms.js` | `VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/permission.js` | 2 处 `VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/layout/components/Navbar.vue` | 4 处 `VUE_APP_local` URL 派生改用 `config.*`（accountInfo/password/signout/outHandle），添加 import |
| `src/layout/components/Sidebar/index.vue` | `VUE_APP_local` → `config.mpBase`（首页跳转），添加 import |
| `src/views/404.vue` | `VUE_APP_local` → `config.mpBase`，添加 import |
| `src/views/auth/gologin.vue` | `VUE_APP_LOGIN` → `config.loginUrl`，添加 import |
| `src/views/auth/shoperror.vue` | `VUE_APP_local` → `config.mpBase`，添加 import |
| `src/views/auth/mallerror.vue` | `VUE_APP_local` → `config.mpBase`，添加 import |
| `src/views/auth/nopurchased.vue` | `VUE_APP_local` → `config.mpBase`，添加 import |
| `src/views/auth/noauth.vue` | `VUE_APP_local` → `config.mpBase`，添加 import |
| `src/views/auth/nonet.vue` | `VUE_APP_local` → `config.mpBase`，添加 import |
| `src/views/account/list.vue` | `VUE_APP_BIM` → `config.bimUrl`、2 处 `VUE_APP_local` → `config.mpBase`（导出 URL），添加 import |
| `src/views/account/batch.vue` | `VUE_APP_local` → `config.mpBase`（siteHost + 导出 URL），添加 import |
| `src/views/account/info.vue` | 保留 `VUE_APP_VERSION`（业务常量） |
| `src/api/upload.js` | 保留 `VUE_APP_UPLOAD_API`（axios baseURL） |
| `src/utils/img.js` | 保留 `VUE_APP_PIC_ROOT`（独立主域 IMAGE，4 处） |
| `vue.config.js:40` | 保留 `VUE_APP_local`（构建期 proxy target） |

## 5. 风险与遗留

### 5.1 `VUE_APP_MALL_PLUGIN_URL` 0 引用

`VUE_APP_MALL_PLUGIN_URL` 在源码中无任何引用，但 env 文件声明。可能是基座 window 注入或未来兼容，本治理保留 env 不动（prod 已替换为 `https://plugin.${CM_DOMAIN_MP}/`）。

### 5.2 `VUE_APP_VERSION` 业务常量

`VUE_APP_VERSION` 在 `src/views/account/info.vue:95` 用于版本号显示，属业务常量，保留 env 不动。

### 5.3 `VUE_APP_BIM` 派生路径

`VUE_APP_BIM` 原值为 `http://mp.mallcoo.cn/a/console/bim`，本质是 `${mpBase}/a/console/bim` 派生形式。本治理保留 env 变量（env 已替换为 `${CM_DOMAIN_MP}/a/console/bim`），源码通过 `config.bimUrl` 读取，便于后续若要彻底派生只需改 config.js。

## 6. 验证

### 6.1 同主域合并规则（步骤 5.5）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_IMAGE}
```

`CM_DOMAIN_MP` 出现 3 次（local 派生源 + BIM 派生路径 + MALL_PLUGIN_URL 独立子域），满足 5.5 规则。

### 6.2 源码无残留 `VUE_APP_LOGIN` / `VUE_APP_COOKIE_DOMAIN` 引用

```bash
$ grep -rn "VUE_APP_LOGIN\|VUE_APP_COOKIE_DOMAIN" src/
# 仅 config.js 中 VUE_APP_COOKIE_DOMAIN 作派生源（回退 mpHost）
```

### 6.3 vue.config.js 构建期读取

vue.config.js:40 proxy target 仍读 `VUE_APP_local`（构建期注入，CI 已注入 `CM_DOMAIN_MP`），无需改动。

## 7. 治理后状态

| 文件 | 变量数 | 说明 |
| --- | --- | --- |
| `.env.production` | 6 | `${CM_DOMAIN_MP}×3`（local/BIM/PLUGIN）+ UPLOAD/IMAGE + VERSION |
| `.env.development` | 6 | `*-base.mallcoo.net` 字面值 + VERSION |
| `src/utils/config.js` | 14 派生字段 + `propOptions` 嵌套 | 从 `VUE_APP_local` 派生 |
| `.env.simulation` | 未治理 | 按固定规则不动（空文件） |
| `.env.staging` | 未治理 | 按固定规则不动 |

## 8. 下一步

- 提交时由用户自行 `git add` + `git commit`（Claude 不执行 git 操作）。
- BMS 项目无关，本治理为 cdp 子域（mp-cdp-t / mp.mallcoo.cn），CI 需注入 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` 环境变量。
- simulation/staging 按固定规则未治理。
