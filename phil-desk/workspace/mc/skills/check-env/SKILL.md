---
name: check-env
description: Use when you need to audit .env.production variable usage — find which variables are actually referenced in source code, generate a usage report, clean up unused variables, and replace hardcoded domain values with CM_DOMAIN_* variable references.
---

# check-env

检查 `.env.production` 中所有变量是否在项目源码中实际被使用，生成汇总报告，删除未使用的变量，并将硬编码域名替换为 `${CM_DOMAIN_*}` 变量引用。

## 步骤

### 1. 读取变量列表

读取 `.env.production`，提取所有 `KEY=value` 形式的变量名（忽略注释行和空行）。

### 2. 搜索使用情况

对每个变量名，在 `.js` / `.ts` / `.vue` 文件中搜索 `process.env.VARIABLE_NAME`，排除 `node_modules` 和 `dist`：

```bash
grep -r "process\.env\.VARIABLE_NAME" . \
  --include="*.js" --include="*.ts" --include="*.vue" \
  --exclude-dir=node_modules --exclude-dir=dist
```

统计每个变量的：
- **引用次数**（总匹配行数）
- **涉及文件数**（去重后的文件数）

### 3. 生成报告

将结果写入项目根目录 `env-usage-report.md`，格式为单张汇总表，未使用的变量用 ⚠️ 标注：

```markdown
# .env.production 变量使用情况报告

> 生成时间：YYYY-MM-DD
> 检查范围：所有 .js / .ts / .vue 文件（排除 node_modules、dist）

| 变量 | 引用次数 | 涉及文件数 |
|------|:--------:|:---------:|
| `VAR_A` | 6 | 3 |
| ⚠️ `VAR_B` | **0 — 未使用** | — |
```

### 4. 删除未使用变量

对每个引用次数为 0 的变量，在 `.env.production` 中删除：
- 变量行本身
- 紧邻其上方的注释行（`//` 或 `#` 开头）

编辑完成后无需重新生成报告，表格中 ⚠️ 行已说明清楚。

### 5. 替换硬编码域名为 CM_DOMAIN_* 变量

当提供了 CM_DOMAIN 域名映射表（JSON 格式）时，将 `.env.production` 中各变量值里的硬编码域名替换为 `${CM_DOMAIN_*}` 引用。dotenv-expand 会在运行时展开这些引用。

**按照以下映射表替换，自行推断：**

| CM_DOMAIN 变量 | 对应域名 |
|---------------|---------|
| `CM_DOMAIN_M` | `m-midend-t.mallcoo.net` |
| `CM_DOMAIN_MP` | `mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_IMAGE` | `i1-midend-t.mallcoo.net` |
| `CM_DOMAIN_VIDEO` | `v1-midend-t.mallcoo.net` |
| `CM_DOMAIN_OSS` | `oss-midend-t.mallcoo.net` |
| `CM_DOMAIN_RES` | `mpres-midend-t.mallcoo.net` |
| `CM_DOMAIN_UPLOAD` | `upload3-midend-t.mallcoo.net` |
| `CM_DOMAIN_OPENAPI` | `openapi-midend-t.mallcoo.net` |
| `CM_DOMAIN_CALLBACK_OPENAPI` | `openapi20-midend-t.mallcoo.net` |
| `CM_DOMAIN_BIMP` | `bi-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_CATCOUPONMP` | `catcoupon-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_COUPONMP` | `coupon-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_INCENTIVEMP` | `incentive-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_PAYMP` | `pay-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_SHOPPINGMP` | `shopping-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_TRANSFERMP` | `transfer-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_TUANMP` | `tuan-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_USERMP` | `user-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_VIPMP` | `vip-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_APOLLO` | `apollo-midend-t.mallcoo.net` |
| `CM_DOMAIN_BIOPENAPI` | `biopenapi.service-midend-t.mallcoo.net` |
| `CM_DOMAIN_ALARM` | `monitor-alarm-midend-t.mallcoo.net` |
| `CM_DOMAIN_TSP` | `monitor-tsp-midend-t.mallcoo.net` |
| `CM_DOMAIN_TELEPATHY` | `telepathy-midend-t.mallcoo.net` |
| `CM_DOMAIN_TRACING` | `tracing-midend-t.mallcoo.net` |
| `CM_DOMAIN_HUIAPI` | `huiapi-midend-t.mallcoo.net` |
| `CM_DOMAIN_TUANAPI` | `tuanapi-midend-t.mallcoo.net` |
| `CM_DOMAIN_LITEAPPMP` | `liteapp-mp-midend-t.mallcoo.net` |
| `CM_DOMAIN_INVITEMP` | `invite-mp-midend-t.mallcoo.net` |

**规则：**
- 只替换域名部分，路径保持不变
- 优先做精确匹配；找不到精确对应时，根据域名语义从映射表中推断最近的变量，并在替换后告知用户哪些是推断结果、需要确认
- 语义推断参考：域名含 `i1`/图片 → `CM_DOMAIN_IMAGE`；含 `res`/静态资源 → `CM_DOMAIN_RES`；含 `upload` → `CM_DOMAIN_UPLOAD`；含 `bi` → `CM_DOMAIN_BIMP`；含 `coupon` → `CM_DOMAIN_COUPONMP`；主服务/其他 MP 路径 → `CM_DOMAIN_MP`

**替换示例**：

```dotenv
# 替换前
VUE_APP_ROOT = 'https://mem-mp-uat.shenyejituan.com/'
VUE_APP_PIC_ROOT = 'https://mem-i1-uat.shenyekeji.com'

# 替换后
VUE_APP_ROOT = 'https://${CM_DOMAIN_MP}/'
VUE_APP_PIC_ROOT = 'https://${CM_DOMAIN_IMAGE}'
```

## 注意事项

- `NODE_ENV` 是 Vue CLI 内置变量，即使搜索结果少也属正常，不应删除。
- `VUE_APP_*_PROXY` 类变量通常仅在 `vue.config.js` 的 devServer proxy 中使用，搜不到 `process.env` 引用属正常，**不要删除**。
- 只删除确认 0 引用且无特殊用途的变量。
- 域名替换需要项目支持 dotenv-expand（Vue CLI 默认支持），纯 dotenv 不会展开 `${VAR}` 语法。
