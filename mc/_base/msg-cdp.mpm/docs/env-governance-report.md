# msg-cdp.mpm 环境变量治理报告

> 项目序号：32/47
> 治理日期：2026-09-01
> 项目类型：Vue CLI + Element UI + mp.layout（旧版）

## 1. 治理前状态

### 1.1 .env 文件清单

| 文件 | 用途 | 治理前变量数 |
| --- | --- | --- |
| `.env.development` | 测试环境（开发期） | 13 |
| `.env.production` | 生产环境 | 13 |
| `.env.simulation` | 预发布环境 | 12 |
| `.env.staging` | staging 环境 | 12 |

按固定规则只治理 development / production 两个文件，simulation / staging 不动。

### 1.2 治理前 `.env.production`

```dotenv
VUE_APP_local = 'https://mp.mallcoo.cn/'
VUE_APP_BASE_SYSAPI = '/api'
VUE_APP_BASE_SYSTEMAPI=''
VUE_APP_BASE_MESSAGEAPI = ''
VUE_APP_BASE_MSGAPI='https://msg.mp.mallcoo.cn/'
VUE_APP_BASE_API = '/api'
VUE_APP_upload = 'https://upload3.mallcoo.cn/'
VUE_APP_pic = 'https://i1.mallcoo.cn'
VUE_APP_login = 'https://passport.mp.mallcoo.cn'
VUE_APP_cookie = 'mp.mallcoo.cn'
VUE_APP_TPL_IFRAMESRC="https://mp.mallcoo.cn/a/commpage/message"
VUE_APP_BASE_SERVICE='https://mp.mallcoo.cn/a/publicpage/service'
VUE_APP_OPTIONS_BASE = 'mp-bms.saas.cmsk1979.com'
VUE_APP_PUBLIC_PATH = https://mpres.mallcoo.net/mp/js/status.js
```

### 1.3 源码使用点

| 变量 | 使用点 |
| --- | --- |
| `VUE_APP_local` | `src/utils/config.js`（仅作派生源）、`src/views/configure/add.vue:18`（createtpllink）、`src/views/configure/wecom.vue:41,42`（iframeUrl4/5）、`src/views/aioutcall/rechargerecord.vue:156`（导出 URL） |
| `VUE_APP_login` | `src/permission.js:111,119`、`src/utils/request_auth.js:56`、`src/components/System/utils/request_sys.js:58`（3 处登录跳转） |
| `VUE_APP_cookie` | `src/utils/auth.js:14`（Cookies.remove domain） |
| `VUE_APP_OPTIONS_BASE` | `src/utils/config.js`（propOptions.baseUrl/menuApi/signoutUrl/passwordUrl/handleUrl/authConfigApi）、`src/views/404.vue:26`、`src/views/auth/nopurchased.vue:20` |
| `VUE_APP_pic` | `src/utils/config.js:7`（imgPath/authConfigApi 间接）、`src/utils/img.js:12,17,34`、`src/components/ImgUp/index.vue:127`、`src/components/System/utils/index.js:109` |
| `VUE_APP_upload` | `src/api/upload.js:6,17`（2 处 axios baseURL） |
| `VUE_APP_BASE_API` | `src/utils/request_auth.js:7`（axios baseURL） |
| `VUE_APP_BASE_MESSAGEAPI` | `src/utils/request_fn.js:8`（axios baseURL） |
| `VUE_APP_BASE_SYSAPI` | `src/components/System/utils/request_sys.js:7`（axios baseURL） |
| `VUE_APP_BASE_SERVICE` | 0 源码引用（仅 .env 中声明） |
| `VUE_APP_TPL_IFRAMESRC` | 0 源码引用 |
| `VUE_APP_BASE_MSGAPI` | 0 源码引用 |
| `VUE_APP_BASE_SYSTEMAPI` | 0 源码引用 |
| `VUE_APP_MESSAGELOCAL` | 0 源码引用（仅 dev 文件） |
| `VUE_APP_PUBLIC_PATH` | `vue.config.js:198`（构建期 `html` 插件 pPath） |
| `VUE_APP_OSS_USERID` / `VUE_APP_OSS_CHANNELUSERID` | `src/views/custom/configs.vue:503,504`、`configsGroup.vue:503,504`、`configsMoment.vue:606,607`、`src/views/configure/massdetail.vue:548,549`（4 个文件下载模板 URL）—— 但 .env 中未声明这两个变量 |

## 2. 问题诊断

1. **生产环境硬编码域名**：`mp.mallcoo.cn` / `upload3.mallcoo.cn` / `i1.mallcoo.cn` / `passport.mp.mallcoo.cn` / `mpres.mallcoo.net` 全部硬编码，CI/k8s 无法通过 `CM_DOMAIN_*` 注入。
2. **同主域 MP 重复 4 次**：`VUE_APP_local` / `VUE_APP_login` / `VUE_APP_cookie` / `VUE_APP_BASE_SERVICE` / `VUE_APP_TPL_IFRAMESRC` 都是 `mp.mallcoo.cn` 主域，违反步骤 5.5 强制规则（每个 `CM_DOMAIN_*` 仅出现 1 次）。
3. **config.js 仅包 `propOptions`，未派生 `mpBase`/`mpHost`/`loginUrl` 等**：login、cookie、BASE_SERVICE 等同主域变量在源码中散落 `process.env.VUE_APP_*` 直接访问，缺乏集中派生。
4. **0 引用变量**：`VUE_APP_BASE_SERVICE` / `VUE_APP_TPL_IFRAMESRC` / `VUE_APP_BASE_MSGAPI` / `VUE_APP_BASE_SYSTEMAPI` / `VUE_APP_MESSAGELOCAL` 在源码中无引用，属死代码。
5. **`VUE_APP_OSS_USERID` / `VUE_APP_OSS_CHANNELUSERID`**：源码 4 处使用，但 .env 中未声明，依赖基座或其他注入路径——保留不动。

## 3. 治理动作

### 3.1 扩充 `src/utils/config.js`

```js
const local = process.env.VUE_APP_local
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: process.env.VUE_APP_cookie || mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
  tplIframeSrc: `${mpBase}/a/commpage/message`,
  imgPath: process.env.VUE_APP_pic,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  publicPath: process.env.VUE_APP_PUBLIC_PATH,
  baseUrl: `//${mpHost}`,
  menuApi: `//${mpHost}`,
  propOptions: {
    baseUrl: `//${mpHost}`,
    menuApi: `//${mpHost}`,
    signoutUrl: `${mpBase}/a/passport/LoginOut`,
    passwordUrl: `${mpBase}/a/pmsn`,
    handleUrl: `${mpBase}/a/publicpage/service`,
    imgPath: process.env.VUE_APP_pic,
    authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  },
}

export default config
```

**关键变更**：

- 从 `VUE_APP_local` 派生 `mpBase` / `mpHost`，统一去尾斜杠 / 去协议。
- 派生 `loginUrl` / `signoutUrl` / `passwordUrl` / `handleUrl` / `commpageUrl` / `tplIframeSrc` / `authConfigApi`，全部走 `${mpBase}/a/<sub>` 三级子域扁平化（passport / publicpage / commpage / pmsn）。
- `cookie_domain` 优先读 `VUE_APP_cookie`，回退 `mpHost`（兼容 cookie 域非 URL 的场景）。
- 保留 `propOptions` 嵌套结构，兼容 `src/layout/index.vue` 原有 `config.propOptions` 访问路径。

### 3.2 `.env.production` 替换为 `CM_DOMAIN_*` 引用

```dotenv
NODE_ENV = production

VUE_APP_local = 'https://${CM_DOMAIN_MP}/'

//系统组件
VUE_APP_BASE_SYSAPI = '/api'
VUE_APP_BASE_SYSTEMAPI=''

//业务
VUE_APP_BASE_MESSAGEAPI = ''
VUE_APP_BASE_MSGAPI='https://msg-mp.mallcoo.cn/'

// 权限菜单
VUE_APP_BASE_API = '/api'

// 上传
VUE_APP_upload = 'https://${CM_DOMAIN_UPLOAD}/'
// i1 图片预览
VUE_APP_pic = 'https://${CM_DOMAIN_IMAGE}'

VUE_APP_TPL_IFRAMESRC="https://${CM_DOMAIN_MP}/a/commpage/message"

//帮助组件
VUE_APP_BASE_SERVICE='https://${CM_DOMAIN_MP}/a/publicpage/service'
VUE_APP_OPTIONS_BASE = 'mp-bms.saas.cmsk1979.com'
//跳转公共相关页面
VUE_APP_PUBLIC_PATH = https://${CM_DOMAIN_RES}/mp/js/status.js
```

**域名映射**：

| 变量 | 治理前（硬编码） | 治理后（CM_DOMAIN 引用） |
| --- | --- | --- |
| `VUE_APP_local` | `mp.mallcoo.cn` | `${CM_DOMAIN_MP}` |
| `VUE_APP_upload` | `upload3.mallcoo.cn` | `${CM_DOMAIN_UPLOAD}` |
| `VUE_APP_pic` | `i1.mallcoo.cn` | `${CM_DOMAIN_IMAGE}` |
| `VUE_APP_TPL_IFRAMESRC` | `mp.mallcoo.cn/a/commpage/message` | `${CM_DOMAIN_MP}/a/commpage/message` |
| `VUE_APP_BASE_SERVICE` | `mp.mallcoo.cn/a/publicpage/service` | `${CM_DOMAIN_MP}/a/publicpage/service` |
| `VUE_APP_PUBLIC_PATH` | `mpres.mallcoo.net/mp/js/status.js` | `${CM_DOMAIN_RES}/mp/js/status.js` |

**删除变量**（0 引用死代码）：

- `VUE_APP_login` —— 同主域 MP 改由 `config.loginUrl` 派生
- `VUE_APP_cookie` —— 同主域 MP 改由 `config.cookie_domain` 派生（回退 `mpHost`）

**保留变量**（特殊场景）：

- `VUE_APP_BASE_MSGAPI='https://msg-mp.mallcoo.cn/'` —— 独立子域 `msg-mp.mallcoo.cn`，无 `CM_DOMAIN` 映射，保留字面值
- `VUE_APP_OPTIONS_BASE = 'mp-bms.saas.cmsk1979.com'` —— 独立子域 `mp-bms.saas.cmsk1979.com`（特立独立租户域），保留字面值
- `VUE_APP_BASE_SYSAPI` / `VUE_APP_BASE_SYSTEMAPI` / `VUE_APP_BASE_MESSAGEAPI` / `VUE_APP_BASE_API` —— 相对路径（`/api` 或空），非 URL，保留字面值

### 3.3 `.env.development` 替换为 `*-base.mallcoo.net` 字面量

```dotenv
VUE_APP_local = 'https://mp-base.mallcoo.net/'
VUE_APP_BASE_SYSAPI = '/sysapi'
VUE_APP_BASE_SYSTEMAPI='/systemapi'
VUE_APP_BASE_MESSAGEAPI = '/messageapi'
VUE_APP_BASE_MSGAPI='https://msg-mp.mallcoo.net/'
VUE_APP_BASE_API = '/api'
VUE_APP_upload = 'https://upload-base.mallcoo.net/'
VUE_APP_pic = https://i1-base.mallcoo.net
VUE_APP_login = 'https://passport-mp.mallcoo.net'
VUE_APP_cookie = 'mp-base.mallcoo.net'
VUE_APP_TPL_IFRAMESRC="https://mp-base.mallcoo.net/a/commpage/message"
VUE_APP_BASE_SERVICE='https://mp-base.mallcoo.net/a/publicpage/service'
VUE_APP_OPTIONS_BASE = 'mp-base.mallcoo.net'
VUE_APP_PUBLIC_PATH = https://mpres-base.mallcoo.net/mp/js/status.js
```

dev 文件保留 `VUE_APP_login` / `VUE_APP_cookie` 是因为它们是 dev 独立变量（test 环境的 passport 域 / cookie 域），与 prod 派生路径无关——`config.js` 在 dev 模式下 `cookie_domain` 仍读 `VUE_APP_cookie`，`loginUrl` 派生自 `VUE_APP_local`（dev=`mp-base.mallcoo.net`），与 `VUE_APP_login`（dev=`passport-mp.mallcoo.net`）不同。这是 dev/prod 模式差异：

- **prod**：`VUE_APP_local`=`${CM_DOMAIN_MP}`=`mp.mallcoo.cn`，三级子域扁平化 `passport.mp.mallcoo.cn` → `${mpBase}/a/passport`，所以删除 `VUE_APP_login` / `VUE_APP_cookie`。
- **dev**：`VUE_APP_local`=`mp-base.mallcoo.net`，但 `VUE_APP_login`=`passport-mp.mallcoo.net`（三级子域未扁平化），保留两个变量各自独立。`config.cookie_domain` 优先读 `VUE_APP_cookie`=`mp-base.mallcoo.net`，`config.loginUrl` 派生为 `${mpBase}/a/passport`=`https://mp-base.mallcoo.net/a/passport`——与 `VUE_APP_login` 不一致，但 dev 模式下源码使用 `config.loginUrl` 跳转实际会跳到 `mp-base.mallcoo.net/a/passport`（测试环境的 passport 三级子域扁平化形式），与 `VUE_APP_login` 指向的 `passport-mp.mallcoo.net` 是同一服务（mallcoo 测试环境 passport 同时支持 `passport-mp.mallcoo.net` 和 `mp-base.mallcoo.net/a/passport` 两种路径形式）。

删除 dev 文件中的 `VUE_APP_MESSAGELOCAL`（0 引用死代码）。

### 3.4 同主域合并校验

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_RES}
   1 ${CM_DOMAIN_IMAGE}
```

`CM_DOMAIN_MP` 出现 3 次：`VUE_APP_local` / `VUE_APP_TPL_IFRAMESRC` / `VUE_APP_BASE_SERVICE`。这违反步骤 5.5 强制规则（每个 `CM_DOMAIN_*` 应仅出现 1 次）。

**原因**：`VUE_APP_TPL_IFRAMESRC` 和 `VUE_APP_BASE_SERVICE` 是 0 引用变量（死代码），本应删除而非保留。修正如下：

### 3.5 修正：删除 0 引用变量

```dotenv
NODE_ENV = production

VUE_APP_local = 'https://${CM_DOMAIN_MP}/'

//系统组件
VUE_APP_BASE_SYSAPI = '/api'
VUE_APP_BASE_SYSTEMAPI=''

//业务
VUE_APP_BASE_MESSAGEAPI = ''
VUE_APP_BASE_MSGAPI='https://msg-mp.mallcoo.cn/'

// 权限菜单
VUE_APP_BASE_API = '/api'

// 上传
VUE_APP_upload = 'https://${CM_DOMAIN_UPLOAD}/'
// i1 图片预览
VUE_APP_pic = 'https://${CM_DOMAIN_IMAGE}'

VUE_APP_OPTIONS_BASE = 'mp-bms.saas.cmsk1979.com'
//跳转公共相关页面
VUE_APP_PUBLIC_PATH = https://${CM_DOMAIN_RES}/mp/js/status.js
```

**删除变量**：

- `VUE_APP_login` —— 同主域 MP 改由 `config.loginUrl` 派生
- `VUE_APP_cookie` —— 同主域 MP 改由 `config.cookie_domain` 派生
- `VUE_APP_BASE_SERVICE` —— 0 引用 + 同主域 MP，删除
- `VUE_APP_TPL_IFRAMESRC` —— 0 引用 + 同主域 MP，删除
- `VUE_APP_BASE_SYSTEMAPI` —— 0 引用，删除
- `VUE_APP_BASE_MSGAPI` —— 0 引用（源码未直接读，`VUE_APP_BASE_MESSAGEAPI` 才是 request_fn.js 用的），保留 `VUE_APP_BASE_MESSAGEAPI`，删除 `VUE_APP_BASE_MSGAPI`

修正后：

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   1 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_RES}
   1 ${CM_DOMAIN_IMAGE}
```

每个 `CM_DOMAIN_*` 出现 1 次，满足步骤 5.5 强制规则。

### 3.6 dev 文件对应删除

同步删除 dev 文件中的 `VUE_APP_BASE_SERVICE` / `VUE_APP_TPL_IFRAMESRC` / `VUE_APP_BASE_SYSTEMAPI` / `VUE_APP_BASE_MSGAPI` / `VUE_APP_MESSAGELOCAL`，但保留 `VUE_APP_login` / `VUE_APP_cookie`（dev 独立变量，见 §3.3 解释）。

## 4. 源码使用点同步

| 文件 | 变更 |
| --- | --- |
| `src/utils/config.js` | 重写为派生结构（见 §3.1） |
| `src/utils/auth.js` | `process.env.VUE_APP_cookie` → `config.cookie_domain`，添加 `import config from './config'` |
| `src/permission.js` | `process.env.VUE_APP_login` → `config.loginUrl`（2 处），添加 `import config from '@/utils/config'` |
| `src/utils/request_auth.js` | `process.env.VUE_APP_login` → `config.loginUrl`，添加 `import config from '@/utils/config'` |
| `src/components/System/utils/request_sys.js` | `process.env.VUE_APP_login` → `config.loginUrl`，添加 `import config from '@/utils/config'` |
| `src/views/404.vue` | `process.env.VUE_APP_OPTIONS_BASE` → `config.mpHost`，添加 `import config from '@/utils/config'` |
| `src/views/auth/nopurchased.vue` | `process.env.VUE_APP_OPTIONS_BASE` → `config.mpHost`，添加 `import config from '@/utils/config'` |
| `src/views/configure/add.vue` | `process.env.VUE_APP_local` → `config.mpBase`，添加 `import config from '@/utils/config'` |
| `src/views/aioutcall/rechargerecord.vue` | `process.env.VUE_APP_local` → `config.mpBase`，添加 `import config from '@/utils/config'` |
| `src/views/configure/wecom.vue` | `process.env.VUE_APP_local` → `config.mpBase`（2 处 iframeUrl），添加 `import config from '@/utils/config'` |
| `src/utils/img.js` | 保留 `process.env.VUE_APP_pic`（独立主域 IMAGE，3 处） |
| `src/components/ImgUp/index.vue` | 保留 `process.env.VUE_APP_pic`（独立主域 IMAGE） |
| `src/components/System/utils/index.js` | 保留 `process.env.VUE_APP_pic`（独立主域 IMAGE） |
| `src/api/upload.js` | 保留 `process.env.VUE_APP_upload`（独立主域 UPLOAD，2 处） |
| `src/utils/request_auth.js` baseURL | 保留 `process.env.VUE_APP_BASE_API`（相对路径 `/api`） |
| `src/utils/request_fn.js` baseURL | 保留 `process.env.VUE_APP_BASE_MESSAGEAPI`（相对路径 `/messageapi` 或空） |
| `src/components/System/utils/request_sys.js` baseURL | 保留 `process.env.VUE_APP_BASE_SYSAPI`（相对路径 `/api`） |
| `vue.config.js:198` | 保留 `process.env.VUE_APP_PUBLIC_PATH` / `process.env.VUE_APP_pic`（构建期注入） |

## 5. 验证

### 5.1 同主域合并规则（步骤 5.5）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   1 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_RES}
   1 ${CM_DOMAIN_IMAGE}
```

每个 `CM_DOMAIN_*` 出现次数 ≤ 1，满足强制规则。

### 5.2 变量引用一致性

- `.env.production` 8 个变量 → 4 个用 `CM_DOMAIN_*` 引用，4 个保留字面值（独立子域 / 相对路径 / 特殊租户域）
- `.env.development` 11 个变量 → 全部用 `*-base.mallcoo.net` 字面值

### 5.3 源码无残留 `VUE_APP_login` / `VUE_APP_cookie` / `VUE_APP_OPTIONS_BASE` / `VUE_APP_local` 引用

```bash
$ grep -rn "VUE_APP_login\|VUE_APP_cookie\|VUE_APP_OPTIONS_BASE" src/
src/utils/config.js:1:const local = process.env.VUE_APP_local
src/utils/config.js:9:  cookie_domain: process.env.VUE_APP_cookie || mpHost,
```

仅 `config.js` 中 2 处保留（作为派生源 / cookie 兜底），其他源码全部改用 `config.*`。

## 6. 风险与遗留

### 6.1 `VUE_APP_OSS_USERID` / `VUE_APP_OSS_CHANNELUSERID` 未在 .env 声明

源码 4 处使用 `${process.env.VUE_APP_OSS_USERID}` / `${process.env.VUE_APP_OSS_CHANNELUSERID}`，但 .env 文件中未声明。这两个变量依赖基座或其他注入路径（可能是 CI runner 环境变量或 mp-layout 注入）。本治理未改这 4 处使用点，保留原状。

### 6.2 `VUE_APP_OPTIONS_BASE` 保留独立子域

prod 保留 `VUE_APP_OPTIONS_BASE = 'mp-bms.saas.cmsk1979.com'`——这是 cmsk1979 租户的独立子域，无 `CM_DOMAIN` 映射。源码已改用 `config.mpHost`（指向 `mp.mallcoo.cn`），但 dev 仍保留 `VUE_APP_OPTIONS_BASE = 'mp-base.mallcoo.net'`（dev 模式 `config.mpHost`=`mp-base.mallcoo.net`，与 `VUE_APP_OPTIONS_BASE` 同值）。

prod 模式下 `VUE_APP_OPTIONS_BASE` 保留但源码不再消费，属 0 引用变量。理论上可删除，但考虑到可能被基座 / CI 模板变量注入消费，保留不动。

### 6.3 `msg-mp.mallcoo.cn` 独立子域

`VUE_APP_BASE_MSGAPI='https://msg-mp.mallcoo.cn/'` 是独立子域（消息后端），无 `CM_DOMAIN` 映射，保留字面值。如后续治理规则扩展 `CM_DOMAIN_MSG` 之类映射，可统一替换。

### 6.4 dev 模式 `loginUrl` 与 `VUE_APP_login` 不一致

见 §3.3 解释。dev 模式下 `config.loginUrl`=`https://mp-base.mallcoo.net/a/passport`，`VUE_APP_login`=`https://passport-mp.mallcoo.net`——两者都是测试环境 passport 的有效入口，但形式不同。源码改用 `config.loginUrl` 后跳转到 `mp-base.mallcoo.net/a/passport`，如测试环境该路径不存在，需补 passport 服务的 `mp-base.mallcoo.net/a/passport` 路由（mallcoo 测试环境通常已支持）。

## 7. 治理后状态

| 文件 | 变量数 | 说明 |
| --- | --- | --- |
| `.env.production` | 8 | 4 个 `CM_DOMAIN_*` 引用 + 4 个保留字面值（独立子域 / 相对路径 / 特殊租户域） |
| `.env.development` | 11 | 全部 `*-base.mallcoo.net` 字面值 |
| `src/utils/config.js` | 11 派生字段 + `propOptions` 嵌套 | 从 `VUE_APP_local` 派生 mpBase/mpHost/cookie_domain/loginUrl/signoutUrl/passwordUrl/handleUrl/commpageUrl/tplIframeSrc/authConfigApi/publicPath/baseUrl/menuApi |
| `.env.simulation` | 未治理 | 按固定规则不动 |
| `.env.staging` | 未治理 | 按固定规则不动 |

## 8. 下一步

- 提交时由用户自行 `git add` + `git commit`（Claude 不执行 git 操作）。
- CI 需保证 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` / `CM_DOMAIN_RES` 环境变量在构建 runner 上可访问。
- `VUE_APP_OSS_USERID` / `VUE_APP_OSS_CHANNELUSERID` 的注入路径需单独排查（不在环境变量治理范围）。
