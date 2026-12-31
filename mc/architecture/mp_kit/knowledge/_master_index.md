# mp_kit 知识库主索引

> 本项目是基于 **unplugin-vue-router** 的 Vue3 后台管理系统脚手架。
> AI 请从本索引开始导航，逐级定位所需知识。

## 导航规则

1. 读取本索引，确定目标主题
2. 进入对应主题的 `index.md`，找到具体词条
3. 读取词条页获取详细知识

---

## 主题目录

| 主题 | 路径 | 描述 | 词条数 |
|------|------|------|--------|
| 技术架构 | [wiki/architecture/index.md](wiki/architecture/index.md) | 技术栈、目录结构、模块职责 | 3 |
| 文件系统路由 | [wiki/routing/index.md](wiki/routing/index.md) | unplugin-vue-router 核心用法、definePage、路由命名规范 | 4 |
| 权限控制 | [wiki/permissions/index.md](wiki/permissions/index.md) | RBAC 方案、导航守卫、菜单过滤 | 3 |
| 常量与枚举 | [wiki/constants/index.md](wiki/constants/index.md) | src/constants/ 管理规范、枚举两种写法 | 2 |
| 构建与配置 | [wiki/config/index.md](wiki/config/index.md) | vite.config.ts、自动导入链路、TypeScript 配置 | 3 |

---

## 关键决策速查

> 这里列出项目中最重要的技术选型决策，方便 AI 快速定位。

| 问题 | 决策 | 详情 |
|------|------|------|
| 路由元信息怎么写？ | 使用 `definePage()` 宏，不用 `<route>` 块 | [[define-page]] |
| `VueRouterAutoImports` 从哪里导入？ | 从主包 `unplugin-vue-router` 导入，不是 `/vite` 子入口 | [[vite-config]] |
| 枚举用 enum 还是 as const？ | 两者均可，as const 推荐（类型更精确）| [[enum-pattern]] |
| 常量放哪里？ | `src/constants/`，按类型分文件，通过 `index.ts` 统一导出 | [[constants-structure]] |
| 权限控制怎么做？ | 运行时：导航守卫拦截 + 侧边菜单过滤，不做动态 addRoute | [[rbac-design]] |

---

## 已知问题与修复记录

| 问题 | 原因 | 修复 | 状态 |
|------|------|------|------|
| `Cannot find name 'definePage'` | AutoImport 未注册 VueRouterAutoImports | vite.config.ts 引入并注册 | ✅ 已修复 |
| `VueRouterAutoImports` 导出路径错误 | 误从 `unplugin-vue-router/vite` 导入 | 改为从主包 `unplugin-vue-router` 导入 | ✅ 已修复 |