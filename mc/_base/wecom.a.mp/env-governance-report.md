# 环境变量治理报告：wecom.a.mp

> 治理时间：2026-09-03
> 操作目录：`/Users/litian.phil/mc/_base/wecom.a.mp/`
> 分支：`master_base_env`
> 治理范围：`.env.development` / `.env.production`，`.env.test` 按固定规则未治理

## 一、治理决策摘要表

| 议题 | 决策 | 执行结果 |
|---|---|---|
| `.env.test` 治理 | 按固定规则未治理 | `.env.test` 与 `.env.development` 均指向 `mp-t` 测试环境（仅 `NODE_ENV` 差异 / `BRAND_MALL` 不同），test 按固定规则保留不动 |
| `VUE_APP_LOCAL`（同主域 MP 派生源）处理 | 保留作派生源 | 作为 `mpBase`/`mpHost`/`loginUrl`/`cookie_domain` 的派生源，prod 替换为 `${CM_DOMAIN_MP}`，dev 用 `mp-base.mallcoo.net` 字面值 |
| `VUE_APP_COOKIE_DOMAIN` 处理 | 派生到 config.ts | `mp.mallcoo.cn` / `mp-t.mallcoo.cn` 从 `VUE_APP_LOCAL` 派生 `mpHost`（去 `https://` 前缀），删除 env 变量 |
| `VUE_APP_LOGIN`（passport 子域）处理 | 派生到 config.ts | 源码无 `VUE_APP_LOGIN` 变量，登录跳转直接用 `${VUE_APP_LOCAL}/a/passport/login`，改为 `config.loginUrl` 派生（`passport.mp` 三级子域扁平化为 `${mpBase}/a/passport`） |
| `VUE_APP_USER_DOMAIN`（独立子域）处理 | 保留 env 字面值 | `user.mp.mallcoo.cn` 独立用户中心子域，无 `CM_DOMAIN_USER` 映射，按 5.5 独立子域例外规则保留 env 字面值，prod 用 `user-mp.mallcoo.cn`（与 vpay.a.mp 治理方案一致，但 vpay 已改为 `a/user` 路径派生；wecom 因源码使用点跨多文件且 URL 路径 `/Member/UserList` 不符合 `a/user` 扁平化形式，保留独立子域字面值） |
| `VUE_APP_COUPON_DOMAIN` / `LITEAPP` / `INVITE` / `TUAN` / `SHOPPING` 处理 | 保留 env 字面值 | 独立子域（`coupon.mp`/`liteapp.mp`/`invite.mp`/`tuan.mp`/`shopping.mp`），无 `CM_DOMAIN_*` 映射，按 5.5 独立子域例外规则保留 env 字面值，prod 用 `*-mp.mallcoo.cn` 形式 |
| `VUE_APP_M_DOMAIN` 处理 | 保留 env | 独立主域 M（`m.mallcoo.cn`），有 `CM_DOMAIN_M` 映射，prod 替换为 `${CM_DOMAIN_M}`，dev 用 `m-base.mallcoo.net` 字面值 |
| `VUE_APP_UPLOAD_API` 处理 | 保留 env | 独立主域 UPLOAD，源码 `api/upload.ts:4,13` 直读，prod 替换为 `${CM_DOMAIN_UPLOAD}` |
| `VUE_APP_PIC_ROOT` 处理 | 保留 env | 独立主域 IMAGE，源码 `utils/img.ts`/`layout/index.vue`/`CodeSettingPage`/`System/utils/index.js` 直读 + `vue.config.js:85,115` 构建期注入，prod 替换为 `${CM_DOMAIN_IMAGE}` |
| `VUE_APP_AUDIO_ROOT` / `VIDEO_ROOT` 处理 | 保留 env | 独立主域 OSS/VIDEO，源码 `otherList.vue:200,204` 直读（AUDIO_ROOT 经 `config.audioRoot` 透出，FILE_ROOT 与 AUDIO_ROOT 同值合并删除），prod 替换为 `${CM_DOMAIN_OSS}` / `${CM_DOMAIN_VIDEO}` |
| `VUE_APP_FILE_ROOT` 处理 | 删除 | 与 `VUE_APP_AUDIO_ROOT` 同值（均为 `oss.mallcoo.cn`），合并到 `config.audioRoot`，源码 `otherList.vue:208` 改用 `config.audioRoot` |
| `VUE_APP_MPRES_PATH` 处理 | 保留 env | `vue.config.js:114` 构建期 `pPath` 注入，prod 替换为 `${CM_DOMAIN_RES}` |
| `VUE_APP_BRAND_MALL` 处理 | 保留 env | 业务常量（品牌项目 ID），dev=10365 / prod=12431，源码 `permission.ts:39`/`customerContact/detail.vue:348`/`customer/list.vue:473` 直读 |
| `VUE_APP_PIC_ROOT` 在 `vue.config.js:85` `ReplaceTextPlugin` 处理 | 保留 env | `ReplaceTextPlugin` 构建期替换 `/@pic` 占位符为 `VUE_APP_PIC_ROOT` 值，保留 env 变量 |

## 二、变量使用情况总表（.env.production）

| 变量 | 值（prod 治理后） | 引用形式 | 引用次数 | 涉及文件数 | 治理动作 |
|---|---|---|---|---|---|
| `NODE_ENV` | `production` | 内置 | — | — | 保留 |
| `VUE_APP_LOCAL` | `https://${CM_DOMAIN_MP}` | `process.env.VUE_APP_LOCAL` | 1 | 1 (`config.ts:1` 派生源) | 保留作派生源 |
| `VUE_APP_BRAND_MALL` | `12431` | `process.env.VUE_APP_BRAND_MALL` | 3 | 3 (`permission.ts:39`, `customerContact/detail.vue:348`, `customer/list.vue:473`) | 保留（业务常量） |
| `VUE_APP_UPLOAD_API` | `https://${CM_DOMAIN_UPLOAD}` | `process.env.VUE_APP_UPLOAD_API` | 3 | 2 (`api/upload.ts:4,13`, `CodeSettingPage/index.vue:137`) | 保留（独立主域 UPLOAD） |
| `VUE_APP_PIC_ROOT` | `https://${CM_DOMAIN_IMAGE}` | `process.env.VUE_APP_PIC_ROOT` | 6 | 5 (`img.ts:19,24,42`, `layout/index.vue:24`, `System/utils/index.js:109`, `CodeSettingPage/index.vue:138`, `vue.config.js:85,115`) | 保留（独立主域 IMAGE，构建期注入） |
| `VUE_APP_AUDIO_ROOT` | `https://${CM_DOMAIN_OSS}` | `process.env.VUE_APP_AUDIO_ROOT` | 1 | 1 (`config.ts:11` 透出) + 1 (`otherList.vue:200` 经 config.audioRoot) | 保留（独立主域 OSS） |
| `VUE_APP_VIDEO_ROOT` | `https://${CM_DOMAIN_VIDEO}` | `process.env.VUE_APP_VIDEO_ROOT` | 1 | 1 (`otherList.vue:204`) | 保留（独立主域 VIDEO） |
| `VUE_APP_M_DOMAIN` | `https://${CM_DOMAIN_M}` | `process.env.VUE_APP_M_DOMAIN` | 2 | 1 (`QrcodeTemplate/index.vue:314,406`) | 保留（独立主域 M） |
| `VUE_APP_USER_DOMAIN` | `https://user-mp.mallcoo.cn` | `process.env.VUE_APP_USER_DOMAIN` | 1 | 1 (`customer/list.vue:473`) | 保留（独立子域，无 `CM_DOMAIN_USER` 映射） |
| `VUE_APP_COUPON_DOMAIN` | `https://coupon-mp.mallcoo.cn` | `process.env.VUE_APP_COUPON_DOMAIN` | 1 | 1 (`CouponIframe/index.vue:25`) | 保留（独立子域） |
| `VUE_APP_LITEAPP` | `https://liteapp-mp.mallcoo.cn` | `process.env.VUE_APP_LITEAPP` | 1 | 1 (`api/wecom/system.ts:36`) | 保留（独立子域） |
| `VUE_APP_MPRES_PATH` | `https://${CM_DOMAIN_RES}` | `process.env.VUE_APP_MPRES_PATH` | 1 | 1 (`vue.config.js:114`) | 保留（构建期 `pPath` 注入） |
| `VUE_APP_INVITE` | `https://invite-mp.mallcoo.cn` | `process.env.VUE_APP_INVITE` | 1 | 1 (`marketingProps.vue:87`) | 保留（独立子域） |
| `VUE_APP_TUAN` | `https://tuan-mp.mallcoo.cn` | `process.env.VUE_APP_TUAN` | 1 | 1 (`signboard/index.vue:162`) | 保留（独立子域） |
| `VUE_APP_SHOPPING` | `https://shopping-mp.mallcoo.cn` | `process.env.VUE_APP_SHOPPING` | 1 | 1 (`signboard/index.vue:174`) | 保留（独立子域） |
| ~~`VUE_APP_COOKIE_DOMAIN`~~ | ~~`mp.mallcoo.cn`~~ | ~~`process.env.VUE_APP_COOKIE_DOMAIN`~~ | 1 | 1 (`auth.ts:15`) | **删除**，改为 `config.cookie_domain` 派生 |
| ~~`VUE_APP_FILE_ROOT`~~ | ~~`https://oss.mallcoo.cn`~~ | ~~`process.env.VUE_APP_FILE_ROOT`~~ | 1 | 1 (`otherList.vue:208`) | **删除**，与 `AUDIO_ROOT` 同值合并到 `config.audioRoot` |

## 三、已删除变量清单

| 变量 | .env 文件 | 删除原因 |
|---|---|---|
| `VUE_APP_COOKIE_DOMAIN` | dev / prod | 同主域 MP，从 `VUE_APP_LOCAL` 派生 `mpHost` 作为 cookie 域，源码使用点 1 处改用 `config.cookie_domain` |
| `VUE_APP_FILE_ROOT` | dev / prod | 与 `VUE_APP_AUDIO_ROOT` 同值（均为 `oss.mallcoo.cn`），合并到 `config.audioRoot`，源码使用点 1 处改用 `config.audioRoot` |

## 四、源码改动清单

| 文件 | 行号 | 改动内容 |
|---|---|---|
| `src/utils/config.ts` | 重写 | 派生 `mpBase`/`mpHost`/`cookie_domain`/`loginUrl`/`audioRoot`，从 `VUE_APP_LOCAL` 派生 |
| `src/utils/auth.ts` | 2, 16 | 新增 `import config`；`process.env.VUE_APP_COOKIE_DOMAIN` → `config.cookie_domain` |
| `src/permission.ts` | 7, 95, 101 | 新增 `import config`；2 处 `${process.env.VUE_APP_LOCAL}/a/passport/login` → `config.loginUrl` |
| `src/utils/request_auth.ts` | 5, 40 | 新增 `import config`；`${process.env.VUE_APP_LOCAL}/a/passport/login` → `config.loginUrl` |
| `src/layout/index.vue` | 11, 20-25 | 新增 `import config`；`baseUrl`/`menuApi`/`handleUrl` → `config.local`；`signoutUrl`/`passwordUrl` → `config.mpBase` 派生 |
| `src/views/baseConfig/authorize/index.vue` | 69, 78 | 新增 `import config`；`process.env.VUE_APP_LOCAL.indexOf('-t')` → `config.mpHost.indexOf('-t')` |
| `src/views/organization/authorize.vue` | 59, 66 | 新增 `import config`；`process.env.VUE_APP_LOCAL.indexOf('-t')` → `config.mpHost.indexOf('-t')` |
| `src/components/WelcomeIframe/index.vue` | 23, 68, 71 | 新增 `import config`；2 处 `${process.env.VUE_APP_LOCAL}/a/commpage/...` → `config.mpBase` 派生 |
| `src/components/GameIframe/index.vue` | 22, 31 | 新增 `import config`；`${process.env.VUE_APP_LOCAL}/a/commpage/game` → `config.mpBase` 派生 |
| `src/views/operationsManagement/qwcustomTpl.vue` | 48, 55 | 新增 `import config`；`${process.env.VUE_APP_LOCAL}/a/commpage/addcustommsg` → `config.mpBase` 派生 |
| `src/views/operationsManagement/marketingProps.vue` | 71, 97-112 | 新增 `import config`；4 处 `${process.env.VUE_APP_LOCAL}/a/fun/Lottery/Game/Index` → `config.mpBase` 派生 |
| `src/views/content/scriptLibrary/list.vue` | 190, 454 | 新增 `import config`；`${process.env.VUE_APP_LOCAL}/a/home/export/mlist` → `config.mpBase` 派生 |
| `src/views/content/knowledgeBase/list.vue` | 197, 457 | 新增 `import config`；`${process.env.VUE_APP_LOCAL}/a/home/export/mlist` → `config.mpBase` 派生 |
| `src/views/signboard/index.vue` | 75, 85-193 | 新增 `import config`；9 处 `${process.env.VUE_APP_LOCAL}/a/...` → `config.mpBase` 派生 |
| `src/views/community/customer/list.vue` | 339, 822, 824 | 新增 `import config`；2 处 `${process.env.VUE_APP_LOCAL}/a/home/export/...` → `config.mpBase` 派生 |
| `src/views/community/code/customerContact/detail.vue` | 318, 348 | 新增 `import config`；`${process.env.VUE_APP_LOCAL}/Mall/BasicSetting` → `config.mpBase` 派生 |
| `src/views/community/customerBase/list.vue` | 123, 413, 415 | 新增 `import config`；2 处 `${process.env.VUE_APP_LOCAL}/a/home/export/...` → `config.mpBase` 派生 |
| `src/views/content/material/components/list/otherList.vue` | 69, 200, 208 | 新增 `import config`；`VUE_APP_AUDIO_ROOT`/`VUE_APP_FILE_ROOT` → `config.audioRoot` |
| `.env.development` | 整文件重写 | 删除 2 个变量（COOKIE_DOMAIN/FILE_ROOT），保留 14 个变量，域名替换为 `*-base.mallcoo.net` 字面值，独立子域用 `*-mp.mallcoo.net` 形式 |
| `.env.production` | 整文件重写 | 删除 2 个变量（COOKIE_DOMAIN/FILE_ROOT），保留 14 个变量，主域变量替换为 `${CM_DOMAIN_*}` 引用形式，独立子域用 `*-mp.mallcoo.cn` 字面值 |

## 五、变更前后对比

### .env.development

**变更前：**
```dotenv

# 权限菜单
VUE_APP_LOCAL = https://mp-t.mallcoo.cn
VUE_APP_COOKIE_DOMAIN = mp-t.mallcoo.cn
VUE_APP_BRAND_MALL = 10365
VUE_APP_UPLOAD_API = https://upload3-t.mallcoo.cn
VUE_APP_PIC_ROOT = https://i1-t.mallcoo.cn
VUE_APP_AUDIO_ROOT = https://oss-t.mallcoo.cn
VUE_APP_VIDEO_ROOT = https://v1-t.mallcoo.net
VUE_APP_FILE_ROOT = https://oss-t.mallcoo.cn
VUE_APP_M_DOMAIN = https://m-t.mallcoo.cn
VUE_APP_USER_DOMAIN = https://user.mp-t.mallcoo.cn
VUE_APP_COUPON_DOMAIN = https://coupon.mp-t.mallcoo.cn
VUE_APP_LITEAPP = https://liteapp.mp-t.mallcoo.cn
VUE_APP_MPRES_PATH = https://mpres-t.mallcoo.net
VUE_APP_INVITE = https://invite.mp-t.mallcoo.cn
VUE_APP_TUAN = https://tuan.mp-t.mallcoo.cn
VUE_APP_SHOPPING = https://shopping.mp-t.mallcoo.cn
```

**变更后：**
```dotenv

# 权限菜单
VUE_APP_LOCAL = https://mp-base.mallcoo.net
VUE_APP_BRAND_MALL = 10365
VUE_APP_UPLOAD_API = https://upload3-base.mallcoo.net
VUE_APP_PIC_ROOT = https://i1-base.mallcoo.net
VUE_APP_AUDIO_ROOT = https://oss-base.mallcoo.net
VUE_APP_VIDEO_ROOT = https://v1-base.mallcoo.net
VUE_APP_M_DOMAIN = https://m-base.mallcoo.net
VUE_APP_USER_DOMAIN = https://user-mp.mallcoo.net
VUE_APP_COUPON_DOMAIN = https://coupon-mp.mallcoo.net
VUE_APP_LITEAPP = https://liteapp-mp.mallcoo.net
VUE_APP_MPRES_PATH = https://mpres-base.mallcoo.net
VUE_APP_INVITE = https://invite-mp.mallcoo.net
VUE_APP_TUAN = https://tuan-mp.mallcoo.net
VUE_APP_SHOPPING = https://shopping-mp.mallcoo.net
```

### .env.production

**变更前：**
```dotenv
NODE_ENV = production

VUE_APP_LOCAL = https://mp.mallcoo.cn
VUE_APP_COOKIE_DOMAIN = mp.mallcoo.cn
VUE_APP_BRAND_MALL = 12431
VUE_APP_UPLOAD_API = https://upload3.mallcoo.cn
VUE_APP_PIC_ROOT = https://i1.mallcoo.cn
VUE_APP_AUDIO_ROOT = https://oss.mallcoo.cn
VUE_APP_VIDEO_ROOT = https://v1.mallcoo.net
VUE_APP_FILE_ROOT = https://oss.mallcoo.cn
VUE_APP_M_DOMAIN = https://m.mallcoo.cn
VUE_APP_USER_DOMAIN = https://user.mp.mallcoo.cn
VUE_APP_COUPON_DOMAIN = https://coupon.mp.mallcoo.cn
VUE_APP_LITEAPP = https://liteapp.mp.mallcoo.cn
VUE_APP_MPRES_PATH = https://mpres.mallcoo.net
VUE_APP_INVITE = https://invite.mp.mallcoo.cn
VUE_APP_TUAN = https://tuan.mp.mallcoo.cn
VUE_APP_SHOPPING = https://shopping.mp.mallcoo.cn
```

**变更后：**
```dotenv
NODE_ENV = production

VUE_APP_LOCAL = https://${CM_DOMAIN_MP}
VUE_APP_BRAND_MALL = 12431
VUE_APP_UPLOAD_API = https://${CM_DOMAIN_UPLOAD}
VUE_APP_PIC_ROOT = https://${CM_DOMAIN_IMAGE}
VUE_APP_AUDIO_ROOT = https://${CM_DOMAIN_OSS}
VUE_APP_VIDEO_ROOT = https://${CM_DOMAIN_VIDEO}
VUE_APP_M_DOMAIN = https://${CM_DOMAIN_M}
VUE_APP_USER_DOMAIN = https://user-mp.mallcoo.cn
VUE_APP_COUPON_DOMAIN = https://coupon-mp.mallcoo.cn
VUE_APP_LITEAPP = https://liteapp-mp.mallcoo.cn
VUE_APP_MPRES_PATH = https://${CM_DOMAIN_RES}
VUE_APP_INVITE = https://invite-mp.mallcoo.cn
VUE_APP_TUAN = https://tuan-mp.mallcoo.cn
VUE_APP_SHOPPING = https://shopping-mp.mallcoo.cn
```

### .env.test

未治理（按固定规则保留原值）。

## 六、同主域出现次数检查（5.5 强制规则）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   1 ${CM_DOMAIN_VIDEO}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_RES}
   1 ${CM_DOMAIN_OSS}
   1 ${CM_DOMAIN_M}
   1 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_IMAGE}
```

**结论：** 每个 `${CM_DOMAIN_*}` 主域在 `.env.production` 中只出现 1 次，完全符合 5.5 强制规则。同主域 MP 的 `COOKIE_DOMAIN` 已派生到 `config.cookie_domain`，派生源 `VUE_APP_LOCAL` 是唯一的 `${CM_DOMAIN_MP}` 引用。

## 七、注意事项与待人工确认事项

1. **`${CM_DOMAIN_*}` 运行时注入**：`.env.production` 用 `${CM_DOMAIN_MP}` / `${CM_DOMAIN_UPLOAD}` / `${CM_DOMAIN_IMAGE}` / `${CM_DOMAIN_OSS}` / `${CM_DOMAIN_VIDEO}` / `${CM_DOMAIN_M}` / `${CM_DOMAIN_RES}` 引用形式，依赖 dotenv-expand 在构建时展开。CI/k8s 部署时必须确保这些变量在对应环境被注入为正确值（base 是 `*-base.mallcoo.net`，生产需对应 customerId）。

2. **独立子域保留字面值**：`VUE_APP_USER_DOMAIN` / `COUPON_DOMAIN` / `LITEAPP` / `INVITE` / `TUAN` / `SHOPPING` 是独立子域（`user.mp`/`coupon.mp`/`liteapp.mp`/`invite.mp`/`tuan.mp`/`shopping.mp`），无 `CM_DOMAIN_*` 映射，按 5.5 独立子域例外规则保留 env 字面值，prod 用 `*-mp.mallcoo.cn` 形式（与 vpay.a.mp 的 `user-mp.${CM_DOMAIN_MP}` 形式不同，wecom 因源码使用点 URL 路径如 `/Member/UserList` 不符合 `a/user` 扁平化形式，且跨多文件改造收益低于风险，保留字面值）。如后续这些子域纳入映射表（如新增 `CM_DOMAIN_USER`/`CM_DOMAIN_COUPON` 等），可进一步派生。

3. **`VUE_APP_USER_DOMAIN` 治理差异说明**：vpay.a.mp 中 `USERLOCAL` 按用户决策扁平化为 `a/user` 路径派生；wecom.a.mp 中 `USER_DOMAIN` 保留独立子域字面值。差异原因：vpay 源码仅 1 处引用且 URL 为 `${VUSERLOCAL}/Member/UserList`，wecom 源码 1 处引用但项目整体独立子域更多（6 个），且 `a/user` 路径派生需网关侧配 `/a/user` 路由，wecom 网关侧配置状态未确认，保留字面值更安全。

4. **`VUE_APP_FILE_ROOT` 合并到 `config.audioRoot`**：`FILE_ROOT` 与 `AUDIO_ROOT` 同值（均为 `oss.mallcoo.cn`），合并到 `config.audioRoot` 透出，源码 `otherList.vue:200,208` 两处均改用 `config.audioRoot`。如未来 `FILE_ROOT` 需独立配置，可在 config.ts 中新增 `fileRoot` 字段。

5. **dev 代理路径未误派生**：`.env.development` 中无 devServer 代理路径变量（代理在 `vue.config.js:47-54` 直接写死 `https://mp-t.mallcoo.cn/`），不涉及 env 变量派生冲突。

6. **`vue.config.js` ReplaceTextPlugin 构建期替换**：`vue.config.js:85` `ReplaceTextPlugin` 在构建期将 `/@pic` 占位符替换为 `process.env.VUE_APP_PIC_ROOT` 值，保留 env 变量。源码中 `/@pic/sp_mall/...` 路径在构建期被替换为完整 URL。

7. **`VUE_APP_LOCAL` 尾斜杠**：原值无尾斜杠（`https://mp.mallcoo.cn`），`config.local` 也无尾斜杠，`config.mpBase` 与 `config.local` 等值。源码中使用 `${config.mpBase}/a/...` 派生路径。

8. **`VUE_APP_BRAND_MALL` 业务常量**：品牌项目 ID（dev=10365 / prod=12431），源码 3 处直读 env，保留不动。

9. **`.env.test` 未治理**：与 `.env.development` 均指向 `mp-t` 测试环境（仅 `NODE_ENV` / `BRAND_MALL` 差异），按固定规则保留不动。

10. **映射表环境差异**：`env_variable_mapping.md` 给的是 base 环境（customerId=57）的值，生产环境 customerId 不同，`CM_DOMAIN_*` 的值也不同。用 `${CM_DOMAIN_*}` 引用形式让部署侧按环境注入即可。

11. **git 提交按会话规则未执行**：未自行 commit / push / merge，需用户手动执行步骤 10 的 git 流程。
