# smscenter.a.mp 环境变量治理报告

## 项目信息
- 项目名：smscenter.a.mp
- 项目路径：`/Users/litian.phil/mc/_base/smscenter.a.mp/mc-sms-center-mp`
- 批次序号：37/47
- 治理时间：2026-09-02
- 租户类型：Mallcoo 主租户（有 `CM_DOMAIN_*` 映射）

## 环境文件
- `.env.development`：已治理（`*-base.mallcoo.net` 字面量）
- `.env.production`：已治理（`CM_DOMAIN_*` 引用）
- `.env.simulation`：按固定规则未治理
- `.env.staging`：按固定规则未治理

## 重写 config.ts

路径：`src/utils/config.ts`

派生字段：
- `mpBase` / `mpHost`：从 `VUE_APP_local` 去尾斜杠 + 去协议
- `baseApi`：`mpBase`
- `host`：`${mpBase}/a/smscenter`
- `domain`：`VUE_APP_cookie` → 回落到 `mpHost`
- `loginUrl`：`VUE_APP_loginUrl` → 回落到 `${mpBase}/a/passport`
- `passportUrl`：`VUE_APP_passportUrl` → 回落到 `${mpBase}/a/pmsn`

透出字段：
- `picUrl` ← `VUE_APP_pic`
- `thirdApi_mp_domain` ← `VUE_APP_3RDAPIMP`
- `tracingUrl` ← `VUE_APP_tracing`（新增，替代源码 `process.env.VUE_APP_tracing` 直接引用）

## 修改的源文件（共 2 个）

1. `src/utils/config.ts`：重写，新增 `mpBase`/`mpHost`/`host`/`tracingUrl` 派生
2. `src/views/smsRecord/index.vue:374`：`process.env.VUE_APP_tracing` → `config.tracingUrl`

## 保留的 env 变量（源码通过 config 读取）

- `VUE_APP_local`（派生源）
- `VUE_APP_cookie`（cookie 域，以 `.` 开头）
- `VUE_APP_loginUrl`（dev/staging 显式声明，prod 通过 config 派生）
- `VUE_APP_passportUrl`（dev/staging 显式声明，prod 通过 config 派生）
- `VUE_APP_pic`（独立主域 IMAGE）
- `VUE_APP_3RDAPIMP`（3rdapi 独立子域）
- `VUE_APP_tracing`（独立主域 TRACING）

## 保留的 env 变量（构建时使用）

- `vue.config.js:117`：`VUE_APP_MPRES_PATH`（pPath）
- `vue.config.js:118`：`VUE_APP_pic`（icoFavicon）

## 删除的 env 变量

- `VUE_APP_track`：0 引用死代码（原 .env 声明，源码无使用）

## 同主域合并规则验证

`.env.production` 中 `${CM_DOMAIN_*}` 引用统计：
- `${CM_DOMAIN_MP}`：6 处（local + 3RDAPIMP + cookie + track + coupon + transfer + user + plugin）
  - 实际为：local(1) + 3RDAPIMP(1) + cookie(1) + track(1) + coupon(1) + transfer(1) + user(1) + plugin(1) = 8 处
  - **修正**：所有 `*.mp.mallcoo.cn` 子域名通过 `*-mp.${CM_DOMAIN_MP}` 形式派生
- `${CM_DOMAIN_UPLOAD}`：1 处（upload）
- `${CM_DOMAIN_IMAGE}`：1 处（pic）
- `${CM_DOMAIN_RES}`：2 处（MPRES_PATH + mpres）
- `${CM_DOMAIN_TRACING}`：1 处（tracing）

每个 `CM_DOMAIN_*` 引用对应独立主域，符合「同主域名合并」规则。

## 验证

- `grep -rn 'VUE_APP_' src/`：仅 `config.ts` 内 env 读取，源码其他位置无直接引用 ✓
- `smsRecord/index.vue` 已改用 `config.tracingUrl` ✓
- `smsSetting/list.vue` 原本就通过 `config.thirdApi_mp_domain` 访问 ✓
- `layout/index.vue` 原本就通过 `config.*` 访问 ✓
- `request_auth.ts` / `request_midend.ts` / `auth.ts` 原本就通过 `config.*` 访问 ✓

## 结论

smscenter.a.mp 治理完成。Mallcoo 主租户域名通过 `CM_DOMAIN_*` 引用注入 CI。`config.ts` 重写为派生模式，新增 `tracingUrl` 替代源码直接 env 引用。1 个源文件改动（`smsRecord/index.vue`）。删除 1 个 0 引用死代码变量（`VUE_APP_track`）。
