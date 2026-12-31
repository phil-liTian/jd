# 微前端集成与启动机制 Guide

> 领域：微前端集成与启动（Module Federation / 基座联调 / mp-layout WC 注入 / 环境变量 / 构建命令）
> 生成方式：doc-init 深写横向机制 Guide · 基线提交 f5932aa · 2026-09-04

---

## 1. 文档定位

本文档覆盖 crm.client（子应用名 `clyconfig`，部署 `/a/clyconfig`，挂 `paascrm.mallcoo.cn` 基座）作为微前端**子应用**侧的集成与启动机制：Module Federation 配置、MF 与 Vite 的冲突修复、public path 修复、远程模块加载适配、mp-layout Web Component 预注册、布局与导航接线、环境变量体系、启动与构建命令。

**不在本文范围**（另有归属）：

- 请求封装、登录鉴权、`{m,e,d:{bizCode}}` 响应契约 → `REQUEST_AUTH_GUIDE.md`
- 通用业务组件（JDForm/JDTable 等基座远程组件的 props/事件用法）→ `COMMON_COMPONENTS_GUIDE.md` 及 `.codebuddy/skills/mf-skill/`（见下）

**既有文档吸收声明**：`.codebuddy/skills/mf-skill/`（SKILL.md + reference/JDForm.md、JDHttp.md、JDProjectSelector.md、JDTable.md）已完整覆盖「基座远程组件怎么用」（暴露模块清单、JDProjectSelector 性能特性、MF 架构最佳实践），本文**不重复**其内容，仅在「领域引用」与相关章节导航引用。本文补充的是它未覆盖的**本仓侧机制**：MF 配置细节、optimizeDeps 冲突修复、public path 运行时补丁、mp-layout WC 注入链路、环境变量矩阵、启动/构建命令差异。

---

## 2. 机制定位（微前端拓扑）

```mermaid
graph TB
    subgraph 浏览器
        subgraph 本子应用["clyconfig（本仓，/a/clyconfig）"]
            MAIN["main.ts<br/>安装 publicPath 补丁"]
            BOOT["bootstrap.ts<br/>先拉 base/pinia 再起 app"]
            APP["App.vue<br/>挂 LocalLayout(同源适配层)"]
            MAIN -->|动态 import<br/>MF 异步边界| BOOT --> APP
        end
        subgraph MF远程["MF remotes（module-federation.config.ts）"]
            BASE["base<br/>/a/mf/mf-manifest.json"]
            LEGACY["remoteApp (legacy)<br/>/a/base/js/remoteEntry.js"]
        end
        BOOT -->|"import('base/pinia')"| BASE
        BOOT -.->|"shims 声明，按需"| LEGACY
    end
    subgraph 基座侧["paascrm.mallcoo.cn 基座"]
        MFMANIFEST["/a/mf/mf-manifest.json"]
        BASEJS["/a/base/js/remoteEntry.js (legacy)"]
        MPRES["/api/mpres/manifest<br/>mp-layout WC 清单"]
    end
    BASE --- MFMANIFEST
    LEGACY --- BASEJS
    subgraph WC["<mp-layout> Web Component"]
        ENSURE["ensure-mp-layout.ts<br/>拉清单→注样式/脚本→whenDefined 兜底"]
    end
    MPRES --> ENSURE
    ENSURE --> APP
```

要点：

- **子应用自己就是宿主（host）**：`base` 与 `remoteApp` 都是本应用消费的 remote；本应用不 exposes 任何模块给基座，页面由基座按部署路径 `/a/clyconfig` 整页加载。
- **双 remote 并存**：`base`（新 MF manifest 格式）承担布局/pinia 共享；`remoteApp`（legacy webpack remoteEntry）承载 JDTable/JDForm 等老远程组件（`.codebuddy/skills/mf-skill/SKILL.md` 暴露模块清单）。
- **`base/Layout` 被本仓同源适配层替换**：`src/remote-modules/base/Layout.ts` 直接 re-export `LocalLayout.vue`，实际不消费远程 Layout（原因见 §4 使用约束）。

---

## 3. 核心入口

| 场景 | 入口 | 代码/配置 | 说明 |
|---|---|---|---|
| MF 配置总入口 | 改 remotes/shared/runtimePlugins | `module-federation.config.ts` · `createClyconfigFederationConfig` | name=clyconfig；remotes: base + remoteApp(legacy)；shared: vue/vue-router/pinia singleton；shareStrategy=loaded-first；runtimePlugins 挂 public path 修复；dts.consumeTypes |
| MF↔Vite 冲突修复 | 排查 dev 页面卡死/双 Vue 实例 | `vite.config.ts` · `stripMfSharedFromOptimizeDeps` | MF vite 插件会把 shared 推进 optimizeDeps.include，预构建出第二份 vue；此插件在 config 与 configResolved 两阶段把 `vue/vue-router/pinia` 从 include 剔除并加入 exclude |
| public path 运行时修复 | 远程 chunk 404 / 资源打到 localhost:5173 | `src/mf-fix-public-path.ts` · `fixBaseManifestPublicPath` / `installBadPublicPathRewrite` | 双层修复：①拦截 mf-manifest 响应改写 `metaData.publicPath`；②monkey-patch HTMLLinkElement/HTMLScriptElement 的 href/src setter 与 `Element.setAttribute`，把 `http://localhost:5173/` 等坏前缀重写为 `{origin}/a/mf/`。例外：`localhost:5173/index.js` 是 mp-layout WC 的 base_component 入口，不改写；本地联调（VITE_MF_BASE_REMOTE 含 localhost/127.0.0.1）整体跳过 |
| 远程模块类型声明 | import 'base/xxx' 类型报错 | `src/remote-modules/base/shims.d.ts` | fallback 声明 `base/Layout`、`base/pinia`、`remoteApp/JDProjectSelector`；优先用 dts.consumeTypes 自动生成的 `./@mf-types` |
| 远程模块取值 | import 远程模块拿到 pending Promise/多层 default | `src/remote-modules/base/load-remote.ts` · `loadRemoteDefault` | MF vite 远程模块 load 完成前通过 proxy 抛 pending Promise，此工具捕获 thenable 并循环解包 default（最多 8 层） |
| 远程 Layout 适配 | 改布局外壳/菜单跳转 | `src/remote-modules/base/LocalLayout.vue` · `BaseLayout` 组件 | 与 MF3/base Layout.vue 同源、在宿主 bundle 内渲染 `<mp-layout>` 的适配层；监听 `submenu-click` CustomEvent，`toRouterLocation` 把菜单 url 转 vue-router location |
| 菜单 url→路由 | 子菜单点击不跳转排查 | `src/remote-modules/base/menu-nav.ts` · `toRouterLocation` | 按 `menuIdentify` 前缀裁剪 url 为路由 path+query，对齐 MF3/base 行为 |
| mp-layout WC 注入 | 布局加载中卡住 / ready 永远 false | `src/utils/ensure-mp-layout.ts` · `ensureMpLayoutReady` | 拉取 VITE_MPRES_MANIFEST 清单 → 注入 styles/headScripts/bodyScripts → `customElements.whenDefined('mp-layout')` 兜底 + 20s 超时；幂等（单例 loading promise，已注册直接 resolve）。dev 下远程注入 script onload 不回调时靠 whenDefined 兜底 |
| 启动链 | 排查启动时序问题 | `src/main.ts` → `src/bootstrap.ts` | main.ts 先装 publicPath 补丁再动态 import bootstrap（MF 异步边界）；bootstrap 顺序：`ensureMpLayoutReady()` → 拉 `base/pinia`（触发远程容器 init+shareScope 注册）→ 再 import 本地 vue/router → createApp 挂载 |
| 布局挂载 | 改页面布局 | `src/App.vue` · `src/layouts/default.vue` · `src/layouts/blank.vue` · `src/layouts/LanguageSelector.vue` | App.vue 挂 `BaseLayout`（title="CRM配置" menu-identify="/a/clyconfig"），header 插槽放语言选择器；default 布局只透传 router-view（菜单/头部由 BaseLayout 承接），blank 纯空壳 |
| 事件总线 | 跨组件轻量通信 | `src/plugin/bus.ts` | mitt 单例，无类型约束（emit/on 任意 string 事件） |
| Vite 基础配置 | 改 base 路径/代理/产物命名 | `vite.config.ts` · `defineConfig` | base=`/a/clyconfig`；dev 端口 8888、CORS 头 `*`；代理 `/api`→VITE_API_BASE_URL、`/a/mf` 与 `/a/base`→paascrm.mallcoo.cn；build 产物按 js/css/font/img/video 分目录命名 |
| 环境变量 | 加/改 VITE_ 变量 | `.env` / `.env.development` / `.env.production` / `.env.test` | 全部变量见 §5 矩阵 |
| 启动/构建命令 | 选择正确命令 | `package.json` · `scripts` | 见 §6 |

---

## 4. 使用约束

### 【必须】shared singleton 的 requiredVersion 与 package.json 保持对齐

`module-federation.config.ts` · `createClyconfigFederationConfig` 声明 `vue: '^3.5.17'`、`vue-router: '^4.4.5'`、`pinia: '^2.2.4'`，而 `package.json` 实际为 `vue ^3.5.13`、`vue-router ^4.4.5`、`pinia ^2.2.6`。**升级这三个依赖时必须同步改两处**。对不齐的后果：`shareStrategy: 'loaded-first'` 下远程容器按 requiredVersion 匹配共享作用域，版本声明不满足时 MF 会走独立实例回退——出现双 Vue（远程组件里 `getCurrentInstance()` 为空、插槽 `ce=null`、响应式断连）这类难排查的运行时问题。同理 `vite.config.ts` 的 `resolve.dedupe` 也列了这四个包，三处需联动。

### 【必须】新增 VITE_ 变量须评估四个 env 文件的三环境同步

环境文件为 `.env`（仅 `VITE_API_BASE_URL=''` 公共默认）、`.env.development`、`.env.production`、`.env.test`。注意 `.env.test` **缺失** `VITE_LOGIN_URL`、`VITE_PMSN_URL`（读代码时这两变量在 test 模式下为 undefined）——新增变量若三环境值不同，须逐文件显式写值，禁止依赖「缺省回落 .env」掩盖分环境差异；变量必须 `VITE_` 前缀才会暴露给客户端代码（各 env 文件首行注释亦如此声明）。

### 【必须】构建产物模式按发布目标选用

`build` = `vue-tsc && vite build`（含类型检查，**开发本地自验**用）；`build:product` / `build:test` = `vite build -m production|test`（**不带** vue-tsc，CI 发布用，避免测试环境产物被本地类型问题阻塞）。发版前若改了 TS 代码，至少跑一次 `npm run build` 兜类型，否则类型错误只在线上暴露。

### 【必须】深链直开冷启动「主内容空白」的两大根因与兜底（2026-10-09 已修，commit 4bec9ad）

线上实测曾出现「完整 URL 直开页面偶发框架渲染但主内容永久空白、零报错；菜单点进同页正常」。两个独立根因，都已加兜底，**排查同类现象时禁止再重验**：

1. **路由守卫被权限接口绑架**：`src/router/index.ts` 全局守卫冷启动时 `await userStore.loadPermissions()`，该接口挂起/慢时主导航被押住不放行——框架(mp-layout)已渲染、主内容空白最长至 axios 50s 超时、console 零报错；站内菜单导航因权限已进内存不受此影响。修复：`Promise.race` 竞态 2s，超时先放行渲染，权限到齐后 `checkPermission` 读响应式 store 按钮自动出现。教训：**守卫里任何 await 外部请求都会把「接口稳定性」变成「页面能否渲染」的硬依赖，新增守卫 await 外部请求必须加竞态/超时兜底**。
2. **未匹配路由静默空白**：若子路由零匹配（如被裁剪过头的裸段子路径），vue-router router-view 不渲染且零报错。修复：路由表加了 `/:pathMatch(.*)*` 重定向首页的兜底。注意：页面组件是 `importMode: 'sync'` 全量进主 chunk，**「异步 chunk 加载失败静默」的假说已证伪，排查空白不用再看 chunk**。

### 【必须】dev 与基座联调的两种方式按需切换

`.env.development` 已内置两套配置（注释切换）：

1. **默认（线上基座 CDN）**：`VITE_MF_BASE_REMOTE = /a/mf/mf-manifest.json` + `VITE_MPRES_MANIFEST = /api/mpres/manifest`（走 Vite 同源代理避免 CORS）——只起本仓 `npm run dev` 即可，依赖线上 base chunk 与 mp-layout WC 清单。
2. **本地全链（metacrm 基座本地起）**：`VITE_MF_BASE_REMOTE = http://localhost:5175/mf-manifest.json`（MF base 5175）+ `VITE_MP_LAYOUT_SCRIPT = http://localhost:5173/index.js`（mp-layout WC 5173）——用于联调基座本身改动。此时 `src/mf-fix-public-path.ts` · `isLocalBaseRemote` 检测到 localhost 会整体跳过 publicPath 重写（本地 5173 前缀是合法的 WC 地址）。**`VITE_MP_LAYOUT_SCRIPT` 必须配**：`ensureMpLayoutReady` 在 `base/Layout` 之前预注册 WC，若仍走 `VITE_MPRES_MANIFEST`，CDN 那份脚本会先注册 `<mp-layout>`，基座 `loadMpLayout` 检测到已注册直接短路，本地 5173 的改动永不生效。metacrm 侧同步把 `.env.development` 切成 `PUBLIC_MP_LAYOUT_SCRIPT_URL=http://localhost:5173/index.js` + `PUBLIC_ASSET_PREFIX=http://localhost:5175/`。

### 【禁止】删除或绕过 public path 修复链

`src/mf-fix-public-path.ts` 是针对线上 base 远程把 publicPath 误写死为 `http://localhost:5173/` 的兜底（manifest 改写 + DOM setter patch 双层）。删除后果：CSS/JS async chunk 按坏前缀加载、资源 404。同时 `src/main.ts` 必须保持「先 `installBadPublicPathRewrite()` 再动态 import('./bootstrap')」的顺序——补丁须在加载任何 remote 前生效。

### 【禁止】绕过 `loadRemoteDefault` 直接裸 import 远程模块深层依赖

`src/remote-modules/base/load-remote.ts` · `loadRemoteDefault` 处理 MF vite 远程模块的 pending-Promise-as-throw 与多层 default 解包。新增远程消费点（如 `base/pinia` 模式）必须走此工具；裸 `import('base/xxx')` 拿到的可能是一层未解包的 proxy/thenable。远程模块的 TS 类型优先依赖 `module-federation.config.ts` 的 `dts.consumeTypes`（生成 `./@mf-types`），`src/remote-modules/base/shims.d.ts` 只是 fallback——新增远程模块若 consumeTypes 失败需在 shims 补声明，否则 vue-tsc 报 `Cannot find module`。

### 【禁止】绕开 `ensureMpLayoutReady` 直接渲染 `<mp-layout>`

`<mp-layout>` 是外部 Web Component，不经清单注入就是未知标签。所有挂载路径（`src/bootstrap.ts` 的 app 挂载前预注册 + `src/remote-modules/base/LocalLayout.vue` 的 `onMounted` 确认）都依赖 `ensureMpLayoutReady`。新建入口/独立页面若要渲染布局外壳，必须先 await 该函数；它幂等（`loading` 单例 promise），重复调用无成本，20s 超时会 reject。**注意：超时在控制台看不到任何报错**——`bootstrap.ts` 的挂载链整体 `.catch(()=>{})` 静默吞掉启动异常，production 构建又 drop console（2026-09-28 实测纠正此前「控制台会报错」的说法）。已知两类触发：①清单 URL 不可达或网络拦截（排查 `VITE_MPRES_MANIFEST` 的 env 值与代理）；②清单接口 200 但 styles/bodyScripts 为空（基座 mpres 侧布局资源登记丢失，非本仓问题）——两类都表现为整应用白屏、零报错，完整排障实录见 §8-K8。

### 【隐性依赖】`base/Layout` 实为本地同源适配层，远程 Layout 被刻意替换

`src/remote-modules/base/Layout.ts` re-export `LocalLayout.vue`（注释明示：dev 走 /a/mf 远程基座时，远程 base/Layout chunk 的 ready 更新不可靠，故在宿主侧实现）。**若基座侧 Layout 行为更新（新 prop/新插槽），本仓不会自动跟上**，需人工比对 MF3/base Layout.vue 并同步改 LocalLayout.vue。同样 `src/remote-modules/base/menu-nav.ts` 的 url→路由转换是对齐基座实现的复制，菜单跳转规则变化时两侧需同步。

### 【隐性依赖】bootstrap 的共享作用域初始化顺序不可乱

`src/bootstrap.ts` 的顺序是：先 `import('base/pinia')` 触发远程容器 init + shareScope 注册，再消费 host 的 vue/router（注释：与 MF3/app 顺序一致，避免双实例）。乱序（先 import vue 依赖再拉远程）可能导致远程拿到的共享实例与本地不一致。改启动链时保持此顺序，并在改完后在 dev（CDN 基座）+ `start:product` 两种模式下冒烟布局渲染。

### 【隐性依赖】dev 的登录态与代理目标

dev 模式下路由守卫跳过登录校验（见根 AGENTS.md「验证章节」与 `src/router` 的 isDev 分支），但接口仍直连测试环境后端（`.env.development` 的 `VITE_API_BASE_URL=https://paascrm.mallcoo.cn` 经 Vite `/api` 代理）；涉及登录态依赖的页面行为与线上不同，不要据此误判为 MF 缺陷。

---

## 5. 环境变量矩阵

| 变量 | dev | production | test | 消费方 |
|---|---|---|---|---|
| `VITE_API_BASE_URL` | `https://paascrm.mallcoo.cn` | 同左 | 同左 | `vite.config.ts` · `/api` 代理 target；请求层详见 REQUEST_AUTH_GUIDE.md |
| `VITE_API_CLYCONFIG_BASE_URL` | 仅 `.env.development.local`（不进 git）：`http://127.0.0.1:8080` | 不使用 | 不使用 | `vite.config.ts` · `/api/clyconfig` 代理 target，指向本地 appconfig-mp；未配置时回退 `VITE_API_BASE_URL` |
| `VITE_API_CLYOPS_BASE_URL` | 仅 `.env.development.local`（不进 git）：`http://127.0.0.1:8085` | 不使用 | 不使用 | `vite.config.ts` · `/api/clyops` 代理 target，指向本地 appopsconfig-mp；未配置时回退 `VITE_API_BASE_URL` |
| `VITE_APP_REMOTE_URL` | `/a/base/`（相对，走代理） | `https://paascrm.mallcoo.cn/a/base/` | 同 production | `vite.config.ts` · 拼出 legacy remoteApp 的 `js/remoteEntry.js` |
| `VITE_LOGIN_URL` | `https://paascrm.mallcoo.cn/a/passport/login` | 同左 | **缺失** | 登录跳转（详见 REQUEST_AUTH_GUIDE.md） |
| `VITE_PMSN_URL` | `https://paascrm.mallcoo.cn/a/pmsn` | 同左 | **缺失** | 权限服务 |
| `VITE_META_URL` | `https://paascrm.mallcoo.cn/a/model` | 同左 | 同左 | 元数据模型服务 |
| `VITE_MF_BASE_REMOTE` | `/a/mf/mf-manifest.json`（可切 `http://localhost:5175/mf-manifest.json` 本地联调） | `https://paascrm.mallcoo.cn/a/mf/mf-manifest.json` | `/a/mf/mf-manifest.json`（同源代理） | `vite.config.ts` → `createClyconfigFederationConfig` · base remote manifest |
| `VITE_MPRES_MANIFEST` | `/api/mpres/manifest`（Vite 同源代理） | `https://paascrm.mallcoo.cn/api/mpres/manifest` | 同 production | `src/utils/ensure-mp-layout.ts` · MANIFEST_URL；未配置时回退「dev 相对路径 / prod 完整 URL」硬编码逻辑 |
| `VITE_MP_LAYOUT_SCRIPT` | `http://localhost:5173/index.js`（本地联调 WC 时配；与 `VITE_MPRES_MANIFEST` 互斥且优先） | 不使用 | 不使用 | `src/utils/ensure-mp-layout.ts` · SCRIPT_URL；配了就直连该脚本注册 `<mp-layout>`，不拉 CDN 清单 |

约定：所有变量必须 `VITE_` 前缀；`NODE_ENV` 由 Vite 自动管理（`.env.production` 注释明示，勿手写）。

**【规则，2026-09-15 定】部署形态/功能开关禁止走构建期环境变量**：发布平台会向前端项目注入 `.env.production`（应用配置，基准版项目 8248）覆盖仓库里的 `.env.base`/`.env.production`，依赖「构建模式」做环境级功能区分会在平台重发后静默翻转（曾因此误把业务池入口藏错环境）。部署形态相关开关一律由后端接口下发（`/api/clyconfig/envConfig/info`，后端读发布系统注入的应用配置），前端按运行时返回值决定特性可见性；现有实现：`src/utils/scope.ts` · `loadDeployEdition` / `businessPoolVisible`。

---

## 6. 启动与构建命令

Node 版本由 volta 锁定 `22.18.0`（`package.json` · `volta`）。

| 命令 | 实际行为 | 用途 |
|---|---|---|
| `npm run dev` | `vite`（等价 development 模式） | 本地开发，端口 8888（`vite.config.ts` · `server.port`），`open: true` 自动开浏览器，热更新 |
| `npm run start:dev` / `start:product` / `start:test` | `vite -m development|production|test` | 以指定 mode 起 dev server（切换对应 .env.* 变量组合） |
| `npm run build` | `vue-tsc && vite build` | 本地全量构建 + **类型检查**（自验门禁） |
| `npm run build:product` | `vite build -m production`（**无** vue-tsc） | 生产发布产物 |
| `npm run build:test` | `vite build -m test`（**无** vue-tsc） | 测试发布产物 |
| `npm run preview` | `vite preview` | 本地预览构建产物 |

dev server 细节（`vite.config.ts` · `server`）：`host 0.0.0.0`、CORS `*`（供基座 iframe/MF 场景加载本应用资源）、代理 `/a/mf` 与 `/a/base` 到 `https://paascrm.mallcoo.cn`。production build 会 drop console/debugger（`esbuild.drop`），sourcemap 仅 dev 生成。

---

## 7. 领域引用

| 引用 | 内容 |
|---|---|
| `.codebuddy/skills/mf-skill/SKILL.md` | 基座 MF 架构总述、暴露模块清单（JDHttp/JDTable/JDForm/JDButton/JDModal/JDPage/JDMenu/JDHooks/MpLayout/JDUtils/JDProjectSelector）、MF 最佳实践与排障（**本文不重复**） |
| `.codebuddy/skills/mf-skill/reference/JDHttp.md` | 远程 HTTP 请求库 defHttp 用法 |
| `.codebuddy/skills/mf-skill/reference/JDTable.md` | 远程表格组件用法 |
| `.codebuddy/skills/mf-skill/reference/JDForm.md` | 远程表单组件用法 |
| `.codebuddy/skills/mf-skill/reference/JDProjectSelector.md` | 远程项目选择组件（虚拟滚动/懒加载/防抖） |
| `REQUEST_AUTH_GUIDE.md`（本仓 docs） | 请求封装、登录鉴权、`{m,e,d:{bizCode}}` 嵌套契约、VITE_LOGIN_URL/PMSN_URL 消费细节 |
| `COMMON_COMPONENTS_GUIDE.md`（本仓 docs） | 本仓通用业务组件 |
| 根 `AGENTS.md` | 项目简介、代码约定、验证章节（dev 登录态跳过等） |

---

## 8. 已知问题（附代码证据）

| # | 问题 | 证据 |
|---|---|---|
| K1 | **本机无私仓凭据，`npm install` 401**：依赖公司私仓 `repo.mallcoo.cn`（`@shkp/shkp.editor ^3.0.4` 仅存于私仓），本机无凭据/非 VPN 时安装失败，启动与构建验证受阻——本文所有命令均**待运行验证** | `package.json` · `dependencies`；根 `AGENTS.md`「验证章节」同记 |
| K2 | **dev 下 mp-layout WC 注入 script onload 不回调、ready 永远 false**：`ensureMpLayoutReady` 用 `customElements.whenDefined` 兜底 + 20s 超时；互补方案是本地起 metacrm（MF 5175 + WC 5173） | `src/utils/ensure-mp-layout.ts` · `waitForTag` / 文件头注释 |
| K3 | **线上 base manifest publicPath 可能被误写为 localhost:5173**：远程 CSS/JS async chunk 按坏前缀加载导致 404；已由运行时补丁双层拦截（manifest 改写 + DOM setter patch），但补丁本身是针对**上游配置错误**的防御，若上游修复，补丁仍应保留（幂等、无副作用） | `src/mf-fix-public-path.ts` · `BAD_PREFIXES` / `rewriteBadPublicPathUrl` |
| K4 | **MF shared 被 Vite optimizeDeps 预构建出第二份 vue**：@module-federation/vite 会把 shared 推进 optimizeDeps.include，与共享作用域冲突（双 Vue 实例症状）；自定义插件两阶段剔除。**升级 @module-federation/vite 后需复验此插件仍生效**（若上游修复则可简化） | `vite.config.ts` · `stripMfSharedFromOptimizeDeps` / `MF_SHARED` |
| K5 | **`.env.test` 缺 `VITE_LOGIN_URL`、`VITE_PMSN_URL`**：test 模式构建产物中这两变量为 undefined，若页面依赖会运行时才暴露 | `.env.test` vs `.env.development` / `.env.production` 对比 |
| K6 | **`requiredVersion` 与 package.json 版本声明不对齐**（vue `^3.5.17` vs 实装 `^3.5.13`；pinia `^2.2.4` vs `^2.2.6`）：当前区间兼容故未爆发，但升级依赖时若只改一处会触发共享回退/双实例 | `module-federation.config.ts` · `createClyconfigFederationConfig` vs `package.json` · `dependencies` |

---

## 9. 本地联调 + 浏览器自动化验收配方（2026-09-15 实踩打通）

在本地用 agent-browser（或任意真浏览器）对**直连本机后端**的 vite dev 做端到端验收的完整配方，四个连环坑及解法：

1. **基座 manifest 重复前缀 404**：MF 运行时把 manifest 里 `metaData.remoteEntry` 以清单自身 URL 为基准解析，本地会拼出 `/a/mf/a/mf/static/...`、`/a/mf/a/base/js/remoteEntry.js` 双重前缀 → 404、bootstrap failed。解法：`vite.config.ts` 已加通用去重代理 `^/a/mf/a/` → 去掉一层 `/a/mf/a/` 再代理（dev only）。
2. **网关前缀剥离误装了测试环境**：`^/api/clyconfig` 代理原来无条件剥 `/api/clyconfig` 前缀——只在本地直连 8080 时是对的，回退网关时必须有前缀，否则网关打回 401。已改为：仅当配置了 `VITE_API_CLYCONFIG_BASE_URL`/`VITE_API_CLYOPS_BASE_URL` 时才剥离前缀。
3. **登录态三件套**：① 路由守卫 dev 放行，但基座布局的鉴权跳转会相对路径导到 `/a/passport/login`（vite 404 白页）——`agent-browser network route "**/api/pmsn/account/get/curr"` 等三个 pmsn 端点 mock 掉可解除；② 真实 `mp_session` 用 `agent-browser cookies set <名> <值> --domain 127.0.0.1 --path /` 注入（**注意**：写 `--name <名>` 会退化为名为 `--name` 的垃圾 cookie，属实测踩坑）；③ **`request_auth` 拦截器没有 dev 分支**，任一 pmsn 跨源请求回 m=1002 会 `removeToken()` 把注入的 cookie 清掉——mock 路由必须在首页加载前装好。
4. **本地后端登录**：本机 MP host（8080 appconfig-mp）用 `scripts/mock_usercenter.py`（9876）+ 重启时带 `USER_API_URL=http://127.0.0.1:9876/`，生产源密钥馆发的真实 `mp_session` 直接可用（拦截器本地解密后调 mock `/user/get`），vite 起 `VITE_API_CLYCONFIG_BASE_URL=http://127.0.0.1:8080`。

**遗留限制**：`remoteApp`（legacy webpack remoteEntry）的动态 expose chunk 在 vite dev + MF2 运行时组合下加载失败（「Unhandled error during execution of async component loader」），即 `JDProjectSelector` 类远程选择器**本地不可开弹窗**，但生产环境正常——本地验收选择器相关交互请改走测试环境构建产物评估本项（适用范围选择器已改用本系统镜像下拉接口，不再受此限制）。已知问题联合 K7：

| # | 问题 | 证据 |
|---|---|---|
| K8 | **线上整应用白屏零报错：mpres 清单返回空 scripts → mp-layout 20s 超时 → 异常被静默吞**：`bootstrap.ts` 挂载链 `.catch(()=>{})` + production drop console，`[mp-layout] 等待 <mp-layout> 注册超时（20000ms）` 的 reject 无任何可见输出，`#app` 永远为空。诊断三步：①同域旧架构子应用（如 `/a/model`，不依赖 mp-layout）正常即圈定是本应用启动链、排除登录态与基座路由；②agent-browser `open <url> --init-script <钩子>`（钩子内 patch `Promise.prototype.catch` 记录 reject + error/unhandledrejection）**且等满 20s 以上**（超时才 reject，9s 级别等待抓不到），抓被吞异常原文；③curl `VITE_MPRES_MANIFEST`（测试环境 `https://paascrm.mallcoo.cn/api/mpres/manifest`）看 `styles`/`bodyScripts`——为空 = 基座 mpres 资源登记丢失（上游仓库 H5/mc-mpres-java、发布项目 `mpres.api.mp`、负责人汪涛华），属平台侧问题，与本仓代码和发布配置无关。判断「mcd 配置有没有被动过」：`mcd projects get <id> --system midend --json` 看 `updateTime`/`updator`；「最近发了什么」：`mcd history <项目名>` + tag → `git rev-list` 映射 commit。2026-09-28 测试环境实锤：clyconfig.a.paascrm 配置 updateTime 停在 2026/08/20、mpres.api.mp 自 9/9 无发布，都未被动过，根因为清单 styles/bodyScripts 变空 | 线上实机抓到的被吞异常原文；`/api/mpres/manifest` 200 但 `{"styles":[],"headScripts":[status.js],"bodyScripts":[]}`；mcd projects get/history 对照 |
| K9 | **发版/热部署替换静态目录后，旧会话引用已下线的 JS chunk → 跳转卡死白屏（用户需强刷）**：热部署原子替换 `/mnt/myapp`、平台发布换目录都会让旧 hash 的 chunk 立即 404；已打开标签页或持旧缓存入口的浏览器跳到懒加载路由时 import 失败，页面无任何提示。本仓已内置兜底：`src/chunk-lost-reload.ts`（入口同步阶段装载）监听 `vite:preloadError` + `router.onError` + `unhandledrejection`/`error` 的 chunk 加载失败特征串，命中即 `location.reload()` 拉新版，60s 内只刷一次防循环（sessionStorage 记录）。2026-10-15 上线并四组用例实测（自动刷新 / 防风暴拦截 / 普通网络错误不误触发 / 线上真机派发伪事件）。排障旧版本时：用户报「点了没反应/白屏」且强刷即愈，先想这一类 | 四组本地浏览器用例 + 线上 paascrm 真机派发 `vite:preloadError` 实测自动刷新 |
| K7 | **remoteApp legacy 容器经 MF2 fetch+eval 后 currentScript=null，expose chunk 本地加载失败**：远程选择器组件（JDProjectSelector 等）本地不可启，生产正常；适用范围选择器已于 2026-09-15 全量改用本系统镜像下拉接口（不再消费 remoteApp 选择器），其余仍用远程组件的页面如需本地验证选择器仍受本项限制 | vite dev console「Unhandled error during execution of async component loader」；网络请求 `/a/mf/a/...` 双前缀 404（已由本指南 §9-1 代理绕行后隔示剩余暴露失败）|

## 10. 待补充

- 【待运行验证】全部启动/构建命令（`npm run dev`、`build`、`build:product`、`build:test`）因 K1 私仓凭据阻塞未实测；有凭据环境补验后更新本文。
- 【待用户经验输入】用户确认暂无已知踩坑；后续遇到 MF 相关线上问题（双实例、chunk 404、WC 超时等）按 K1–K6 证据格式追加到 §8。
- 【待补】`base` 基座（/a/mf）与 mpres 清单的**服务端**生成机制不在本仓，上游仓库（metacrm/base_component）的构建配置未考察；跨仓联调时需参考上游文档。
- 【待补】`@mf-types`（dts.consumeTypes 自动生成）在本仓的实际生成情况未验证（受 K1 阻塞无法 install）；shims.d.ts 覆盖范围可能需随新远程消费点扩充。

<!-- doc-init 生成：微前端集成与启动机制 Guide · 基线提交 f5932aa · 2026-09-04 -->
