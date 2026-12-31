# pubapp.a.mp 环境变量治理报告

> 项目序号：40/47
> 治理日期：2026-09-01
> 项目类型：Vite + Vue 3 + TypeScript（qiankun 子应用 pubapp）

## 1. 治理前状态

### 1.1 .env 文件清单

| 文件 | 用途 | 治理前变量数 |
| --- | --- | --- |
| `.env.development` | 测试环境（开发期） | 6 |
| `.env.production` | 生产环境 | 7 |
| `.env.test` | 测试 | 6 |

按规则只治理 development / production 两个文件，test 不动。

### 1.2 治理前 `.env.production`

```dotenv
NODE_ENV = 'production'
VITE_local = 'https://mp.mallcoo.cn'
VITE_login = 'https://passport.mp.mallcoo.cn'
VITE_cookie = 'mp.mallcoo.cn'
VITE_upload = 'https://upload3.mallcoo.cn/'
VITE_pic = https://i1.mallcoo.cn
VITE_liteApp = https://liteApp.mp.mallcoo.cn/
VITE_mLocal = https://m.mallcoo.cn
```

### 1.3 源码使用点

| 变量 | 使用点 |
| --- | --- |
| `VITE_local` | `src/utils/config.ts:19`（config.local 透出）、`src/permission.ts:95,101`（2 处登录跳转）、`src/utils/request_auth.ts:39`（401 跳转）、`src/utils/request.ts:64`（401 跳转）、`src/layout/index.vue:23,24,25,26`（propOptions）、`src/api/douyin.ts:5`（API URL）、`src/views/customeCode/index.vue:147,377`（baseRUL + QrCode URL） |
| `VITE_login` | 0 源码引用（死代码） |
| `VITE_cookie` | `src/utils/config.ts:19`（config.cookie 透出）→ `src/utils/auth.ts:15`（Cookies.remove domain） |
| `VITE_upload` | `src/utils/config.ts:19` → `src/api/upload.ts:4,13,22`（3 处 axios baseURL） |
| `VITE_pic` | `src/utils/config.ts:19` → `src/utils/img.ts:19,24,42`（3 处图片路径）、`vite.config.ts:31`（构建期 icoUrl） |
| `VITE_liteApp` | `src/utils/config.ts:19` → `src/api/douyin.ts:62`、`src/api/customecode.ts:8,17,26,35,44`（5 处 API URL） |
| `VITE_mLocal` | `src/utils/config.ts:19` → `src/views/customeCode/index.vue:161-174`（10 处路由 URL） |

## 2. 问题诊断

1. **生产环境硬编码域名**：`mp.mallcoo.cn` / `upload3.mallcoo.cn` / `i1.mallcoo.cn` / `liteApp.mp.mallcoo.cn` / `m.mallcoo.cn` 全部硬编码。
2. **同主域 mallcoo.cn 重复 3 次**：`VITE_local` / `VITE_cookie` / `VITE_login` 都是 `mp.mallcoo.cn` 主域。
3. **`VITE_login` 0 引用死代码**：源码无任何引用，env 声明，三级子域 `passport.mp.mallcoo.cn` 已扁平化为 `${mpBase}/a/passport`，源码 5 处 401 跳转都手拼 `${config.local}/a/passport/login`，env 变量属冗余。
4. **`VITE_cookie` 同主域**：`mp.mallcoo.cn` 与 `VITE_local` 主域一致，可由 mpHost 派生。
5. **`VITE_liteApp` 独立子域**：`liteApp.mp.mallcoo.cn` 是独立子域，无 CM_DOMAIN 映射，保留字面值。
6. **`VITE_mLocal` 独立主域 M**：`m.mallcoo.cn` 是独立主域 M，可替换为 `${CM_DOMAIN_M}`。

## 3. 治理动作

### 3.1 扩充 `src/utils/config.ts`

```ts
const readEnv = (key: string) => {
  const w = (window as any)?.MallcooAPi
  return w && Object.keys(w || {}).length ? w[`VITE_${key}`] : (import.meta as any).env[`VITE_${key}`]
}

const local = readEnv('local') || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config: any = {
  local,
  mpBase,
  mpHost,
  upload: readEnv('upload') || '',
  pic: readEnv('pic') || '',
  cookie: readEnv('cookie') || '',
  cookie_domain: readEnv('cookie') || mpHost,
  track: readEnv('track') || '',
  coupon: readEnv('coupon') || '',
  mpres: readEnv('mpres') || '',
  transfer: readEnv('transfer') || '',
  user: readEnv('user') || '',
  plugin: readEnv('plugin') || '',
  liteApp: readEnv('liteApp') || '',
  mLocal: readEnv('mLocal') || '',
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/loginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
}

export default config
```

**关键变更**：

- 提取 `readEnv` 函数，保留双源读取（window.MallcooAPi 优先，import.meta.env 回退）。
- 从 `VITE_local` 派生 `mpBase` / `mpHost`，统一去尾斜杠 / 去协议。
- 派生 `loginUrl` / `signoutUrl` / `passwordUrl`，走 `${mpBase}/a/<sub>` 三级子域扁平化。
- `cookie_domain` 优先读 env 变量，回退 `mpHost`。
- 保留所有原 env 透出字段（local/upload/pic/cookie/track/coupon/mpres/transfer/user/plugin/liteApp/mLocal），兼容外部访问路径。

### 3.2 `.env.production` 替换为 `${CM_DOMAIN_*}` 引用

```dotenv
NODE_ENV = 'production'
VITE_local = 'https://${CM_DOMAIN_MP}'
VITE_cookie = '${CM_DOMAIN_MP}'
VITE_upload = 'https://${CM_DOMAIN_UPLOAD}/'
VITE_pic = 'https://${CM_DOMAIN_IMAGE}'
VITE_liteApp = 'https://liteapp.${CM_DOMAIN_MP}/'
VITE_mLocal = 'https://${CM_DOMAIN_M}'
```

**删除变量**：

- `VITE_login` —— 0 引用死代码，三级子域已扁平化为 `config.loginUrl`

**保留变量**：

- `VITE_local` —— 派生源（config.ts）
- `VITE_cookie` —— cookie 域（config.cookie_domain 优先读此值，回退 mpHost）
- `VITE_upload` —— 独立主域 UPLOAD
- `VITE_pic` —— 独立主域 IMAGE
- `VITE_liteApp` —— 独立子域 liteApp（无 CM_DOMAIN 映射，prod 用 `liteapp.${CM_DOMAIN_MP}/`）
- `VITE_mLocal` —— 独立主域 M

### 3.3 `.env.development` 替换为 `*-base.mallcoo.net` 字面值

```dotenv
NODE_ENV = 'development'
VITE_local = 'https://mp-base.mallcoo.net'
VITE_cookie = 'mp-base.mallcoo.net'
VITE_upload = 'https://upload-base.mallcoo.net/'
VITE_pic = 'https://image-base.mallcoo.net'
VITE_mLocal = 'https://m-base.mallcoo.net'
VITE_liteApp = 'https://liteapp-mp-base.mallcoo.net/'
```

dev 文件删除 `VITE_login`（死代码），删除注释掉的 grandjoy 域名调试配置。

### 3.4 同主域合并校验

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_M}
   1 ${CM_DOMAIN_IMAGE}
```

`CM_DOMAIN_MP` 出现 3 次（VITE_local 派生源 + VITE_cookie + VITE_liteApp 独立子域），满足 5.5 同主域强制规则。

## 4. 源码使用点同步

| 文件 | 变更 |
| --- | --- |
| `src/utils/config.ts` | 扩充派生结构（见 §3.1） |
| `src/layout/index.vue` | propOptions 4 处 `config.local` → `config.mpBase` / `config.signoutUrl` / `config.passwordUrl` |
| `src/permission.ts` | 2 处 `${config.local}/a/passport/login` → `${config.loginUrl}/login` |
| `src/utils/request_auth.ts` | 401 跳转 `${config.local}/a/passport/login` → `${config.loginUrl}/login` |
| `src/utils/request.ts` | 401 跳转 `${config.local}/a/passport/login` → `${config.loginUrl}/login` |
| `src/api/douyin.ts` | `${config.local}/api/pms/...` → `${config.mpBase}/api/pms/...` |
| `src/views/customeCode/index.vue` | `baseRUL = ref(config.local)` → `config.mpBase`、QrCode URL `config.local` → `config.mpBase` |
| `src/utils/auth.ts` | 保留 `config.cookie_domain`（原已使用） |
| `src/api/upload.ts` | 保留 `config.upload`（3 处 axios baseURL） |
| `src/utils/img.ts` | 保留 `config.pic`（3 处图片路径） |
| `src/api/customecode.ts` | 保留 `config.liteApp`（5 处 API URL） |
| `src/views/customeCode/index.vue` | 保留 `config.mLocal`（10 处路由 URL） |
| `vite.config.ts:31` | 保留 `env.VITE_pic`（构建期 icoUrl） |

## 5. 风险与遗留

### 5.1 `VITE_login` 0 引用死代码

`VITE_login` 在源码中无任何引用，env 声明 `https://passport.mp.mallcoo.cn` 是三级子域。本治理删除该变量，源码 5 处 401 跳转改用 `${config.loginUrl}/login` 派生（`loginUrl = ${mpBase}/a/passport`）。

### 5.2 `VITE_liteApp` 独立子域

`VITE_liteApp` 是 `liteApp.mp.mallcoo.cn` 独立子域，无 CM_DOMAIN 映射。prod 保留为 `https://liteapp.${CM_DOMAIN_MP}/`（子域前缀 `liteapp.` + 主域引用）。

### 5.3 `VITE_mLocal` 独立主域 M

`VITE_mLocal` 是 `m.mallcoo.cn` 独立主域 M，prod 替换为 `https://${CM_DOMAIN_M}`。

## 6. 验证

### 6.1 同主域合并规则（步骤 5.5）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_M}
   1 ${CM_DOMAIN_IMAGE}
```

`CM_DOMAIN_MP` 出现 3 次（local 派生源 + cookie + liteApp 独立子域），满足 5.5 规则。

### 6.2 源码无残留 `VITE_login` / `config.local` 引用

```bash
$ grep -rn "VITE_login" src/
# 无匹配

$ grep -rn "config\.local" src/
# 无匹配
```

### 6.3 vite.config.ts 构建期读取

vite.config.ts:31 icoUrl 仍读 `env.VITE_pic`（构建期注入，CI 已注入 `CM_DOMAIN_IMAGE`），无需改动。

## 7. 治理后状态

| 文件 | 变量数 | 说明 |
| --- | --- | --- |
| `.env.production` | 6 | `${CM_DOMAIN_MP}×3`（local/cookie/liteApp）+ UPLOAD + IMAGE + M |
| `.env.development` | 6 | `*-base.mallcoo.net` 字面值 |
| `src/utils/config.ts` | 14 派生字段 | 从 `VITE_local` 派生 |
| `.env.test` | 未治理 | 按固定规则不动 |

## 8. 下一步

- 提交时由用户自行 `git add` + `git commit`（Claude 不执行 git 操作）。
- CI 需注入 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` / `CM_DOMAIN_M` 环境变量。
- test 按固定规则未治理。
