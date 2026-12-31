---
name: 技术栈总览
description: 项目所有依赖的技术选型、版本要求及各自职责
type: concept
status: confirmed
updated: 2026-06-11
source: readme.md#一、技术栈清单
tags: [vue3, vite, typescript, element-plus, pinia, axios]
---

## 定义

mp_kit 是一个 Vue3 后台管理系统脚手架，以文件系统路由（unplugin-vue-router）为核心区别于传统方案。

## 核心要点

| 类别 | 技术 | 版本 | 职责 |
|------|------|------|------|
| 框架 | Vue 3 | ^3.4.0 | UI 渲染，Composition API |
| 构建 | Vite | ^5.0.0 | 开发服务器、生产打包 |
| 路由 | vue-router + unplugin-vue-router | ^4.4.0 / ^0.13.0 | **文件系统自动路由**，零手写 routes 数组 |
| 状态管理 | Pinia | ^2.1.0 | 用户 token、权限、用户信息 |
| UI 库 | Element Plus | ^2.8.0 | 表单、表格、菜单等业务组件 |
| 语言 | TypeScript | ^5.0.0 | 类型安全 |
| HTTP | Axios | ^1.6.0 | 请求封装，Token 注入，错误处理 |
| 自动导入 | unplugin-auto-import / unplugin-vue-components | 可选 | 减少手动 import |

## 与传统 Vue3 项目的核心区别

- ❌ 传统方案：手动维护 `routes` 数组，`router.addRoute()` 实现动态路由
- ✅ 本项目：`src/pages/` 目录即路由，构建时自动生成 `typed-router.d.ts`
- 权限控制不靠动态 addRoute，而是靠**导航守卫拦截 + 菜单过滤**

## 相关词条

- [[directory-structure]]
- [[vite-config]]
- [[rbac-design]]