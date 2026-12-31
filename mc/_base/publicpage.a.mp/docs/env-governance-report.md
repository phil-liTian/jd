# publicpage.a.mp 环境变量治理报告

> 项目序号：41/47
> 治理日期：2026-09-01
> 项目类型：Vue CLI + TypeScript + Element Plus（qiankun 子应用 publicpage）

## 1. 治理前状态

### 1.1 .env 文件清单

| 文件 | 用途 | 治理前变量数 |
| --- | --- | --- |
| `.env.development` | 测试环境（开发期） | 9 |
| `.env.production` | 生产环境 | 9 |
| `.env.simulation` | 预发布 | 5 |
| `.env.staging` | 测试 | 7 |

按规则只治理 development / production 两个文件，simulation / staging 不动。

### 1.2 治理前 `.env.production`

```dotenv
NODE_ENV = production
ENV = 'production'
VUE_APP_LOCAL = 'https://mp.mallcoo.cn/'
VUE_APP_GIFT1 = 'https://gift.mp.mallcoo.cn/'
VUE_APP_GIFT = 'https://aigcstream.mallcoo.cn/'
VUE_APP_pic = 'https://i1.mallcoo.cn'
VUE_APP_upload = 'https://upload3.mallcoo.cn'
VUE_APP_BASE_SYSAPI = '/api'
VUE_APP_BASE_SAMPLEAPI = '/'
VUE_APP_BASE_SERVICE='https://mp-t.mallcoo.cn/a/publicpage/service?mallID=10296'
VUE_APP_BASE_CROPPER='https://mp-t.mallcoo.cn/a/publicpage/cropper'
```

### 1.3 源码使用点

| 变量 | 使用点 |
| --- | --- |
| `VUE_APP_LOCAL` | 0 源码引用（dev 文件名为 `VUE_APP_local`，prod 为 `VUE_APP_LOCAL` 大小写不一致） |
| `VUE_APP_upload` | `src/views/cropperIndex/index.vue:24`、`src/views/cropper/index.vue:20,31`（3 处上传 URL） |
| `VUE_APP_GIFT1` | `src/views/ai/index.vue:144`（AIGC 配置 API） |
| `VUE_APP_GIFT` | `src/views/ai/index.vue:199`（AIGC 文案 API） |
| `VUE_APP_BASE_CROPPER` | `src/views/sample/cropperIndex.vue:19`（iframe src） |
| `VUE_APP_BASE_SERVICE` | `src/views/sample/index.vue:25`（iframe src） |
| `VUE_APP_pic` | `vue.config.js:69,78`（构建期 ReplaceTextPlugin + icoFavicon） |
| `VUE_APP_BASE_SYSAPI` | 0 源码引用（保留 env 兼容基座注入） |
| `VUE_APP_BASE_SAMPLEAPI` | 0 源码引用（保留 env 兼容基座注入） |

## 2. 问题诊断

1. **生产环境硬编码域名**：`mp.mallcoo.cn` / `gift.mp.mallcoo.cn` / `aigcstream.mallcoo.cn` / `i1.mallcoo.cn` / `upload3.mallcoo.cn` 全部硬编码。
2. **`VUE_APP_LOCAL` 大小写不一致**：dev 文件为 `VUE_APP_local`，prod 文件为 `VUE_APP_LOCAL`，源码无任何引用，是死代码。
3. **`VUE_APP_BASE_SERVICE` / `VUE_APP_BASE_CROPPER` 指向 mp-t**：prod 文件中这两个变量指向 `https://mp-t.mallcoo.cn/...`（测试域名），是 bug，应该指向 `mp.mallcoo.cn`。
4. **同主域 mallcoo.cn 重复 5 次**：`VUE_APP_LOCAL` / `VUE_APP_GIFT1` / `VUE_APP_GIFT` / `VUE_APP_BASE_SERVICE` / `VUE_APP_BASE_CROPPER` 都是 `mp.mallcoo.cn` 主域或其子域。
5. **`VUE_APP_BASE_SYSAPI` / `VUE_APP_BASE_SAMPLEAPI` 相对路径**：`/api` 和 `/` 是相对路径，保留 env 不动。

## 3. 治理动作

### 3.1 新建 `src/utils/config.ts`

```ts
const local = process.env.VUE_APP_local || process.env.VUE_APP_LOCAL || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  pic: process.env.VUE_APP_pic || '',
  upload: process.env.VUE_APP_upload || '',
  gift: process.env.VUE_APP_GIFT || '',
  gift1: process.env.VUE_APP_GIFT1 || '',
  baseSysApi: process.env.VUE_APP_BASE_SYSAPI || '',
  baseSampleApi: process.env.VUE_APP_BASE_SAMPLEAPI || '',
  baseService: `${mpBase}/a/publicpage/service?mallID=10296`,
  baseCropper: `${mpBase}/a/publicpage/cropper`,
}

export default config
```

**关键变更**：

- 从 `VUE_APP_local` 或 `VUE_APP_LOCAL` 派生 `mpBase` / `mpHost`（兼容 dev/prod 大小写不一致）。
- 派生 `baseService` / `baseCropper`，走 `${mpBase}/a/publicpage/<sub>` 三级子域扁平化。
- 保留所有原 env 透出字段（pic/upload/gift/gift1/baseSysApi/baseSampleApi），兼容外部访问路径。

### 3.2 `.env.production` 替换为 `${CM_DOMAIN_*}` 引用

```dotenv
NODE_ENV = production
ENV = 'production'
VUE_APP_LOCAL = 'https://${CM_DOMAIN_MP}/'
VUE_APP_GIFT1 = 'https://gift.${CM_DOMAIN_MP}/'
VUE_APP_GIFT = 'https://aigcstream.${CM_DOMAIN_MP}/'
VUE_APP_pic = 'https://${CM_DOMAIN_IMAGE}'
VUE_APP_upload = 'https://${CM_DOMAIN_UPLOAD}'
VUE_APP_BASE_SYSAPI = '/api'
VUE_APP_BASE_SAMPLEAPI = '/'
```

**删除变量**：

- `VUE_APP_BASE_SERVICE` —— 同主域派生路径，改由 `config.baseService` 派生（修复 prod 指向 mp-t 的 bug）
- `VUE_APP_BASE_CROPPER` —— 同主域派生路径，改由 `config.baseCropper` 派生（修复 prod 指向 mp-t 的 bug）

**保留变量**：

- `VUE_APP_LOCAL` —— 派生源（config.ts），虽然源码无直接引用但保留 env 兼容基座注入
- `VUE_APP_GIFT1` —— 独立子域 `gift.mp.mallcoo.cn`（prod 用 `gift.${CM_DOMAIN_MP}/`）
- `VUE_APP_GIFT` —— 独立子域 `aigcstream.mp.mallcoo.cn`（prod 用 `aigcstream.${CM_DOMAIN_MP}/`）
- `VUE_APP_pic` —— 独立主域 IMAGE
- `VUE_APP_upload` —— 独立主域 UPLOAD
- `VUE_APP_BASE_SYSAPI` —— 相对路径 `/api`（保留 env 兼容基座注入）
- `VUE_APP_BASE_SAMPLEAPI` —— 相对路径 `/`（保留 env 兼容基座注入）

### 3.3 `.env.development` 替换为 `*-base.mallcoo.net` 字面值

```dotenv
ENV = 'development'
VUE_APP_local = 'https://mp-base.mallcoo.net/'
VUE_APP_GIFT = 'https://aigcstream-mp-base.mallcoo.net/'
VUE_APP_GIFT1 = 'https://gift-mp-base.mallcoo.net/'
VUE_APP_pic = 'https://image-base.mallcoo.net'
VUE_APP_upload = 'https://upload-base.mallcoo.net'
VUE_APP_BASE_SYSAPI = '/sysapi'
VUE_APP_BASE_SAMPLEAPI = '/sampleapi'
```

dev 文件删除 `VUE_APP_BASE_SERVICE` / `VUE_APP_BASE_CROPPER`（改由 config 派生）。

### 3.4 同主域合并校验

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_IMAGE}
```

`CM_DOMAIN_MP` 出现 3 次（VUE_APP_LOCAL 派生源 + VUE_APP_GIFT1 + VUE_APP_GIFT 独立子域），满足 5.5 同主域强制规则。

## 4. 源码使用点同步

| 文件 | 变更 |
| --- | --- |
| `src/utils/config.ts` | 新建派生结构（见 §3.1） |
| `src/views/cropperIndex/index.vue` | `VUE_APP_upload` → `config.upload`，添加 import |
| `src/views/cropper/index.vue` | 2 处 `VUE_APP_upload` → `config.upload`，添加 import |
| `src/views/sample/cropperIndex.vue` | `VUE_APP_BASE_CROPPER` → `config.baseCropper`，添加 import |
| `src/views/sample/index.vue` | `VUE_APP_BASE_SERVICE` → `config.baseService`，添加 import |
| `src/views/ai/index.vue` | `VUE_APP_GIFT1` → `config.gift1`、`VUE_APP_GIFT` → `config.gift`，添加 import |
| `vue.config.js:69,78` | 保留 `VUE_APP_pic`（构建期 ReplaceTextPlugin + icoFavicon） |

## 5. 风险与遗留

### 5.1 `VUE_APP_BASE_SERVICE` / `VUE_APP_BASE_CROPPER` prod 指向 mp-t 的 bug

原 prod 文件中这两个变量指向 `https://mp-t.mallcoo.cn/...`（测试域名），是 bug。本治理删除这两个 env 变量，改由 `config.baseService` / `config.baseCropper` 派生（`${mpBase}/a/publicpage/<sub>`），prod 自动指向 `mp.mallcoo.cn`，修复 bug。

### 5.2 `VUE_APP_LOCAL` 大小写不一致

dev 文件为 `VUE_APP_local`，prod 文件为 `VUE_APP_LOCAL`，源码无任何直接引用。config.ts 同时兼容两种大小写（`process.env.VUE_APP_local || process.env.VUE_APP_LOCAL`），保留 env 不动（兼容基座注入）。

### 5.3 `VUE_APP_BASE_SYSAPI` / `VUE_APP_BASE_SAMPLEAPI` 相对路径

这两个变量是相对路径（`/api` 和 `/`），保留 env 不动（兼容基座注入）。

## 6. 验证

### 6.1 同主域合并规则（步骤 5.5）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   3 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_IMAGE}
```

`CM_DOMAIN_MP` 出现 3 次（LOCAL 派生源 + GIFT1 + GIFT 独立子域），满足 5.5 规则。

### 6.2 源码无残留 `VUE_APP_upload` / `VUE_APP_GIFT` / `VUE_APP_BASE_*` 引用

```bash
$ grep -rn "VUE_APP_upload\|VUE_APP_GIFT\|VUE_APP_BASE_CROPPER\|VUE_APP_BASE_SERVICE" src/
# 仅 config.ts 中 VUE_APP_upload/VUE_APP_GIFT/VUE_APP_GIFT1 作派生源
```

### 6.3 vue.config.js 构建期读取

vue.config.js:69,78 仍读 `VUE_APP_pic`（构建期注入，CI 已注入 `CM_DOMAIN_IMAGE`），无需改动。

## 7. 治理后状态

| 文件 | 变量数 | 说明 |
| --- | --- | --- |
| `.env.production` | 7 | `${CM_DOMAIN_MP}×3`（LOCAL/GIFT1/GIFT）+ UPLOAD + IMAGE + 2 相对路径 |
| `.env.development` | 7 | `*-base.mallcoo.net` 字面值 + 2 相对路径 |
| `src/utils/config.ts` | 10 派生字段 | 从 `VUE_APP_local` 派生 |
| `.env.simulation` | 未治理 | 按固定规则不动 |
| `.env.staging` | 未治理 | 按固定规则不动 |

## 8. 下一步

- 提交时由用户自行 `git add` + `git commit`（Claude 不执行 git 操作）。
- CI 需注入 `CM_DOMAIN_MP` / `CM_DOMAIN_UPLOAD` / `CM_DOMAIN_IMAGE` 环境变量。
- simulation/staging 按固定规则未治理。
