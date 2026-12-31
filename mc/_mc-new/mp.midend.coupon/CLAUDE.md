# template-crm

基于 **Vue 3.5 + Vite 7 + TypeScript 5.9 + Element Plus + Pinia + Vue Router + Module Federation** 的 CRM 模板项目。

本文件是 Claude Code 的项目入口，`@` 引用的文档会被自动加载进上下文。

## 文档索引

- @docs/architecture/frontend-architecture.md
  前端架构基线，管"分层 / 边界 / 选型"。包含：工程基建、目录分层、数据状态、路由权限、组件 UI、微前端、性能、可观测、测试体系、领域知识沉淀。每次改动前先看分层边界（§2.3）与变更约束（§12）。
- @docs/architecture/ai-code-conventions.md
  AI 生成代码硬约束，管"具体组件怎么写"。当前覆盖表格（分页器居右、操作列 fixed right、按钮 ≥4 折叠三点）、表单（labelWidth 110px / 140px 扩展）的统一约定与 AI 自检 checklist。生成列表页 / 表单页 / 详情页前必读。
- @docs/architecture/menu-architecture.md
  菜单架构说明，管"菜单外壳来源 + 事件契约 + mp-layout 边界"。本仓库菜单由外部 mp-layout Web Component 渲染，与架构基线 §4 规划的"前端自渲染菜单"模式不同，`menuVisible` / `menuIcon` 等字段当前 `[不实现]`。新增页面 / 改动菜单响应前必读。
- @docs/architecture/coupon-list-logic.md
  券模板列表逻辑，管"操作按钮可见性规则 + 优惠内容展示逻辑"。改、评审或排查券模板列表前必读。
- @docs/knowledge/README.md
  领域知识索引入口。承接业务需求时先读此处定位业务域，再按索引指向读对应 `prd.md` 确认需求范围。详见架构基线 §11。

## .joycode 资源接入

`.joycode/` 是 joycode 工具维护的资源目录，Claude Code 通过以下方式接入：

### Skills（可调用）

`.joycode/skills/` 下的 skill 通过 `scripts/sync-joycode-skills.sh` 同步到 `.claude/skills/`（已 gitignore，本地生成）。`pnpm install` 触发 `prepare` 钩子自动同步，也可手动 `pnpm sync:skills`。

同步后 Claude Code 的 Skill 工具可识别并调用以下 skill：

- `vue-form-page` — Vue 3 + Element Plus 表单提交页生成指南
- `vue-table-form-page` — Vue 3 + Element Plus「筛选表单 + 数据表格」页生成指南
- `layout-skill` — mp-layout 布局系统快速接入指南
- `mf-enum-integration` — 模块联邦远端枚举接入指南
- `mf-project-selector` — 模块联邦组织架构选择器接入指南

`.joycode/skills/` 内容变更后，重新执行 `pnpm sync:skills` 即可生效。

### Rules（按需读取）

`.joycode/rules/` 下的 `.mdc` 规则文件**不自动加载**，需要确认某项规范细节时按需 Read：

| 规则文件                          | 用途                                                                 |
| --------------------------------- | -------------------------------------------------------------------- |
| `.joycode/rules/前端架构.mdc`     | 前端架构基线（与 `docs/architecture/frontend-architecture.md` 同源） |
| `.joycode/rules/AI生成规范.mdc`   | AI 生成代码规范（表格 / 表单约定）                                   |
| `.joycode/rules/Vue规范.mdc`      | Vue 组件写法约定                                                     |
| `.joycode/rules/JS规范.mdc`       | JavaScript / TypeScript 写法约定                                     |
| `.joycode/rules/CSS规范.mdc`      | CSS / 样式约定                                                       |
| `.joycode/rules/HTML规范.mdc`     | HTML 模板约定                                                        |
| `.joycode/rules/菜单架构.mdc`     | 菜单外壳 + mp-layout 事件契约                                        |
| `.joycode/rules/Mock接口规范.mdc` | Mock 数据结构与接口对齐约定                                          |
| `.joycode/rules/团队规范.mdc`     | 团队协作约定                                                         |
| `.joycode/rules/领域知识索引.mdc` | 业务域知识索引入口                                                   |

> 注：`.joycode/rules/` 与 `docs/architecture/` 部分内容同源但维护方不同，冲突时以 `docs/architecture/` 为准（本仓库架构基线）。

## 技术栈与约定

- 包管理固定 **pnpm**（lockfile 已存在，禁止混用 npm / yarn）。
- 路由基于 `unplugin-vue-router` 文件系统自动生成，页面用 `definePage()` 宏声明路由字段，**不再**手写 `routes/modules/*.ts`。
- 微前端 host（federation name `meta-app`），remote 前缀 `remoteApp`，已暴露 `JDHttp` / `JDTable` / `JDForm` / `JDButton`。
- `defHttp` 仅在 `src/apis/request.ts` 内包装使用，业务模块经 `apis/modules/<domain>` 调用，**禁止**在 views / components / 域内 api.ts 直接 import `defHttp`。
- 路径别名：`@` → `src`、`@r` → `src/router`、`@s` → `src/store`、`@a` → `src/apis`。新增别名需评审。

## 跨文件架构事实

以下事实单看一个文件看不出来，跨多个文件组合才能理解，改动前必须知道：

- **应用基路径**：`vite.config.ts` 的 `base: '/a/mpv-coupon'`，所有路由 / 资源都在 `/a/mpv-coupon/...` 下；`router/index.ts` 用 `createWebHistory(import.meta.env.VITE_local)` 保持一致。
- **dev server 不是 localhost**：`vite.config.ts` 的 `server.host: 'f.mp-midend-t.mallcoo.net'`、`port: 8888`。必须用该域名访问，因为 `mp-layout` 脚本、`remoteApp/remoteEntry.js` 都依赖 mallcoo 域名Cookie / 同源策略。`/a/base` 代理到 `mp-midend-t.mallcoo.net` 拿 remoteEntry，`/api/mpv-coupon` 代理到 `localhost:8080` 走本地后端。
- **菜单外壳是外部 Web Component**：`index.html` 注入 `<script src="<%= resUrl %>/mp/layout/index.js">`，模板变量 `<%= resUrl %>` / `<%= jsversion %>` 由 `vite.config.ts` 的内联 `htmlInjectPlugin` 替换。`App.vue` 用 `<mp-layout :app-id="appId">` 包裹 `<RouterView>`，`withLayout = route.meta?.layout !== false`（`meta.layout = false` 关闭外壳，用于登录 / 空白页）。
- **mp-layout ↔ Vue 事件桥**：`src/utils/mp-layout.ts` 在 `document` 上监听 `submenu-click`（`detail.url` → `router.getRoutes()` 按 `includes` 匹配 → `router.push`）和 `menu-loaded`（`detail.menuList` → `userStore.setMenu`）。业务代码**禁止**直接监听这两个事件，统一走 `utils/mp-layout.ts`。详见 `menu-architecture.md` §3。
- **自动引入范围**：`vite.config.ts` 的 `AutoImport` 扫描 `src/apis` + `src/utils` 命名导出，这些标识符**全局可用无需 import**（`defHttp` / `useVModel` / `handlerExportCommon` 等）。`eslint.config.ts` 读取 AutoImport 生成的 `.eslintrc-auto-import.json` 注册全局，避免 `no-undef` 误报；该文件首次 `pnpm dev` 后才生成，缺失时 eslint 回退空对象。
- **接口双层响应包装**：外层 `{ m, d, e }`（`defHttp` 解包到 `d`），内层 `{ bizCode, msg, data }`（`bizCode !== 1` 抛错）。`apis/<domain>/index.ts` 普遍定义 `couponPost<T>` 之类的 helper 统一解包，新写接口按此模式。文件上传走 `fetch` 不走 `defHttp`（避免 axios 序列化 FormData），见 `apis/couponTemplate/index.ts` `importThirdVCode`。
- **`envconfig.ts` 双源读取**：`src/utils/envconfig.ts` 优先读 `window.MallcooAPi.VITE_*`（基座注入），否则回退 `import.meta.env.VITE_*`。生产环境域名由基座 window 注入，不是 `.env.production`。
- **路由生成排除项**：`VueRouter` 配置 `exclude: ['**/couponTemplate/VoucherForm.vue']`——`VoucherForm.vue` 是组件不是页面，被 `Create.vue` / `Modify.vue` 直接 import，不进路由表。新增"组件型 .vue"到 `src/views/` 下时需同步加 exclude，否则会被当成页面生成路由。
- **Pinia store 双导出**：每个 store 模块同时导出 `useXxxStore`（setup 内用）和 `useXxxStoreWithOut()`（非 setup 上下文用，如 `utils/mp-layout.ts` 监听器、路由守卫），后者内部 `useXxxStore(store)` 传入已创建的 pinia 实例。

## 常用脚本

| 脚本                          | 作用                                                                                |
| ----------------------------- | ----------------------------------------------------------------------------------- |
| `pnpm dev`                    | 启动 Vite 开发服务器（域名 `f.mp-midend-t.mallcoo.net`）                            |
| `pnpm build`                  | vue-tsc 类型检查 + 生产构建                                                         |
| `pnpm typecheck`              | 独立类型检查（不产产物）                                                            |
| `pnpm lint` / `pnpm lint:fix` | ESLint 检查 / 自动修复                                                              |
| `pnpm format`                 | Prettier 格式化                                                                     |
| `pnpm test`                   | Vitest 单测（跑全部 `*.test.ts` / `*.spec.ts`）                                     |
| `pnpm test <file>`            | 跑单个测试文件，如 `pnpm test src/utils/__tests__/foo.ts`                           |
| `pnpm test -t "<name>"`       | 按用例名过滤，如 `pnpm test -t "formatDate"`                                        |
| `pnpm test:coverage`          | Vitest 覆盖率（门槛 30%，覆盖范围仅 utils/store/apis/components）                   |
| `pnpm test:e2e`               | Playwright E2E（`./e2e`，webServer 自动起 dev）                                     |
| `pnpm pa <cmd>`               | `phil admin` CLI：`git-commit` / `changelog` / `cleanup` / `release` / `update-pkg` |
| `pnpm commit`                 | 等价 `pnpm pa git-commit`，交互式生成 Conventional Commits                          |

## 提交规范

- Conventional Commits（feat / fix / chore / refactor / docs / test / build / ci / perf / optimize / typo / revert / feat-wip）。
- 已注册 scope：`projects` / `packages` / `components` / `hooks` / `utils` / `types` / `styles` / `deps` / `release` / `other`。
- husky + commitlint + lint-staged 已就绪，`pre-commit` 自动跑 eslint + prettier。
- **Claude 不执行 git commit / push**，需要提交时由用户自行操作。

## 工作约束

- 改动前先读对应架构章节，确认是否触碰分层边界（§2.3）。
- 生成表格 / 表单代码前必读 `ai-code-conventions.md`，按 §3 checklist 自检。
- 新增页面 / 改动菜单响应 / 改动 mp-layout 接入前必读 `menu-architecture.md`，确认 `definePage` 字段（只需 `name` + `meta.title`）与事件契约（菜单外包给 mp-layout，不实现 `menuVisible` / `menuIcon`）。
- 承接业务需求时先读 `docs/knowledge/README.md` 定位业务域，再读对应 `prd.md`；业务域未沉淀 PRD 时主动提示用户先补全（见架构基线 §11）。
- 新增 `[基线]` 条目需配套可验证检查方式（lint 规则 / checklist / 构建报错）。
- `[延伸]` 转 `[基线]` 时必须在同一次变更中给出落地参照（文件路径、代码示例）。
- TS 错误即构建失败，不允许 `// @ts-ignore` 屏蔽；`any` 只允许在 `.d.ts` 声明 remote 模块时使用。

<!-- teamstudio:start -->
<!-- 此区块由 ctx sync 自动维护，请勿手动修改 -->

@AGENTS.md
<!-- teamstudio:end -->
