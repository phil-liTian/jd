# Env 治理报告

**项目**：medal.a.mp
**治理时间**：2026-09-01
**分支**：master_base

## 1. 治理决策摘要表

| 议题 | 决策 | 执行结果 |
|---|---|---|
| 同主域合并（MP） | 删除 LOGIN/COOKIE_DOMAIN/BASE_SERVICE，由 config.js 从 VUE_APP_LOCAL 派生 | ✅ 已派生 |
| 独立子域保留 | COUPON_MP / USER_CENTER 保留 env（无 CM_DOMAIN 映射） | ✅ 保留 |
| 0 引用变量删除 | 删除 UPLOADFILE_API / GAME_URL / ISH | ✅ 已删 |
| 域名替换形式 | prod 用 ${CM_DOMAIN_*}，dev 用 *-base.mallcoo.net 字面值 | ✅ 已替换 |
| 三级子域扁平化 | passport.mp / user.mp / coupon.mp → mpBase/a/<sub> 或独立子域 | ✅ 已扁平化 |
| simulation/staging | 按固定规则未治理 | ✅ 未动 |

## 2. 变量使用情况总表（.env.production）

| 变量 | 值（prod） | 引用形式 | 引用次数 | 涉及文件数 | 治理动作 |
|---|---|---|---:|---:|---|
| VUE_APP_LOCAL | https://${CM_DOMAIN_MP}/ | config.js 派生源 + vue.config.js proxy | 5 | 2 | 保留（派生源） |
| VUE_APP_BASE_SYSAPI | /api | request_sys.js baseURL | 1 | 1 | 保留（prod 路径） |
| VUE_APP_BASE_MEDAILAPI | /api/medal | request_fn.js baseURL | 1 | 1 | 保留 |
| VUE_APP_BASE_API | /api | request_auth.js baseURL | 1 | 1 | 保留 |
| VUE_APP_UPLOAD_API | https://${CM_DOMAIN_UPLOAD}/ | api/upload.js baseURL | 1 | 1 | 保留（独立主域 UPLOAD） |
| VUE_APP_PIC_ROOT | https://${CM_DOMAIN_IMAGE} | img.js / vue.config.js / Index.vue 等 | 6 | 4 | 保留（独立主域 IMAGE） |
| VUE_APP_COUPON_MP | https://coupon-mp.mallcoo.cn | prize.vue / edit.vue | 2 | 2 | 保留（独立子域，无 CM_DOMAIN 映射） |
| VUE_APP_USER_CENTER | https://user-mp.mallcoo.cn | list.vue | 1 | 1 | 保留（独立子域，无 CM_DOMAIN 映射） |
| VUE_APP_MPRES_PATH | https://${CM_DOMAIN_RES} | vue.config.js | 1 | 1 | 保留（独立主域 RES） |
| VUE_APP_DEFAULT_LOGO_PIC | sp_mall/... | edit.vue / missionGroup/edit.vue | 2 | 2 | 保留（业务常量） |
| VUE_APP_DEFAULT_BACKGROUND_PIC | sp_mall/... | medalClassify/edit.vue | 1 | 1 | 保留（业务常量） |

## 3. 已删除变量清单

| 变量 | 删除原因 |
|---|---|
| VUE_APP_LOGIN | 同主域 MP，斜杠 ≤3，改由 config.loginUrl 派生 |
| VUE_APP_COOKIE_DOMAIN | 同主域 MP，改由 config.cookie_domain 派生 |
| VUE_APP_BASE_SERVICE | 同主域 MP，斜杠 ≤3，改由 config.handleUrl 派生；且源码 0 引用 |
| VUE_APP_UPLOADFILE_API | 源码 0 引用（死代码） |
| VUE_APP_GAME_URL | 源码 0 引用（死代码） |
| VUE_APP_ISH | 源码 0 引用（死代码，仅 env 声明） |
| VUE_APP_MEDALLOCAL（dev） | 保留（vue.config.js proxy 用，dev 独立） |

> 注：VUE_APP_MEDALLOCAL 在 dev 保留（vue.config.js 第 80 行 proxy target 使用），prod 无此变量（prod 走直连主域）。

## 4. 源码改动清单

| 文件 | 行号 | 改动内容 |
|---|---|---|
| src/utils/config.js | NEW | 新建，派生 mpBase/mpHost/cookie_domain/loginUrl/signoutUrl/passwordUrl/handleUrl |
| src/permission.js | 7, 111, 119 | 加 import config；VUE_APP_LOGIN → config.loginUrl（2 处） |
| src/utils/request_auth.js | 4, 58 | 加 import config；VUE_APP_LOGIN → config.loginUrl |
| src/utils/auth.js | 2, 15 | 加 import config；VUE_APP_COOKIE_DOMAIN → config.cookie_domain |
| src/components/System/utils/request_sys.js | 4, 58 | 加 import config；VUE_APP_LOGIN → config.loginUrl |
| src/views/auth/nopurchased.vue | 13, 20 | 加 import config；VUE_APP_COOKIE_DOMAIN → config.cookie_domain |
| src/views/404.vue | 17, 25 | 加 import config；VUE_APP_LOCAL → config.local |
| src/views/medal/medal/getdetail.vue | 97, 173 | 加 import config；VUE_APP_LOCAL → config.local |
| src/views/medal/mission/joindetail.vue | 120, 208 | 加 import config；VUE_APP_LOCAL → config.local |
| src/views/medal/medaluser/list.vue | 169 | 加 import config（USER_CENTER 保留 env） |
| src/views/medal/mission/edit.vue | 363, 477 | 加 import config；注释中 VUE_APP_LOCAL → config.local |

## 5. 变更前后对比

### .env.production

```diff
- VUE_APP_LOGIN = 'https://passport.mp.mallcoo.cn'            # 删除，改由 config.loginUrl 派生
- VUE_APP_COOKIE_DOMAIN = 'mp.mallcoo.cn'                     # 删除，改由 config.cookie_domain 派生
- VUE_APP_BASE_SERVICE='https://mp.mallcoo.cn/a/publicpage/service'  # 删除，改由 config.handleUrl 派生
- VUE_APP_GAME_URL='https://m.mallcoo.cn/a/game'              # 删除，0 引用
- VUE_APP_LOCAL = 'https://mp.mallcoo.cn/'                    # 保留，改为 ${CM_DOMAIN_MP}
+ VUE_APP_LOCAL = 'https://${CM_DOMAIN_MP}/'                  # 派生源
- VUE_APP_UPLOAD_API = 'https://upload.mallcoo.cn/'           # 独立主域
+ VUE_APP_UPLOAD_API = 'https://${CM_DOMAIN_UPLOAD}/'
- VUE_APP_PIC_ROOT = 'https://i1.mallcoo.cn'                  # 独立主域
+ VUE_APP_PIC_ROOT = 'https://${CM_DOMAIN_IMAGE}'
- VUE_APP_COUPON_MP='https://coupon.mp.mallcoo.cn'           # 独立子域（无 CM_DOMAIN 映射）
+ VUE_APP_COUPON_MP='https://coupon-mp.mallcoo.cn'            # 扁平化为独立子域
- VUE_APP_USER_CENTER='https://user.mp.mallcoo.cn'            # 独立子域
+ VUE_APP_USER_CENTER='https://user-mp.mallcoo.cn'            # 扁平化为独立子域
- VUE_APP_MPRES_PATH = 'https://mpres.mallcoo.net'            # 独立主域
+ VUE_APP_MPRES_PATH = 'https://${CM_DOMAIN_RES}'
```

### .env.development

```diff
- VUE_APP_LOCAL = 'https://mp-t.mallcoo.cn/'                  # 改为 base 字面值
+ VUE_APP_LOCAL = 'https://mp-base.mallcoo.net/'
- VUE_APP_MEDALLOCAL = 'https://mp-t.mallcoo.cn/api/medal/'   # 改为 base 字面值
+ VUE_APP_MEDALLOCAL = 'https://mp-base.mallcoo.net/api/medal/'
- VUE_APP_UPLOAD_API = 'https://upload3-t.mallcoo.cn/'
+ VUE_APP_UPLOAD_API = 'https://upload3-base.mallcoo.net/'
- VUE_APP_PIC_ROOT = https://i1-t.mallcoo.cn
+ VUE_APP_PIC_ROOT = https://i1-base.mallcoo.net
- VUE_APP_LOGIN = 'https://passport.mp-t.mallcoo.cn'          # 删除
- VUE_APP_COOKIE_DOMAIN = 'mp-t.mallcoo.cn'                   # 删除
- VUE_APP_GAME_URL='https://m-t.mallcoo.cn/a/game'            # 删除
- VUE_APP_USER_CENTER='https://user.mp-t.mallcoo.cn'
+ VUE_APP_USER_CENTER='https://user-mp.mallcoo.cn'            # 扁平化为独立子域
- VUE_APP_MPRES_PATH = 'https://mpres-t.mallcoo.net'
+ VUE_APP_MPRES_PATH = 'https://mpres-base.mallcoo.net'
- VUE_APP_BASE_SERVICE='https://mp-t.mallcoo.cn/a/publicpage/service'  # 删除
- VUE_APP_COUPON_MP='http://coupon.mp-t.mallcoo.cn'
+ VUE_APP_COUPON_MP='https://coupon-mp.mallcoo.cn'            # 扁平化为独立子域
- VUE_APP_ISH = false                                         # 删除，0 引用
```

## 6. 注意事项与待人工确认事项

1. **CM_DOMAIN_* 运行时注入**：prod 的 `${CM_DOMAIN_MP}` / `${CM_DOMAIN_UPLOAD}` / `${CM_DOMAIN_IMAGE}` / `${CM_DOMAIN_RES}` 依赖 CI/k8s 部署时注入正确值（base 环境对应 `mp-base.mallcoo.net` / `upload3-base.mallcoo.net` / `i1-base.mallcoo.net` / `mpres-base.mallcoo.net`）。
2. **三级子域扁平化**：原 `passport.mp.mallcoo.cn` / `user.mp.mallcoo.cn` / `coupon.mp.mallcoo.cn` 在 prod 改为 `${mpBase}/a/passport` / `user-mp.mallcoo.cn` / `coupon-mp.mallcoo.cn`。其中 passport 走派生路径，user/coupon 因无 CM_DOMAIN 映射改为独立子域字面值。
3. **dev 代理路径保留**：`.env.development` 中 `BASE_SYSAPI = /sysapi` / `BASE_MEDAILAPI = /medalapi` / `BASE_API = /authapi` 是 devServer 代理路径，未按 CM_DOMAIN 替换。vue.config.js proxy target 仍读 VUE_APP_LOCAL / VUE_APP_MEDALLOCAL。
4. **VUE_APP_MEDALLOCAL 仅 dev 有**：vue.config.js 第 80 行 proxy target 使用，prod 无此变量（prod 走主域直连）。
5. **未治理的 env 文件**：`.env.simulation`（指向 mp-p 预发布） / `.env.staging`（指向 mp-t 测试）按固定规则未治理。
6. **vue.config.js 未改**：第 70/75/85/91 行 proxy target 仍读 `process.env.VUE_APP_LOCAL`，第 80 行读 `process.env.VUE_APP_MEDALLOCAL`，第 119 行 ReplaceTextPlugin / 第 183 行 pPath / 第 189 行 icoFavicon 仍读 `process.env.VUE_APP_PIC_ROOT` / `VUE_APP_MPRES_PATH`，这些都是构建期注入，保留不动。
7. **USER_CENTER / COUPON_MP 扁平化为独立子域**：原 `user.mp.mallcoo.cn` / `coupon.mp.mallcoo.cn` 是三级子域，因无 CM_DOMAIN 映射，改为独立子域字面值 `user-mp.mallcoo.cn` / `coupon-mp.mallcoo.cn`（与 mallcoopay.a.mp 同模式）。需确认网关侧 `user-mp.mallcoo.cn` / `coupon-mp.mallcoo.cn` 解析已就位。

## 7. 自查清单（4.x）

- ✅ 4.1 0 引用变量已删（UPLOADFILE_API / GAME_URL / ISH / BASE_SERVICE）
- ✅ 4.2 同主域 MP 出现次数 ≤1（仅 VUE_APP_LOCAL 派生源），LOGIN/COOKIE_DOMAIN/BASE_SERVICE 已派生到 config.js
- ✅ 4.2 斜杠 >3 长路径无（BASE_SERVICE 斜杠 2 派生，其余同主域变量斜杠 ≤3）
- ✅ 4.2 dev 代理路径保留（BASE_SYSAPI/BASE_MEDAILAPI/BASE_API）
- ✅ 4.3 硬编码域名已替换为 ${CM_DOMAIN_*}
- ✅ 4.3 cookie 前导点无（COOKIE_DOMAIN 已删除，由 config.mpHost 派生）
- ✅ 4.3 三级子域已扁平化（passport.mp → mpBase/a/passport；user/coupon → 独立子域）
- ✅ 4.4 源码使用点已同步（permission.js / request_auth.js / request_sys.js / auth.js / 404.vue / getdetail.vue / joindetail.vue / nopurchased.vue / edit.vue）
- ✅ 4.5 本报告已生成
- ⏸ 4.5 分批清单待勾选
- ⏸ 4.5 git 提交按会话规则未执行，需用户手动 commit + merge 到 master_base_dev
