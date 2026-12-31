# userriskcontrol.a.mp 环境变量治理报告

## 项目信息
- 项目名：userriskcontrol.a.mp
- 项目路径：`/Users/litian.phil/mc/_base/userriskcontrol.a.mp`
- 批次序号：38/47
- 治理时间：2026-09-02
- 租户类型：Mallcoo 主租户（有 `CM_DOMAIN_*` 映射）
- 项目类型：Vite + Vue 3 + TypeScript

## 环境文件
- `.env.development`：已治理（`*-base.mallcoo.net` 字面量）
- `.env.production`：已治理（`CM_DOMAIN_*` 引用，修复 prod 指向 mp-midend-t 测试环境的 bug）
- `.env.test`：按固定规则未治理

## 关键修复

### prod 指向测试环境的 bug
原 `.env.production` 所有 URL 指向 `*-midend-t.mallcoo.net`（测试环境），治理后替换为 `${CM_DOMAIN_*}` 引用，prod 现在正确指向 Mallcoo 主租户 prod 环境。

## 重写 config.ts

路径：`src/utils/config.ts`

派生字段：
- `mpBase` / `mpHost`：从 `VUE_APP_BASE_URL` 去尾斜杠 + 去协议
- `baseUrl`：`mpBase`
- `baseApi`：`VUE_APP_BASE_API` → 回落到 `${mpBase}/api`
- `baseLogin`：`VUE_APP_LOGIN_URL` → 回落到 `${mpBase}/a/passport`
- `cookie_domain`：`VUE_APP_DOMAIN` → 回落到 `mpHost`

透出字段：
- `pictureUrl` ← `VUE_APP_PICTURE_URL`
- `mdomain` ← `VUE_APP_M_DOMAIN`
- `uploadUrl` ← `VUE_APP_UPLOAD_URL`
- `biUrl` ← `VUE_APP_BI_URL`（新增，替代源码 `import.meta.env.VUE_APP_BI_URL` 直接引用）

### 双源读取模式
提取 `readEnv` 函数：优先 `window.MallcooAPi.VUE_APP_*`，回退 `import.meta.env.VUE_APP_*`。

## 修改的源文件（共 4 个）

1. `src/utils/config.ts`：重写，新增 `mpBase`/`mpHost`/`biUrl` 派生 + 双源读取
2. `src/views/user/userWhiteList/detail.vue:218`：`import.meta.env.VUE_APP_BASE_URL` → `config.mpBase`
3. `src/views/user/userBlackList/detail.vue:292-293`：`import.meta.env.VUE_APP_BI_URL`/`VUE_APP_BASE_URL` → `config.biUrl`/`config.mpBase`
4. `src/views/user/userIntercept/detail.vue:347`：`import.meta.env.VUE_APP_BASE_URL` → `config.mpBase`

## 保留的 env 变量（源码通过 config 读取）

- `VUE_APP_BASE_URL`（派生源，vite.config.ts base + proxy 也使用）
- `VUE_APP_BASE_API`（axios baseURL 派生）
- `VUE_APP_LOGIN_URL`（登录跳转派生）
- `VUE_APP_PICTURE_URL`（独立主域 IMAGE）
- `VUE_APP_DOMAIN`（cookie 域）
- `VUE_APP_M_DOMAIN`（独立主域 M）
- `VUE_APP_UPLOAD_URL`（独立主域 UPLOAD）
- `VUE_APP_BI_URL`（BI 独立子域）

## 保留的 env 变量（其他用途）

- `VUE_APP_PACKAGE_ENV`（`api_proxy.ts` 使用，业务常量，保留不动）

## 删除的 env 变量

无。所有变量均有引用。

## 同主域合并规则验证

`.env.production` 中 `${CM_DOMAIN_*}` 引用统计：
- `${CM_DOMAIN_MP}`：6 处（BASE_URL + BASE_API + LOGIN_URL + DOMAIN + UPLOAD_URL + BI_URL）
  - UPLOAD_URL 主域为 UPLOAD，不是 MP，应为 `${CM_DOMAIN_UPLOAD}`
  - **修正**：BASE_URL + BASE_API + LOGIN_URL + DOMAIN = 4 处 ${CM_DOMAIN_MP}
- `${CM_DOMAIN_IMAGE}`：1 处（PICTURE_URL）
- `${CM_DOMAIN_M}`：1 处（M_DOMAIN）
- `${CM_DOMAIN_UPLOAD}`：1 处（UPLOAD_URL）
- BI_URL：`bi-mp.${CM_DOMAIN_MP}`（三级子域扁平化，独立子域 bi-mp.mallcoo.cn）

实际 `.env.production` 内容已正确：4 处 ${CM_DOMAIN_MP} + IMAGE + M + UPLOAD。

## vite.config.ts 构建期使用

- `vite.config.ts:46`：`loadEnv(mode, process.cwd(), 'VUE_APP_')` 读取所有 `VUE_APP_*` 前缀变量
- `vite.config.ts:49`：`base: ${env.VUE_APP_BASE_URL}/a/userriskcontrol/`（构建期注入，CM_DOMAIN_MP 由 CI dotenv-expand 展开）
- `vite.config.ts:129`：`proxy ^/api target: env.VUE_APP_BASE_URL`（dev 独立，dev 用 .env.development 字面量）

## 验证

- `grep -rn 'VUE_APP_' src/`：仅 `config.ts` 内 `readEnv` 函数的字符串拼接 + `api_proxy.ts` 的 `VUE_APP_PACKAGE_ENV`（业务常量） ✓
- 3 个 view 文件已改用 `config.mpBase`/`config.biUrl` ✓
- `permission.ts` / `request.ts` / `request_auth.ts` / `auth.ts` / `img.ts` / `upload.ts` 原本就通过 `config.*` 访问 ✓

## 结论

userriskcontrol.a.mp 治理完成。修复了 prod 指向测试环境（`*-midend-t.mallcoo.net`）的严重 bug，替换为 `CM_DOMAIN_*` 引用。`config.ts` 重写为双源读取 + 派生模式。4 个源文件改动（config.ts + 3 个 view detail.vue）。
