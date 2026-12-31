# 前端模板规范仓库

用于约束 AI 在 TeamStudio 中进行前端代码生成行为的规范集合。本仓库作为 TeamStudio 项目模板的 skills 与 rules 来源，AI 在生成 Vue 3 + Element Plus 项目代码时遵循此处的约定。

## 内容构成

- `skills/` — Skill 文档，按用户输入自动匹配激活，提供页面生成与组件接入的完整流程
- `rules/` — 编码规范（`.mdc` 格式），按文件 glob 自动应用，约束具体代码风格与结构
- `docs/` — 架构与领域知识主源文档，被 `rules/` 中的入口文件通过 `@` 引用

## Skills 一览

### 页面生成

| Skill | 用途 | 触发关键词 |
| --- | --- | --- |
| [`vue-table-form-page`](skills/vue-table-form-page/SKILL.md) | 生成「筛选表单 + 数据表格 + 分页器」列表页 | 列表页、表格页、查询页、筛选加表格、CRM 列表、管理后台列表 |
| [`vue-form-page`](skills/vue-form-page/SKILL.md) | 生成表单录入/编辑/新增页（含校验、多选、动态字段、嵌套表格） | 新建表单页、编辑页、详情录入页、新增页面、数据录入表单 |

### 模块联邦（MF）组件接入

| Skill | 用途 | 触发关键词 |
| --- | --- | --- |
| [`mf-enum-integration`](skills/mf-enum-integration/SKILL.md) | 接入 `crm.base` 基座 `./JDEnums` 远端枚举 | 接入 MF 枚举、使用远端枚举、remoteApp 引入枚举 |
| [`mf-cropper-integration`](skills/mf-cropper-integration/SKILL.md) | 接入 `./JDCropper` 图片裁剪组件 | 接入图片裁剪、头像裁剪、jd-cropper |
| [`mf-richtext-integration`](skills/mf-richtext-integration/SKILL.md) | 接入 `./JDRichText` 富文本编辑器 | 接入富文本、接入 jd-richText、远程编辑器 |
| [`mf-project-selector`](skills/mf-project-selector/SKILL.md) | 接入 `jd-project-selector` 组织架构选择器 | 接入项目选择器、组织架构选择、选项目/项目组 |

### 布局接入

| Skill | 用途 | 触发关键词 |
| --- | --- | --- |
| [`layout-skill`](skills/layout-skill/SKILL.md) | 集成 `mp-layout` 布局系统（Vue CLI / Vite / .NET） | 接入布局系统、mp-layout 组件、菜单管理 |

## Rules 一览

### 编码规范（按文件类型自动应用）

| 规则 | 适用范围 | 核心约束 |
| --- | --- | --- |
| [`HTML规范`](rules/HTML规范.mdc) | HTML 文档 | HTML5 文档类型、UTF-8、语义化标签 |
| [`CSS规范`](rules/CSS规范.mdc) | 样式代码 | 命名、格式、性能最佳实践 |
| [`JS规范`](rules/JS规范.mdc) | JavaScript/TypeScript | 变量声明、基础语法、强制项 ❤️ |
| [`Vue规范`](rules/Vue规范.mdc) | Vue 2/3 组件 | 组件命名、结构、生命周期 |
| [`Mock接口规范`](rules/Mock接口规范.mdc) | `mock/**/*.ts` | 响应结构 `{ m, e, d }`、`m===1` 为成功 |

### 架构与流程规范

| 规则 | 用途 |
| --- | --- |
| [`前端架构`](rules/前端架构.mdc) | 目录分层、接口层边界、路由、状态、领域知识——AI 改动 `src/` 前必读 |
| [`菜单架构`](rules/菜单架构.mdc) | mp-layout 外壳、`definePage` 字段、事件契约、状态管理 |
| [`AI生成规范`](rules/AI生成规范.mdc) | AI 生成 views/components 时的表格、表单核心约束速查 |
| [`团队规范`](rules/团队规范.mdc) | 命名、Git、代码评审、强制项 ❤️ |
| [`领域知识索引`](rules/领域知识索引.mdc) | 业务域 PRD 定位规则，承接需求前先读 |

## Docs 一览

主源文档，被 `rules/` 中对应入口文件通过 `@../docs/...` 引用。

| 文档 | 用途 | 关联 rule |
| --- | --- | --- |
| [`docs/architecture/frontend-architecture.md`](docs/architecture/frontend-architecture.md) | 前端架构基线：目录分层、接口层边界、路由、状态、领域知识 | `rules/前端架构.mdc` |
| [`docs/architecture/menu-architecture.md`](docs/architecture/menu-architecture.md) | 菜单架构：mp-layout 外壳、definePage 字段、事件契约 | `rules/菜单架构.mdc` |
| [`docs/architecture/ai-code-conventions.md`](docs/architecture/ai-code-conventions.md) | AI 生成表格/表单代码的具体约定 | `rules/AI生成规范.mdc` |
| [`docs/knowledge/README.md`](docs/knowledge/README.md) | 业务域索引：承接需求先读此文件定位业务域 PRD | `rules/领域知识索引.mdc` |

## 目录结构

```
front-template/
├── README.md                         ← 本文件
├── docs/                             ← 架构与领域知识主源（被 rules @ 引用）
│   ├── architecture/
│   │   ├── frontend-architecture.md
│   │   ├── menu-architecture.md
│   │   └── ai-code-conventions.md
│   └── knowledge/
│       └── README.md
├── skills/                            ← Skill 文档（按用户输入激活）
│   ├── vue-form-page/
│   │   ├── SKILL.md
│   │   └── templates/                ← 真实项目源码模板（生成新页面时参照）
│   │       ├── Form.vue
│   │       ├── types.ts
│   │       ├── constants.ts
│   │       └── __tests__/Form.spec.ts
│   ├── vue-table-form-page/
│   │   ├── SKILL.md
│   │   └── templates/
│   │       ├── List.vue
│   │       ├── types.ts
│   │       ├── constants.ts
│   │       └── __tests__/
│   │           ├── List.spec.ts
│   │           └── constants.spec.ts
│   ├── mf-enum-integration/SKILL.md
│   ├── mf-cropper-integration/SKILL.md
│   ├── mf-richtext-integration/SKILL.md
│   ├── mf-project-selector/SKILL.md
│   └── layout-skill/SKILL.md
└── rules/                            ← 编码规范（按 glob 自动应用）
    ├── HTML规范.mdc
    ├── CSS规范.mdc
    ├── JS规范.mdc
    ├── Vue规范.mdc
    ├── Mock接口规范.mdc
    ├── 前端架构.mdc
    ├── 菜单架构.mdc
    ├── AI生成规范.mdc
    ├── 团队规范.mdc
    └── 领域知识索引.mdc
```

## 使用方式

在 TeamStudio 中创建新项目时，将本仓库的 `skills/` 与 `rules/` 目录作为项目 `.claude/` 的来源：

- `skills/` → `.claude/skills/`：AI 根据用户输入自动匹配对应 skill 的 `description` 字段并激活
- `rules/` → `.claude/rules/`（或 joycode 等价目录）：按 frontmatter `globs` 字段自动应用到匹配的文件

## 核心约定

- **单一 API 层**：业务域接口出口唯一在 `src/apis/<domain>/index.ts`，禁止在 views 层直接 import `defHttp`
- **类型分层**：跨域共享类型放 `src/types/<domain>.ts`，域内私有类型 re-export 全局类型保持 import 路径稳定
- **Mock 响应结构**：统一 `{ m, e, d }` 信封格式（`m`=状态码，`e`=错误信息，`d`=业务数据，`m===1` 为成功）
- **MF 组件不重复封装**：基座已暴露的组件直接 `import('remoteApp/xxx')` 消费端不再 copy
- **测试要求**：每个业务域需包含 constants 单测和组件单测（Vitest + @vue/test-utils）
- **命名规范**：目录/文件用 camelCase，Vue 组件用 PascalCase，禁止 kebab-case
