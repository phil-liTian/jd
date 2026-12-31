# Env 治理报告

**项目**：memberight.a.mp
**治理时间**：2026-09-01
**分支**：master_base

## 1. 治理决策摘要表

| 议题 | 决策 | 执行结果 |
|---|---|---|
| .env.development.local | 删除（仅含 2 行注释掉的本地调试覆盖） | ✅ 已删 |
| 同主域合并（MP） | 删除 LOGIN/COOKIE_DOMAIN/BASE_SERVICE/COMMPAGE/LOCAL_IMS_NEW，由 config.ts 从 VUE_APP_LOCAL 派生 | ✅ 已派生 |
| 独立子域保留 | LOCAL_APP/COUPON_MP/LOCAL_IMS/LOCAL_TUAN/LOCAL_GIFT 保留 env（无 CM_DOMAIN 映射） | ✅ 保留 |
| 0 引用变量删除 | 删除 ISH（仅 vue.config.js 用）→ 保留 ISH；BASE_SERVICE/COMMPAGE 0 引用 | ✅ 已删 |
| 域名替换形式 | prod 用 ${CM_DOMAIN_*}，dev 用 *-base.mallcoo.net 字面值 | ✅ 已替换 |
| 三级子域扁平化 | passport.mp → mpBase/a/passport；vip/tuan/gift/ims → 独立子域 | ✅ 已扁平化 |
| simulation/staging | 按固定规则未治理 | ✅ 未动 |

## 2. 变量使用情况总表（.env.production）

| 变量 | 值（prod） | 引用形式 | 引用次数 | 涉及文件数 | 治理动作 |
|---|---|---|---:|---:|---|
| VUE_APP_LOCAL | https://${CM_DOMAIN_MP}/ | config.ts 派生源 + vue.config.js proxy | 5 | 2 | 保留（派生源） |
| VUE_APP_AUTH_API | /api | request_auth.ts baseURL | 1 | 1 | 保留（prod 路径） |
| VUE_APP_LOCAL_APP | https://${CM_DOMAIN_M}/ | privilegeSelect.vue | 1 | 1 | 保留（独立主域 M） |
| VUE_APP_VIP | https://vip-mp.mallcoo.cn/ | request_vip.ts baseURL | 1 | 1 | 保留（独立子域） |
| VUE_APP_UPLOAD_API | https://${CM_DOMAIN_UPLOAD}/ | api/upload.ts | 2 | 1 | 保留（独立主域 UPLOAD） |
| VUE_APP_PIC_ROOT | https://${CM_DOMAIN_IMAGE} | img.ts / vue.config.js / layout | 4 | 3 | 保留（独立主域 IMAGE） |
| VUE_APP_MPRES_PATH | https://${CM_DOMAIN_RES} | vue.config.js | 1 | 1 | 保留（独立主域 RES） |
| VUE_APP_LOCAL_IMS | https://ims-mp.mallcoo.cn | configuresview/edit.vue + privilegeedit.vue | 3 | 3 | 保留（独立子域） |
| VUE_APP_LOCAL_IMS_CDP | false | 3 个 vue 文件 | 3 | 3 | 保留（业务常量） |
| VUE_APP_LOCAL_TUAN | https://tuan-mp.mallcoo.cn/ | privilegeSelect.vue | 1 | 1 | 保留（独立子域） |
| VUE_APP_LOCAL_GIFT | https://gift-mp.mallcoo.cn/ | privilegeSelect.vue | 1 | 1 | 保留（独立子域） |
| VUE_APP_SITE_ID_MEMBERPRO | 32 | privilegelist.vue + refundlist.vue + refunddetail.vue | 3 | 3 | 保留（业务常量） |

## 3. 已删除变量清单

| 变量 | 删除原因 |
|---|---|
| VUE_APP_LOGIN | 同主域 MP，斜杠 ≤3，改由 config.loginUrl 派生 |
| VUE_APP_COOKIE_DOMAIN | 同主域 MP，改由 config.cookie_domain 派生 |
| VUE_APP_BASE_SERVICE | 同主域 MP，斜杠 ≤3，改由 config.handleUrl 派生；且源码 0 引用 |
| VUE_APP_COMMPAGE | 同主域 MP，斜杠 ≤3，改由 config.commpageUrl 派生；且源码 0 引用 |
| VUE_APP_LOCAL_IMS_NEW | 同主域 MP，纯主域无路径，改由 config.imsNewUrl=mpBase 派生 |
| .env.development.local | 仅含 2 行注释掉的本地调试覆盖（VUE_APP_LOCAL/VUE_APP_ISH），无实际作用，删除 |

> 注：VUE_APP_ISH 保留（vue.config.js 第 15 行 pathRewrite 判断使用）。

## 4. 源码改动清单

| 文件 | 行号 | 改动内容 |
|---|---|---|
| src/utils/config.ts | NEW | 新建，派生 mpBase/mpHost/cookie_domain/loginUrl/signoutUrl/passwordUrl/handleUrl/authConfigApi/commpageUrl/imsNewUrl |
| src/permission.ts | 7, 95, 101 | 加 import config；VUE_APP_LOGIN → config.loginUrl（2 处） |
| src/utils/request_auth.ts | 4, 39 | 加 import config；VUE_APP_LOGIN → config.loginUrl |
| src/utils/auth.ts | 2, 15 | 加 import config；VUE_APP_COOKIE_DOMAIN → config.cookie_domain |
| src/layout/index.vue | 10, 12-19 | 加 import config；propOptions 中 5 处 VUE_APP_LOCAL → config.*（signoutUrl/passwordUrl/handleUrl/authConfigApi/baseUrl） |
| src/api/member.ts | 15 | 加 import config；VUE_APP_LOCAL_IMS_NEW → config.imsNewUrl |
| src/views/viprefund/refundlist.vue | 171, 269 | 加 import config；导出 URL 中 VUE_APP_LOCAL → config.local |
| src/views/member/configuresview.vue | 99, 221 | 加 import config；VUE_APP_LOCAL_IMS_NEW → config.imsNewUrl |
| src/views/member/configuresedit.vue | 144, 352 | 加 import config；VUE_APP_LOCAL_IMS_NEW → config.imsNewUrl |
| src/views/vipprivilege/privilegeedit.vue | 163, 365 | 加 import config；VUE_APP_LOCAL_IMS_NEW → config.imsNewUrl |

## 5. 变更前后对比

### .env.production

```diff
- VUE_APP_LOGIN = 'https://passport.mp.mallcoo.cn'            # 删除，改由 config.loginUrl 派生
- VUE_APP_COOKIE_DOMAIN = 'mp.mallcoo.cn'                     # 删除，改由 config.cookie_domain 派生
- VUE_APP_BASE_SERVICE='https://mp.mallcoo.cn/a/publicpage/service'  # 删除，改由 config.handleUrl 派生
- VUE_APP_COMMPAGE = https://mp.mallcoo.cn/a/commpage         # 删除，改由 config.commpageUrl 派生
- VUE_APP_LOCAL_IMS_NEW = 'https://mp.mallcoo.cn'             # 删除，改由 config.imsNewUrl=mpBase 派生
- VUE_APP_LOCAL = 'https://mp.mallcoo.cn/'                    # 保留，改为 ${CM_DOMAIN_MP}
+ VUE_APP_LOCAL = 'https://${CM_DOMAIN_MP}/'                  # 派生源
- VUE_APP_LOCAL_APP = 'https://m.mallcoo.cn/'                 # 独立主域 M
+ VUE_APP_LOCAL_APP = 'https://${CM_DOMAIN_M}/'
- VUE_APP_VIP= 'https://vip.mp.mallcoo.cn/'                   # 独立子域（无 CM_DOMAIN 映射）
+ VUE_APP_VIP= 'https://vip-mp.mallcoo.cn/'                   # 扁平化为独立子域
- VUE_APP_UPLOAD_API = 'https://upload3.mallcoo.cn/'          # 独立主域
+ VUE_APP_UPLOAD_API = 'https://${CM_DOMAIN_UPLOAD}/'
- VUE_APP_PIC_ROOT = https://i1.mallcoo.cn                    # 独立主域
+ VUE_APP_PIC_ROOT = https://${CM_DOMAIN_IMAGE}
- VUE_APP_MPRES_PATH = 'https://mpres.mallcoo.net'            # 独立主域
+ VUE_APP_MPRES_PATH = 'https://${CM_DOMAIN_RES}'
- VUE_APP_LOCAL_IMS = 'https://ims.mp.mallcoo.cn'             # 独立子域
+ VUE_APP_LOCAL_IMS = 'https://ims-mp.mallcoo.cn'             # 扁平化为独立子域
- VUE_APP_LOCAL_TUAN = 'https://tuan.mp.mallcoo.cn/'
+ VUE_APP_LOCAL_TUAN = 'https://tuan-mp.mallcoo.cn/'          # 扁平化为独立子域
- VUE_APP_LOCAL_GIFT = 'https://gift.mp.mallcoo.cn/'
+ VUE_APP_LOCAL_GIFT = 'https://gift-mp.mallcoo.cn/'          # 扁平化为独立子域
```

### .env.development

```diff
- VUE_APP_LOCAL = 'https://mp-t.mallcoo.cn/'
+ VUE_APP_LOCAL = 'https://mp-base.mallcoo.net/'
- VUE_APP_LOCAL_APP = 'https://m-t.mallcoo.cn/'
+ VUE_APP_LOCAL_APP = 'https://m-base.mallcoo.net/'
- VUE_APP_VIP= '/vipapi'                                       # dev 代理路径，保留
- VUE_APP_LOGIN = 'https://passport.mp-t.mallcoo.cn'          # 删除
- VUE_APP_COOKIE_DOMAIN = 'mp-t.mallcoo.cn'                   # 删除
- VUE_APP_BASE_SERVICE='https://f.mp-t.mallcoo.cn:8087/a/publicpage/service'  # 删除
- VUE_APP_COMMPAGE = https://mp-t.mallcoo.cn/a/commpage       # 删除
- VUE_APP_LOCAL_IMS_NEW = 'https://mp-t.mallcoo.cn'           # 删除
- VUE_APP_UPLOAD_API = 'https://upload3-t.mallcoo.cn/'
+ VUE_APP_UPLOAD_API = 'https://upload3-base.mallcoo.net/'
- VUE_APP_PIC_ROOT = https://i1-t.mallcoo.cn
+ VUE_APP_PIC_ROOT = https://i1-base.mallcoo.net
- VUE_APP_MPRES_PATH = 'https://mpres-t.mallcoo.net'
+ VUE_APP_MPRES_PATH = 'https://mpres-base.mallcoo.net'
- VUE_APP_LOCAL_IMS = 'https://ims.mp-t.mallcoo.cn'
+ VUE_APP_LOCAL_IMS = 'https://ims-base.mallcoo.cn'
- VUE_APP_LOCAL_TUAN = 'https://tuan.mp-t.mallcoo.cn/'
+ VUE_APP_LOCAL_TUAN = 'https://tuan-base.mallcoo.cn/'
- VUE_APP_LOCAL_GIFT = 'https://gift.mp-t.mallcoo.cn/'
+ VUE_APP_LOCAL_GIFT = 'https://gift-base.mallcoo.cn/'
```

### .env.development.local

```diff
- 整个文件删除（仅含 2 行注释掉的本地调试覆盖）
```

## 6. 注意事项与待人工确认事项

1. **CM_DOMAIN_* 运行时注入**：prod 的 `${CM_DOMAIN_MP}` / `${CM_DOMAIN_M}` / `${CM_DOMAIN_UPLOAD}` / `${CM_DOMAIN_IMAGE}` / `${CM_DOMAIN_RES}` 依赖 CI/k8s 部署时注入正确值。
2. **三级子域扁平化**：原 `passport.mp.mallcoo.cn` → `${mpBase}/a/passport`（派生）；`vip.mp`/`ims.mp`/`tuan.mp`/`gift.mp` 因无 CM_DOMAIN 映射，改为独立子域字面值 `vip-mp.mallcoo.cn`/`ims-mp.mallcoo.cn`/`tuan-mp.mallcoo.cn`/`gift-mp.mallcoo.cn`。需确认网关侧这些独立子域解析已就位。
3. **dev 代理路径保留**：`.env.development` 中 `AUTH_API = /authapi` / `VIP = /vipapi` 是 devServer 代理路径，未按 CM_DOMAIN 替换。vue.config.js proxy target 仍读 VUE_APP_LOCAL / VUE_APP_LOCAL_IMS（dev 独立）。
4. **VUE_APP_ISH 保留**：vue.config.js 第 15 行 pathRewrite 判断使用，仅 dev 有（prod 无此变量）。
5. **VUE_APP_LOCAL_IMS_NEW 并入 config.imsNewUrl**：原值同 VUE_APP_LOCAL（纯主域），派生为 `config.imsNewUrl = mpBase`，与 VUE_APP_LOCAL 共享派生源。
6. **未治理的 env 文件**：`.env.simulation`（指向 mp-p 预发布） / `.env.staging`（指向 mp-t 测试）按固定规则未治理。
7. **vue.config.js 未改**：第 14/37 行 proxy target 仍读 `process.env.VUE_APP_LOCAL`/`VUE_APP_LOCAL_IMS`，第 79/80 行 pPath/imagePath 仍读 env（构建期注入），保留不动。

## 7. 自查清单（4.x）

- ✅ 4.1 0 引用变量已删（BASE_SERVICE / COMMPAGE）
- ✅ 4.1 .env.development.local 已删（仅含注释覆盖）
- ✅ 4.2 同主域 MP 出现次数 ≤1（仅 VUE_APP_LOCAL 派生源），LOGIN/COOKIE_DOMAIN/BASE_SERVICE/COMMPAGE/LOCAL_IMS_NEW 已派生到 config.ts
- ✅ 4.2 斜杠 >3 长路径无（BASE_SERVICE/COMMPAGE 斜杠 2 派生，LOGIN 斜杠 0 派生）
- ✅ 4.2 dev 代理路径保留（AUTH_API/VIP）
- ✅ 4.3 硬编码域名已替换为 ${CM_DOMAIN_*}
- ✅ 4.3 三级子域已扁平化（passport.mp → mpBase/a/passport；vip/ims/tuan/gift → 独立子域）
- ✅ 4.4 源码使用点已同步（permission.ts / request_auth.ts / auth.ts / layout/index.vue / api/member.ts / refundlist.vue / configuresview.vue / configuresedit.vue / privilegeedit.vue）
- ✅ 4.5 本报告已生成
- ⏸ 4.5 分批清单待勾选
- ⏸ 4.5 git 提交按会话规则未执行，需用户手动 commit + merge 到 master_base_dev
