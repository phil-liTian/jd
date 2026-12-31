---
name: 目录结构规范
description: src/ 下各目录的用途、约定及禁止事项
type: concept
status: confirmed
updated: 2026-06-11
source: readme.md#二、项目目录结构
tags: [directory, structure, convention]
---

## 定义

项目的目录结构遵循"职责单一、按类型分层"原则，各目录有明确的用途边界。

## 核心要点

```
src/
├── pages/          # ⭐ 路由页面（文件名即路由路径，不可放非页面组件）
├── layouts/        # 布局组件（DefaultLayout / BlankLayout，非自动路由）
├── components/     # 公共业务组件（common/ 通用，business/ 业务专用）
├── store/          # Pinia 状态（modules/ 按业务模块拆分）
├── api/            # Axios 请求模块（request.ts 封装 + 业务接口文件）
├── utils/          # 工具函数（auth.ts / permissions.ts / menu.ts）
├── constants/      # 常量与枚举（enums / system / http / regexp / options）
├── types/          # TypeScript 类型声明（global.d.ts 全局类型扩展）
└── router/         # 路由实例 + 导航守卫（仅 index.ts，不写 routes 数组）
```

## 各目录约定

| 目录 | 存放什么 | 禁止存放 |
|------|---------|---------|
| `pages/` | 路由页面组件 | 非页面的复用组件 |
| `layouts/` | 布局容器组件 | 业务逻辑、状态管理 |
| `components/` | 可复用组件 | 路由页面、状态管理 |
| `store/` | Pinia store | 直接调用 API，改用 actions 封装 |
| `api/` | 接口函数 | 业务逻辑、状态更新 |
| `utils/` | 纯函数工具 | 常量、枚举（归 constants/） |
| `constants/` | 常量、枚举、选项 | 函数（归 utils/），类型（归 types/） |
| `types/` | interface / type | 运行时值（归 constants/） |
| `router/` | 路由守卫 | routes 数组定义（由 unplugin-vue-router 自动生成） |

## 自动生成文件（不可手动修改）

| 文件 | 生成时机 | 用途 |
|------|---------|------|
| `src/typed-router.d.ts` | `npm run dev` 首次启动 | 路由类型，RouteNames / RouteParams |
| `src/auto-imports.d.ts` | dev server 启动 | 自动导入的全局类型声明 |
| `src/components.d.ts` | dev server 启动 | 组件自动导入声明 |

## 相关词条

- [[module-boundaries]]
- [[constants-structure]]
- [[file-system-routing]]