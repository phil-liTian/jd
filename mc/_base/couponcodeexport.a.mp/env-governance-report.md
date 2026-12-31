# 环境变量治理报告

> 项目：couponcodeexport.a.mp（mp.couponcode.export）
> 治理时间：2026-08-31
> 治理分支：master_base_env
> 治理范围：`.env.development` + `.env.production`（`.env.simulation` / `.env.staging` 按用户决策保留不动）

---

## 一、治理决策摘要表

| 议题 | 用户决策 | 执行结果 |
|---|---|---|
| simulation / staging 去重 | 保留两者，仅检查变量名重复 | 两个 env 文件值指向不同环境（staging=-t test，simulation=-p pre），变量名完全相同无重复，保留不动 |
| 0 引用变量（ENV / VUE_APP_LOCAL / VUE_APP_LITEAPP_API）| 全部删除 | 已删除；其中 VUE_APP_LOCAL 是 dev 主域但 0 引用（vue.config.js 用字面值 mp-t），改由 VUE_APP_MP_URL 派生承载 |
| 三级子域名扁平化（passport./coupon./liteapp.）| 按固定规则执行 | 已扁平化为 `${CM_DOMAIN_MP}/a/<sub>` 路径前缀，源码改走 config.js 派生 |
| 域名替换形式 | 固定规则 | prod 用 `${CM_DOMAIN_*}` 引用，dev 用 `*-base.mallcoo.net` 字面值 |

---

## 二、变量使用情况总表

### 2.1 `.env.development`（治理前）

| 变量 | 治理前值 | 引用次数 | 涉及文件 | 治理动作 |
|---|---|:---:|:---:|---|
| `ENV` | `'development'` | 0 | 0 | 删除（0 引用，仅 mode 标识） |
| `VUE_APP_LOCAL` | `'http://mp-t.mallcoo.cn/'` | 0 | 0 | 删除（0 引用，devServer proxy 用字面值 mp-t） |
| `VUE_APP_SAMPLELOCAL` | `'http://localhost:8080/'` | 1 | vue.config.js:49 | 保留（devServer proxy target） |
| `VUE_APP_BASE_SYSAPI` | `'/sysapi'` | 1 | request_sys.js:7 | 保留（devServer 代理路径） |
| `VUE_APP_BASE_COUPONCODEEXPORTAPI` | `'/sampleapi'` | 1 | request_fn.js:8 | 保留（devServer 代理路径） |
| `VUE_APP_BASE_API` | `'/authapi'` | 1 | request_auth.js:8 | 保留（devServer 代理路径） |
| `VUE_APP_LITEAPP_API` | `'/liteappapi'` | 0 | 0 | 删除（死代码，vue.config.js:54 实际匹配 `^/liteappapi` 但 target 读 `VUE_APP_MP_LIATEAPP`） |
| `VUE_APP_UPLOAD_API` | `'https://upload3-t.mallcoo.cn/'` | 1 | upload.js:6 | 保留（独立域，替换为 `upload3-base.mallcoo.net`） |
| `VUE_APP_PIC_ROOT` | `https://i1-t.mallcoo.cn` | 5 | img.js / ImgUp/index.vue / System/utils/index.js | 保留（独立域，替换为 `i1-base.mallcoo.net`） |
| `VUE_APP_LOGIN` | `'https://passport.mp-t.mallcoo.cn'` | 4 | permission.js / request_auth.js / request_sys.js | 删除（改由 config.login 派生，扁平化为 `mp-base.mallcoo.net/a/passport`） |
| `VUE_APP_COOKIE_DOMAIN` | `'mp-t.mallcoo.cn'` | 1 | auth.js:14 | 保留（替换为 `mp-base.mallcoo.net`） |
| `VUE_APP_MP_COUPON` | `'https://coupon.mp-t.mallcoo.cn/'` | 1 | edit.vue:854 | 删除（改由 config.couponMp 派生） |
| `VUE_APP_MP_LIATEAPP` | `'https://liteapp.mp-t.mallcoo.cn/'` | 4 | liteapp.js ×3 + vue.config.js:55 | 删除（源码改 config.liteappMp 派生；vue.config.js 改 fallback 字面值） |
| `VUE_APP_MPRES_PATH` | `'https://mpres-t.mallcoo.net'` | 1 | vue.config.js:149 | 保留（替换为 `mpres-base.mallcoo.net`） |
| `VUE_APP_COUPON_URL` | `'https://m.mallcoo.cn/a/coupon/'` | 1 | edit.vue:445 | 删除（改由 config.couponUrl 从 mUrl 派生） |
| `VUE_APP_MP_URL` | — | — | — | 新增（派生源头：mp 主域） |
| `VUE_APP_M_URL` | — | — | — | 新增（派生源头：m 主域） |

### 2.2 `.env.production`（治理前）

| 变量 | 治理前值 | 引用次数 | 涉及文件 | 治理动作 |
|---|---|:---:|:---:|---|
| `NODE_ENV` | `production` | 0（eslintrc/vue.config 用 `process.env.NODE_ENV` 但非 VUE_APP_） | — | 保留（Vue CLI 内置） |
| `ENV` | `'production'` | 0 | 0 | 删除（0 引用） |
| `VUE_APP_BASE_SYSAPI` | `'/api'` | 1 | request_sys.js:7 | 删除（prod 与 `VUE_APP_BASE_API` 同值 `/api`，合并；改由 `config.sysApi` 派生：`process.env.VUE_APP_BASE_SYSAPI \|\| process.env.VUE_APP_BASE_API`） |
| `VUE_APP_BASE_COUPONCODEEXPORTAPI` | `'/api/couponcodeexport'` | 1 | request_fn.js:8 | 保留 |
| `VUE_APP_BASE_API` | `'/api'` | 1 | request_auth.js:8 | 保留（兼并 sysApi 同值） |
| `VUE_APP_UPLOAD_API` | `'https://upload.mallcoo.cn/'` | 1 | upload.js:6 | 保留（替换为 `${CM_DOMAIN_UPLOAD}/`） |
| `VUE_APP_PIC_ROOT` | `'https://i1.mallcoo.cn'` | 5 | img.js / ImgUp / System/utils | 保留（替换为 `${CM_DOMAIN_IMAGE}`） |
| `VUE_APP_LOGIN` | `'https://passport.mp.mallcoo.cn'` | 4 | permission / request_auth / request_sys | 删除（改由 config.login 派生为 `${CM_DOMAIN_MP}/a/passport`） |
| `VUE_APP_COOKIE_DOMAIN` | `'mp.mallcoo.cn'` | 1 | auth.js:14 | 保留（替换为 `${CM_DOMAIN_MP}`） |
| `VUE_APP_MP_COUPON` | `'https://coupon.mp.mallcoo.cn/'` | 1 | edit.vue:854 | 删除（改由 config.couponMp 派生） |
| `VUE_APP_MP_LIATEAPP` | `'https://liteapp.mp.mallcoo.cn/'` | 4 | liteapp.js ×3 + vue.config.js:55 | 删除（源码改 config.liteappMp；vue.config.js 改 fallback 字面值） |
| `VUE_APP_MPRES_PATH` | `'https://mpres.mallcoo.net'` | 1 | vue.config.js:149 | 保留（替换为 `${CM_DOMAIN_RES}`） |
| `VUE_APP_COUPON_URL` | `'https://m.mallcoo.cn/a/coupon/'` | 1 | edit.vue:445 | 删除（改由 config.couponUrl 从 mUrl 派生） |
| `VUE_APP_MP_URL` | — | — | — | 新增（派生源头：`${CM_DOMAIN_MP}`） |
| `VUE_APP_M_URL` | — | — | — | 新增（派生源头：`${CM_DOMAIN_M}`） |

---

## 三、已删除变量清单

| 变量 | 删除原因 |
|---|---|
| `ENV` | 0 引用，仅作为 mode 标识（vue-cli 用 `--mode` 区分） |
| `VUE_APP_LOCAL` | 0 引用，devServer proxy 用字面值 `mp-t.mallcoo.cn` 不读它 |
| `VUE_APP_LITEAPP_API` | 0 引用死代码，vue.config.js:54 的 proxy 实际 target 读 `VUE_APP_MP_LIATEAPP` |
| `VUE_APP_LOGIN` | 改由 `config.login` 从 `VUE_APP_MP_URL` 派生（扁平化三级子域 `passport.mp-t` → `mp-base/a/passport`） |
| `VUE_APP_MP_COUPON` | 改由 `config.couponMp` 从 `VUE_APP_MP_URL` 派生（扁平化 `coupon.mp-t` → `mp-base/a/coupon`） |
| `VUE_APP_MP_LIATEAPP` | 改由 `config.liteappMp` 从 `VUE_APP_MP_URL` 派生（扁平化 `liteapp.mp-t` → `mp-base/a/liteapp`） |
| `VUE_APP_COUPON_URL` | 改由 `config.couponUrl` 从 `VUE_APP_M_URL` 派生 |
| `VUE_APP_BASE_SYSAPI`（prod） | prod 与 `VUE_APP_BASE_API` 同值 `/api`，合并；改由 `config.sysApi` 派生（`VUE_APP_BASE_SYSAPI \|\| VUE_APP_BASE_API`，dev 保留 `VUE_APP_BASE_SYSAPI='/sysapi'` 不同值时仍可读取） |

---

## 四、源码改动清单

| 文件 | 行号 | 改动内容 |
|---|---|---|
| `src/utils/config.js` | 新建 | 新增派生配置：从 `VUE_APP_MP_URL` / `VUE_APP_M_URL` 派生 `login` / `couponMp` / `liteappMp` / `couponUrl`，处理尾斜杠；新增 `sysApi` 派生（`VUE_APP_BASE_SYSAPI \|\| VUE_APP_BASE_API`，吸收 prod 同值合并） |
| `src/permission.js` | 7 | 新增 `import config from "@/utils/config"` |
| `src/permission.js` | 111, 119 | `process.env.VUE_APP_LOGIN` → `config.login` |
| `src/utils/request_auth.js` | 4 | 新增 `import config from "@/utils/config"` |
| `src/utils/request_auth.js` | 57 | `process.env.VUE_APP_LOGIN` → `config.login` |
| `src/components/System/utils/request_sys.js` | 4 | 新增 `import config from "@/utils/config"` |
| `src/components/System/utils/request_sys.js` | 8 | `process.env.VUE_APP_BASE_SYSAPI` → `config.sysApi` |
| `src/components/System/utils/request_sys.js` | 58 | `process.env.VUE_APP_LOGIN` → `config.login` |
| `src/api/liteapp.js` | 2, 8, 18, 27 | 新增 `import config`，3 处 `process.env.VUE_APP_MP_LIATEAPP` → `config.liteappMp` |
| `src/views/codeexport/edit.vue` | 366 | 新增 `import config from "@/utils/config"` |
| `src/views/codeexport/edit.vue` | 445 | `process.env.VUE_APP_COUPON_URL` → `config.couponUrl` |
| `src/views/codeexport/edit.vue` | 854 | `process.env.VUE_APP_MP_COUPON` → `config.couponMp` |
| `vue.config.js` | 55 | devServer proxy liteapp target：`VUE_APP_MP_LIATEAPP` → `VUE_APP_LITEAPP_TARGET \|\| "https://mp-base.mallcoo.net/"`（dev 直连 base 主域，不再依赖已删除的 `VUE_APP_MP_LIATEAPP`） |

---

## 五、变更前后对比

### 5.1 `.env.development`

```diff
 # just a flag
-ENV = 'development'
-
-# base api
-
-VUE_APP_LOCAL = 'http://mp-t.mallcoo.cn/'
-
 #VUE_APP_SAMPLELOCAL = 'http://mp-t.mallcoo.cn/api/couponcodeexport/'
 VUE_APP_SAMPLELOCAL = 'http://localhost:8080/'

 //系统组件
 VUE_APP_BASE_SYSAPI = '/sysapi'

 //业务（各个页面）
 VUE_APP_BASE_COUPONCODEEXPORTAPI = '/sampleapi'

 // 权限菜单
 VUE_APP_BASE_API = '/authapi'

-// 小程序后台
-VUE_APP_LITEAPP_API = '/liteappapi'
-
 // 上传
-VUE_APP_UPLOAD_API = 'https://upload3-t.mallcoo.cn/'
+VUE_APP_UPLOAD_API = 'https://upload3-base.mallcoo.net/'

 // i1 图片预览
-VUE_APP_PIC_ROOT = https://i1-t.mallcoo.cn
+VUE_APP_PIC_ROOT = https://i1-base.mallcoo.net

-VUE_APP_LOGIN = 'https://passport.mp-t.mallcoo.cn'
-
-VUE_APP_COOKIE_DOMAIN = 'mp-t.mallcoo.cn'
+VUE_APP_COOKIE_DOMAIN = 'mp-base.mallcoo.net'

-//券后台
-VUE_APP_MP_COUPON = 'https://coupon.mp-t.mallcoo.cn/'
-//小程序后台
-VUE_APP_MP_LIATEAPP = 'https://liteapp.mp-t.mallcoo.cn/'
-
 # mp资源站点
-VUE_APP_MPRES_PATH = 'https://mpres-t.mallcoo.net'
+VUE_APP_MPRES_PATH = 'https://mpres-base.mallcoo.net'
+
+// 主域名（派生 login/couponMp/liteappMp）
+VUE_APP_MP_URL = 'https://mp-base.mallcoo.net'
+// 小程序主域名（派生 couponUrl）
+VUE_APP_M_URL = 'https://m-base.mallcoo.net'
```

### 5.2 `.env.production`

```diff
 NODE_ENV = production
-# just a flag
-ENV = 'production'

-//系统组件
-VUE_APP_BASE_SYSAPI = '/api'
-
 //业务
 VUE_APP_BASE_COUPONCODEEXPORTAPI = '/api/couponcodeexport'

-// 权限菜单
-VUE_APP_BASE_API = '/api'
+// 权限菜单 / 系统组件（prod 同值合并，sysApi 由 config 从 BASE_API 派生）
+VUE_APP_BASE_API = '/api'

 // 上传
-VUE_APP_UPLOAD_API = 'https://upload.mallcoo.cn/'
+VUE_APP_UPLOAD_API = 'https://${CM_DOMAIN_UPLOAD}/'
 // i1 图片预览
-VUE_APP_PIC_ROOT = 'https://i1.mallcoo.cn'
+VUE_APP_PIC_ROOT = 'https://${CM_DOMAIN_IMAGE}'

-VUE_APP_LOGIN = 'https://passport.mp.mallcoo.cn'
-
-VUE_APP_COOKIE_DOMAIN = 'mp.mallcoo.cn'
+VUE_APP_COOKIE_DOMAIN = '${CM_DOMAIN_MP}'

-//券后台
-VUE_APP_MP_COUPON = 'https://coupon.mp.mallcoo.cn/'
-//小程序后台
-VUE_APP_MP_LIATEAPP = 'https://liteapp.mp.mallcoo.cn/'
-
 # mp资源站点
-VUE_APP_MPRES_PATH = 'https://mpres.mallcoo.net'
+VUE_APP_MPRES_PATH = 'https://${CM_DOMAIN_RES}'
+
+// 主域名（派生 login/couponMp/liteappMp）
+VUE_APP_MP_URL = 'https://${CM_DOMAIN_MP}'
+// 小程序主域名（派生 couponUrl）
+VUE_APP_M_URL = 'https://${CM_DOMAIN_M}'
```

---

## 六、注意事项与待人工确认事项

### 6.1 部署侧需注入 `CM_DOMAIN_*` 环境变量

`.env.production` 用 `${CM_DOMAIN_*}` 引用形式，依赖 dotenv-expand 在构建时展开。CI/k8s 部署时必须确保以下变量在对应环境被注入为正确值：

- `CM_DOMAIN_MP`（mp 主域，base 环境为 `mp-base.mallcoo.net`）
- `CM_DOMAIN_M`（小程序主域，base 环境为 `m-base.mallcoo.net`）
- `CM_DOMAIN_UPLOAD`（文件上传，base 为 `upload3-base.mallcoo.net`）
- `CM_DOMAIN_IMAGE`（i1 图片，base 为 `i1-base.mallcoo.net`）
- `CM_DOMAIN_RES`（mpres 资源，base 为 `mpres-base.mallcoo.net`）

映射表值是 base 环境（customerId=57），生产环境 customerId 不同，`CM_DOMAIN_*` 的值也不同，由部署侧按环境注入。

### 6.2 三级子域名扁平化 → 网关侧需配 `/a/<sub>` 路由

治理后以下子域名改为路径前缀形式，对应服务需在网关侧配置 `/a/<sub>` 路由：

- `passport.mp-*` → `${CM_DOMAIN_MP}/a/passport`（登录服务）
- `coupon.mp-*` → `${CM_DOMAIN_MP}/a/coupon`（券后台 Export/List 接口）
- `liteapp.mp-*` → `${CM_DOMAIN_MP}/a/liteapp`（小程序后台 API）

**如网关侧尚未配置 `/a/coupon` 或 `/a/liteapp` 路由，需先与运维确认是否补配置或保留旧三级域名。**

### 6.3 dev 直连 base 主域的 CORS 风险

`vue.config.js` devServer proxy 的 liteapp target 原读 `VUE_APP_MP_LIATEAPP`（`https://liteapp.mp-t.mallcoo.cn/`），治理后改为 `VUE_APP_LITEAPP_TARGET || "https://mp-base.mallcoo.net/"`。

- 如 dev 直连 `mp-base.mallcoo.net` 出现 CORS 问题，可在 `.env.development` 中新增 `VUE_APP_LITEAPP_TARGET` 指向可访问的 liteapp 服务地址
- 或保留原 `https://liteapp.mp-t.mallcoo.cn/` 字面值（如 -t 环境仍可用）

### 6.4 未治理的 env 文件

按用户决策，`.env.simulation`（pre 环境，`-p` 域名）与 `.env.staging`（test 环境，`-t` 域名）保留不动。如后续需治理，可参照 dev/prod 的派生与扁平化规则套用。

### 6.5 `public/config/config.js` 运行时注入机制

本项目无 `public/config/config.js`（无 `window.MallcooAPi` 动态注入），所有变量走 `process.env.VUE_APP_*` 构建时注入。治理不影响此机制。

### 6.6 git 提交与合并

按会话规则，未执行 `git commit / push / merge`。请用户在 `master_base_env` 分支手动提交后，按治理流程步骤 10 合并到 `master_base_dev` 并推送远程。

---

## 七、自查清单

- [x] 0 引用变量已全部删除（ENV / VUE_APP_LOCAL / VUE_APP_LITEAPP_API）
- [x] `NODE_ENV` 保留（Vue CLI 内置）
- [x] devServer 代理路径（`/sysapi` / `/sampleapi` / `/authapi`）保留不动
- [x] 同主域短路径变量已派生（login / couponMp / liteappMp / couponUrl）
- [x] 派生变量斜杠数 ≤3（`/a/passport`、`/a/coupon/`、`/a/liteapp/` 均为 2-3 斜杠）
- [x] 项目原本无 `src/utils/config.js`，已按 5.4 新建，尾斜杠处理就位（`mpBase` 去尾斜杠后拼接）
- [x] `.env.production` 硬编码域名全部替换为 `${CM_DOMAIN_*}`
- [x] cookie 域名保留前导结构（无前导点，原值也无前导点）
- [x] 三级子域名扁平化（passport./coupon./liteapp. → `/a/<sub>`）
- [x] 源码使用点全部同步修改，`grep` 核验 0 残留
- [x] `.env.simulation` / `.env.staging` 按用户决策保留不动
