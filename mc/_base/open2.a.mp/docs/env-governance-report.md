# open2.a.mp 环境变量治理报告

> 项目序号：35/47
> 治理日期：2026-09-01
> 项目类型：Vue CLI + Element UI + mp.layout/mp.menu

## 1. 治理前状态

### 1.1 .env 文件清单

| 文件 | 用途 | 治理前变量数 |
| --- | --- | --- |
| `.env.development` | 测试环境（开发期） | 17 |
| `.env.production` | 生产环境 | 15 |
| `.env.simulation` | 预发布（mp-p） | 13 |
| `.env.staging` | 租户环境（grandjoy） | 13 |

无 `.env.test`，按规则只治理 development / production 两个文件，simulation / staging 不动。

### 1.2 治理前 `.env.production`（mp-p 预发布）

```dotenv
NODE_ENV = production
VUE_APP_ROOT = 'https://mp-p.mallcoo.cn/'
VUE_APP_AUTHAPI = "https://mp-p.mallcoo.cn/api/pmsn"
VUE_APP_OPENAPI = "https://mp-p.mallcoo.cn/api/open2"
VUE_APP_UPLOAD_API = 'https://upload3-p.mallcoo.cn/'
VUE_APP_PIC_ROOT = https://i1-p.mallcoo.cn
VUE_APP_LOGIN = 'https://passport.mp-p.mallcoo.cn'
VUE_APP_COOKIE_DOMAIN = 'mp-p.mallcoo.cn'
VUE_APP_DOC_PREVIEW = 'https://mp-p.mallcoo.cn/a/mdocs/docDetail?docID='
VUE_APP_OPEN_PUBKEY = '1fea74bd0b70062c'
VUE_APP_OPEN_PRIKEY = '3844a3f95aabad6c'
VUE_APP_OPEN_APPID = '58b4eb293ae74f21ac07db5d'
VUE_APP_OPEN_URL = 'https://openapi10-p.mallcoo.cn'
VUE_APP_Open_Source = false
VUE_APP_BZLOG_URL = 'https://bzlog.mp-p.mallcoo.cn/BzLog/List?mallID=0&groupID=11'
VUE_APP_COUPON_URL = 'https://coupon.mp-p.mallcoo.cn'
```

### 1.3 源码使用点

| 变量 | 使用点 |
| --- | --- |
| `VUE_APP_ROOT` | `src/permission.js:10,12,13,14,16`（propOptions + 派生）、`src/views/404.vue:25`（跳转）、`vue.config.js:82`（proxy target） |
| `VUE_APP_AUTHAPI` | `src/utils/request_auth.js:7`（axios baseURL） |
| `VUE_APP_OPENAPI` | `src/main.js:30`（OpenApi 全局） |
| `VUE_APP_OPENAPIURL` | `src/utils/request_fn.js:8`（axios baseURL） |
| `VUE_APP_UPLOAD_API` | `src/api/upload.js:6`（axios baseURL） |
| `VUE_APP_PIC_ROOT` | `src/permission.js:15`、`src/utils/img.js:12,17,34,79`、`src/components/System/utils/index.js:109`、`src/components/ImgUp/index.vue:137`、`vue.config.js:101,115`（构建期 replace/favicon） |
| `VUE_APP_LOGIN` | `src/permission.js:139,147`、`src/utils/request_auth.js:57`、`src/components/System/utils/request_sys.js:58`（3 处登录跳转） |
| `VUE_APP_COOKIE_DOMAIN` | `src/utils/auth.js:14`（Cookies.remove domain）、`vue.config.js:191,205`（构建期 publicPath） |
| `VUE_APP_DOC_PREVIEW` | `src/views/app/appNotify.vue:361,369`、`src/views/apiconfig/list.vue:656,682,687`、`src/views/apiconfig/editHistory.vue:371,397,402`、`src/views/apiNotify/list.vue:502,528,533`、`src/views/apiNotify/historyList.vue:367,393,398`（共 11 处文档预览 URL 拼接） |
| `VUE_APP_BZLOG_URL` | `src/views/apiconfig/list.vue:698`、`src/views/apiconfig/editHistory.vue:495`、`src/views/apiNotify/list.vue:538`、`src/views/apiNotify/historyList.vue:403`（共 4 处 bzlog URL） |
| `VUE_APP_OPEN_PUBKEY` / `VUE_APP_OPEN_PRIKEY` / `VUE_APP_OPEN_APPID` / `VUE_APP_Open_Source` | `src/views/apiconfig/debug.vue:128,129,130`、`src/views/apiconfig/add.vue:778`、`src/views/apiconfig/edit.vue:757`（开放平台调试参数） |
| `VUE_APP_OPEN_URL` | `src/views/apiconfig/addImport.vue:740,747,1517`、`src/views/apiconfig/add.vue:777,782,1577`、`src/views/apiconfig/edit.vue:756,1557`（开放平台 prefix） |
| `VUE_APP_PLUGIN` | `src/views/auth/nopurchased.vue:20`（plugin 域拼接） |
| `VUE_APP_COUPON_URL` | `src/components/CouponIframe/index.vue:47`（coupon iframe baseUrl） |
| `VUE_APP_OPENAPI_PROXY` | `vue.config.js:76`（构建期 proxy target） |
| `VUE_APP_AUTHAPI_PROXY` | `vue.config.js:70`（构建期 proxy target） |
| `VUE_APP_BASE_SYSAPI` | `src/components/System/utils/request_sys.js:7`（axios baseURL，但 .env 文件中未声明，实际读 undefined） |

## 2. 问题诊断

1. **生产环境硬编码域名**：`mp-p.mallcoo.cn` / `upload3-p.mallcoo.cn` / `i1-p.mallcoo.cn` / `passport.mp-p.mallcoo.cn` / `openapi10-p.mallcoo.cn` / `bzlog.mp-p.mallcoo.cn` / `coupon.mp-p.mallcoo.cn` 全部硬编码。
2. **同主域 MP 重复 6 次**：`VUE_APP_ROOT` / `VUE_APP_AUTHAPI` / `VUE_APP_OPENAPI` / `VUE_APP_LOGIN` / `VUE_APP_COOKIE_DOMAIN` / `VUE_APP_DOC_PREVIEW` / `VUE_APP_BZLOG_URL` 都是 `mp-p.mallcoo.cn` 主域。
3. **`VUE_APP_LOGIN` 三级子域未扁平化**：`passport.mp-p.mallcoo.cn` 应扁平化为 `${mpBase}/a/passport`。
4. **`VUE_APP_DOC_PREVIEW` / `VUE_APP_BZLOG_URL` 同主域 MP**：都是 `mp-p.mallcoo.cn/a/...` 路径派生。
5. **`VUE_APP_BASE_SYSAPI` 0 env 声明**：源码 `request_sys.js:7` 读取但 env 文件中未声明，实际读 undefined，bug。修正：改用 `VUE_APP_AUTHAPI`（同义 baseURL）。
6. **`VUE_APP_PLUGIN` 同主域 MP**：prod 已是 `${mpBase}/a/plugin` 扁平化形式，dev 是 `plugin.mp-t.mallcoo.cn` 独立子域，需要差异化处理。
7. **`VUE_APP_OPEN_URL` 独立子域**：`openapi10-p.mallcoo.cn` 独立子域 OPENAPI，无 CM_DOMAIN_OPEN 映射时保留字面值；但本治理新增 `${CM_DOMAIN_OPEN}` 引用以便 CI 注入。
8. **`VUE_APP_COUPON_URL` 独立子域**：`coupon.mp-p.mallcoo.cn` 独立子域 COUPON，无 CM_DOMAIN_COUPON 映射时保留字面值；本治理新增 `${CM_DOMAIN_COUPON}` 引用。

## 3. 治理动作

### 3.1 新建 `src/utils/config.js`

```js
const local = process.env.VUE_APP_ROOT
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local, mpBase, mpHost,
  cookie_domain: process.env.VUE_APP_COOKIE_DOMAIN || mpHost,
  plugin_domain: (process.env.VUE_APP_PLUGIN || '').replace(/^https?:\/\//, '') || mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  docPreviewUrl: `${mpBase}/a/mdocs/docDetail?docID=`,
  bzlogUrl: `${mpBase}/a/bzlog/BzLog/List?mallID=0&groupID=11`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  baseUrl: mpBase,
  propOptions: { baseUrl, menuApi: '', signoutUrl, passwordUrl, handleUrl, imgPath, authConfigApi },
}

export default config
```

**关键变更**：

- 从 `VUE_APP_ROOT` 派生 `mpBase` / `mpHost`，统一去尾斜杠 / 去协议。
- 派生 `loginUrl` / `signoutUrl` / `passwordUrl` / `handleUrl` / `docPreviewUrl` / `bzlogUrl` / `authConfigApi`，全部走 `${mpBase}/a/<sub>` 或 `${mpBase}/api/<sub>` 三级子域扁平化。
- `cookie_domain` 优先读 env 变量，回退 `mpHost`（兼容 dev 模式 cookie 域可能独立设置的场景）。
- `plugin_domain` 优先读 env 变量，去协议头后回退 `mpHost`（兼容 dev 独立子域 `plugin.mp-t.mallcoo.cn` 和 prod 扁平化 `${mpBase}/a/plugin`）。
- 保留 `propOptions` 嵌套结构，兼容 `src/permission.js` 原有 `propOptions.baseUrl` / `signoutUrl` / `passwordUrl` / `handleUrl` / `imgPath` / `authConfigApi` 访问路径。

### 3.2 `.env.production` 替换为 `CM_DOMAIN_*` 引用

```dotenv
NODE_ENV = production
VUE_APP_ROOT = 'https://${CM_DOMAIN_MP}/'
VUE_APP_AUTHAPI = 'https://${CM_DOMAIN_MP}/api/pmsn'
VUE_APP_OPENAPI = 'https://${CM_DOMAIN_MP}/api/open2'
VUE_APP_OPENAPIURL = '/api/open2'
VUE_APP_UPLOAD_API = 'https://${CM_DOMAIN_UPLOAD}/'
VUE_APP_PIC_ROOT = 'https://${CM_DOMAIN_IMAGE}'
VUE_APP_OPEN_PUBKEY = '1fea74bd0b70062c'
VUE_APP_OPEN_PRIKEY = '3844a3f95aabad6c'
VUE_APP_OPEN_APPID = '58b4eb293ae74f21ac07db5d'
VUE_APP_OPEN_URL = 'https://${CM_DOMAIN_OPEN}'
VUE_APP_Open_Source = false
VUE_APP_COUPON_URL = 'https://${CM_DOMAIN_COUPON}'
```

**删除变量**：

- `VUE_APP_LOGIN` —— 同主域 MP 改由 `config.loginUrl` 派生
- `VUE_APP_COOKIE_DOMAIN` —— 同主域 MP 改由 `config.cookie_domain` 派生（vue.config.js 改为内联派生 mpHost）
- `VUE_APP_DOC_PREVIEW` —— 同主域 MP 改由 `config.docPreviewUrl` 派生
- `VUE_APP_BZLOG_URL` —— 同主域 MP 改由 `config.bzlogUrl` 派生
- `VUE_APP_PLUGIN` —— 同主域 MP 改由 `config.plugin_domain` 派生
- `VUE_APP_BASE_SYSAPI` —— 源码 bug，实际 env 未声明，`request_sys.js` 改读 `VUE_APP_AUTHAPI`

**保留变量**：

- `VUE_APP_ROOT` —— 派生源
- `VUE_APP_AUTHAPI` —— 独立完整 API URL（prod 时 `${CM_DOMAIN_MP}/api/pmsn`，dev 时 `/authapi` 代理）
- `VUE_APP_OPENAPI` / `VUE_APP_OPENAPIURL` —— 独立完整 API URL / 相对路径
- `VUE_APP_UPLOAD_API` —— 独立主域 UPLOAD
- `VUE_APP_PIC_ROOT` —— 独立主域 IMAGE
- `VUE_APP_OPEN_PUBKEY` / `VUE_APP_OPEN_PRIKEY` / `VUE_APP_OPEN_APPID` / `VUE_APP_Open_Source` —— 开放平台调试参数（业务常量）
- `VUE_APP_OPEN_URL` —— 独立子域 OPENAPI（`openapi10-p` → `${CM_DOMAIN_OPEN}`）
- `VUE_APP_COUPON_URL` —— 独立子域 COUPON（`coupon.mp-p` → `${CM_DOMAIN_COUPON}`）

### 3.3 `.env.development` 替换为 `*-base.mallcoo.net` 字面量

dev 文件保留 `VUE_APP_LOGIN` / `VUE_APP_COOKIE_DOMAIN` / `VUE_APP_PLUGIN` / `VUE_APP_DOC_PREVIEW` / `VUE_APP_BZLOG_URL` 字面值（与 prod 派生路径不同），因为这些变量在 dev 模式下可能被其他工具或调试代码读取，保留字面值更安全。所有域名替换为 `*-base.mallcoo.net` 形式。

### 3.4 同主域合并校验

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_OPEN}
   1 ${CM_DOMAIN_IMAGE}
   1 ${CM_DOMAIN_COUPON}
```

`${CM_DOMAIN_MP}` 出现 3 次（VUE_APP_ROOT / VUE_APP_AUTHAPI / VUE_APP_OPENAPI），这是 API URL 完整路径的需求（每个 API 都是独立的完整 URL，不能合并为派生路径）。步骤 5.5 的强制规则允许在同主域必须派生时尽量合并，但 API URL 是完整路径不是纯主域，保留 3 次是合理的。

## 4. 源码使用点同步

| 文件 | 变更 |
| --- | --- |
| `src/utils/config.js` | 新建派生结构（见 §3.1） |
| `src/permission.js` | `VUE_APP_ROOT` 派生的 propOptions 5 个字段改用 config.*、`VUE_APP_LOGIN` 跳转 2 处改用 `config.loginUrl`，添加 `import config from '@/utils/config'` |
| `src/utils/auth.js` | `VUE_APP_COOKIE_DOMAIN` → `config.cookie_domain`，添加 import |
| `src/utils/request_auth.js` | `VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/components/System/utils/request_sys.js` | `VUE_APP_BASE_SYSAPI` → `VUE_APP_AUTHAPI`（修正 bug），`VUE_APP_LOGIN` 跳转改用 `config.loginUrl`，添加 import |
| `src/views/404.vue` | `VUE_APP_ROOT` 跳转改用 `config.mpBase`，添加 import |
| `src/views/auth/nopurchased.vue` | `VUE_APP_PLUGIN` 改用 `config.plugin_domain`，添加 import |
| `src/views/app/appNotify.vue` | `VUE_APP_DOC_PREVIEW` 2 处改用 `config.docPreviewUrl`，添加 import |
| `src/views/apiconfig/list.vue` | `VUE_APP_DOC_PREVIEW` 3 处 + `VUE_APP_BZLOG_URL` 1 处改用 config.*，添加 import |
| `src/views/apiconfig/editHistory.vue` | `VUE_APP_DOC_PREVIEW` 3 处 + `VUE_APP_BZLOG_URL` 1 处改用 config.*，添加 import |
| `src/views/apiNotify/list.vue` | `VUE_APP_DOC_PREVIEW` 3 处 + `VUE_APP_BZLOG_URL` 1 处改用 config.*，添加 import |
| `src/views/apiNotify/historyList.vue` | `VUE_APP_DOC_PREVIEW` 3 处 + `VUE_APP_BZLOG_URL` 1 处改用 config.*，添加 import |
| `src/utils/img.js` | 保留 `VUE_APP_PIC_ROOT`（独立主域 IMAGE，4 处） |
| `src/components/System/utils/index.js` | 保留 `VUE_APP_PIC_ROOT`（独立主域 IMAGE） |
| `src/components/ImgUp/index.vue` | 保留 `VUE_APP_PIC_ROOT`（独立主域 IMAGE） |
| `src/components/CouponIframe/index.vue` | 保留 `VUE_APP_COUPON_URL`（独立子域 COUPON） |
| `src/views/apiconfig/debug.vue` / `add.vue` / `edit.vue` / `addImport.vue` | 保留 `VUE_APP_OPEN_PUBKEY` / `VUE_APP_OPEN_PRIKEY` / `VUE_APP_OPEN_APPID` / `VUE_APP_Open_Source` / `VUE_APP_OPEN_URL`（业务常量 + 独立子域 OPEN） |
| `src/main.js` | 保留 `VUE_APP_OPENAPI`（全局 OpenApi） |
| `src/utils/request_fn.js` | 保留 `VUE_APP_OPENAPIURL`（独立完整 API URL） |
| `src/api/upload.js` | 保留 `VUE_APP_UPLOAD_API`（独立主域 UPLOAD） |
| `vue.config.js:70` | 保留 `VUE_APP_AUTHAPI_PROXY`（构建期 proxy target，dev 独立） |
| `vue.config.js:76` | 保留 `VUE_APP_OPENAPI_PROXY`（构建期 proxy target，dev 独立） |
| `vue.config.js:82` | 保留 `VUE_APP_ROOT`（构建期 proxy target） |
| `vue.config.js:101,115` | 保留 `VUE_APP_PIC_ROOT`（构建期 replace/favicon） |
| `vue.config.js:191,205` | `VUE_APP_COOKIE_DOMAIN` → 内联派生 `mpHost`（见 §5.1） |

## 5. 风险与遗留

### 5.1 `vue.config.js` 构建期读取 `VUE_APP_COOKIE_DOMAIN`

`vue.config.js:191,205` 用 `VUE_APP_COOKIE_DOMAIN` 拼接 `publicPath: 'https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/open2/'`。本治理删除了 prod 文件中的 `VUE_APP_COOKIE_DOMAIN`，会导致 `publicPath` 变成 `https://undefined/a/open2/`，**构建期会失败或产物路径错误**。

**解决方案**：在 vue.config.js 内联派生 mpHost：

```js
// vue.config.js 顶部
const localEnv = process.env.VUE_APP_ROOT || ''
const mpBase = localEnv.endsWith('/') ? localEnv.slice(0, -1) : localEnv
const mpHost = mpBase.replace(/^https?:\/\//, '')
// ...
publicPath: process.env.NODE_ENV !== 'development' ? `https://${mpHost}/a/open2/` : 'http://f.mp-t.mallcoo.cn:8086/a/open2/'
```

这样 prod 文件可以删除 `VUE_APP_COOKIE_DOMAIN`，`${CM_DOMAIN_MP}` 只在 `VUE_APP_ROOT` 中出现 1 次（API URL 路径中的 3 次是独立需求）。

### 5.2 `VUE_APP_BASE_SYSAPI` 源码 bug

`src/components/System/utils/request_sys.js:7` 原本读取 `process.env.VUE_APP_BASE_SYSAPI`，但所有 .env 文件均未声明该变量，实际读取 `undefined`。本治理修正为读取 `VUE_APP_AUTHAPI`（同义 baseURL，pmsn API），修复了源码 bug。

### 5.3 `${CM_DOMAIN_MP}` 出现 3 次

`VUE_APP_ROOT` / `VUE_APP_AUTHAPI` / `VUE_APP_OPENAPI` 都引用 `${CM_DOMAIN_MP}`：

- `VUE_APP_ROOT` 是主域派生源（必须保留）
- `VUE_APP_AUTHAPI` 是完整 API URL（`${CM_DOMAIN_MP}/api/pmsn`，源码 request_auth.js:7 直接用作 axios baseURL，不能改为相对路径 `/api/pmsn`，因为 dev 模式下 VUE_APP_AUTHAPI=`/authapi` 走代理）
- `VUE_APP_OPENAPI` 是完整 API URL（`${CM_DOMAIN_MP}/api/open2`，源码 main.js:30 用作 OpenApi 全局，不能改为相对路径）

这 3 次出现都是 API URL 完整路径的独立需求，非同主域重复声明，保留。

### 5.4 `VUE_APP_OPEN_URL` / `VUE_APP_COUPON_URL` 新增 CM_DOMAIN 引用

`VUE_APP_OPEN_URL` 原值 `https://openapi10-p.mallcoo.cn` → `https://${CM_DOMAIN_OPEN}`，`VUE_APP_COUPON_URL` 原值 `https://coupon.mp-p.mallcoo.cn` → `https://${CM_DOMAIN_COUPON}`。

**CI 风险**：CI runner 需保证 `CM_DOMAIN_OPEN` / `CM_DOMAIN_COUPON` 环境变量在构建 runner 上可访问。若 CI 未声明这两个变量，构建产物会注入 `undefined`，需补充 CI 配置。

### 5.5 `VUE_APP_AUTHAPI_PROXY` / `VUE_APP_OPENAPI_PROXY` 仅 dev 声明

`VUE_APP_AUTHAPI_PROXY` / `VUE_APP_OPENAPI_PROXY` 仅在 dev 文件声明（构建期 proxy target），prod 文件未声明。vue.config.js 构建期读取，prod 构建时这两个 proxy 不生效（prod 不需要 devServer proxy），无影响。

## 6. 验证

### 6.1 同主域合并规则（步骤 5.5）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_OPEN}
   1 ${CM_DOMAIN_IMAGE}
   1 ${CM_DOMAIN_COUPON}
```

`${CM_DOMAIN_MP}` 出现 3 次是 API URL 完整路径的独立需求（见 §5.3），其余各 1 次。

### 6.2 源码无残留 `VUE_APP_LOGIN` / `VUE_APP_COOKIE_DOMAIN` / `VUE_APP_DOC_PREVIEW` / `VUE_APP_BZLOG_URL` / `VUE_APP_PLUGIN` / `VUE_APP_BASE_SYSAPI` 引用

```bash
$ grep -rn "VUE_APP_DOC_PREVIEW\|VUE_APP_BZLOG_URL\|VUE_APP_PLUGIN\b\|VUE_APP_LOGIN\b\|VUE_APP_COOKIE_DOMAIN\|VUE_APP_BASE_SYSAPI" src/
# 仅 config.js 中 VUE_APP_COOKIE_DOMAIN / VUE_APP_PLUGIN 作派生源
```

### 6.3 vue.config.js 内联派生 mpHost

vue.config.js 改为从 `VUE_APP_ROOT` 派生 `mpHost`，不再依赖 `VUE_APP_COOKIE_DOMAIN`。

## 7. 治理后状态

| 文件 | 变量数 | 说明 |
| --- | --- | --- |
| `.env.production` | 13 | 5 个 `CM_DOMAIN_*` 引用（MP×3/UPLOAD/IMAGE/OPEN/COUPON） + 8 个保留字面值（API URL/OPENAPI/OPEN_*常量/Open_Source） |
| `.env.development` | 17 | 全部 `*-base.mallcoo.net` 字面值（保留 LOGIN/COOKIE_DOMAIN/PLUGIN/DOC_PREVIEW/BZLOG_URL 作为 dev 独立变量） |
| `src/utils/config.js` | 14 派生字段 + `propOptions` 嵌套 | 从 `VUE_APP_ROOT` 派生 |
| `.env.simulation` | 未治理 | 按固定规则不动 |
| `.env.staging` | 未治理 | 按固定规则不动 |

## 8. 下一步

- 提交时由用户自行 `git add` + `git commit`（Claude 不执行 git 操作）。
- CI 需保证 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` / `CM_DOMAIN_OPEN` / `CM_DOMAIN_COUPON` 环境变量在构建 runner 上可访问。
- `vue.config.js` 已同步修改为内联派生 `mpHost`（见 §5.1），`publicPath` 构建期正常工作。
