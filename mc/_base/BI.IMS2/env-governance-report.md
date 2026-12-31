# ENV 治理报告

> 生成时间：2026-08-28（二轮修订）
> 项目：BI.IMS2（Vite + Vue 3 + TypeScript）
> 治理范围：`.env.development` / `.env.production`，以及 `src/utils/config.ts`
> 检查范围：所有 `.ts` / `.vue` 源码（排除 `node_modules`、`dist`）
> 映射依据：`/Users/litian.phil/mc/_base/.claude/skills/env-variable-governance/references/env_variable_mapping.md`（base 环境，customerId=57）
> 上一轮治理：2026-08-26（同值合并 + 域名替换 + 6.5 扁平化 + Vite define 展开）
> 本轮治理：在上一轮基础上应用同主域名变量合并 + 6.6 路径派生（斜杠 ≤3）

---

## 一、本轮治理决策摘要

| 议题 | 决策 | 执行结果 |
|------|---------|---------|
| 治理范围 | 固定规则：dev + prod | dev/prod 应用同主域名合并 + 路径派生；test 不动 |
| 域名替换形式 | 固定规则：prod 用 `${CM_DOMAIN_*}`，dev 用 `*-base.mallcoo.net` | 沿用上一轮，未改动 |
| **同主域名变量合并** | 9 个 `/a/<sub>` 短路径变量与 `VITE_local` 同主域名，删除 | `VITE_bi`/`bim`/`user`/`coupon`/`giftbag`/`mp3rdapi`/`incentive`/`ims_old` 8 个变量从 .env 删除，改由 `config.ts` 从 `config.local` 派生 |
| **路径派生**（斜杠 ≤3） | 8 个 `/a/<sub>` 变量斜杠均为 2，派生 | `config.ts` 中 `config.bi = ${local}/a/bi` 等派生 |
| **`VITE_m` 保留** | `m-base.mallcoo.net` 独立子域，非 `${CM_DOMAIN_MP}` | 保留 `VITE_m = https://${CM_DOMAIN_M}`（prod）/ `https://m-base.mallcoo.net`（dev） |
| BI 客户专属域名 | 保留原值 | `VITE_bi_shshkpmall` / `VITE_bi_parccentral` 保留 |
| vite.config.ts 展开 | 沿用上一轮 `.env.base` + `define` 机制 | 本轮未改动 |

---

## 二、同主域名变量合并说明

### 2.1 `.env.production` 合并前后对比

`.env.production` 变更前 9 个变量同主域名 `https://${CM_DOMAIN_MP}`：

| 变量 | 变更前值 | 斜杠数 | 变更后 |
|------|---------|:----:|---------|
| `VITE_local` | `https://${CM_DOMAIN_MP}` | 0 | **保留**（合并目标，主域名源） |
| `VITE_bi` | `https://${CM_DOMAIN_MP}/a/bi` | 2 | **删除**（派生 `config.local + /a/bi`） |
| `VITE_bim` | `https://${CM_DOMAIN_MP}/a/bim` | 2 | **删除**（派生 `config.local + /a/bim`） |
| `VITE_user` | `https://${CM_DOMAIN_MP}/a/user` | 2 | **删除**（派生 `config.local + /a/user`） |
| `VITE_coupon` | `https://${CM_DOMAIN_MP}/a/coupon` | 2 | **删除**（派生 `config.local + /a/coupon`） |
| `VITE_giftbag` | `https://${CM_DOMAIN_MP}/a/giftbag` | 2 | **删除**（派生 `config.local + /a/giftbag`） |
| `VITE_mp3rdapi` | `https://${CM_DOMAIN_MP}/a/3rdapi` | 2 | **删除**（派生 `config.local + /a/3rdapi`） |
| `VITE_incentive` | `https://${CM_DOMAIN_MP}/a/incentive` | 2 | **删除**（派生 `config.local + /a/incentive`） |
| `VITE_ims_old` | `https://${CM_DOMAIN_MP}/a/ims` | 2 | **删除**（派生 `config.local + /a/ims`） |

### 2.2 `VITE_m` 为何不合并

`VITE_m` 在 prod 中值为 `https://${CM_DOMAIN_M}`（映射表 `m-base.mallcoo.net`，独立于 `CM_DOMAIN_MP` 的 `mp-base.mallcoo.net`），主域名与 `VITE_local` 不同，**不参与合并**，保留为独立变量。

源码中 `config.m` 用法：
- `Medal/index.vue:90`：`${config.m}/a/medal/${mallID}/MissionList`
- `Reached/index.vue:87`：`${config.m}/a/incentive/${mallID}`
- `GiftBag/index.vue:173`：`${config.m}/a/giftbag/${mallID}/giftbag/index`
- `type_7.vue:282`、`Reached/index.vue:139`：类似用法

如合并到 `config.local`，`m-base.mallcoo.net` 和 `mp-base.mallcoo.net` 是不同子域，合并后链接指向错误。故 `VITE_m` 独立保留。

---

## 三、`.env.production` 变量使用情况总表

| 变量 | 引用形式 | 引用次数 | 治理动作 |
|------|---------|:--------:|---------|
| `VITE_local` | `config.local`（10+ 处含 `common.ts`、`Header.vue`、`permission.ts`、`request.ts`、`Msg/index.vue`、`testPluginOld`、`GroupBuy`、`Game`、`Medal`、`pushMessageTable`） | 10+ | 保留（合并目标 + 派生源） |
| `VITE_pic` | `config.pic`（`img.ts:14,24,26,28,30`） | 5 | 保留 |
| `VITE_cookie` | `config.cookie`（`auth.ts`、`common.ts`、`Header.vue`、`PageNotice.vue`） | 5+ | 保留（cookie 域，前导点） |
| `VITE_m` | `config.m`（`Medal`、`Reached`、`GiftBag`、`type_7` 等） | 4+ | 保留（独立子域 `m-base.mallcoo.net`） |
| `VITE_mpres` | `config.mpres`（`vite.config.ts:23`） | 1 | 保留（独立域名 `mpres-base.mallcoo.net`） |
| `VITE_bi_shshkpmall` | `config.bi_shshkpmall`（`common.ts:114`） | 1 | 保留（客户专属域名） |
| `VITE_bi_parccentral` | `config.bi_parccentral`（`common.ts:118`） | 1 | 保留（客户专属域名） |
| ⚠️ `VITE_bi` | `config.bi`（`common.ts:172`、`type_8.vue:100`） | 2 | **删除**（同主域名合并 + 路径派生） |
| ⚠️ `VITE_bim` | `config.bim`（`Header.vue:120`） | 1 | **删除**（同主域名合并 + 路径派生） |
| ⚠️ `VITE_user` | `config.user`（`errorCheck.vue:90,91`） | 2 | **删除**（同主域名合并 + 路径派生） |
| ⚠️ `VITE_coupon` | `config.coupon`（`Coupon/Dialog:35`） | 1 | **删除**（同主域名合并 + 路径派生） |
| ⚠️ `VITE_giftbag` | `config.giftbag`（`GiftBag/Dialog:129`） | 1 | **删除**（同主域名合并 + 路径派生） |
| ⚠️ `VITE_mp3rdapi` | `config.mp3rdapi`（`errorCheck.vue:89`） | 1 | **删除**（同主域名合并 + 路径派生） |
| ⚠️ `VITE_incentive` | `config.incentive`（`Reached/Dialog:188`） | 1 | **删除**（同主域名合并 + 路径派生） |
| ⚠️ `VITE_ims_old` | `config.ims_old`（`Header.vue:122`、`testPluginOld:101`） | 2 | **删除**（同主域名合并 + 路径派生） |

### 本轮删除变量清单

| 变量 | 删除原因 |
|------|---------|
| `VITE_bi` | 与 `VITE_local` 同主域名 `${CM_DOMAIN_MP}`，路径 `/a/bi` 斜杠 2，派生 |
| `VITE_bim` | 同上，路径 `/a/bim` 斜杠 2 |
| `VITE_user` | 同上，路径 `/a/user` 斜杠 2 |
| `VITE_coupon` | 同上，路径 `/a/coupon` 斜杠 2 |
| `VITE_giftbag` | 同上，路径 `/a/giftbag` 斜杠 2 |
| `VITE_mp3rdapi` | 同上，路径 `/a/3rdapi` 斜杠 2 |
| `VITE_incentive` | 同上，路径 `/a/incentive` 斜杠 2 |
| `VITE_ims_old` | 同上，路径 `/a/ims` 斜杠 2 |

---

## 四、变更前后对比

### `.env.production` 变更前（上一轮治理后）

```dotenv
# 站点
VITE_local = https://${CM_DOMAIN_MP}
VITE_pic = https://${CM_DOMAIN_IMAGE}
VITE_cookie = .${CM_DOMAIN_MP}

VITE_m = https://${CM_DOMAIN_M}
VITE_bi = https://${CM_DOMAIN_MP}/a/bi
VITE_bim = https://${CM_DOMAIN_MP}/a/bim
VITE_user = https://${CM_DOMAIN_MP}/a/user
VITE_coupon = https://${CM_DOMAIN_MP}/a/coupon
VITE_giftbag = https://${CM_DOMAIN_MP}/a/giftbag
VITE_mp3rdapi = https://${CM_DOMAIN_MP}/a/3rdapi
VITE_incentive = https://${CM_DOMAIN_MP}/a/incentive
VITE_mpres = https://${CM_DOMAIN_RES}
VITE_ims_old = https://${CM_DOMAIN_MP}/a/ims

# BI定制标签站点
VITE_bi_shshkpmall = https://bi.shshkpmall.com.cn
VITE_bi_parccentral = https://bi3.parccentral.com.cn:9020
```

### `.env.production` 变更后

```dotenv
# 站点
VITE_local = https://${CM_DOMAIN_MP}
VITE_pic = https://${CM_DOMAIN_IMAGE}
VITE_cookie = .${CM_DOMAIN_MP}
VITE_m = https://${CM_DOMAIN_M}
VITE_mpres = https://${CM_DOMAIN_RES}

# BI定制标签站点
VITE_bi_shshkpmall = https://bi.shshkpmall.com.cn
VITE_bi_parccentral = https://bi3.parccentral.com.cn:9020
```

### `.env.development` 变更后

```dotenv
# 站点
VITE_local = https://mp-base.mallcoo.net
VITE_pic = https://i1-base.mallcoo.net
VITE_cookie = .mp-base.mallcoo.net
VITE_m = https://m-base.mallcoo.net
VITE_mpres = https://mpres-base.mallcoo.net
```

### `src/utils/config.ts` 变更后

```ts
const config = {
  local: '',
  pic: '',
  cookie: '',
  m: '',
  mpres: '',
  bi_shshkpmall: '',
  bi_parccentral: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

// 路径派生：/a/<sub> 形式的短路径（斜杠 2）从 local 主域名拼接
config.bi = `${config.local}/a/bi`
config.bim = `${config.local}/a/bim`
config.user = `${config.local}/a/user`
config.coupon = `${config.local}/a/coupon`
config.giftbag = `${config.local}/a/giftbag`
config.mp3rdapi = `${config.local}/a/3rdapi`
config.incentive = `${config.local}/a/incentive`
config.ims_old = `${config.local}/a/ims`

config.appBase = '/a/ims'

export default config
```

> **说明：** `bi`/`bim`/`user`/`coupon`/`giftbag`/`mp3rdapi`/`incentive`/`ims_old` 8 个 key 从 `config` 初始对象中删除，改在 `for` 循环之后从 `config.local` 派生。源码中 `config.bi` 等使用点通过 JS 运行时属性赋值读到派生值，无需改动。

### `.env.test` 保持原样（未治理）

按固定规则「治理范围固定为 dev + prod」，`.env.test` 不动。`.env.test` 中 9 个 `/a/<sub>` 变量仍保留，与 dev/prod 不同步。

**注意：** `config.ts` 派生逻辑会覆盖 `import.meta.env.VITE_bi` 等读取。`.env.test` 中 `VITE_bi = https://mp-t.mallcoo.cn/a/bi`、`VITE_local = https://mp-t.mallcoo.cn`，派生后 `config.bi = https://mp-t.mallcoo.cn/a/bi`（与原值一致），test 构建不受影响。

### `vite.config.ts` 未改动

沿用上一轮 `.env.base` + `define` 展开机制（如已配置），否则部署侧需保证 `CM_DOMAIN_MP` / `CM_DOMAIN_IMAGE` / `CM_DOMAIN_RES` / `CM_DOMAIN_M` 在构建时被注入。

---

## 五、源码改动清单

### 1. `src/utils/config.ts`

- 删除 `bi`/`bim`/`user`/`coupon`/`giftbag`/`mp3rdapi`/`incentive`/`ims_old` 8 个 key 的初始声明
- 新增 8 行派生逻辑：从 `config.local` 拼接 `${config.local}/a/<sub>`
- `local`/`pic`/`cookie`/`m`/`mpres`/`bi_shshkpmall`/`bi_parccentral` 7 个 key 保留在初始对象中，由 `for` 循环读取 `import.meta.env`

### 2. 源码使用点（无需改动）

`config.bi`/`bim`/`user`/`coupon`/`giftbag`/`mp3rdapi`/`incentive`/`ims_old` 在以下文件中通过 `config.<key>` 引用，全部通过 `config.ts` 间接读到派生值，无需改动：

| 文件 | 引用 |
|------|------|
| `common.ts:172` | `config.bi` |
| `type_8.vue:100` | `config.bi` |
| `Header.vue:120` | `config.bim` |
| `Header.vue:122` | `config.ims_old` |
| `testPluginOld/index.vue:101` | `config.ims_old` |
| `errorCheck.vue:89` | `config.mp3rdapi` |
| `errorCheck.vue:90,91` | `config.user` |
| `Coupon/Dialog:35` | `config.coupon` |
| `GiftBag/Dialog:129` | `config.giftbag` |
| `Reached/Dialog:188` | `config.incentive` |

---

## 六、注意事项与待人工确认事项

### 6.1 Vite 默认不展开 `${VAR}`

沿用上一轮 `.env.base` + `vite.config.ts` `define` 展开机制。本轮新增 `CM_DOMAIN_M`（`m-base.mallcoo.net`），需在 `.env.base` 中补充该变量（如未配置）。

**验证方式：** `npm run dev` 后浏览器控制台输入 `import.meta.env.VITE_local`，应输出 `https://mp-base.mallcoo.net`；输入 `config.m`，应输出 `https://m-base.mallcoo.net`。

### 6.2 `.env.test` 未治理

`.env.test` 中 8 个 `/a/<sub>` 变量仍保留。由于 `config.ts` 派生逻辑会覆盖 `import.meta.env` 读取，test 构建时 `config.bi` 等会从 `config.local`（`mp-t.mallcoo.cn`）派生为 `https://mp-t.mallcoo.cn/a/bi`，与 `.env.test` 中原值一致，不影响构建。

### 6.3 `VITE_m` 独立保留

`VITE_m` 主域名 `m-base.mallcoo.net`（prod 用 `${CM_DOMAIN_M}`）与 `VITE_local` 主域名 `mp-base.mallcoo.net`（prod 用 `${CM_DOMAIN_MP}`）是不同子域，不参与合并。

**部署侧需注入 `CM_DOMAIN_M` 环境变量**（如未在 `.env.base` 中配置）。

### 6.4 同主域名合并后单点依赖

`VITE_local` 现在是 `config.bi`/`bim`/`user`/`coupon`/`giftbag`/`mp3rdapi`/`incentive`/`ims_old` 8 个派生变量的唯一主域名源。如 `VITE_local` 注入失败，8 个派生 URL 全部失效。部署侧需确保 `CM_DOMAIN_MP` 注入正确。

### 6.5 路径派生与 simulation 的冲突（无）

本项目无 `.env.simulation`，不存在 simulation 冲突问题。

### 6.6 devServer 代理目标仍是 `env.VITE_local`

`vite.config.ts:62` 中 `server.proxy` 的 target 仍是 `env.VITE_local`（dev 时为 `https://mp-base.mallcoo.net`）。dev 环境浏览器读到 `VITE_local = https://mp-base.mallcoo.net`（字面值），API 请求走代理到该域名。

**如 dev 联调不通（如 base 环境未部署 ims 服务），需把 `VITE_local` 改回 `mp-t.mallcoo.cn` 或同步调整 devServer 代理目标为测试环境。**

### 6.7 BI 客户专属域名保留

`VITE_bi_shshkpmall`（`https://bi.shshkpmall.com.cn`）和 `VITE_bi_parccentral`（`https://bi3.parccentral.com.cn:9020`）是 BI 定制标签的客户专属域名，不在 CM_DOMAIN 映射表中，保留原值。

### 6.8 `public/config/config.js` 的运行时注入

`src/utils/config.ts:20` 优先读 `window.MallcooAPi`，空对象时才回退到 `import.meta.env`。如需运行时动态切换环境，可在 `public/config/config.js` 中注入对应键值（如 `VITE_local`、`VITE_m` 等）。

**注意：** 派生的 8 个变量（`bi`/`bim`/`user` 等）无法通过 `window.MallcooAPi` 注入覆盖，派生逻辑在 `for` 循环之后强制覆盖。如需保留注入覆盖能力，删除 `config.ts` 中对应派生行即可。

### 6.9 映射表环境差异

`env_variable_mapping.md` 提供的是 base 环境值（customerId=57，`*-base.mallcoo.net`）。生产环境应使用对应 customerId 的 `CM_DOMAIN_MP` / `CM_DOMAIN_M` 等值。

---

## 七、执行步骤回顾

1. 盘点 3 个 `.env.*` 文件、`vite.config.ts`、`src/utils/config.ts`。
2. 搜索每个 `VITE_*` 变量在 `src/**/*.{ts,vue}` 中的 `config.<key>` 引用（通过 `config.ts:20` 动态读取 `VITE_<key>`）。
3. 识别 `config.ts:20` 集中读取模式 + `vite.config.ts:23,62` 直接读 `VITE_mpres` / `VITE_local` 两种引用方式。
4. 按 6.6 路径派生规则判断：8 个 `/a/<sub>` 变量斜杠均为 2，应派生；`VITE_m` 主域名不同（`m-base` vs `mp-base`），不合并。
5. 修改 `.env.production`：删除 8 个 `/a/<sub>` 变量，保留 `local`/`pic`/`cookie`/`m`/`mpres` + 客户专属域名。
6. 修改 `.env.development`：同 production 结构，域名用 `*-base.mallcoo.net` 字面值。
7. 修改 `src/utils/config.ts`：`bi`/`bim`/`user`/`coupon`/`giftbag`/`mp3rdapi`/`incentive`/`ims_old` 8 个 key 从初始对象删除，改在 `for` 循环后从 `config.local` 派生。
8. `.env.test` 按固定规则保持原样。
9. 核验：源码中 `config.*` 使用点全部通过 `config.ts` 间接读到正确值。
10. 生成本报告。
