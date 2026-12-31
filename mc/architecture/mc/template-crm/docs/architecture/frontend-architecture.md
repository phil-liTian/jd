# 前端架构设计

> 本文档是 template-crm 项目的前端架构基线，后续所有设计、评审、重构都以此为锚点。
> 文档遵循"够用、可落地、可证伪"原则——**不写未落地的抽象，不写未使用的层**。
> 标注约定：`[基线]` 当前必须遵守；`[延伸]` 后续按需展开，未展开前不实现。

---

## 0. 设计原则

1. **贴合现状**：基于 Vue 3 + Vite + TS + Element Plus + Pinia + Vue Router + Module Federation 的实际栈，不引入未使用的能力。
2. **分层而非分堆**：每层职责单一，依赖方向单向（外层依赖内层，反向依赖必须通过显式接口反转）。
3. **拒绝过早抽象**：三处相似再抽公共，一处需求直接写。业务治理类能力（字典、表单引擎、权限指令等）暂不预制。
4. **类型优先**：跨层边界必须带类型，`any` 只允许在 `.d.ts` 声明 remote 模块时使用。
5. **可观测先于可优化**：性能与错误先能看到，再谈优化。

---

## 1. 工程基建 `[基线]`

### 1.1 模块管理与脚本

- 包管理固定为 **pnpm**（lockfile 已存在，禁止混用 npm/yarn）。
- 脚本：`dev` / `build` / `preview` / `lint` / `format` / `format:check`，新增脚本必须语义化命名（如 `build:staging`）。

### 1.2 环境变量分层

- 文件分层：`.env`（公共）、`.env.development`、`.env.staging`、`.env.production`。
- 命名前缀 `VITE_`，业务变量统一前缀 `VITE_APP_*`，域名类用 `VITE_APP_API_*`。
- 读取入口集中在 `src/config/env.ts`（待建），业务代码不直接 `import.meta.env.VITE_*`。
- `[延伸]` 接入 `check-env` skill 清理未使用变量、统一域名引用。

### 1.3 别名

固定为以下四项（见 `vite.config.ts` + `tsconfig.app.json`）：

| 别名 | 指向         | 用途       |
| ---- | ------------ | ---------- |
| `@`  | `src`        | 业务代码根 |
| `@r` | `src/router` | 路由       |
| `@s` | `src/store`  | Pinia      |
| `@a` | `src/apis`   | 接口层     |

新增别名需评审。**禁止**业务代码直接 `remoteApp/*` 路径裸引用（见 §7）。

### 1.4 代码规范

- prettier / eslint / commitlint / husky 已就绪，规则不擅自放宽。
- 提交信息走 Conventional Commits（feat/fix/chore/refactor/docs/test）。
- `[基线]` 不提交 `node_modules`、`.history`、本地 `.env.local`。

### 1.5 Mock

- 仅开发环境启用（`viteMockServe` 已配置 `enable: mode === 'development'`）。
- mock 目录按业务域组织：`mock/<domain>/index.ts`，与 `src/apis/<domain>` 一一对应。
- mock 返回结构与真实接口**必须一致**，类型来自 `src/types/<domain>`。

### 1.6 构建产物

- `build` 走 `vue-tsc -b && vite build`，TS 错误即构建失败，不允许 `// @ts-ignore` 屏蔽构建。
- 产物 chunk 拆分策略见 §8 性能。

---

## 2. 目录分层 `[基线]`

### 2.1 通用基础分层（`src/` 全局结构）

```
src/
├── apis/                 # 接口层：defHttp 包装、接口封装、统一错误处理
│   ├── request.ts        #   defHttp 的 host 侧包装（业务拦截器/错误码/loading）
│   ├── modules/          #   按业务域拆：order.ts / user.ts / finance.ts
│   └── index.ts          #   统一导出 modules，不 re-export defHttp
├── assets/               # 静态资源：图片、字体
├── components/           # 公共组件
│   ├── ui/               #   基础组件：二次封装 element-plus（Button/Input/Table）
│   ├── business/         #   业务通用组件：SearchBar / FormDialog / UploadButton
│   └── layout/           #   布局组件：PageContainer / CardList
├── composables/          # 跨业务域复用的组合式函数：useDebounce / usePermission  [按需创建]
├── config/               # 全局配置
│   ├── env.ts            #   环境变量集中读取  [待建，见 §1.2]
│   ├── constants.ts      #   常量枚举（订单状态、用户角色等）[按需]
│   ├── menu.ts           #   菜单元信息  [延伸]
│   └── permission.ts     #   权限码映射  [延伸]
├── router/               # 路由
│   ├── index.ts          #   createRouter + setupRouter（已就绪），routes 来自 vue-router/auto-routes
│   └── routes/
│       ├── index.ts      #   静态路由扩展点（登录/404 等，[延伸]）
│       ├── routes-static.ts  #  静态路由：登录、404、空白页  [待建]
│       ├── routes-dynamic.ts #  动态路由：后端菜单生成  [延伸]
│       └── guard/        #   路由守卫（已就绪，见 §4.3）
├── store/                # 全局状态（按业务域分模块）
│   ├── modules/
│   │   ├── app.ts        #   全局配置、主题、侧边栏（已就绪）
│   │   ├── user.ts       #   用户信息、权限  [延伸]
│   │   └── preference.ts #   用户偏好、token 持久化  [延伸]
│   └── index.ts          #   setupPinia（已就绪）
├── styles/               # 全局样式
│   ├── variables.css     #   CSS 变量：主色、间距、圆角  [待建]
│   ├── reset.css         #   [待建]
│   └── common.css        #   通用布局类  [待建]
├── types/                # 全局类型
│   ├── global.d.ts       #   全局声明（已就绪）
│   ├── remoteApp.d.ts    #   remote 模块声明（已就绪）
│   ├── api.ts            #   接口 DTO  [按需]
│   └── business.ts       #   业务实体（User / Order）[按需]
├── utils/                # 纯工具函数（无副作用、无状态）[按需创建]
├── directives/           # 全局指令：v-permission / v-copy / v-debounce  [按需创建]
├── plugins/              # 第三方插件封装  [按需创建]
├── views/                # 业务页面（按业务域分文件夹，见 §2.2）
├── App.vue
└── main.ts               # bootstrap：仅做插件挂载与启动
```

**现状迁移项**（标 `[待建]` / 迁移，需在落地 PR 中一并完成）：

- `src/style.css` → `src/styles/` 目录，`main.ts` 的 `import './style.css'` 同步改为 `import '@/styles/index.css'`。
- `src/apis/demo/index.ts` → `src/apis/modules/demo.ts`，平铺风格统一；`apis/index.ts` 由 re-export `defHttp` 改为 re-export `modules/*`。
- `src/router/routes/index.ts` 装配逻辑改为 `routes-static + glob(modules)`，`routes-dynamic.ts` 仅在接入后端菜单时创建。

### 2.2 业务域自治（`views/<domain>/`）

每个业务域是一个内聚单元，域内私有资源不外泄：

```
views/order/
├── components/           # 订单域私有组件（只在本域复用）：OrderCard / OrderStatusTag
├── composables/          # 订单域私有 hooks：useOrderList
├── store.ts              # 订单域本地 store（仅本域使用，不进全局 store）
├── types.ts              # 订单域私有类型
├── List.vue              # 订单列表页
├── Detail.vue            # 订单详情页
└── Create.vue            # 创建订单页
```

**域自治规则**：

- 域内 `components/` / `composables/` / `store.ts` / `types.ts` 只被本域 `*.vue` 引用，**禁止跨域 import**。
- 域内 `store.ts` 是 Pinia store 但只供本域使用，**不进 `src/store/modules/`**，也**不做持久化**（持久化只走全局 `preference` / `user` 模块，见 §3.3）。
- **业务域不再设 `api.ts`**：页面 / 组件 / 组合式函数 / 域内 store 一律直接调用全局 `apis/modules/<domain>`，**禁止** import `defHttp` 或 `apis/request`。`apis/modules/<domain>` 即业务域的唯一接口出口。
- 当域内组件/hook 被 ≥2 个域需要时，提升到全局 `components/` / `composables/`，不在域间互相引用。

### 2.3 边界规则

全局层依赖方向（外层 → 内层，反向必须显式反转接口）：

| 层             | 可依赖                                                                  | 禁止依赖                           |
| -------------- | ----------------------------------------------------------------------- | ---------------------------------- |
| `views/*.vue`  | 域内私有 + 全局 components / composables / apis / store / types / utils | 跨域 import、直接 import `defHttp` |
| `components`   | types / composables / utils                                             | apis / store / router / views      |
| `composables`  | apis / store / types / utils                                            | views / components                 |
| `apis`         | `apis/request` / types                                                  | store / views / components         |
| `apis/request` | `remoteApp/JDHttp` (defHttp) / types                                    | store / views / components         |
| `store`        | apis / types / utils                                                    | views / components / router        |
| `utils`        | types                                                                   | 任何业务层                         |
| `directives`   | store（只读）/ types                                                    | views / components                 |

业务域层（`views/<domain>/`）：

| 域内                    | 可依赖                                | 禁止依赖                      |
| ----------------------- | ------------------------------------- | ----------------------------- |
| `views/<d>/*.vue`       | 域内私有 + 全局层                     | 其他域 `views/<d2>/*`         |
| `views/<d>/components`  | 域内 types / composables              | 域内 store、全局 apis / store |
| `views/<d>/composables` | 域内 types、全局 apis / store / types | 域外任何                      |
| `views/<d>/store.ts`    | 全局 `apis/modules/<d>`、域内 types   | 全局 store 之外的域、持久化   |

### 2.4 `main.ts` 约束

- 只做 `createApp → use(plugins) → mount`，不放业务初始化逻辑。
- 业务初始化（如启动期拉用户信息、权限预热）走 `src/bootstrap/` 下的显式函数 `[延伸]`。

---

## 3. 数据状态 `[基线]`

### 3.1 选型

- 状态库 **Pinia**。不引入 vuex、不混用 `reactive` 全局单例。
- 服务端数据**不强制放 store**——只在跨视图共享或跨组件协同时进 store；否则用请求组合式函数（如 `useDemoList`）配合组件局部状态。

### 3.2 写法约定

- 优先 **setup store**（`defineStore('id', () => {...})`），options store 仅在迁移存量时保留。
- 每个 store 模块文件同时导出 `useXxxStoreWithOut()`（已有 `app` 模块范例），供非 setup 上下文（如路由守卫、axios 拦截器）使用。

### 3.3 持久化

- `[基线]` 不引入 `pinia-plugin-persistedstate` 等插件。
- 需要持久化的字段（如 token、用户偏好）由 store 内显式 `localStorage` 读写，并集中在全局 `preference` / `user` 模块，**禁止**散落各处。
- **业务域本地 store（`views/<d>/store.ts`）不做持久化**——域内状态随页面销毁即释放；确需跨会话保留的，提升到全局 `preference` 模块。

### 3.4 SSR 兼容

- 暂不 SSR。但 store 内不直接访问 `window`/`document`，跨环境访问统一走 `composables/useEnv` `[延伸]`。

---

## 4. 路由权限 `[基线]`

### 4.1 路由组织

- 路由基于文件系统自动生成（`unplugin-vue-router`），`routesFolder` 指向 `src/views`，由 `vite.config.ts` 的 `VueRouter()` 插件驱动。
- 每个 `.vue` 页面通过 `definePage()` 宏声明 `name` / `path` / `redirect` / `meta` 等路由字段，**无需 import**（全局宏，构建期提取）。
- `name` 必填且全局唯一，`meta.title` 必填。组件一律懒加载（插件 `importMode: 'async'` 已全局生效）。
- 路由表来源：`import { routes } from 'vue-router/auto-routes'`，`src/router/index.ts` 装配。
- 静态路由（登录页 / 404 / redirect 等不随文件生成的）放 `src/router/routes/index.ts` 的 `routes` 数组，与自动路由合并后再传给 `createRouter` `[延伸]`。
- 类型声明：`typed-router.d.ts` 自动生成在项目根，已加入 `tsconfig.app.json` include；`src/env.d.ts` 已 reference `unplugin-vue-router/client`。
- `[基线]` 不再使用 `src/router/routes/modules/*.ts` + `import.meta.glob` 手写模式，已废弃。

### 4.2 meta 规范

```ts
interface RouteMeta {
  title?: string; // 页面标题（已用于 document.title）
  public?: boolean; // 是否免登录
  requiresAuth?: boolean; // 是否需要登录（与 public 互补，由 definePage 声明）
  layout?: string; // 布局名：default / blank 等
  hidden?: boolean; // 是否在菜单隐藏  [不实现，见 menu-architecture.md §6]
  permission?: string; // 权限位标识  [延伸]
  keepAlive?: boolean; // 是否缓存
  menuVisible?: boolean; // 菜单是否展示  [不实现，见 menu-architecture.md §6]
}
```

自定义 meta 字段（`layout` / `requiresAuth` / `hidden` 等）由各 `.vue` 文件的 `definePage()` 宏声明，类型可扩展自 `vue-router/auto-routes` 的 `RouteMeta` `[延伸]`。

> **菜单外壳来源、mp-layout 事件契约、与"前端自渲染菜单"模式的差异详见 `menu-architecture.md`。**
> 本节 §4.2 列出的 `menuVisible` / `hidden` 字段在当前 mp-layout 外包模式下**`[不实现]`**——菜单结构由后端下发，前端 meta 不影响菜单展示。详见该文档 §6 差异表。菜单相关冲突以 `menu-architecture.md` 为准。

### 4.3 守卫

- 当前 `guard/index.ts` 仅设置标题。`[基线]` 在此扩展：
  1. 登录校验：`meta.public !== true` 时检查 token，缺失跳登录页。
  2. 权限校验：`[延伸]` 接入权限位比对，失败跳 403。
  3. 进度条：`[延伸]` 接入 `nprogress`。
- 守卫文件保持单一 `setupRouterGuard(router)` 入口，内部按职责拆函数。

### 4.4 动态路由

- `[延伸]` 后端下发菜单的场景：登录后拉路由表 → `router.addRoute` → 跳转目标页。本阶段不实现，但 meta 留好字段。

---

## 5. 组件 UI `[基线]`

### 5.1 三层来源

| 层           | 来源                                                   | 用途                                              |
| ------------ | ------------------------------------------------------ | ------------------------------------------------- |
| 基础组件     | `element-plus`                                         | 直接使用，按需引入已由 `unplugin` 待接入 `[延伸]` |
| 业务通用组件 | `remoteApp/JDTable` / `JDForm` / `JDButton` 等远程组件 | 跨子应用复用                                      |
| 应用内组件   | `src/components`                                       | 仅本应用复用                                      |

### 5.2 二次封装边界

- **不在 `views` 直接用基础组件堆砌**，重复出现的表格/表单/筛选条封到 `components` 或走 remote `JD*`。
- 封装组件**只做 props 透传 + 默认值 + 事件收敛**，不内置业务请求逻辑；请求由调用方通过 props/slots 注入。
- 封装目录：`src/components/<ComponentName>/index.vue` + `index.ts` 命名导出。

### 5.3 样式

- 全局样式入口 `src/style.css`，主题变量集中定义。
- 组件样式用 `<style scoped>`，跨组件复用的样式走 `src/styles/*.less` `[延伸]`。
- 不允许 `!important` 进业务样式，除非覆盖 element-plus 且有注释说明原因。

---

## 6. 微前端 `[基线]`

### 6.1 角色与命名

- 本应用为 **host**，federation name 固定 `meta-app`。
- remote 统一前缀 `remoteApp`，目前已暴露 `JDHttp`/`JDTable`/`JDForm`/`JDButton`。
- 新增 remote 模块必须同时在 `src/types/remoteApp.d.ts` 补类型声明，**裸 any 导入会被 review 打回**。

### 6.2 shared 策略

- 当前 shared：`vue`、`element-plus`，`generate: false`（host 侧不产 shared chunk，由 remote 提供）。
- `[基线]` 新增 shared 依赖需满足：体积 > 50KB 且被 ≥2 个子应用使用。否则不进 shared。
- 版本对齐：shared 依赖版本号在所有子应用中必须兼容（major 一致），变更需同步所有子应用。

### 6.3 消费 remote 的边界

- **HTTP**：`defHttp` 来自 `remoteApp/JDHttp`，**仅在 `apis/request.ts` 内包装使用**（加业务拦截器、错误码统一、loading 等）；业务模块经 `apis/modules/<domain>` 调用，**禁止**在 views / components / 域内 store 直接 import `defHttp`。
- **组件**：remote 组件（`JDTable`/`JDForm`/`JDButton`）在 `components/business/` 封装一层后再供 views 使用，便于 props 适配与替换。
- remote 不可用时（dev 起子应用失败）的降级策略 `[延伸]`：本地 stub 组件 + 控制台告警。

### 6.4 类型透传

- remote 组件 props 类型在 host 侧重新声明为精确接口，不依赖 remote 的内部类型。
- 接口响应类型在 `src/types/<domain>.ts` 定义，host 与 remote 共享同一份 DTO 定义 `[延伸]`：抽到独立 `@meta/types` 包。

---

## 7. 性能 `[基线+延伸]`

### 7.1 首屏

- 路由懒加载（已就绪）。
- element-plus 全量 CSS 已引入，`[延伸]` 改按需 CSS，预估产物 -200KB。
- federation `modulePreload: true` 保留，依赖预加载不关闭。

### 7.2 chunk 拆分

- `[基线]` 在 `vite.config.ts` 配 `build.rollupOptions.output.manualChunks`：
  - `vendor-vue`：vue / vue-router / pinia
  - `vendor-element`：element-plus
  - 其余按 `src/apis`、`src/views` 自然分块。
- 单 chunk > 500KB 触发 review。

### 7.3 运行时

- 长列表用虚拟滚动 `[延伸]`，不在基线阶段引入。
- 防抖/节流走 `composables/useDebounce` `[延伸]`，不直接在组件写 `setTimeout`。
- `v-for` 必带稳定 `:key`，禁止用 index。

### 7.4 资源

- 图片走 `public/` 或 `import`，禁止外链裸 URL（除非 CDN 配置走 `VITE_APP_CDN_*`）。
- SVG 优先 `vite-plugin-svg-icons` `[延伸]`。

---

## 8. 可观测 `[延伸为主，基线少量]`

### 8.1 日志 `[基线]`

- `main.ts` 内根据 `import.meta.env.DEV` 开启 `console`，生产环境统一走 `composables/useLogger`（封装后可下沉到上报）`[延伸]`。
- 禁止业务代码散落 `console.log`，提交前 prettier/eslint 不拦但 review 拦。

### 8.2 错误上报 `[延伸]`

- 全局错误兜底：`app.config.errorHandler`（Vue）+ `window.addEventListener('unhandledrejection')` + `window.onerror`。
- 上报通道：`[延伸]` 接入内部 Sentry / 自建 endpoint，本阶段仅 console + 本地 localStorage 滚动日志。

### 8.3 性能埋点 `[延伸]`

- 首屏 FCP / LCP / TTI 通过 `performance.observe` 采集 `[延伸]`。
- 接口耗时在 `defHttp` 拦截器统一打点 `[延伸]`。

---

## 9. 业务治理 `[延伸，暂不实现]`

> 本阶段**不预制**以下能力，但在目录与类型上预留扩展点，避免后续返工。

- **权限指令** `v-perm`：路由 meta 已留 `permission` 字段，指令实现待业务真有按钮级权限需求时再补。
- **字典系统**：`useDict` composable + store，待 ≥3 处用到字典再抽。
- **表单引擎**：基于 `JDForm` 的 schema 驱动封装，待 ≥2 个复杂表单页再抽。
- **错误兜底页**：403 / 404 / 500 路由占位先建，UI 后补。
- **国际化 i18n**：暂不接入，文案直接写中文；接入时机由业务驱动。

---

## 10. 测试体系 `[基线+延伸]`

> 核心目标：**防迭代崩盘**。大型项目没有测试，每次改一行都怕。测试体系分四级——静态检测、单元测试、组件测试、E2E，性价比依次降低、覆盖面依次收窄。不追求全覆盖，只追求"改一行怕"的地方有网。

### 10.1 四级体系总览

| 层级     | 工具                        | 覆盖范围                                         | 触发时机           | 状态                |
| -------- | --------------------------- | ------------------------------------------------ | ------------------ | ------------------- |
| 静态检测 | eslint + vue-tsc + prettier | 全量源码                                         | pre-commit / build | `[基线]` 已就绪     |
| 单元测试 | Vitest                      | utils / composables / apis 纯函数 / store 状态机 | pre-push / CI      | `[基线]` 工具链就绪 |
| 组件测试 | @vue/test-utils             | components/business 封装组件                     | pre-push / CI      | `[延伸]`            |
| E2E      | Playwright                  | P0 业务流程                                      | 发布前 staging     | `[延伸]`            |

### 10.2 静态检测 `[基线]`

- **已就绪**：`eslint` (flat config)、`vue-tsc -b`（build 前置）、`prettier`、`commitlint`、`lint-staged`。
- 作为测试体系第一道关：`pnpm build` 内含 `vue-tsc -b`，TS 错误即构建失败（见 §1.6）。
- `[基线]` 新增 `typecheck` 脚本，独立于 build，供 CI 与本地快速校验：
  ```json
  { "typecheck": "vue-tsc -b --noEmit" }
  ```
- 验证方式：`pnpm typecheck` 退出码非 0 即失败；`lint-staged` 已配置 `eslint --fix --max-warnings 0`。

### 10.3 单元测试 `[基线]`

#### 10.3.1 工具与配置

- 选型 **Vitest**（与 Vite 同构，复用 `vite.config.ts` 的 alias 与插件，零额外配置成本），**不引入 Jest**。
- `[基线]` 新增 `vitest.config.ts`：
  ```ts
  import { defineConfig } from 'vitest/config';
  import vue from '@vitejs/plugin-vue';

  export default defineConfig({
    plugins: [vue()],
    resolve: {
      alias: { '@': '/src', '@r': '/src/router', '@s': '/src/store', '@a': '/src/apis' },
    },
    test: {
      environment: 'jsdom',
      globals: true,
      include: ['src/**/*.{test,spec}.ts'],
      coverage: {
        provider: 'v8',
        reporter: ['text', 'html', 'lcov'],
        thresholds: { lines: 30, functions: 30, branches: 30, statements: 30 },
      },
    },
  });
  ```
- `[基线]` 新增脚本：
  ```json
  {
    "test": "vitest run",
    "test:watch": "vitest",
    "test:coverage": "vitest run --coverage"
  }
  ```
- `[基线]` `tsconfig.app.json` 的 `include` 不含 `*.test.ts`，避免 `vue-tsc` 把测试文件计入构建类型校验；测试文件类型由 vitest 独立处理。

#### 10.3.2 目录约定

- 测试文件与源码**同构就近**：`src/utils/format.ts` ↔ `src/utils/__tests__/format.test.ts`。
- 不另建 `test/` 顶级目录，避免源码与测试分离后失去对应关系。
- 域内私有逻辑测试放 `src/views/<domain>/__tests__/`，遵守 §2.2 域自治边界，不跨域 mock。

#### 10.3.3 优先覆盖范围

按"易错程度"优先级（高 → 低）：

1. **日期/时间**：格式化、时区、跨月跨年、闰年。
2. **树处理**：扁平 ↔ 树转换、查找、去重、移动节点。
3. **金额计算**：精度（分 ↔ 元）、四舍五入、累加顺序。
4. **状态机**：订单/审批流转，状态迁移合法性（store 中的纯判断函数）。
5. **权限/路由守卫纯函数**：见 §4.3 守卫逻辑拆出的纯判断函数，便于单测覆盖。

#### 10.3.4 覆盖率目标

| 阶段          | 整体  | 核心模块（utils / apis / store） |
| ------------- | ----- | -------------------------------- |
| `[基线]` 当前 | ≥ 30% | ≥ 50%                            |
| `[延伸]` 目标 | ≥ 60% | ≥ 80%                            |

- 覆盖率门槛在 `vitest.config.ts` 的 `coverage.thresholds` 固化，低于门槛 CI 失败。
- `[基线]` 不为追覆盖率写无意义断言（如 `expect(true).toBe(true)`），review 拦。

### 10.4 组件测试 `[延伸]`

- 工具 **@vue/test-utils**，配合 `mount` / `shallowMount`。
- **测交互而非实现**：点击 / 输入 / 提交，断言渲染结果与 emit 事件，不断言内部状态。
- **避免快照测试滥用**：快照失败不等于 bug，容易"重新生成"蒙混过关。仅在样式/结构稳定的纯展示组件用，且必须在 PR 中说明不可自动更新。
- 范围：`src/components/business/*` 封装组件、`src/components/ui/*` 二次封装 element-plus 的适配层。
- **不测** `views/<domain>/*.vue` 整页——整页交互走 E2E。

### 10.5 E2E 自动化测试 `[延伸]`

- 工具 **Playwright**（不选 Cypress：并行能力、多浏览器、与 Vite 生态契合度更优）。
- 目录：`e2e/`（项目根，独立于 `src/`），脚本 `pnpm test:e2e`。
- **只覆盖 P0 流程**，不追求全覆盖：
  1. 登录 → 主页加载
  2. 列表查询 → 详情 → 操作（创建/编辑/删除）
  3. 跨子应用联动（federation 跳转，如有）
- 触发时机：**发布前在 staging 跑一遍**，30 分钟内出结果。日常 PR 不跑（成本高）。
- `[延伸]` 数据隔离：每个 case 用独立测试账号 + 数据库清理脚本，不依赖前置 case 顺序。

### 10.6 CI 集成 `[延伸]`

| 阶段          | 触发           | 执行                                   | 时长目标 |
| ------------- | -------------- | -------------------------------------- | -------- |
| pre-commit    | `git commit`   | `lint-staged`（eslint + prettier）     | < 5s     |
| pre-push / PR | CI             | `pnpm typecheck && pnpm test:coverage` | < 3min   |
| release       | 手动 / staging | `pnpm test:e2e`                        | < 30min  |

- `[基线]` pre-commit 已就绪（husky + lint-staged）。
- `[延伸]` pre-push 钩子与 CI workflow 待接入，本阶段先靠本地自觉 + review 把关。

### 10.7 落地节奏

按性价比从高到低分四步，**每步独立可交付**，不混在一次 PR：

1. **基线工具链**：`vitest.config.ts` + 脚本 + 1 个示例测试（`src/utils/__tests__/demo.test.ts`）+ `typecheck` 脚本。
2. **核心 utils 单测**：覆盖 §10.3.3 前三项（日期、树、金额），核心模块覆盖率达标 50%。
3. **组件测试**：`components/business/*` 封装层，接入 @vue/test-utils。
4. **E2E P0**：Playwright + 1 条核心流程，staging 跑通。

> 每步落地后，在本节对应条目把 `[延伸]` 改为 `[基线]`，并补落地参照（文件路径、配置示例）——遵守 §11 变更约束。

---

## 11. 领域知识沉淀 `[基线]`

### 11.1 定位

`docs/knowledge/` 是项目的**领域知识库**，承载产品 PRD、技术设计、接口契约、业务术语等**非架构基线**的文档。架构基线（本文件 + `ai-code-conventions.md`）管"怎么写代码"，领域知识管"做什么、为什么、业务规则是什么"。

AI 在承接需求、改动业务域前，**必须先通过索引定位并阅读对应业务域的领域知识文档**，再进入实现阶段。无领域知识文档的业务域视为未沉淀，禁止直接编码。

### 11.2 目录结构

按业务域分文件夹，每个业务域一个目录，内放该域的 PRD / 技术设计 / 接口契约等：

```
docs/
└── knowledge/
    ├── README.md              # 索引入口，列出所有业务域 + 文档清单
    ├── order/                 # 订单域
    │   ├── prd.md             # 产品需求文档
    │   ├── design.md          # 技术设计文档
    │   ├── api-contract.md    # 接口/数据契约
    │   └── glossary.md        # 业务术语表（可选，术语多时单独建）
    ├── coupon-verify/         # 券核销域
    │   ├── prd.md
    │   └── design.md
    └── _shared/               # 跨域共享的术语表、枚举定义
        └── glossary.md
```

**命名约定**：

- 业务域文件夹名与 `src/views/<domain>/` 一致（如 `order` / `coupon-verify`），保持同构对应。
- 文档文件名固定为：`prd.md` / `design.md` / `api-contract.md` / `glossary.md`，禁止自由命名。
- 跨域共享知识放 `_shared/`（前缀 `_` 避免与业务域混淆）。

### 11.3 文档类型

| 类型          | 文件名            | 内容                                                       | 必备 |
| ------------- | ----------------- | ---------------------------------------------------------- | ---- |
| 产品需求      | `prd.md`          | 业务背景、功能点、验收标准、流程图、状态流转               | 是   |
| 技术设计      | `design.md`       | 方案选型、关键决策、依赖关系、风险点、与架构基线的差异说明 | 否   |
| 接口/数据契约 | `api-contract.md` | 接口路径、请求/响应结构、字段语义、枚举值、错误码          | 否   |
| 业务术语表    | `glossary.md`     | 业务专有名词解释、状态枚举、流转规则                       | 否   |

- **PRD 是必备文档**：新业务域开发前必须先沉淀 `prd.md`，否则视为需求未明确，不进入编码阶段。
- 简单业务域可只建 `prd.md`；复杂域按需补 `design.md` / `api-contract.md` / `glossary.md`。
- 文档内容用中文，结构与表格优先，避免长段落。

### 11.4 索引文件（`docs/knowledge/README.md`）

- 索引文件列出所有业务域及其文档清单，按业务域分组。
- 每个业务域条目包含：域名、一句话描述、文档链接、状态（沉淀中 / 已沉淀 / 已废弃）。
- 新增/变更文档时**同步更新索引**，索引与目录不一致视为文档失效。

索引文件模板：

```markdown
# 领域知识索引

> 本文件是 docs/knowledge/ 的入口，AI 承接需求时先读此处定位业务域文档。
> 业务域名与 src/views/<domain>/ 保持一致。

## 业务域清单

### order（订单域）

订单管理相关业务。

- [PRD](./order/prd.md) - 订单列表、详情、创建、状态流转
- [技术设计](./order/design.md) - 订单域架构与关键决策
- [接口契约](./order/api-contract.md) - 订单接口字段定义

**状态**：已沉淀

### coupon-verify（券核销域）

券码核销相关业务。

- [PRD](./coupon-verify/prd.md) - 券核销列表与核销流程

**状态**：已沉淀

## 共享知识

- [跨域术语表](./_shared/glossary.md) - 通用业务名词、全局枚举
```

### 11.5 AI 使用规则 `[基线]`

1. **承接需求时**：AI 收到业务需求后，先读 `docs/knowledge/README.md` 定位业务域，再读对应 `prd.md` 确认需求范围。
2. **需求未沉淀时**：若 `docs/knowledge/<domain>/` 不存在或缺少 `prd.md`，AI 主动提示用户"该业务域未沉淀领域知识，建议先补 PRD"，不直接进入编码。
3. **改动业务域时**：改动前先读该域的 `design.md` / `api-contract.md`，确认改动不破坏已有契约与设计决策。
4. **沉淀新文档时**：完成需求后，AI 主动建议用户沉淀或更新 `docs/knowledge/<domain>/` 下的文档，并同步更新索引。
5. **不跨域引用**：领域知识文档之间可引用（如 `order/design.md` 引用 `_shared/glossary.md`），但业务代码不依赖 `docs/` 内容——`docs/` 仅为开发指引，不进构建。

### 11.6 验证方式

- **目录存在性**：`docs/knowledge/` 与 `docs/knowledge/README.md` 必须存在，PR 中新增业务域但未同步新增对应 knowledge 目录视为不合规。
- **索引一致性**：索引列出的文档路径必须真实存在，review 时核对。
- **PRD 完备性**：新业务域 `prd.md` 至少包含「业务背景 / 功能点 / 验收标准」三节，缺一不可。
- **业务域对应**：`docs/knowledge/<domain>/` 的 `<domain>` 必须与 `src/views/<domain>/` 同名，不一致时 review 打回。

---

## 12. 变更约束

- 本文档变更需在 PR 中说明动机与影响面，不接受"顺手改一下"。
- 每个章节新增 `[基线]` 条目必须配套可验证的检查方式（lint 规则 / 评审 checklist / 构建报错）。
- `[延伸]` 项转为 `[基线]` 时，必须在同一次变更中给出落地参照（文件路径、代码示例）。

---

## 附录：章节状态速查

| 章节         | 状态          | 说明                          |
| ------------ | ------------- | ----------------------------- |
| §1 工程基建  | `[基线]`      | 已就绪，§1.2 env 集中读取待建 |
| §2 目录分层  | `[基线]`      | 现状迁移项见 §2.1 末          |
| §3 数据状态  | `[基线]`      | 持久化策略已明确              |
| §4 路由权限  | `[基线]`      | 文件路由已就绪，守卫待扩展    |
| §5 组件 UI   | `[基线]`      | 三层来源已明确                |
| §6 微前端    | `[基线]`      | host/remote 边界已明确        |
| §7 性能      | `[基线+延伸]` | chunk 拆分待配                |
| §8 可观测    | `[延伸为主]`  | 仅日志基线                    |
| §9 业务治理  | `[延伸]`      | 全部暂不实现                  |
| §10 测试体系 | `[基线+延伸]` | 工具链基线就绪，组件/E2E 延伸 |
| §11 领域知识 | `[基线]`      | docs/knowledge/ 目录待初始化  |
| §12 变更约束 | `[基线]`      | —                             |
