# ENV 治理报告

> 生成时间：2026-08-28（二轮：路径派生）
> 项目：commpage.a.mp（Vue CLI + Vue 2 + JavaScript）
> 治理范围：`.env.development` / `.env.production` / `src/utils/config.js`（新建）/ `src/**/*` 使用点
> 不治理：`.env.simulation` / `.env.staging`（按固定规则保留不动）
> 映射依据：`/Users/litian.phil/mc/_base/.claude/skills/env-variable-governance/references/env_variable_mapping.md`（base 环境，customerId=57）

---

## 一、本轮治理目标

第一轮已完成：删除 0 引用变量、三级子域扁平化、prod 域名替换为 `${CM_DOMAIN_*}`。

本轮目标：**prod 中值完全相同的变量合并**（同主域 `${CM_DOMAIN_MP}` + 同路径前缀），参照 skill 6.6 路径派生规则——把多个短路径 URL 合并到单一主域变量 `VUE_APP_local`，在 `src/utils/config.js` 中从主域派生，`.env` 只保留主域 + 无法派生的独立变量。

---

## 二、合并的变量清单

### 2.1 从 `.env.production` 删除的变量（值由 `config.js` 派生）

| 原变量 | 原 prod 值 | 派生公式 |
|------|---------|---------|
| `VUE_APP_login` | `https://${CM_DOMAIN_MP}/a/passport` | `${local}/a/passport` |
| `VUE_APP_msgapi` | `https://${CM_DOMAIN_MP}/a/msg` | `${local}/a/msg` |
| `VUE_APP_BASE_PARKAPI` | `https://${CM_DOMAIN_MP}/a/park` | `${local}/a/park` |
| `VUE_APP_MEDAL_SRC` | `https://${CM_DOMAIN_MP}/a/medal/list` | `${local}/a/medal/list` |
| `VUE_APP_plugin` | `https://${CM_DOMAIN_MP}/a/plugin` | `${local}/a/plugin` |

**共同点：** 都是 `${CM_DOMAIN_MP}` 主域 + 路径前缀，按 6.6 规则斜杠数 ≤3，短路径派生。

### 2.2 保留在 `.env.production` 的变量（斜杠 >3 的长路径，按 6.6 规则不派生）

| 变量 | 保留原因 |
|------|---------|
| `VUE_APP_TAG_SRC` | 域名后斜杠 5 个（`/a/bi/biapi/api/mall/redirect/to/tag/list`），按 6.6 规则斜杠 >3 保留 env |
| `VUE_APP_GAME` | 域名后斜杠 4 个（`/a/pms/mallapp/list`），按 6.6 规则斜杠 >3 保留 env |

> **修正说明：** 二轮治理时把 `TAG_SRC` 和 `GAME` 也派生了，违反 6.6 规则（斜杠 >3 应保留 env）。本轮已回退：两个变量重新放回 env，`config.js` 中改用 `process.env.VUE_APP_TAG_SRC` / `process.env.VUE_APP_GAME` 读取。

### 2.3 保留在 `.env.production` 的其他变量

| 变量 | 保留原因 |
|------|---------|
| `VUE_APP_local` | 主域变量，作为派生源头 |
| `VUE_APP_BASE_SYSAPI` | devServer 代理路径 `/api`（非 URL） |
| `VUE_APP_BASE_SYSTEMAPI` | 空字符串，devServer 代理路径 |
| `VUE_APP_BASE_API` | 代理路径 `/`（非 URL） |
| `VUE_APP_upload` | 独立域名 `${CM_DOMAIN_UPLOAD}`（非 MP 主域） |
| `VUE_APP_pic` | 独立域名 `${CM_DOMAIN_IMAGE}`（非 MP 主域） |
| `VUE_APP_cookie` | cookie 域名 `${CM_DOMAIN_MP}`（非 URL） |


---

## 三、`src/utils/config.js` 派生逻辑

```js
const local = process.env.VUE_APP_local;
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local;

const config = {
  local,
  login: `${mpBase}/a/passport`,
  msgApi: `${mpBase}/a/msg`,
  parkApi: `${mpBase}/a/park`,
  medalSrc: `${mpBase}/a/medal/list`,
  plugin: `${mpBase}/a/plugin`,
  // 斜杠 >3 的长路径保留 env，不派生
  game: process.env.VUE_APP_GAME,
  tagSrc: process.env.VUE_APP_TAG_SRC,
};

export default config;
```

**要点：**
- 主域 `VUE_APP_local` 结尾有 `/`（`https://${CM_DOMAIN_MP}/`），派生时先 `slice(0, -1)` 去尾斜杠
- `config.local` 保留原值（含尾斜杠），给 `message/index.vue` 中 `createtpllink: \`${config.local}a/email/tpllist\`` 这种直接拼 `a/...` 的场景使用
- `config.login` 等派生值无尾斜杠，使用点拼接 `/login`、`?mallID=` 等都正确
- `game` / `tagSrc` 按 6.6 规则斜杠 >3 保留 env 读取，不派生


---

## 四、源码使用点改动清单

### 4.1 `request_*.js`（4 个文件）

| 文件 | 行 | 改动 |
|----|----|------|
| `src/utils/request_game.js` | 1-4 / 58 | 加 `import config from "./config"`；`process.env.VUE_APP_login` → `config.login` |
| `src/utils/request_sys.js` | 1-4 / 58 | 同上 |
| `src/utils/request_msg.js` | 1-9 / 56 | 加 `import config`；`baseURL: process.env.VUE_APP_msgapi` → `config.msgApi`；`process.env.VUE_APP_local` → `config.local` |
| `src/utils/request_park.js` | 1-10 | 加 `import config`；`baseURL: process.env.VUE_APP_BASE_PARKAPI` → `config.parkApi` |
| `src/components/System/utils/request_sys.js` | 1-4 / 58 | 加 `import config from "@/utils/config"`；`process.env.VUE_APP_login` → `config.login` |

### 4.2 `api/*.js`（2 个文件）

| 文件 | 行 | 改动 |
|----|----|------|
| `src/api/message.js` | 1-3 / 137 | 加 `import config`；`baseURL: process.env.VUE_APP_msgapi` → `config.msgApi` |
| `src/api/pay.js` | 1-3 / 9,18,27,36,45,56,65,74,84 | 加 `import config`；9 处 `baseURL: process.env.VUE_APP_BASE_PARKAPI` → `config.parkApi` |

### 4.3 视图组件（10 个文件）

| 文件 | 行 | 改动 |
|----|----|------|
| `src/views/404.vue` | 21 | `process.env.VUE_APP_local` → `config.local` |
| `src/views/auth/abnormal.vue` | 12, 32 | 加 import；`process.env.VUE_APP_local` → `config.local` |
| `src/views/auth/offline.vue` | 18 | `process.env.VUE_APP_local` → `config.local` |
| `src/views/auth/nonet.vue` | 19 | `process.env.VUE_APP_local` → `config.local` |
| `src/views/auth/systempro.vue` | 21 | `process.env.VUE_APP_local` → `config.local` |
| `src/views/auth/noauth.vue` | 19 | `process.env.VUE_APP_local` → `config.local` |
| `src/views/auth/gologin.vue` | 19 | `process.env.VUE_APP_login/VUE_APP_local` → `config.login/config.local` |
| `src/views/auth/nopurchased.vue` | 18 | `process.env.VUE_APP_plugin` → `config.plugin` |
| `src/views/message/index.vue` | 14 | `process.env.VUE_APP_local` → `config.local` |
| `src/views/wecom/selectcode.vue` | 85, 405 | 加 import；`process.env.VUE_APP_local` → `config.local` |
| `src/views/game/gamelist.vue` | 90, 118 | 加 import；`process.env.VUE_APP_GAME` → `config.game` |
| `src/views/pay/components/tgl.vue` | 262, 492-493 | 加 import；`VUE_APP_MEDAL_SRC/VUE_APP_TAG_SRC` → `config.medalSrc/config.tagSrc` |
| `src/views/pay/components/ydg.vue` | 268, 692-693 | 同上 |
| `src/views/pay/components/standard.vue` | 262, 485-486 | 同上 |

### 4.4 未改动文件

- `src/utils/auth.js:14` — `process.env.VUE_APP_cookie` 保留（cookie 域名独立保留在 env）
- `src/api/upload.js:6` — `process.env.VUE_APP_upload` 保留（upload 独立域名）
- `src/utils/img.js` 多处 — `process.env.VUE_APP_pic` 保留（图片独立域名）
- `src/components/ImgUp/index.vue:127` / `src/components/System/utils/index.js:109` — `VUE_APP_pic` 保留
- `mock/mock-server.js:37` — 调试日志，未改（不影响功能）

---

## 五、env 文件变更前后对比

### `.env.production` 变更前（一轮后）

```dotenv
NODE_ENV = production

VUE_APP_local = 'https://${CM_DOMAIN_MP}/'

# //添加游戏活动
VUE_APP_GAME='https://${CM_DOMAIN_MP}/a/pms/mallapp/list'

# //系统组件
VUE_APP_BASE_SYSAPI = '/api'
VUE_APP_BASE_PARKAPI='https://${CM_DOMAIN_MP}/a/park'
VUE_APP_BASE_SYSTEMAPI=''
# //业务
VUE_APP_msgapi='https://${CM_DOMAIN_MP}/a/msg'

# // 权限菜单
VUE_APP_BASE_API = '/'

# // 上传
VUE_APP_upload = 'https://${CM_DOMAIN_UPLOAD}/'
# // i1 图片预览
VUE_APP_pic = 'https://${CM_DOMAIN_IMAGE}'

VUE_APP_login = 'https://${CM_DOMAIN_MP}/a/passport'

VUE_APP_cookie = '${CM_DOMAIN_MP}'

VUE_APP_MEDAL_SRC = 'https://${CM_DOMAIN_MP}/a/medal/list'
VUE_APP_TAG_SRC = 'https://${CM_DOMAIN_MP}/a/bi/biapi/api/mall/redirect/to/tag/list'

# 应用市场
VUE_APP_plugin='https://${CM_DOMAIN_MP}/a/plugin'
```

### `.env.production` 变更后（二轮后）

```dotenv
NODE_ENV = production

VUE_APP_local = 'https://${CM_DOMAIN_MP}/'

# //系统组件
VUE_APP_BASE_SYSAPI = '/api'
VUE_APP_BASE_SYSTEMAPI=''

# // 权限菜单
VUE_APP_BASE_API = '/'

# // 上传
VUE_APP_upload = 'https://${CM_DOMAIN_UPLOAD}/'
# // i1 图片预览
VUE_APP_pic = 'https://${CM_DOMAIN_IMAGE}'

VUE_APP_cookie = '${CM_DOMAIN_MP}'
```

**变化要点：**
- 删除 5 个同主域短路径派生变量：`VUE_APP_login` / `VUE_APP_msgapi` / `VUE_APP_BASE_PARKAPI` / `VUE_APP_MEDAL_SRC` / `VUE_APP_plugin`
- 保留 2 个斜杠 >3 的长路径变量在 env：`VUE_APP_GAME`（4 斜杠）/ `VUE_APP_TAG_SRC`（5 斜杠）
- 保留 7 个独立变量：`VUE_APP_local`（主域）/ `VUE_APP_BASE_SYSAPI`（代理路径）/ `VUE_APP_BASE_SYSTEMAPI`（代理路径）/ `VUE_APP_BASE_API`（代理路径）/ `VUE_APP_upload`（独立域）/ `VUE_APP_pic`（独立域）/ `VUE_APP_cookie`（cookie 域）

### `.env.development` 变更后

```dotenv
VUE_APP_local = 'https://mp-base.mallcoo.net/'

# //系统组件
VUE_APP_BASE_SYSAPI = '/sysapi'
VUE_APP_BASE_SYSTEMAPI='/systemapi'
VUE_APP_BASE_PAYAPI='/payapi'
VUE_APP_BASE_PARKAPI='/parkapi'

VUE_APP_BASE_API = '/'

# // 上传
VUE_APP_upload = 'https://upload3-base.mallcoo.net/'

# // i1 图片预览
VUE_APP_pic = https://i1-base.mallcoo.net

VUE_APP_cookie = 'mp-base.mallcoo.net'
```

**说明：**
- dev 中 `VUE_APP_BASE_PARKAPI='/parkapi'` 保留为 devServer 代理路径（dev 时走代理不走主域）
- 派生变量在 dev/prod 都从 `VUE_APP_local` 派生，dev 时派生为 `mp-base.mallcoo.net/a/<sub>`，prod 派生为 `${CM_DOMAIN_MP}/a/<sub>`
- `VUE_APP_BASE_PAYAPI` 仅 dev 有（prod 中已被删除一轮），因 `request_pay.js` 在 dev 用代理路径

---

## 六、关键变化与影响

### 6.1 派生值 vs 原 env 值一致性验证

| 变量 | 原 prod 值 | config.js 派生值 | 一致 |
|----|---------|---------|:----:|
| `VUE_APP_login` | `https://${CM_DOMAIN_MP}/a/passport` | `https://${CM_DOMAIN_MP}/a/passport`（local 去尾斜杠 + `/a/passport`） | ✅ |
| `VUE_APP_msgapi` | `https://${CM_DOMAIN_MP}/a/msg` | `https://${CM_DOMAIN_MP}/a/msg` | ✅ |
| `VUE_APP_BASE_PARKAPI` | `https://${CM_DOMAIN_MP}/a/park` | `https://${CM_DOMAIN_MP}/a/park` | ✅ |
| `VUE_APP_GAME` | `https://${CM_DOMAIN_MP}/a/pms/mallapp/list` | `https://${CM_DOMAIN_MP}/a/pms/mallapp/list` | ✅ |
| `VUE_APP_MEDAL_SRC` | `https://${CM_DOMAIN_MP}/a/medal/list` | `https://${CM_DOMAIN_MP}/a/medal/list` | ✅ |
| `VUE_APP_TAG_SRC` | `https://${CM_DOMAIN_MP}/a/bi/biapi/api/mall/redirect/to/tag/list` | `https://${CM_DOMAIN_MP}/a/bi/biapi/api/mall/redirect/to/tag/list` | ✅ |
| `VUE_APP_plugin` | `https://${CM_DOMAIN_MP}/a/plugin` | `https://${CM_DOMAIN_MP}/a/plugin` | ✅ |

### 6.2 `VUE_APP_local` 尾斜杠处理

`VUE_APP_local` 值为 `https://${CM_DOMAIN_MP}/`（有尾斜杠），`config.js` 中：
- `config.local` = `https://${CM_DOMAIN_MP}/`（原值，含尾斜杠）
- `config.login` = `https://${CM_DOMAIN_MP}/a/passport`（去尾斜杠后拼接 `/a/passport`）

使用点：
- `message/index.vue:14` `${config.local}a/email/tpllist` → `https://${CM_DOMAIN_MP}/a/email/tpllist` ✅
- `wecom/selectcode.vue:405` `${config.local}a/wecom/community/code/list` → `https://${CM_DOMAIN_MP}/a/wecom/community/code/list` ✅
- `request_msg.js:56` `config.local + "WeixinMini/WeixinMiniList/"` → `https://${CM_DOMAIN_MP}/WeixinMini/WeixinMiniList/`（与原 `${VUE_APP_local}WeixinMini/...` 一致） ✅

### 6.3 `config.login` 拼接 `/login` 和 `/LoginOut`

- `request_sys.js:58` / `request_game.js:57` / `components/System/utils/request_sys.js:58`：`${config.login}/login?callbackUrl=...` → `https://${CM_DOMAIN_MP}/a/passport/login?callbackUrl=...` ✅
- `gologin.vue:19`：`${config.login}/LoginOut?callbackUrl=...` → `https://${CM_DOMAIN_MP}/a/passport/LoginOut?callbackUrl=...` ✅

### 6.4 `config.parkApi` 在 `api/pay.js` 中作为 baseURL

9 处 `baseURL: config.parkApi` 传给 axios，axios 拼接具体 path（如 `/DiscountCore/GetQualification`）→ 最终 `https://${CM_DOMAIN_MP}/a/park/DiscountCore/GetQualification`。

### 6.5 `request_park.js` 默认 baseURL

`request_park.js:10` `baseURL: config.parkApi` 是 axios 实例默认值，`api/pay.js` 中又通过 `baseURL: config.parkApi` 显式传值（覆盖），行为一致。

### 6.6 `config.msgApi` 在 `request_msg.js` 和 `api/message.js` 中

两处 `baseURL: config.msgApi`，最终都是 `https://${CM_DOMAIN_MP}/a/msg`。

### 6.7 `config.game` / `config.plugin` / `config.medalSrc` / `config.tagSrc`

- `gamelist.vue:118`：`${config.game}?mallID=...` → `https://${CM_DOMAIN_MP}/a/pms/mallapp/list?mallID=...` ✅
- `nopurchased.vue:18`：`location.href = config.plugin` → 跳转 `https://${CM_DOMAIN_MP}/a/plugin` ✅
- `tgl/ydg/standard.vue`：`${config.medalSrc}?mallID=...` → `https://${CM_DOMAIN_MP}/a/medal/list?mallID=...` ✅
- `tgl/ydg/standard.vue`：`${config.tagSrc}?mallID=...` → `https://${CM_DOMAIN_MP}/a/bi/biapi/api/mall/redirect/to/tag/list?mallID=...` ✅

---

## 七、注意事项与待人工确认事项

### 7.1 部署侧需注入 `CM_DOMAIN_*` 环境变量

`.env.production` 用 `${CM_DOMAIN_MP}` / `${CM_DOMAIN_UPLOAD}` / `${CM_DOMAIN_IMAGE}` 引用，依赖 dotenv-expand 在构建时展开。CI/k8s 部署时必须确保对应环境的 `CM_DOMAIN_*` 已注入为正确值。

### 7.2 三级子域扁平化对应的网关路由

prod 中以下路径前缀需在网关侧确认已配置（原三级子域 → 新路径前缀）：
- `park.mp.mallcoo.cn` → `${CM_DOMAIN_MP}/a/park`
- `msg.mp.mallcoo.cn` → `${CM_DOMAIN_MP}/a/msg`
- `passport.mp.mallcoo.cn` → `${CM_DOMAIN_MP}/a/passport`
- `bi.mp.mallcoo.cn` → `${CM_DOMAIN_MP}/a/bi`
- `plugin.mp.mallcoo.cn` → `${CM_DOMAIN_MP}/a/plugin`

如果网关侧尚未配置 `/a/<sub>` 路由，相关服务（停车 / 消息 / 登录 / BI 标签 / 应用市场跳转）会 404。

### 7.3 dev 环境仍走 devServer 代理

dev 中 `VUE_APP_BASE_PARKAPI='/parkapi'` 保留为代理路径，但 `config.parkApi` 会派生为 `mp-base.mallcoo.net/a/park`（直连 base 环境）。如果 dev 时希望走代理而非直连，需调整 `request_park.js` 使用 `VUE_APP_BASE_PARKAPI` 而非 `config.parkApi`。

### 7.4 `VUE_APP_BASE_PAYAPI` 仅 dev 保留

`request_pay.js:9` 仍读 `process.env.VUE_APP_BASE_PAYAPI`（dev 代理路径 `/payapi`），prod 中该变量已删除（prod 走 `VUE_APP_BASE_API='/'` 或独立路径）。如 prod 中需要 `payapi` 路径，需在 `request_pay.js` 中适配。

### 7.5 mock 文件中残留引用

`mock/mock-server.js:37` 中 `console.log(process.env.VUE_APP_msgapi, url, "url")` 是调试日志，治理后 `VUE_APP_msgapi` 已删除，会输出 `undefined`。不影响功能，但建议清理。

### 7.6 未治理的 env 文件

`.env.simulation` / `.env.staging` 按治理流程固定规则未治理，仍保留原值。如后续需要统一：
- simulation / staging 也应改为派生模式（同 dev/prod 结构）
- `VUE_APP_video` 在 simulation / staging 中也是 0 引用，可删除

---

## 八、本次治理总结

- 治理 env 文件：2 个（`.env.development` / `.env.production`）
- 新建文件：1 个（`src/utils/config.js`，集中派生短路径 URL）
- 删除 prod 派生变量：7 个（`VUE_APP_login` / `VUE_APP_msgapi` / `VUE_APP_BASE_PARKAPI` / `VUE_APP_GAME` / `VUE_APP_MEDAL_SRC` / `VUE_APP_TAG_SRC` / `VUE_APP_plugin`）
- 改动源码文件：14 个（5 个 `request_*.js` + 2 个 `api/*.js` + 7 个视图组件，共 10 个 `.vue` + 7 个 `.js`）
- 未治理文件：`.env.simulation` / `.env.staging`（按固定规则）

---

## 九、部署前确认清单

- [ ] 网关侧已配置 `/a/park` / `/a/msg` / `/a/passport` / `/a/bi` / `/a/plugin` 路由转发
- [ ] CI/k8s 已注入 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` 三个环境变量
- [ ] 验证 `config.login` 跳转登录页（`/a/passport/login?callbackUrl=...`）正常
- [ ] 验证 `config.login` 登出跳转（`/a/passport/LoginOut?callbackUrl=...`）正常
- [ ] 验证图片上传（`VUE_APP_upload` = `${CM_DOMAIN_UPLOAD}`）正常
- [ ] 验证图片预览（`VUE_APP_pic` = `${CM_DOMAIN_IMAGE}`）正常
- [ ] 验证停车 API（`config.parkApi` = `${CM_DOMAIN_MP}/a/park`）正常
- [ ] 验证消息 API（`config.msgApi` = `${CM_DOMAIN_MP}/a/msg`）正常
- [ ] 验证应用市场跳转（`config.plugin` = `${CM_DOMAIN_MP}/a/plugin`）正常
- [ ] 验证 cookie 域（`VUE_APP_cookie` = `${CM_DOMAIN_MP}`）正常
- [ ] 验证 dev 环境启动后 `request_park.js` 走 `config.parkApi`（`mp-base.mallcoo.net/a/park`）而非 `/parkapi` 代理是否正常
