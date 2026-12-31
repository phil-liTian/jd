# skynet.a.mp 环境变量治理报告

## 项目信息
- 项目名：skynet.a.mp
- 项目路径：`/Users/litian.phil/mc/_base/skynet.a.mp`
- 批次序号：36/47（之前已治理 35 个，本项目为第 36 个）
- 治理时间：2026-09-02（2026-09-04 修正）
- 租户类型：Panasonic 租户，走标准 `CM_DOMAIN_MP` 体系（与 analysis.a.mp 对齐）

## 环境文件
- `.env.development`：已治理（域名替换为 `mp-base.mallcoo.net` 标准域名，三级子域扁平化，保留 `/skynetapi` dev 代理路径）
- `.env.production`：已治理（`mp.intra.panasonic.cn` → `${CM_DOMAIN_MP}` 占位符）
- `.env.test`：按固定规则未治理

## 修正说明（2026-09-04）

原治理报告将 `mp.intra.panasonic.cn` 判定为"Panasonic 独立租户域名，无 CM_DOMAIN 映射"，保留字面量。经交叉验证：
- **analysis.a.mp**（同为 Panasonic 租户，`localMode=panasonic`）的 `.env.production` 已正确将 `mp.intra.panasonic.cn` 替换为 `${CM_DOMAIN_MP}`
- **console.a.mp** 的治理报告中 `passport.mp.intra.panasonic.cn` → `${mpBase}/a/passport` 扁平化
- skynet.a.mp `.env.test` 使用 `mp-cdp-t.mallcoo.cn`（标准 mallcoo 测试域名），证明走标准 CM_DOMAIN 体系
- skynet.a.mp `.env.development` 使用 `passport.mp-t.mallcoo.cn`（标准 mallcoo 三级子域）

结论：Panasonic 租户域名 `mp.intra.panasonic.cn` 等同于 `CM_DOMAIN_MP`，应替换为占位符。

## 域名映射

| 变量 | Prod 值 | CM_DOMAIN 映射 |
|---|---|---|
| `VUE_APP_config_domain` | `.${CM_DOMAIN_MP}` | CM_DOMAIN_MP |
| `VUE_APP_config_baseApi` | `//${CM_DOMAIN_MP}/api/skynet` | CM_DOMAIN_MP |
| `VUE_APP_config_loginUrl` | `http://${CM_DOMAIN_MP}/a/passport/login` | CM_DOMAIN_MP |
| `VUE_APP_config_changePwd` | `http://${CM_DOMAIN_MP}/a/pmsn/account/editpwd` | CM_DOMAIN_MP |

## 保留双源读取模式
原 `config.ts` 已使用 `window.MallcooApi` + `process.env` 双源读取模式。本次治理保留此模式，仅重构为 `readEnv` 函数形式，并新增 `mpBase`/`mpHost` 派生（从 `baseApi` 反推主域）。

## baseApi 反推 mpBase
`VUE_APP_config_baseApi` 形如 `//${CM_DOMAIN_MP}/api/skynet`，通过 `deriveMpBase` 去掉路径段得到 `https://${CM_DOMAIN_MP}`。dev 环境 `baseApi = /skynetapi`（相对路径），反推结果为空字符串，此时 `baseLogin`/`accountEditpwd` 回落到 env 显式声明的值。

## dev 环境处理
- `VUE_APP_config_domain`：`.mp-base.mallcoo.net`（标准基准域名）
- `VUE_APP_config_baseApi`：`/skynetapi`（dev 代理路径，保留）
- `VUE_APP_config_loginUrl`：`https://mp-base.mallcoo.net/a/passport/login`（三级子域 `passport.mp-t` 扁平化）
- `VUE_APP_config_changePwd`：`https://mp-base.mallcoo.net/a/pmsn/account/editpwd`（三级子域 `pmsn.mp` 扁平化）

## 修改的源文件

仅重写 `src/utils/config.ts`（首次治理已完成）。其他源文件（`auth.ts` / `request.ts` / `permission.ts` / `HeadComponent.vue`）原本就通过 `BI_config.*` / `env_config.*` 访问 config，无需改动。

## vue.config.js 构建

- `vue.config.js:24`：`options[0].pPath = process.env.VUE_APP_MPRES_PATH`
- `public/index.html:16`：`pPath` 引用已被注释掉
- 因此 `VUE_APP_MPRES_PATH` 为 0 引用死代码，`.env.*` 均未声明此变量，无需处理

## 验证

- `grep -rn 'VUE_APP_' src/`：仅 `config.ts` 内 `readEnv` 函数的字符串拼接，无直接 `process.env.VUE_APP_*` 引用 ✓
- `config.ts` 双源读取模式保留 ✓
- prod 域名全部替换为 `${CM_DOMAIN_MP}` 占位符 ✓
- dev 域名全部替换为 `mp-base.mallcoo.net` 标准域名 ✓