# mp_kit — AI 协作配置文件（CLAUDE.md）

> 本文件是项目的 AI 协作"宪法"，定义了 AI 在此项目中的操作准则。请在开始任何任务前读取本文件。

## 项目概述

**mp_kit** 是一个基于 `unplugin-vue-router` 的 Vue3 后台管理系统脚手架，核心特点：
- 文件系统路由：`src/pages/` 目录结构即路由配置，无需手动维护 routes 数组
- TypeScript 严格类型安全：路由参数、名称均有编译期检查
- RBAC 权限：运行时导航守卫拦截 + 菜单过滤，非动态 addRoute

## 知识库

AI 工作前请先读取：`knowledge/_master_index.md` → 按主题导航至具体词条。

## 硬性约束（禁止违反）

1. **禁止手动修改以下自动生成文件**：
   - `src/typed-router.d.ts`
   - `src/auto-imports.d.ts`
   - `src/components.d.ts`

2. **禁止在页面组件中使用 `<route>` 块**，统一使用 `definePage()` 宏（详见 [[define-page]]）

3. **禁止在业务代码中硬编码状态值**，必须从 `src/constants/` 导入

4. **VueRouterAutoImports 必须从主包导入**：
   ```typescript
   // ✅ 正确
   import { VueRouterAutoImports } from 'unplugin-vue-router'
   // ❌ 错误（该子入口不导出此对象）
   import { VueRouterAutoImports } from 'unplugin-vue-router/vite'
   ```

5. **Vite 插件顺序**：`VueRouter()` 必须在 `vue()` 之前注册

6. **不得向 `router/index.ts` 中手动添加 routes 数组**，路由完全由 `src/pages/` 目录生成

## 代码风格约定

| 项目 | 约定 |
|------|------|
| 语言 | TypeScript，严格模式 |
| 组件 API | `<script setup lang="ts">` |
| 路由元信息 | `definePage()` 置于 script 顶部 |
| 常量命名 | UPPER_SNAKE_CASE |
| 组件命名 | PascalCase |
| 页面文件 | kebab-case |
| API 函数 | camelCase + `Api` 后缀 |
| Git 提交 | Conventional Commits |

## 新增页面清单

每次新增页面组件时，AI 需确认以下项：

- [ ] 文件名符合命名规范（动态参数用有意义名词，如 `[userId].vue`）
- [ ] `definePage()` 已在 script 顶部声明 `meta.title`、`meta.permission`、`meta.requiresAuth`
- [ ] 需要在菜单隐藏的页面（详情页、表单页）已设置 `meta.hidden: true`
- [ ] 涉及状态值的地方从 `@/constants` 导入，未硬编码

## 目录速查

```
src/
├── pages/       路由页面（文件名=路由路径）
├── constants/   常量、枚举（禁止硬编码状态值）
├── store/       Pinia 状态（通过 actions 调用 api）
├── api/         HTTP 接口函数（纯函数，不持有状态）
├── utils/       工具函数（无副作用纯函数）
├── router/      路由守卫（不写 routes）
└── layouts/     布局组件（DefaultLayout / BlankLayout）
```