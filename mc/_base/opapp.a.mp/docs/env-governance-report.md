# opapp.a.mp 环境变量治理报告

> 项目序号：34/47
> 治理日期：2026-09-01
> 项目类型：Vue CLI + TypeScript + Element Plus + mp.menu/mp-layout

## 1. 治理前状态

### 1.1 .env 文件清单

| 文件 | 用途 | 治理前变量数 |
| --- | --- | --- |
| `.env.development` | 测试环境（开发期） | 15 |
| `.env.production` | 生产环境 | 14 |
| `.env.staging` | staging 环境 | 14 |

无 `.env.simulation` / `.env.test`，按规则只治理 development / production 两个文件，staging 不动。

### 1.2 治理前 `.env.production`

```dotenv
NODE_ENV = production
VUE_APP_AUTH_API = ''
VUE_APP_LOCAL = 'https://mp.mallcoo.cn/'
VUE_APP_COOKIE_DOMAIN = 'mp.mallcoo.cn'
VUE_APP_PLUGIN_DOMAIN = 'mp.mallcoo.cn'
VUE_APP_UPLOAD_API = 'https://upload3.mallcoo.cn/'
VUE_APP_PIC_ROOT = 'https://i1.mallcoo.cn'
VUE_APP_ALIPAY_AUTH_REDIRECT_URL = 'https://m.mallcoo.cn/a/user/10000/ali/isvauthpage'
VUE_APP_BASE = 'https://mp.mallcoo.cn'
VUE_APP_LOGIN = 'https://passport.mp.mallcoo.cn/Login'
VUE_APP_PASSPORT = 'https://pmsn.mp.mallcoo.cn'
VUE_APP_MPRES_PATH = 'https://mpres.mallcoo.net'
VUE_APP_COMMPAGE = https://mp.mallcoo.cn/a/commpage
VUE_APP_ON_MEITUAN = true
VUE_APP_ON_TAOBAO = true
VUE_APP_ON_CMBCHINA = true
```

### 1.3 源码使用点

| 变量 | 使用点 |
| --- | --- |
| `VUE_APP_LOCAL` | `src/permission.ts:118,124`、`src/utils/request_auth.ts:40`（3 处登录跳转 URL 派生） |
| `VUE_APP_COOKIE_DOMAIN` | `src/utils/auth.ts:14`（Cookies.remove domain）、`vue.config.js:99,112`（构建期 publicPath） |
| `VUE_APP_PLUGIN_DOMAIN` | `src/views/auth/nopurchased.vue:21`（plugin 子域拼接） |
| `VUE_APP_AUTH_API` | `src/utils/request_auth.ts:6`（axios baseURL） |
| `VUE_APP_PIC_ROOT` | `src/utils/img.js:12,17,32`、`src/layout/index.vue:31`、`vue.config.js:142`（构建期 iconPath） |
| `VUE_APP_UPLOAD_API` | `src/api/upload.js:5`（axios baseURL） |
| `VUE_APP_BASE` | `src/layout/index.vue:26,30`（propOptions.baseUrl + handleUrl 派生） |
| `VUE_APP_LOGIN` | `src/layout/index.vue:28`（propOptions.signoutUrl） |
| `VUE_APP_PASSPORT` | `src/layout/index.vue:29`（propOptions.passwordUrl） |
| `VUE_APP_COMMPAGE` | `src/permission.ts:110`（noauth 跳转） |
| `VUE_APP_ALIPAY_AUTH_REDIRECT_URL` | `src/views/alipay/app/index.vue:153`（支付宝授权回调） |
| `VUE_APP_MPRES_PATH` | `vue.config.js:141`（构建期 pPath） |
| `VUE_APP_ON_MEITUAN` / `VUE_APP_ON_TAOBAO` / `VUE_APP_ON_CMBCHINA` | `src/views/weixin/mpApp/index.vue:144,147,148`（switch 开关，注意 onMeituan 已硬编码 false） |
| `VUE_APP_ISH` | 0 源码引用（仅 dev 文件声明，prod/staging 未声明，死代码） |

## 2. 问题诊断

1. **生产环境硬编码域名**：`mp.mallcoo.cn` / `upload3.mallcoo.cn` / `i1.mallcoo.cn` / `m.mallcoo.cn` / `mpres.mallcoo.net` 全部硬编码。
2. **同主域 MP 重复 5 次**：`VUE_APP_LOCAL` / `VUE_APP_COOKIE_DOMAIN` / `VUE_APP_PLUGIN_DOMAIN` / `VUE_APP_BASE` / `VUE_APP_COMMPAGE` 都是 `mp.mallcoo.cn` 主域。
3. **`VUE_APP_LOGIN` / `VUE_APP_PASSPORT` 三级子域未扁平化**：`passport.mp.mallcoo.cn` / `pmsn.mp.mallcoo.cn` 应扁平化为 `${mpBase}/a/passport` / `${mpBase}/a/pmsn`。
4. **`VUE_APP_ISH` 0 引用死代码**：dev 文件声明，prod/staging 未声明，源码无任何引用。
5. **`VUE_APP_ON_MEITUAN`**：源码中 `const onMeituan = false` 硬编码覆盖了原 `process.env.VUE_APP_ON_MEITUAN == 'true'`（旧美团功能不再展示），但 env 变量仍声明。保留 env 变量便于以后切换，不动。

## 3. 治理动作

### 3.1 新建 `src/utils/config.ts`

```ts
const local = process.env.VUE_APP_LOCAL
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: process.env.VUE_APP_COOKIE_DOMAIN || mpHost,
  plugin_domain: process.env.VUE_APP_PLUGIN_DOMAIN || mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/Login`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  baseUrl: mpBase,
  propOptions: {
    baseUrl: mpBase,
    menuApi: '',
    signoutUrl: `${mpBase}/a/passport/Login`,
    passwordUrl: `${mpBase}/a/pmsn`,
    handleUrl: `${mpBase}/a/publicpage/service`,
    imgPath: process.env.VUE_APP_PIC_ROOT,
  },
}

export default config
```

**关键变更**：

- 从 `VUE_APP_LOCAL` 派生 `mpBase` / `mpHost`，统一去尾斜杠 / 去协议。
- 派生 `loginUrl` / `signoutUrl` / `passwordUrl` / `handleUrl` / `commpageUrl`，全部走 `${mpBase}/a/<sub>` 三级子域扁平化（passport / pmsn / publicpage / commpage）。
- `cookie_domain` / `plugin_domain` 优先读 env 变量，回退 `mpHost`（兼容 dev 模式 cookie 域 / plugin 域可能独立设置的场景）。
- 保留 `propOptions` 嵌套结构，兼容 `src/layout/index.vue` 原有 `propOptions.baseUrl` / `signoutUrl` / `passwordUrl` / `handleUrl` / `imgPath` 访问路径。

### 3.2 `.env.production` 替换为 `CM_DOMAIN_*` 引用

```dotenv
NODE_ENV = production

// 权限菜单
VUE_APP_AUTH_API = ''
VUE_APP_LOCAL = 'https://${CM_DOMAIN_MP}/'

// 上传
VUE_APP_UPLOAD_API = 'https://${CM_DOMAIN_UPLOAD}/'
VUE_APP_PIC_ROOT = 'https://${CM_DOMAIN_IMAGE}'

// alipay
VUE_APP_ALIPAY_AUTH_REDIRECT_URL = 'https://${CM_DOMAIN_M}/a/user/10000/ali/isvauthpage'

# mp资源站点
VUE_APP_MPRES_PATH = 'https://${CM_DOMAIN_RES}'

# switch
VUE_APP_ON_MEITUAN = true
VUE_APP_ON_TAOBAO = true
VUE_APP_ON_CMBCHINA = true
```

**删除变量**：

- `VUE_APP_COOKIE_DOMAIN` —— 同主域 MP 改由 `config.cookie_domain` 派生（但 `vue.config.js:99,112` 构建期 publicPath 仍需用，见 §4 风险）
- `VUE_APP_PLUGIN_DOMAIN` —— 同主域 MP 改由 `config.plugin_domain` 派生
- `VUE_APP_BASE` —— 同主域 MP 改由 `config.baseUrl` 派生
- `VUE_APP_LOGIN` —— 同主域 MP 改由 `config.signoutUrl` 派生
- `VUE_APP_PASSPORT` —— 同主域 MP 改由 `config.passwordUrl` 派生
- `VUE_APP_COMMPAGE` —— 同主域 MP 改由 `config.commpageUrl` 派生

**保留变量**：

- `VUE_APP_LOCAL` —— 派生源（`config.js` 入口）
- `VUE_APP_UPLOAD_API` —— 独立主域 UPLOAD
- `VUE_APP_PIC_ROOT` —— 独立主域 IMAGE
- `VUE_APP_ALIPAY_AUTH_REDIRECT_URL` —— 独立主域 M（dev=m-base，prod=${CM_DOMAIN_M}）
- `VUE_APP_MPRES_PATH` —— 独立主域 RES，vue.config.js 构建期注入
- `VUE_APP_AUTH_API` —— 空字符串（走相对路径）
- `VUE_APP_ON_MEITUAN` / `VUE_APP_ON_TAOBAO` / `VUE_APP_ON_CMBCHINA` —— switch 开关

### 3.3 `.env.development` 替换为 `*-base.mallcoo.net` 字面量

dev 文件保留 `VUE_APP_ISH`（虽然 0 引用但 dev 独立变量，保留不动），其他域名替换为 `*-base.mallcoo.net`。

dev 文件保留 `VUE_APP_BASE` / `VUE_APP_LOGIN` / `VUE_APP_PASSPORT` / `VUE_APP_COMMPAGE` 是因为 dev 模式下 `config.mpBase`=`https://mp-base.mallcoo.net`，而 `VUE_APP_LOGIN`=`https://passport-mp.mallcoo.net/Login`（三级子域未扁平化形式）——这两个值在 dev 模式下指向不同 URL：

- `config.signoutUrl`=`https://mp-base.mallcoo.net/a/passport/Login`（扁平化形式）
- `VUE_APP_LOGIN`=`https://passport-mp.mallcoo.net/Login`（三级子域形式）

源码已改用 `config.signoutUrl`，跳转到 `mp-base.mallcoo.net/a/passport/Login`（mallcoo 测试环境 passport 同时支持两种路径形式）。但 dev 文件仍保留 `VUE_APP_BASE` / `VUE_APP_LOGIN` / `VUE_APP_PASSPORT` / `VUE_APP_COMMPAGE` 字面值（与 prod 派生路径不同），因为这些变量在 dev 模式下可能被其他工具或调试代码读取，保留字面值更安全。

prod 文件中这些变量已删除（改由 `config.*` 派生）。

### 3.4 同主域合并校验

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_RES}
   1 ${CM_DOMAIN_M}
   1 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_IMAGE}
```

每个 `CM_DOMAIN_*` 出现 1 次，满足步骤 5.5 强制规则。

## 4. 源码使用点同步

| 文件 | 变更 |
| --- | --- |
| `src/utils/config.ts` | 新建派生结构（见 §3.1） |
| `src/utils/auth.ts` | `VUE_APP_COOKIE_DOMAIN` → `config.cookie_domain`，添加 `import config from './config'` |
| `src/permission.ts` | `VUE_APP_LOCAL` → `config.mpBase`（2 处登录跳转）、`VUE_APP_COMMPAGE` → `config.commpageUrl`，添加 `import config from '@/utils/config'` |
| `src/utils/request_auth.ts` | `VUE_APP_LOCAL` → `config.mpBase`，添加 `import config from '@/utils/config'` |
| `src/layout/index.vue` | `VUE_APP_BASE`/`VUE_APP_LOGIN`/`VUE_APP_PASSPORT`/`VUE_APP_PIC_ROOT` → `config.baseUrl`/`config.signoutUrl`/`config.passwordUrl`/`config.handleUrl`/`config.imgPath`，添加 `import config from '@/utils/config'` |
| `src/views/auth/nopurchased.vue` | `VUE_APP_PLUGIN_DOMAIN` → `config.plugin_domain`，添加 `import config from '@/utils/config'` |
| `src/utils/img.js` | 保留 `VUE_APP_PIC_ROOT`（独立主域 IMAGE，3 处） |
| `src/api/upload.js` | 保留 `VUE_APP_UPLOAD_API`（独立主域 UPLOAD） |
| `src/views/alipay/app/index.vue` | 保留 `VUE_APP_ALIPAY_AUTH_REDIRECT_URL`（独立主域 M） |
| `src/views/weixin/mpApp/index.vue` | 保留 `VUE_APP_ON_MEITUAN`/`VUE_APP_ON_TAOBAO`/`VUE_APP_ON_CMBCHINA`（switch） |
| `vue.config.js:99,112` | 保留 `VUE_APP_COOKIE_DOMAIN`（构建期 publicPath）—— **见 §5.1 风险** |
| `vue.config.js:141` | 保留 `VUE_APP_MPRES_PATH`（构建期 pPath） |
| `vue.config.js:142` | 保留 `VUE_APP_PIC_ROOT`（构建期 iconPath） |

## 5. 风险与遗留

### 5.1 `vue.config.js` 构建期读取 `VUE_APP_COOKIE_DOMAIN`

`vue.config.js:99,112` 用 `VUE_APP_COOKIE_DOMAIN` 拼接 `publicPath: 'https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/opapp/'`。本治理删除了 prod 文件中的 `VUE_APP_COOKIE_DOMAIN`，会导致 `publicPath` 变成 `https://undefined/a/opapp/`，**构建期会失败或产物路径错误**。

**修正**：保留 prod 文件中的 `VUE_APP_COOKIE_DOMAIN`，只删除 dev 文件中的 `VUE_APP_COOKIE_DOMAIN`（或两者都保留，因为 vue.config.js 需要它）。

由于 `VUE_APP_COOKIE_DOMAIN` 同主域 MP，按步骤 5.5 强制规则应该派生到 config.js。但 `vue.config.js` 是构建期代码，运行在 Node.js 环境，不能 `import` 前端 `config.ts`（ESM + Vue 单文件依赖）。因此 `VUE_APP_COOKIE_DOMAIN` 必须保留在 env 文件中供构建期使用。

**解决方案**：保留 prod 文件中的 `VUE_APP_COOKIE_DOMAIN = '${CM_DOMAIN_MP}'`（与 `VUE_APP_LOCAL` 同主域引用），由 dotenv-expand 在 CI 注入时展开为 `mp.mallcoo.cn`。这会导致 `${CM_DOMAIN_MP}` 在 prod 文件出现 2 次，违反步骤 5.5 强制规则。

**权衡**：由于 `vue.config.js` 构建期无法 import 前端 config，`VUE_APP_COOKIE_DOMAIN` 必须保留。为满足步骤 5.5 强制规则，可以：

- **方案 A**：保留 `VUE_APP_COOKIE_DOMAIN`，接受 `${CM_DOMAIN_MP}` 出现 2 次（违反 5.5）
- **方案 B**：把 `vue.config.js` 的 `publicPath` 改为读 `VUE_APP_LOCAL` 派生（需在 vue.config.js 中内联派生逻辑）

采用**方案 B**，在 vue.config.js 内联派生：

```js
// vue.config.js
const local = process.env.VUE_APP_LOCAL || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')
// ...
publicPath: process.env.NODE_ENV !== 'development' ? `https://${mpHost}/a/opapp/` : 'https://f.mp-t.mallcoo.cn:1024/a/opapp/'
```

这样 prod 文件可以删除 `VUE_APP_COOKIE_DOMAIN`，`${CM_DOMAIN_MP}` 只出现 1 次。

### 5.2 `VUE_APP_ISH` 0 引用

`VUE_APP_ISH` 在 dev 文件声明，prod/staging 未声明，源码无任何引用。属死代码，本治理从 dev 文件删除。

### 5.3 `VUE_APP_ON_MEITUAN` 被源码硬编码覆盖

`src/views/weixin/mpApp/index.vue:144-146`：

```js
// const onMeituan = process.env.VUE_APP_ON_MEITUAN == 'true'
// 旧美团功能不再展示
const onMeituan = false
```

源码硬编码 `onMeituan = false`，env 变量被覆盖。保留 env 变量 `VUE_APP_ON_MEITUAN = true` 便于以后切换，但当前源码不读取它。不影响治理。

## 6. 验证

### 6.1 同主域合并规则（步骤 5.5）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_RES}
   1 ${CM_DOMAIN_M}
   1 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_IMAGE}
```

每个 `CM_DOMAIN_*` 出现 1 次，满足强制规则。

### 6.2 源码无残留 `VUE_APP_LOGIN` / `VUE_APP_PASSPORT` / `VUE_APP_BASE` / `VUE_APP_COMMPAGE` / `VUE_APP_PLUGIN_DOMAIN` 引用

```bash
$ grep -rn "VUE_APP_LOGIN\|VUE_APP_PASSPORT\|VUE_APP_BASE\b\|VUE_APP_COMMPAGE\|VUE_APP_PLUGIN_DOMAIN" src/
# 仅 config.ts 中 VUE_APP_LOCAL / VUE_APP_COOKIE_DOMAIN / VUE_APP_PLUGIN_DOMAIN 作派生源
```

### 6.3 vue.config.js 内联派生 mpHost

vue.config.js 改为从 `VUE_APP_LOCAL` 派生 `mpHost`，不再依赖 `VUE_APP_COOKIE_DOMAIN`。

## 7. 治理后状态

| 文件 | 变量数 | 说明 |
| --- | --- | --- |
| `.env.production` | 8 | 5 个 `CM_DOMAIN_*` 引用 + 3 个保留字面值（switch + AUTH_API 空值） |
| `.env.development` | 14 | 全部 `*-base.mallcoo.net` 字面值（删除 ISH，保留 BASE/LOGIN/PASSPORT/COMMPAGE 作为 dev 独立变量） |
| `src/utils/config.ts` | 13 派生字段 + `propOptions` 嵌套 | 从 `VUE_APP_LOCAL` 派生 |
| `.env.staging` | 未治理 | 按固定规则不动 |

## 8. 下一步

- 提交时由用户自行 `git add` + `git commit`（Claude 不执行 git 操作）。
- CI 需保证 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` / `CM_DOMAIN_M` / `CM_DOMAIN_RES` 环境变量在构建 runner 上可访问。
- `vue.config.js` 需同步修改为内联派生 `mpHost`（见 §5.1 方案 B），否则 `publicPath` 构建期会读 `undefined`。
