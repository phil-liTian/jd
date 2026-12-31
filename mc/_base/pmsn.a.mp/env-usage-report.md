# .env.production 变量使用情况报告

> 生成时间：2026-08-31
> 检查范围：所有 .js / .ts / .vue 文件（排除 node_modules、dist）
> 项目：pmsn.a.mp

## .env.production 变量使用情况

| 变量 | 引用次数 | 涉及文件数 |
|------|:--------:|:---------:|
| `NODE_ENV` | — (Vue CLI 内置) | — |
| `VUE_APP_ROOT` | 11 | 7 |
| `VUE_APP_AUTHAPI` | 1 | 1 |
| `VUE_APP_AUTHAPI_MOBI` | 1 | 1 |
| `VUE_APP_PMSNAPI` | 1 | 1 |
| `VUE_APP_MPAPI` | 1 | 1 |
| `VUE_APP_PMSAPI` | 1 | 1 |
| `VUE_APP_UPLOAD_API` | 1 | 1 |
| `VUE_APP_PIC_ROOT` | 5 | 3 |
| `VUE_APP_LOGIN` | 5 | 5 |
| `VUE_APP_COOKIE_DOMAIN` | 2 | 2 |
| `VUE_APP_BASE_GO_URL` | **0 — 未使用** | — |
| `VUE_APP_bi` | 1 | 1 |
| `VUE_APP_MPRES_PATH` | 1 (vue.config.js) | 1 |
| ⚠️ `VUE_APP_MALL_PLUGIN_URL` | **0 — 未使用** | — |

## 已删除变量

| 变量 | 文件 | 删除原因 |
|------|------|---------|
| `VUE_APP_MALL_PLUGIN_URL` | `.env.production` / `.env.staging` / `.env.simulation` / `.env.development` | src 中 0 引用，未接入功能 |
| `VUE_APP_BASE_GO_URL` | 同上 | src 中 0 引用，未接入功能 |

## 各文件引用分布

### VUE_APP_ROOT（11 处，7 文件）

- `src/main.js:27,29,30,31,33`
- `src/views/account/batch.vue:270`
- `src/views/account/shopUserList.vue:332,428`
- `src/views/account/list.vue:342,445`
- `src/views/auth/index.vue:42,65`
- `src/components/mp-layout/laycomponent/components/Navbar.vue:272`
- `vue.config.js:62`（devServer proxy）

### VUE_APP_PIC_ROOT（5 处，3 文件）

- `src/main.js:32`
- `src/utils/img.js:12,17,32`
- `vue.config.js:121`

### VUE_APP_LOGIN（5 处，5 文件）

- `src/utils/request_fn.js:59`
- `src/utils/request_mp.js:56`
- `src/utils/request_bi.js:65`
- `src/utils/request_pms.js:56`
- `src/utils/request_auth.js:64`
- `src/permission.js:66,79`

### VUE_APP_COOKIE_DOMAIN（2 处，2 文件）

- `src/utils/auth.js:14`
- `src/components/mp-layout/utils/auth.js:14`

### VUE_APP_AUTHAPI_MOBI（1 处）

- `src/views/auth/index.vue:24`

## 域名替换策略

本项目所有 env 值原使用 **shenyejituan.com / grandjoy.com / cmsk1979.com** 客户专属域名，经用户确认对应关系：

- `mem-mp-uat.shenyejituan.com` / `mp-crm.grandjoy.com` → `CM_DOMAIN_MP`（管理后台入口，大项目定制域名也走 MP）
- `bmp-mem-m-uat.shenyekeji.com` / `bmp-mp-crm.joycity.mobi` → `CM_DOMAIN_M`（小程序域名，AUTHAPI_MOBI 用）
- `mem-upload3-uat.shenyekeji.com` / `upload3-bms.cmsk1979.com` → `CM_DOMAIN_UPLOAD`
- `mem-i1-uat.shenyekeji.com` / `i1-bms.cmsk1979.com` → `CM_DOMAIN_IMAGE`
- `mem-mpres-uat.shenyejituan.com` / `mpres-bms.cmsk1979.com` → `CM_DOMAIN_RES`
- `bim-mem-mp-uat.shenyejituan.com` / `bim-mp-crm.grandjoy.com` → `CM_DOMAIN_BMP`（bi 后台）

**已执行替换**：

- `.env.production` / `.env.staging` / `.env.simulation`：替换为 `${CM_DOMAIN_*}` 引用形式（CI/k8s 注入）
- `.env.development`：替换为 `*-base.mallcoo.net` 字面值（本地构建无 CI 注入，用 base 环境字面值直连）

## 保留变量说明

- `NODE_ENV`：Vue CLI 内置
- `VUE_APP_*_PROXY`（仅 dev）：devServer 代理 target
- `VUE_APP_bi`：变量名小写不规范，但已沿用，保持不动避免破坏引用
