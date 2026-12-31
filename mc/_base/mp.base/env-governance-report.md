# Env 治理报告

**项目**：mp.base
**治理时间**：2026-09-01
**分支**：master_base

## 1. 治理决策摘要表

| 议题 | 决策 | 执行结果 |
|---|---|---|
| 同主域合并（MP） | 删除 login/cookie/baseservice/payconfig/mapsrc，由 config.ts 从 VUE_APP_local 派生 | ✅ 已派生 |
| 独立子域保留 | midend/tuanbaseurl 保留 env（无 CM_DOMAIN 映射） | ✅ 保留 |
| 0 引用变量删除 | 删除 ISH（仅 env 声明，0 引用） | ✅ 已删 |
| 域名替换形式 | prod 用 ${CM_DOMAIN_*}，dev 用 *-base.mallcoo.net 字面值 | ✅ 已替换 |
| 三级子域扁平化 | passport.mp → mpBase/a/passport；midend/tuan → 独立子域 | ✅ 已扁平化 |
| simulation/staging | 按固定规则未治理 | ✅ 未动 |

## 2. 变量使用情况总表（.env.production）

| 变量 | 值（prod） | 引用形式 | 引用次数 | 涉及文件数 | 治理动作 |
|---|---|---|---:|---:|---|
| VUE_APP_local | https://${CM_DOMAIN_MP}/ | config.ts 派生源 + vue.config.js proxy | 4 | 2 | 保留（派生源） |
| VUE_APP_AUTH_API | '' | request_auth.ts baseURL | 1 | 1 | 保留（空字符串，走相对路径） |
| VUE_APP_upload | https://${CM_DOMAIN_UPLOAD}/ | api/upload.ts + 2 个 vue | 4 | 3 | 保留（独立主域 UPLOAD） |
| VUE_APP_pic | https://${CM_DOMAIN_IMAGE} | img.ts（3 处） | 3 | 1 | 保留（独立主域 IMAGE） |
| VUE_APP_midend | https://midend-mp.mallcoo.cn | request_midend.ts baseURL | 1 | 1 | 保留（独立子域） |
| VUE_APP_tuanbaseurl | https://tuan-mp.mallcoo.cn | api/market.ts baseURL | 1 | 1 | 保留（独立子域） |

## 3. 已删除变量清单

| 变量 | 删除原因 |
|---|---|
| VUE_APP_login | 同主域 MP，斜杠 ≤3，改由 config.loginUrl 派生 |
| VUE_APP_cookie | 同主域 MP，改由 config.cookie_domain 派生 |
| VUE_APP_baseservice | 同主域 MP，斜杠 ≤3，改由 config.handleUrl 派生；且源码 0 引用 |
| VUE_APP_payconfig | 同主域 MP，斜杠 ≤3，改由 config.payconfigUrl 派生 |
| VUE_APP_mapsrc | 同主域 MP，斜杠 ≤3，改由 config.mapsrcUrl 派生 |
| VUE_APP_ISH | 源码 0 引用（仅 env 声明，vue.config.js 未用） |

## 4. 源码改动清单

| 文件 | 行号 | 改动内容 |
|---|---|---|
| src/utils/config.ts | NEW | 新建，派生 mpBase/mpHost/cookie_domain/loginUrl/signoutUrl/passwordUrl/handleUrl/payconfigUrl/mapsrcUrl/commpageUrl |
| src/permission.ts | 9, 105, 111 | 加 import config；VUE_APP_login → config.loginUrl（2 处） |
| src/utils/request_auth.ts | 4, 43 | 加 import config；VUE_APP_login → config.loginUrl |
| src/utils/auth.ts | 2, 14 | 加 import config；VUE_APP_cookie → config.cookie_domain |
| src/views/market/components/equitycenter.vue | 90, 146 | 加 import config；VUE_APP_payconfig → config.payconfigUrl |
| src/views/project/base.vue | 69, 89 | 加 import config；VUE_APP_mapsrc → config.mapsrcUrl |
| src/views/project/detail.vue | 83, 125 | 加 import config；VUE_APP_mapsrc → config.mapsrcUrl |

## 5. 变更前后对比

### .env.production

```diff
- VUE_APP_login = 'http://mp-cdp-t.mallcoo.cn/a/passport/'       # 删除，改由 config.loginUrl 派生
- VUE_APP_cookie = '.mp-cdp-t.mallcoo.cn'                        # 删除，改由 config.cookie_domain 派生
- VUE_APP_baseservice = 'http://mp-cdp-t.mallcoo.cn/a/publicpage/service'  # 删除，改由 config.handleUrl 派生
- VUE_APP_payconfig = 'http://mp-cdp-t.mallcoo.cn/a/commpage/pay'  # 删除，改由 config.payconfigUrl 派生
- VUE_APP_mapsrc = 'http://mp-cdp-t.mallcoo.cn/a/commpage/bdmap'   # 删除，改由 config.mapsrcUrl 派生
- VUE_APP_local = 'http://mp-cdp-t.mallcoo.cn/'                  # 改为 ${CM_DOMAIN_MP}（原为 cdp-t 子域，统一为主域）
+ VUE_APP_local = 'https://${CM_DOMAIN_MP}/'                     # 派生源
- VUE_APP_upload = 'http://upload3-cdp-t.mallcoo.cn/'
+ VUE_APP_upload = 'https://${CM_DOMAIN_UPLOAD}/'
- VUE_APP_pic = 'http://i1-cdp-t.mallcoo.cn'
+ VUE_APP_pic = 'https://${CM_DOMAIN_IMAGE}'
- VUE_APP_midend = 'https://midend.mp-t.mallcoo.cn'              # 独立子域（无 CM_DOMAIN 映射）
+ VUE_APP_midend = 'https://midend-mp.mallcoo.cn'                # 扁平化为独立子域
- VUE_APP_tuanbaseurl = 'http://tuan-cdp-t.mallcoo.cn'
+ VUE_APP_tuanbaseurl = 'https://tuan-mp.mallcoo.cn'             # 扁平化为独立子域
```

### .env.development

```diff
- VUE_APP_ISH = false                                            # 删除，0 引用
- VUE_APP_login = 'https://passport.mp-t.mallcoo.cn'            # 删除
- VUE_APP_cookie = 'mp-t.mallcoo.cn'                             # 删除
- VUE_APP_baseservice='https://f.mp-t.mallcoo.cn:8087/a/publicpage/service'  # 删除
- VUE_APP_payconfig = 'https://f.mp-t.mallcoo.cn:8087/a/commpage/pay'  # 删除
- VUE_APP_mapsrc = 'https://f.mp-t.mallcoo.cn:8087/a/commpage/bdmap'  # 删除
- VUE_APP_local = 'https://mp-t.mallcoo.cn/'
+ VUE_APP_local = 'https://mp-base.mallcoo.net/'
- VUE_APP_upload = 'https://upload3-t.mallcoo.cn/'
+ VUE_APP_upload = 'https://upload3-base.mallcoo.net/'
- VUE_APP_pic = 'https://i1-t.mallcoo.cn'
+ VUE_APP_pic = 'https://i1-base.mallcoo.net'
- VUE_APP_midend = 'https://midend.mp-t.mallcoo.cn'
+ VUE_APP_midend = 'https://midend-base.mallcoo.cn'
- VUE_APP_tuanbaseurl=''
+ VUE_APP_tuanbaseurl = 'https://tuan-base.mallcoo.cn'
```

## 6. 注意事项与待人工确认事项

1. **CM_DOMAIN_* 运行时注入**：prod 的 `${CM_DOMAIN_MP}` / `${CM_DOMAIN_UPLOAD}` / `${CM_DOMAIN_IMAGE}` 依赖 CI/k8s 部署时注入正确值。
2. **原 prod 用 cdp-t 子域**：原 `.env.production` 用 `mp-cdp-t.mallcoo.cn` / `upload3-cdp-t.mallcoo.cn` / `i1-cdp-t.mallcoo.cn` / `tuan-cdp-t.mallcoo.cn`（cdp 测试环境），本次治理统一改为 `${CM_DOMAIN_*}` 主域引用形式，部署侧需注入生产 CM_DOMAIN 值。如需保留 cdp-t 测试环境，请在 simulation/staging 中维护。
3. **三级子域扁平化**：原 `passport.mp-t.mallcoo.cn` → `${mpBase}/a/passport`（派生）；`midend.mp`/`tuan.mp` 因无 CM_DOMAIN 映射，改为独立子域字面值 `midend-mp.mallcoo.cn`/`tuan-mp.mallcoo.cn`。需确认网关侧这些独立子域解析已就位。
4. **VUE_APP_AUTH_API 空字符串**：prod 和 dev 均为空字符串，request_auth.ts baseURL 为空（走相对路径 /api），保留不动。
5. **dev 代理路径**：`.env.development` 中 `AUTH_API = ''`（空），vue.config.js proxy target 仍读 VUE_APP_local。
6. **未治理的 env 文件**：`.env.simulation`（指向 mp-p 预发布） / `.env.staging`（指向 mp-cdp-t 测试）按固定规则未治理。
7. **vue.config.js 未改**：第 23/28/33 行 proxy target 仍读 `process.env.VUE_APP_local`，保留不动。
8. **upload 变量保留 env**：`VUE_APP_upload` 在 3 个文件（api/upload.ts + project/base.vue + project/detail.vue）被读取，保留在 env（独立主域 UPLOAD，不派生）。

## 7. 自查清单（4.x）

- ✅ 4.1 0 引用变量已删（ISH / baseservice）
- ✅ 4.2 同主域 MP 出现次数 ≤1（仅 VUE_APP_local 派生源），login/cookie/baseservice/payconfig/mapsrc 已派生到 config.ts
- ✅ 4.2 斜杠 >3 长路径无（baseservice/payconfig/mapsrc 斜杠 2 派生，login 斜杠 0 派生）
- ✅ 4.3 硬编码域名已替换为 ${CM_DOMAIN_*}
- ✅ 4.3 三级子域已扁平化（passport.mp → mpBase/a/passport；midend/tuan → 独立子域）
- ✅ 4.4 源码使用点已同步（permission.ts / request_auth.ts / auth.ts / equitycenter.vue / project/base.vue / project/detail.vue）
- ✅ 4.5 本报告已生成
- ⏸ 4.5 分批清单待勾选
- ⏸ 4.5 git 提交按会话规则未执行，需用户手动 commit + merge 到 master_base_dev
