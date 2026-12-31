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
- @docs/knowledge/README.md
  领域知识索引入口。承接业务需求时先读此处定位业务域，再按索引指向读对应 `prd.md` 确认需求范围。详见架构基线 §11。

## 技术栈与约定

- 包管理固定 **pnpm**（lockfile 已存在，禁止混用 npm / yarn）。
- 路由基于 `unplugin-vue-router` 文件系统自动生成，页面用 `definePage()` 宏声明路由字段，**不再**手写 `routes/modules/*.ts`。
- 微前端 host（federation name `meta-app`），remote 前缀 `remoteApp`，已暴露 `JDHttp` / `JDTable` / `JDForm` / `JDButton`。
- `defHttp` 仅在 `src/apis/request.ts` 内包装使用，业务模块经 `apis/modules/<domain>` 调用，**禁止**在 views / components / 域内 api.ts 直接 import `defHttp`。
- 路径别名：`@` → `src`、`@r` → `src/router`、`@s` → `src/store`、`@a` → `src/apis`。新增别名需评审。

## 常用脚本

| 脚本                 | 作用                                     |
| -------------------- | ---------------------------------------- |
| `pnpm dev`           | 启动 Vite 开发服务器                     |
| `pnpm build`         | vue-tsc 类型检查 + 生产构建              |
| `pnpm typecheck`     | 独立类型检查（不产产物）                 |
| `pnpm lint`          | ESLint 检查                              |
| `pnpm lint:fix`      | ESLint 自动修复                          |
| `pnpm format`        | Prettier 格式化                          |
| `pnpm test`          | Vitest 单测                              |
| `pnpm test:coverage` | Vitest 覆盖率（门槛 30%）                |
| `pnpm test:e2e`      | Playwright E2E                           |
| `pnpm commit`        | 交互式生成 Conventional Commits 提交信息 |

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
