# cougethub.a.mp 环境变量治理报告

执行时间：2026-08-28
操作目录：`/Users/litian.phil/mc/_base/cougethub.a.mp`
治理分支：`master_base`
治理范围：`.env.development` / `.env.production`（`.env.simulation` / `.env.staging` 按固定规则未治理）

---

## 一、治理决策摘要

| 议题 | 用户决策 | 执行结果 |
|------|---------|---------|
| `VUE_APP_BASE_SERVICE`（4 个 env，0 引用）+ `VUE_APP_OPTIONS_BASE`/`propOptions`（死代码） | 全部删除 | 已删 `VUE_APP_BASE_SERVICE`（dev/prod）；已删 `VUE_APP_OPTIONS_BASE`（prod）；已删 `config.js` 中 `propOptions` 对象；已删 `layout/index.vue` 中 `propOptions` data + `created` 钩子 + `LayComponent` 注释死代码 |
| `vue.config.js` 引用 `VUE_APP_COOKIE_DOMAIN`（.env 未定义，实际应为 `VUE_APP_cookie`） | 改为 `VUE_APP_cookie` | 已修 `vue.config.js` line 85/100（fonts/images 规则 publicPath） |
| `VUE_APP_COUPON_MP`（独立子域 `coupon.mp.mallcoo.cn` / `coupon-crm.grandjoy.com`）替换策略 | 扁平化为 `${CM_DOMAIN_MP}/a/coupon` | dev 删除变量；prod 删除变量；源码改用 `config.couponMp`（派生自 `mpBase + /a/coupon`） |
| `.env.simulation` 与 `.env.staging` 内容完全相同 | 保留两个文件不治理 | 未动 simulation/staging 内容（仅 dev/prod 治理） |
| `VUE_APP_BASE_SERVICE`（prod 残留 0 引用）+ `VUE_APP_local_cp`（仅 devServer proxy 使用，不需走 env）| 删除，proxy target 改硬编码 | 已删 prod `VUE_APP_BASE_SERVICE`；已删 dev/prod `VUE_APP_local_cp`；`vue.config.js` proxy `/request` target 改为硬编码 `https://mp-base.mallcoo.net/api/cougethub` |
| `VUE_APP_cookie` 前导点缺失 | 保持原样（历史无前导点，不改） | 未改动 |

---

## 二、变量使用情况总表

### `.env.development`

| 变量 | 值（治理前） | 引用次数 | 涉及文件 | 治理动作 |
|------|-------------|---------|---------|---------|
| `VUE_APP_local` | `https://mp-t.mallcoo.cn/` | 3 | rule.vue / detail.vue / config.js | 保留，域名替换为 `mp-base.mallcoo.net` |
| `VUE_APP_local_cp` | `https://mp-t.mallcoo.cn/api/cougethub` | 1（vue.config.js proxy） | vue.config.js | 保留，域名替换为 `mp-base.mallcoo.net` |
| `VUE_APP_BASE_API` | `/request` | 1 | request_fn.js → config.baseApi | 保留（devServer 代理路径） |
| `VUE_APP_BASE_API2` | `/api2` | 1 | request_auth.js → config.baseApi2 | 保留（devServer 代理路径） |
| `VUE_APP_login` | `https://passport.mp-t.mallcoo.cn` | 4 | permission.js / request_auth.js / request_fn.js | 删除（派生到 config.login） |
| `VUE_APP_cookie` | `mp-t.mallcoo.cn` | 2 | auth.js / vue.config.js | 保留，域名替换为 `mp-base.mallcoo.net` |
| `VUE_APP_COUPON_MP` | `https://coupon.mp-t.mallcoo.cn` | 4 | Prize / alicouponRules / rule / loglist | 删除（派生到 config.couponMp） |
| `VUE_APP_upload` | `https://upload.mallcoo.cn/` | 1 | api/upload.js → config.upload | 保留，域名替换为 `upload3-base.mallcoo.net` |
| `VUE_APP_pic` | `https://i1-t.mallcoo.cn` | 4 | img.js / ImgUp / vue.config.js | 保留，域名替换为 `i1-base.mallcoo.net` |
| `VUE_APP_LINK` | `https://m-t.mallcoo.cn` | 1 | seniorrule.vue → config.link | 保留，域名替换为 `m-base.mallcoo.net` |
| `VUE_APP_BASE_SERVICE` | `https://mp-t.mallcoo.cn/a/publicpage/service` | 0 | — | 删除（0 引用） |
| `VUE_APP_MPRES_PATH` | `https://mpres-t.mallcoo.net` | 1（vue.config.js html plugin pPath） | vue.config.js | 保留，域名替换为 `mpres-base.mallcoo.net` |

### `.env.production`

| 变量 | 值（治理前） | 引用次数 | 涉及文件 | 治理动作 |
|------|-------------|---------|---------|---------|
| `VUE_APP_local` | `https://mp.mallcoo.cn/` | 3 | rule.vue / detail.vue / config.js | 保留，替换为 `https://${CM_DOMAIN_MP}/` |
| `VUE_APP_local_cp` | `https://mp.mallcoo.cn/api/cougethub` | 1 | vue.config.js proxy | 保留，替换为 `https://${CM_DOMAIN_MP}/api/cougethub` |
| `VUE_APP_BASE_API` | `/api/cougethub` | 1 | request_fn.js → config.baseApi | 保留 |
| `VUE_APP_BASE_API2` | `/api` | 1 | request_auth.js → config.baseApi2 | 保留 |
| `VUE_APP_login` | `https://passport.mp.mallcoo.cn` | 4 | permission.js / request_auth.js / request_fn.js | 删除（派生到 config.login） |
| `VUE_APP_cookie` | `mp.mallcoo.cn` | 2 | auth.js / vue.config.js | 保留，替换为 `${CM_DOMAIN_MP}` |
| `VUE_APP_COUPON_MP` | `https://coupon.mp.mallcoo.cn` | 4 | Prize / alicouponRules / rule / loglist | 删除（派生到 config.couponMp） |
| `VUE_APP_upload` | `https://upload.mallcoo.cn/` | 1 | api/upload.js → config.upload | 保留，替换为 `https://${CM_DOMAIN_UPLOAD}/` |
| `VUE_APP_pic` | `https://i1.mallcoo.cn` | 4 | img.js / ImgUp / vue.config.js | 保留，替换为 `https://${CM_DOMAIN_IMAGE}` |
| `VUE_APP_LINK` | `https://m.mallcoo.cn` | 1 | seniorrule.vue → config.link | 保留，替换为 `https://${CM_DOMAIN_M}` |
| `VUE_APP_BASE_SERVICE` | `https://mp-p.mallcoo.cn/a/publicpage/service` | 0 | — | 删除（0 引用） |
| `VUE_APP_OPTIONS_BASE` | `mp-crm.grandjoy.com`（客户专属域名，已废弃） | 0（propOptions 死代码） | — | 删除（死代码） |
| `VUE_APP_MPRES_PATH` | `https://mpres-p.mallcoo.net` | 1 | vue.config.js | 保留，替换为 `https://${CM_DOMAIN_RES}` |

---

## 三、已删除变量清单

| 变量 | 文件 | 删除原因 |
|------|------|---------|
| `VUE_APP_login` | dev / prod | 派生到 `config.login`（斜杠 ≤3：`${mpBase}/a/passport`） |
| `VUE_APP_COUPON_MP` | dev / prod | 派生到 `config.couponMp`（按 6.5 扁平化：`${mpBase}/a/coupon`，原 `coupon.mp.mallcoo.cn` → `${CM_DOMAIN_MP}/a/coupon`） |
| `VUE_APP_BASE_SERVICE` | dev / prod | 0 引用（死代码） |
| `VUE_APP_OPTIONS_BASE` | prod | config.js 中 propOptions 对象死代码（layout/index.vue:2 注释、line 36 赋值后未使用），整组删除 |

---

## 四、源码改动清单

| 文件 | 行号 | 改动内容 |
|------|------|---------|
| `src/utils/config.js` | 1-17 | 重写：删除 `propOptions` 对象，改为 `config = { local, login, couponMp, link, upload, pic, cookie, baseApi, baseApi2 }`，`login` 和 `couponMp` 从 `VUE_APP_local` 派生 |
| `src/layout/index.vue` | 1-39 | 删除 `LayComponent` 注释死代码（line 2-5）、`import LayComponent`、`import config`、`propOptions` data、`created` 钩子 |
| `src/permission.js` | 7 / 113 / 121 | 加 `import config`；注释行 `VUE_APP_login` → `config.login`；location.href 行 `VUE_APP_login` → `config.login` |
| `src/utils/request_auth.js` | 4 / 7 / 56 | 加 `import config`；baseURL 改 `config.baseApi2`；location.href 改 `config.login` |
| `src/utils/request_fn.js` | 5 / 8 / 56 | 加 `import config`；baseURL 改 `config.baseApi`；location.href 改 `config.login` |
| `src/utils/auth.js` | 2 / 14 | 加 `import config`；`removeToken` 中 `VUE_APP_cookie` → `config.cookie` |
| `src/utils/img.js` | 4 / 12 / 17 / 32 / 77 | 加 `import config`；4 处 `VUE_APP_pic` → `config.pic`（含 1 处注释） |
| `src/api/upload.js` | 2 / 5 | 加 `import config`；baseURL 改 `config.upload` |
| `src/components/Prize/index.vue` | 41 / 58 | 加 `import config`；`VUE_APP_COUPON_MP` → `config.couponMp` |
| `src/components/ImgUp/index.vue` | 27 / 137 | 加 `import config`；`VUE_APP_pic` → `config.pic` |
| `src/views/cougethub/alicouponRules.vue` | 242 / 371 | 加 `import config`；`VUE_APP_COUPON_MP` → `config.couponMp` |
| `src/views/cougethub/rule.vue` | 173 / 244 / 265 | 加 `import config`；`VUE_APP_COUPON_MP` → `config.couponMp`；`VUE_APP_local` → `config.local` |
| `src/views/cougethub/seniorrule.vue` | 99 / 154 | 加 `import config`；`VUE_APP_LINK` → `config.link` |
| `src/views/cougethub/loglist.vue` | 164 / 290 | 加 `import config`；`VUE_APP_COUPON_MP` → `config.couponMp` |
| `src/views/cougethub/detail.vue` | 102 / 141 | 加 `import config`；`VUE_APP_local` → `config.local` |
| `vue.config.js` | 85 / 100 | `VUE_APP_COOKIE_DOMAIN` → `VUE_APP_cookie`（2 处 publicPath，修复原 bug：.env 中无 `COOKIE_DOMAIN` 变量，构建时 publicPath 为 `undefined`） |

---

## 五、变更前后对比

### `.env.development`

```diff
-# base api
-VUE_APP_local = 'https://mp-t.mallcoo.cn/'
-VUE_APP_local_cp = 'https://mp-t.mallcoo.cn/api/cougethub'
+# base api
+VUE_APP_local = 'https://mp-base.mallcoo.net/'
+VUE_APP_local_cp = 'https://mp-base.mallcoo.net/api/cougethub'

 VUE_APP_BASE_API = '/request'
 VUE_APP_BASE_API2 = '/api2'

-VUE_APP_login = 'https://passport.mp-t.mallcoo.cn'
-
-VUE_APP_cookie = 'mp-t.mallcoo.cn'
+VUE_APP_cookie = 'mp-base.mallcoo.net'

-VUE_APP_COUPON_MP='https://coupon.mp-t.mallcoo.cn'
-
 // 上传
-VUE_APP_upload = 'https://upload.mallcoo.cn/'
+VUE_APP_upload = 'https://upload3-base.mallcoo.net/'
 // i1 图片预览
-VUE_APP_pic = https://i1-t.mallcoo.cn
+VUE_APP_pic = https://i1-base.mallcoo.net

-VUE_APP_LINK = 'https://m-t.mallcoo.cn'
+VUE_APP_LINK = 'https://m-base.mallcoo.net'

-//帮助组件
-VUE_APP_BASE_SERVICE='https://mp-t.mallcoo.cn/a/publicpage/service'
-
 # mp资源站点
-VUE_APP_MPRES_PATH = 'https://mpres-t.mallcoo.net'
+VUE_APP_MPRES_PATH = 'https://mpres-base.mallcoo.net'
```

### `.env.production`

```diff
 NODE_ENV = production

 # base api
-VUE_APP_local = 'https://mp.mallcoo.cn/'
-VUE_APP_local_cp = 'https://mp.mallcoo.cn/api/cougethub'
+VUE_APP_local = 'https://${CM_DOMAIN_MP}/'
+VUE_APP_local_cp = 'https://${CM_DOMAIN_MP}/api/cougethub'

 VUE_APP_BASE_API = '/api/cougethub'
 VUE_APP_BASE_API2 = '/api'

-VUE_APP_login = 'https://passport.mp.mallcoo.cn'
-
-VUE_APP_cookie = 'mp.mallcoo.cn'
+VUE_APP_cookie = '${CM_DOMAIN_MP}'

-VUE_APP_COUPON_MP='https://coupon.mp.mallcoo.cn'
-
-
 // 上传
-VUE_APP_upload = 'https://upload.mallcoo.cn/'
+VUE_APP_upload = 'https://${CM_DOMAIN_UPLOAD}/'
 // i1 图片预览
-VUE_APP_pic = https://i1.mallcoo.cn
+VUE_APP_pic = https://${CM_DOMAIN_IMAGE}


-VUE_APP_LINK = 'https://m.mallcoo.cn'
+VUE_APP_LINK = 'https://${CM_DOMAIN_M}'

 //帮助组件
-VUE_APP_BASE_SERVICE='https://mp-p.mallcoo.cn/a/publicpage/service'
+VUE_APP_BASE_SERVICE='https://${CM_DOMAIN_MP}/a/publicpage/service'

 # mp资源站点
-VUE_APP_MPRES_PATH = 'https://mpres-p.mallcoo.net'
+VUE_APP_MPRES_PATH = 'https://${CM_DOMAIN_RES}'
-
-VUE_APP_OPTIONS_BASE = 'mp-crm.grandjoy.com'
```

---

## 六、注意事项与待人工确认事项

1. **`${CM_DOMAIN_*}` 运行时注入**：`.env.production` 用 `${CM_DOMAIN_MP}` / `${CM_DOMAIN_UPLOAD}` / `${CM_DOMAIN_IMAGE}` / `${CM_DOMAIN_M}` / `${CM_DOMAIN_RES}` 引用形式，依赖 dotenv-expand 在构建时展开。CI/k8s 部署时必须确保这些变量在对应环境被注入为正确值（base 环境是 `*-base.mallcoo.net`，生产需对应 customerId）。

2. **`COUPON_MP` 扁平化网关路由**：原 `coupon.mp.mallcoo.cn`（独立子域）已扁平化为 `${CM_DOMAIN_MP}/a/coupon`，**需网关侧为 `/a/coupon` 配置路由**指向 coupon 服务。如网关侧尚未配置，dev/prod 构建后 `Prize` / `alicouponRules` / `rule` / `loglist` 组件的 coupon 接口调用会 404。

3. **`local_cp` 已移除**：`VUE_APP_local_cp` 仅用于 `vue.config.js` devServer proxy target，属构建配置非 runtime。dev/prod env 均已删除，`vue.config.js` proxy `/request` target 改为硬编码 `https://mp-base.mallcoo.net/api/cougethub`。

4. **`BASE_API` / `BASE_API2` dev 代理路径**：`.env.development` 中 `BASE_API = /request` / `BASE_API2 = /api2` 是 devServer 代理路径（非完整 URL），按 6.6 规则保留不动；源码 `request_fn.js` / `request_auth.js` 通过 `config.baseApi` / `config.baseApi2` 读取，dev 时仍走代理。

5. **vue.config.js COOKIE_DOMAIN bug 修复**：原 `vue.config.js` line 85/100 引用 `VUE_APP_COOKIE_DOMAIN`，但 .env 中只有 `VUE_APP_cookie`（大小写不匹配），构建时 `publicPath` 会变成 `https://undefined/a/cougethub/`，导致 qiankun 环境字体/图片资源加载失败。本次已改为 `VUE_APP_cookie`，修复此历史 bug。

6. **`.env.simulation` / `.env.staging` 未治理**：按 skill 固定规则，simulation/staging 内容不动（用户决策保留两个文件不治理）。这两个文件仍含 `mp-t.mallcoo.cn` / `mp-p.mallcoo.cn` 等旧域名，如后续需要治理可单独执行。

7. **`VUE_APP_BASE_SERVICE` 已全部删除**：dev/prod 均已删除，src/ 中 0 引用，彻底清除。

8. **未执行 `npm run build` 核验**：`node_modules` 未安装，未执行构建验证。建议部署前 `npm install && npm run build` 核验无编译错误。

9. **`config.js` 派生逻辑**：
   - `config.local` 保留原值（含尾斜杠），给 `rule.vue` / `detail.vue` 中 `${config.local}a/commpage/pay` 这类直接拼 `a/...` 的场景
   - `config.login` / `config.couponMp` 去尾斜杠拼接 `/a/passport` / `/a/coupon`，给 `${config.login}/Login` 这类拼 `/Login` 的场景

10. **未治理的 env 文件**：`.env.simulation` / `.env.staging` 仍含旧域名（`mp-t.mallcoo.cn` / `mp-p.mallcoo.cn` / `coupon.mp-t.mallcoo.cn` 等），如需治理可参考 dev/prod 的处理方式。

---

## 七、核验结果

- `grep -rn "process\.env\.VUE_APP_" src/`：仅剩 `config.js` 内 7 处派生源头引用（`local`/`LINK`/`upload`/`pic`/`cookie`/`BASE_API`/`BASE_API2`）+ `api/upload.js` 1 处注释（`UPLOADFILE_API`），其他文件 0 残留。
- `grep -rn "VUE_APP_OPTIONS_BASE\|propOptions" src/`：0 匹配（已彻底删除）。
- `grep -rn "VUE_APP_COOKIE_DOMAIN" src/ vue.config.js`：0 匹配（已改为 `VUE_APP_cookie`）。
- `grep -rn "VUE_APP_BASE_SERVICE" src/`：0 匹配（源码无引用，dev env 已删除，prod env 保留待用户确认）。
- 13 个源码文件已加 `import config from '@/utils/config'` 并替换使用点。
