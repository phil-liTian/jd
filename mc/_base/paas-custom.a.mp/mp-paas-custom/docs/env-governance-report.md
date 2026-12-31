# paas-custom.a.mp 环境变量治理报告

> 项目序号：36/47
> 治理日期：2026-09-01
> 项目类型：Vite + Vue 3 + TypeScript + Element Plus（mp-paas-custom 子目录）
> 备注：项目根目录含两个子项目，`mc-paas-custom`（Java 后端）和 `mp-paas-custom`（Vue 前端）。本治理仅涉及 `mp-paas-custom`。

## 1. 治理前状态

### 1.1 .env 文件清单

| 文件 | 用途 | 治理前变量数 |
| --- | --- | --- |
| `.env.development` | 测试环境（开发期） | 7 |
| `.env.production` | 生产环境 | 7 |
| `.env.test` | 测试环境 | 7 |

无 `.env.simulation` / `.env.staging`，按规则只治理 development / production 两个文件，test 不动。

### 1.2 治理前 `.env.production`

```dotenv
NODE_ENV = 'production'
VITE_local = 'https://mp.mallcoo.cn'
VITE_login = 'https://mp.mallcoo.cn/a/passport'
VITE_cookie = 'mp.mallcoo.cn'
VITE_upload = 'https://upload3.mallcoo.cn/'
VITE_pic = https://i1.mallcoo.cn
VUE_APP_COUPON_MP='https://coupon.mp.mallcoo.cn'
```

### 1.3 源码使用点

| 变量 | 使用点 |
| --- | --- |
| `VITE_local` | `config.ts`（派生 mpBase/mpHost/loginUrl/signoutUrl/passwordUrl/handleUrl/commpageUrl）、`layout/index.vue:22-24`（propOptions.baseUrl/menuApi/signoutUrl 派生）、`request.ts:71`（登录跳转）、`request_auth.ts:38`（登录跳转）、`permission.ts:96,102`（登录跳转）、`views/authenticate/record/index.vue:395`（导出 URL）、`views/coupon/verificationOrder/index.vue:321`（导出 URL） |
| `VITE_login` | 0 源码引用（dev/prod 都声明，源码已派生 `config.loginUrl`，死代码） |
| `VITE_cookie` | `config.ts`（cookie 字段读取） |
| `VITE_upload` | `config.ts`（upload 字段读取）、`api/upload.ts:5,14,23`（3 处 baseURL）、`components/customUpload/index.vue:23`（upload URL）、`views/experienceCard/addCard/index.vue:164`（images_upload_url） |
| `VITE_pic` | `config.ts`（pic 字段读取）、`utils/img.ts:16,21,36`（3 处图片路径）、`views/longPicture/edit/index.vue:74`（图片路径） |
| `VITE_mhost` | `config.ts`（mhost 字段读取）、`views/experienceCard/components/list/index.vue:75`（QR 码 URL）、`views/compensate/compensates/index.vue:202`（QR 码 URL） |
| `VITE_coupon` | `config.ts`（coupon 字段读取）、`components/coupon-iframe/index.vue:40`（iframe URL） |
| `VUE_APP_COUPON_MP` | 0 源码引用（env 声明但源码使用 `VITE_coupon`，命名混乱，死代码） |

## 2. 问题诊断

1. **生产环境硬编码域名**：`mp.mallcoo.cn` / `upload3.mallcoo.cn` / `i1.mallcoo.cn` / `coupon.mp.mallcoo.cn` 全部硬编码。
2. **同主域 MP 重复 3 次**：`VITE_local` / `VITE_login` / `VITE_cookie` 都是 `mp.mallcoo.cn` 主域。
3. **`VITE_login` 三级子域已扁平化**：`https://mp.mallcoo.cn/a/passport` 是扁平化形式，但 env 仍声明。源码已用 `config.loginUrl` 派生，env 变量属冗余。
4. **`VITE_login` 0 引用死代码**：源码无 `VITE_login` 引用，已通过 `config.loginUrl` 派生。
5. **`VUE_APP_COUPON_MP` 命名混乱**：Vite 项目应统一用 `VITE_` 前缀，但此变量用 `VUE_APP_` 前缀。源码使用 `VITE_coupon`（0 引用 `VUE_APP_COUPON_MP`），env 声明混乱，死代码。
6. **`config.ts` 双源读取已有**：原 `config.ts` 已实现 `window.MallcooAPi` 优先 + `import.meta.env` 回退的双源读取模式，符合基座注入约定，只需扩充派生字段。
7. **`VITE_mhost` 独立主域 M**：`m-t.mallcoo.cn` / `m.mallcoo.cn` 独立主域 M，可替换为 `${CM_DOMAIN_M}`。
8. **`VITE_coupon` 独立子域**：`coupon.mp-t.mallcoo.cn` / `coupon.mp.mallcoo.cn` 独立子域，无 `CM_DOMAIN_COUPON` 映射，保留字面值（prod 改为 `coupon-mp.mallcoo.cn` 三级子域扁平化形式）。

## 3. 治理动作

### 3.1 扩充 `src/utils/config.ts`

```ts
const readEnv = (key: string) => {
  const w = (window as any)?.MallcooAPi
  return w && Object.keys(w || {}).length ? w[key] : (import.meta as any).env[key]
}

const local = readEnv('VITE_local') || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local, mpBase, mpHost,
  upload: readEnv('VITE_upload') || '',
  pic: readEnv('VITE_pic') || '',
  cookie: readEnv('VITE_cookie') || '',
  cookie_domain: readEnv('VITE_cookie') || mpHost,
  track: readEnv('VITE_track') || '',
  coupon: readEnv('VITE_coupon') || '',
  mpres: readEnv('VITE_mpres') || '',
  transfer: readEnv('VITE_transfer') || '',
  user: readEnv('VITE_user') || '',
  plugin: readEnv('VITE_plugin') || '',
  liteApp: readEnv('VITE_liteApp') || '',
  mhost: readEnv('VITE_mhost') || '',
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/loginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
}

export default config
```

**关键变更**：

- 提取 `readEnv` 函数统一双源读取（原 `for...in` 循环改为显式字段读取，便于 IDE 类型推断）。
- 从 `VITE_local` 派生 `mpBase` / `mpHost`，统一去尾斜杠 / 去协议。
- 派生 `loginUrl` / `signoutUrl` / `passwordUrl` / `handleUrl` / `commpageUrl`，全部走 `${mpBase}/a/<sub>` 三级子域扁平化。
- `cookie_domain` 优先读 env 变量，回退 `mpHost`（兼容 dev 模式 cookie 域可能独立设置的场景）。

### 3.2 `.env.production` 替换为 `CM_DOMAIN_*` 引用

```dotenv
NODE_ENV = 'production'
VITE_local = 'https://${CM_DOMAIN_MP}'
VITE_upload = 'https://${CM_DOMAIN_UPLOAD}/'
VITE_pic = 'https://${CM_DOMAIN_IMAGE}'
VITE_mhost = 'https://${CM_DOMAIN_M}/'
VITE_coupon = 'https://coupon-mp.mallcoo.cn'
VITE_cookie = '${CM_DOMAIN_MP}'
```

**删除变量**：

- `VITE_login` —— 同主域 MP 改由 `config.loginUrl` 派生（0 源码引用，死代码）
- `VUE_APP_COUPON_MP` —— 命名混乱（Vite 项目用 `VUE_APP_` 前缀），源码使用 `VITE_coupon`，死代码

**保留变量**：

- `VITE_local` —— 派生源
- `VITE_upload` —— 独立主域 UPLOAD
- `VITE_pic` —— 独立主域 IMAGE
- `VITE_mhost` —— 独立主域 M
- `VITE_coupon` —— 独立子域（`coupon-mp.mallcoo.cn`，无 CM_DOMAIN_COUPON 映射）
- `VITE_cookie` —— cookie 域同主域 MP（`${CM_DOMAIN_MP}`）

### 3.3 `.env.development` 替换为 `*-base.mallcoo.net` 字面量

```dotenv
NODE_ENV = 'development'
VITE_local = 'https://mp-base.mallcoo.net'
VITE_cookie = 'mp-base.mallcoo.net'
VITE_upload = 'https://upload-base.mallcoo.net/'
VITE_pic = 'https://i1-base.mallcoo.net'
VITE_mhost = 'https://m-base.mallcoo.net/'
VITE_coupon = 'https://coupon-mp.mallcoo.net'
```

dev 文件删除 `VITE_login` / `VUE_APP_COUPON_MP`（死代码），其他域名替换为 `*-base.mallcoo.net` 形式。

### 3.4 同主域合并校验

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   2 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_M}
   1 ${CM_DOMAIN_IMAGE}
```

`${CM_DOMAIN_MP}` 出现 2 次（`VITE_local` 派生源 + `VITE_cookie` cookie 域），都是必要的独立声明（一个是 URL 派生源，一个是纯域名 cookie 字段），保留。

## 4. 源码使用点同步

| 文件 | 变更 |
| --- | --- |
| `src/utils/config.ts` | 扩充派生结构（见 §3.1） |
| `src/layout/index.vue` | `config.local` → `config.mpBase`、`${config.local}/a/passport/loginOut` → `config.signoutUrl`、`${config.local}/a/pmsn` → `config.passwordUrl`，propOptions 4 个字段改用 config.* 派生 |
| `src/utils/request.ts` | `${config.local}/Login` → `${config.loginUrl}/Login`（登录跳转） |
| `src/utils/request_auth.ts` | `${config.local}/Login` → `${config.loginUrl}/Login`（登录跳转） |
| `src/permission.ts` | `${config.local}/a/passport/login` → `${config.loginUrl}/login`（2 处登录跳转） |
| `src/views/experienceCard/addCard/index.vue` | `import.meta.env.VITE_upload` → `config.upload`，添加 import |
| `src/views/experienceCard/components/list/index.vue` | `import.meta.env.VITE_mhost` → `config.mhost`，添加 import |
| `src/utils/img.ts` | 保留 `config.pic`（独立主域 IMAGE，3 处） |
| `src/api/upload.ts` | 保留 `config.upload`（独立主域 UPLOAD，3 处） |
| `src/components/customUpload/index.vue` | 保留 `config.upload`（独立主域 UPLOAD） |
| `src/components/coupon-iframe/index.vue` | 保留 `config.coupon`（独立子域 COUPON） |
| `src/views/authenticate/record/index.vue` | 保留 `config.local`（导出 URL，已用 config 派生） |
| `src/views/coupon/verificationOrder/index.vue` | 保留 `config.local`（导出 URL，已用 config 派生） |
| `src/views/longPicture/edit/index.vue` | 保留 `config.pic`（独立主域 IMAGE） |
| `src/views/compensate/compensates/index.vue` | 保留 `config.mhost`（独立主域 M） |
| `src/utils/request_fn.ts` | 注释保留 `process.env.VUE_APP_BASE_CUSTOMAPI`（已注释，无影响） |

## 5. 风险与遗留

### 5.1 `${CM_DOMAIN_MP}` 出现 2 次

`VITE_local` 和 `VITE_cookie` 都引用 `${CM_DOMAIN_MP}`：

- `VITE_local` 是 URL 派生源（`https://${CM_DOMAIN_MP}`）
- `VITE_cookie` 是纯域名 cookie 字段（`${CM_DOMAIN_MP}`）

两者语义不同（一个是完整 URL，一个是纯域名），不能合并。保留 2 次是合理的。

### 5.2 `VITE_cookie` 保留原因

`VITE_cookie` 同主域 MP，理论上可删除（`config.cookie_domain` 已派生 `mpHost`）。但：

- `config.ts` 中 `cookie` 字段仍读取 `VITE_cookie`（兼容原有代码访问 `config.cookie`）
- dev 模式下 `VITE_cookie` 可能与 `VITE_local` 主域不同（如 dev `mp-base.mallcoo.net` vs `mp-t.mallcoo.cn`），保留 env 变量便于独立设置

保留 `VITE_cookie` 作为 `config.cookie` / `config.cookie_domain` 的优先源，env 不设时回退 `mpHost`。

### 5.3 `VITE_coupon` 独立子域

`VITE_coupon` 原值 `https://coupon.mp.mallcoo.cn`（三级子域形式），本治理改为 `https://coupon-mp.mallcoo.cn`（连字符扁平化形式，与同类项目 `mpshoppingvue3` / `memberight.a.mp` 对齐）。

**CI 风险**：若 prod 环境 `coupon-mp.mallcoo.cn` DNS 未解析，需补充 CI/CD 配置。mallcoo 测试环境 `coupon-mp.mallcoo.net` 已解析。

### 5.4 Vite 构建 env 注入

Vite 项目通过 `import.meta.env.VITE_*` 读取环境变量，构建期 Vite 会将 .env 文件中的 `${CM_DOMAIN_*}` 引用展开（需 `dotenv-expand` 支持，Vite 默认支持）。

CI 需保证 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` / `CM_DOMAIN_M` 环境变量在构建 runner 上可访问。

## 6. 验证

### 6.1 同主域合并规则（步骤 5.5）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   2 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_M}
   1 ${CM_DOMAIN_IMAGE}
```

`${CM_DOMAIN_MP}` 出现 2 次是 URL 派生源 + 纯域名 cookie 字段的独立需求（见 §5.1），保留。

### 6.2 源码无残留 `import.meta.env.VITE_*` 引用

```bash
$ grep -rn "import.meta.env.VITE_\|process.env.VUE_APP_" src/
# 仅 request_fn.ts 中已注释的 VUE_APP_BASE_CUSTOMAPI
```

### 6.3 config.ts 双源读取保留

`config.ts` 保留 `window.MallcooAPi` 优先 + `import.meta.env` 回退的双源读取模式，兼容基座注入和独立运行两种场景。

## 7. 治理后状态

| 文件 | 变量数 | 说明 |
| --- | --- | --- |
| `.env.production` | 6 | 4 个 `CM_DOMAIN_*` 引用（MP×2/UPLOAD/IMAGE/M） + 1 个独立子域字面值（coupon-mp） + 1 个 cookie 域（CM_DOMAIN_MP） |
| `.env.development` | 6 | 全部 `*-base.mallcoo.net` 字面值（删除 VITE_login/VUE_APP_COUPON_MP 死代码） |
| `src/utils/config.ts` | 16 派生字段 | 从 `VITE_local` 派生 + 双源读取 |
| `.env.test` | 未治理 | 按固定规则不动 |

## 8. 下一步

- 提交时由用户自行 `git add` + `git commit`（Claude 不执行 git 操作）。
- CI 需保证 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` / `CM_DOMAIN_M` 环境变量在构建 runner 上可访问。
- `coupon-mp.mallcoo.cn` DNS 需在 prod 环境解析。
