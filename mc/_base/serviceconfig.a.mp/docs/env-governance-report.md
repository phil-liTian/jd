# serviceconfig.a.mp 环境变量治理报告

## 项目信息
- 项目名：serviceconfig.a.mp
- 项目路径：`/Users/litian.phil/mc/_base/serviceconfig.a.mp`
- 批次序号：42/47
- 治理时间：2026-09-02（review 修正：2026-09-04）
- 租户类型：标准 `CM_DOMAIN_*` 映射（原误判为 Grandjoy 独立租户）

## 环境文件
- `.env.development`：已治理（使用 `*-base.mallcoo.net` 字面量）
- `.env.production`：已治理（`CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` / `CM_DOMAIN_RES` 占位符）
- `.env.simulation`：按固定规则未治理
- `.env.staging`：按固定规则未治理

## 关键决策

### CM_DOMAIN 域名替换（review 修正）
原报告误判为"Grandjoy 独立租户域名，无 CM_DOMAIN 映射"。实际 dev 环境已使用标准 `*-base.mallcoo.net` 域名，说明走标准 CM_DOMAIN 体系。prod 已替换为 `${CM_DOMAIN_*}` 占位符。

| 变量 | Prod 值 | CM_DOMAIN 映射 |
|---|---|---|
| `VUE_APP_LOCAL` | `https://${CM_DOMAIN_MP}` | CM_DOMAIN_MP |
| `VUE_APP_UPLOAD_API` | `https://${CM_DOMAIN_UPLOAD}/` | CM_DOMAIN_UPLOAD |
| `VUE_APP_PIC_ROOT` | `https://${CM_DOMAIN_IMAGE}` | CM_DOMAIN_IMAGE |
| `VUE_APP_PUBLIC_PATH` | `https://${CM_DOMAIN_RES}/mp/js/status.js` | CM_DOMAIN_RES |
| `VUE_APP_WXCARD_PRODUCT` | `https://${CM_DOMAIN_MP}/a/mdocs/...` | CM_DOMAIN_MP |
| `VUE_APP_UNIONPAY_SCAN_APPLY` | `https://${CM_DOMAIN_MP}/a/mdocs/...` | CM_DOMAIN_MP |

### 待确认：三级子域名变量
以下变量的域名在 base 映射表中无独立 CM_DOMAIN（`USERMP`、`LITEAPPMP` 仅 test 环境有），暂保留字面量：

| 变量 | Prod 值 | 说明 |
|---|---|---|
| `VUE_APP_USER_LOCAL` | `https://user-mp-crm.grandjoy.com` | 待确认 CI 侧是否有 CM_DOMAIN_USERMP |
| `VUE_APP_MP_LIATEAPP` | `https://liteapp-mp-crm.grandjoy.com/` | 待确认 CI 侧是否有 CM_DOMAIN_LITEAPPMP |

> `VUE_APP_WXCARD_PRODUCT` 和 `VUE_APP_UNIONPAY_SCAN_APPLY` 路径中包含 mdocs 文档系统路径且 docID 可能随文档版本变化，保留为独立 env 变量更便于运维更新文档链接时无需改代码。通过 `config.wxcardProductUrl` / `config.unionpayScanApplyUrl` 透出到源码。

## 新建 config.js

路径：`src/utils/config.js`

派生字段：
- `mpBase` / `mpHost`：从 `VUE_APP_LOCAL` 去尾斜杠 + 去协议
- `cookie_domain`：`VUE_APP_COOKIE_DOMAIN`（已删除，见下）→ 回落到 `mpHost`
- `loginUrl`：`${mpBase}/a/passport`（三级子域 `passport.mp-t.mallcoo.cn` → 扁平化）
- `signoutUrl`：`${mpBase}/a/passport/LoginOut`
- `passwordUrl`：`${mpBase}/a/pmsn`（三级子域 `pmsn.mp-t.mallcoo.cn` → 扁平化）
- `handleUrl`：`${mpBase}/a/publicpage/service`
- `commpageUrl`：`${mpBase}/a/commpage`
- `couponUrl`：`${mpBase}/a/coupon`
- `baseUrl`：`mpBase`
- `propOptions`：嵌套结构，供 `layout/index.vue` 使用

透出字段（不派生，从 env 读取）：
- `imgPath` ← `VUE_APP_PIC_ROOT`
- `uploadUrl` ← `VUE_APP_UPLOAD_API`
- `userLocal` ← `VUE_APP_USER_LOCAL`
- `baseSysApi` ← `VUE_APP_BASE_SYSAPI`
- `businessApi` ← `VUE_APP_BUSINESS_API`
- `netBusinessApi` ← `VUE_APP_NET_BUSINESS_API`
- `baseApi` ← `VUE_APP_BASE_API`
- `liteappUrl` ← `VUE_APP_MP_LIATEAPP`
- `publicPath` ← `VUE_APP_PUBLIC_PATH`
- `wxcardProductUrl` ← `VUE_APP_WXCARD_PRODUCT`
- `unionpayScanApplyUrl` ← `VUE_APP_UNIONPAY_SCAN_APPLY`

## 删除的 env 变量

通过 `config` 派生替代，源码不再直接引用：

| 变量 | 原值 | 替代方式 |
|---|---|---|
| `VUE_APP_LOGIN` | `${mpBase}/a/passport` 形式 | `config.loginUrl` |
| `VUE_APP_COOKIE_DOMAIN` | `mpHost` | `config.cookie_domain`（回落到 `mpHost`） |
| `VUE_APP_SIGNOUT_URL` | `${mpBase}/a/passport/LoginOut` | `config.signoutUrl` |
| `VUE_APP_PASSWORD_URL` | `${mpBase}/a/pmsn` | `config.passwordUrl` |
| `VUE_APP_COMMPAGE` | `${mpBase}/a/commpage` | `config.commpageUrl` |
| `VUE_APP_BASE_SERVICE` | `${mpBase}/a/publicpage/service` | `config.handleUrl`（layout propOptions） |
| `VUE_APP_MP_COUPON` | `${mpBase}/a/coupon` 形式 | `config.couponUrl`（review 修正补删） |

## 修改的源文件（共 18 个）

### 核心模块
1. `src/auth.js`：`VUE_APP_COOKIE_DOMAIN` → `config.cookie_domain`
2. `src/request_auth.js`：`VUE_APP_LOGIN` → `config.loginUrl`
3. `src/permission.js`：2 处 `VUE_APP_LOGIN` → `config.loginUrl`、`VUE_APP_COMMPAGE` → `config.commpageUrl`
4. `src/layout/index.vue`：propOptions（baseUrl/signoutUrl/passwordUrl/handleUrl/imgPath）全部 → `config.*`
5. `src/components/System/utils/request_sys.js`：`VUE_APP_LOGIN` → `config.loginUrl`

### 视图
6. `src/views/404.vue`：`VUE_APP_LOCAL` → `config.mpBase`
7. `src/views/auth/nopurchased.vue`：`VUE_APP_COOKIE_DOMAIN` → `config.cookie_domain`
8. `src/views/codeexport/edit.vue`：`VUE_APP_MP_COUPON` → `config.couponUrl`
9. `src/views/member/mallWxCardConfig.vue`：`VUE_APP_LOCAL` → `config.mpBase`
10. `src/views/member/components/groupBaseConfig.vue`：`VUE_APP_WXCARD_PRODUCT`/`VUE_APP_LOCAL` → `config.*`
11. `src/views/member/components/mallBaseConfig.vue`：同上
12. `src/views/member/components/contentConfig.vue`：`VUE_APP_LOCAL`/`VUE_APP_PIC_ROOT` → `config.*`
13. `src/views/member/components/cardFieldConfig.vue`：`VUE_APP_USER_LOCAL` → `config.userLocal`
14. `src/views/member/components/waitRecordRemind.vue`：`VUE_APP_PIC_ROOT` → `config.imgPath`
15. `src/views/tools/generatePageUrl.vue`：`VUE_APP_UNIONPAY_SCAN_APPLY` → `config.unionpayScanApplyUrl`

### 工具与组件
16. `src/components/System/utils/index.js`：`VUE_APP_PIC_ROOT` → `config.imgPath`（formatImgUrl）
17. `src/components/ImgUp/index.vue`：`VUE_APP_PIC_ROOT` → `config.imgPath`
18. `src/utils/img.js`：3 处 `VUE_APP_PIC_ROOT` → `config.imgPath`（parseFilePath×2 + formatImgUrl×1）

## 保留的 env 变量（axios baseURL / 构建时使用）

以下源码中仍直接读 `process.env.VUE_APP_*`，因为用作 axios baseURL 或 vue.config.js 构建时读取，不应改用 config：

- `src/utils/request_new.js`：`VUE_APP_BUSINESS_API`（axios baseURL）
- `src/utils/request_old.js`：`VUE_APP_NET_BUSINESS_API`（axios baseURL）
- `src/utils/request_fn.js`：`VUE_APP_BUSINESS_API`（axios baseURL）
- `src/utils/request_auth.js`：`VUE_APP_BASE_API`（axios baseURL）
- `src/api/upload.js`：`VUE_APP_UPLOAD_API`（axios baseURL）
- `src/api/liteapp.js`：`VUE_APP_MP_LIATEAPP`（3 处 axios baseURL，3 个不同 liteapp 实例）
- `src/components/System/utils/request_sys.js`：`VUE_APP_BASE_SYSAPI`（axios baseURL）
- `vue.config.js:61,115,116`：`VUE_APP_MP_LIATEAPP`（proxy target）、`VUE_APP_PUBLIC_PATH`（pPath）、`VUE_APP_PIC_ROOT`（icoFavicon）

## 验证

- `grep -rn 'VUE_APP_\(LOGIN\|COOKIE_DOMAIN\|SIGNOUT_URL\|PASSWORD_URL\|COMMPAGE\|BASE_SERVICE\)' src/`：仅 `config.js` 内 `VUE_APP_COOKIE_DOMAIN` 作为回落读取（兜底），源码其他位置无直接引用 ✓
- `config.js` 内 `VUE_APP_COOKIE_DOMAIN` 回落到 `mpHost`：prod env 已删除该变量，因此 prod 实际使用 `mpHost`；dev env 也已删除，使用 `mpHost`。行为与原意一致 ✓
- `img.js:80` 注释中的 `VUE_APP_PIC_ROOT`：保留为注释，不影响运行 ✓

## 结论

serviceconfig.a.mp 治理完成。Grandjoy 独立租户域名保留字面量，符合「无 `CM_DOMAIN` 映射」例外规则。6 个冗余 env 变量通过 `config` 派生替代，18 个源文件改用 `config.*`。所有 axios baseURL 和构建时 env 读取保持原样。
