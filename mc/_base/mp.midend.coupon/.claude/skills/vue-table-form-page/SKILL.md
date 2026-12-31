---

name: vue-table-form-page
description: >
基于 Vue 3 + Element Plus 的「筛选表单 + 数据表格」页面模块生成指南。
当用户需要创建包含查询表单、数据表格、分页器的列表页时使用此 skill，
涵盖普通筛选、高级筛选展开/折叠、分组表头、枚举映射常量、API 封装、
TypeScript 类型定义、Vitest 单元测试等完整模块结构。
当用户提到新建列表页、表格页、查询页、筛选加表格、CRM 列表、
管理后台列表、带搜索的表格时，应激活此 skill。
metadata:
short-description: Vue3 + Element Plus 表格+表单列表页生成
---

# Vue 表格 + 表单列表页生成指南

## 模板文件

`templates/` 目录包含来自真实项目的完整源码，生成新页面时直接读取对应文件作为参照：

- `templates/List.vue` — 页面主组件（单 el-card + h3 标题 + el-divider 分割 + 栅格筛选表单 + 分组表头表格 + 分页器）
- `templates/types.ts` — 域内私有类型（re-export 全局 `@/types/<domain>`）
- `templates/constants.ts` — 枚举映射 + 下拉选项 + toOptions 工具
- `templates/__tests__/constants.spec.ts` — 常量单元测试
- `templates/__tests__/List.spec.ts` — 组件单元测试

> 接口层模板不在 `templates/` 中，按下方"目标模块结构"在 `src/apis/<domain>/` 下生成。

## 目标模块结构

```
mock/<domain>/
└── index.ts          ← vite-plugin-mock 接口（响应结构 { m, e, d }）

src/types/
└── <domain>.ts       ← 跨域共享类型（接口 DTO + 业务实体 + UI 查询入参）

src/apis/
└── <domain>/
    ├── index.ts      ← 业务域唯一接口出口（调用 defHttp，承担响应解包/入参转换/DTO 转换）
    └── __tests__/
        └── index.spec.ts

src/views/<domain>/
├── List.vue
├── types.ts          ← 域内私有类型（re-export @/types/<domain>，保持域内 import 路径稳定）
├── constants.ts
└── __tests__/
    ├── constants.spec.ts
    └── List.spec.ts
```

## 单一 API 层职责

`src/apis/<domain>/index.ts` 是业务域的**唯一接口出口**，承担三件事：

| 职责                   | 说明                                                                                      |
| ---------------------- | ----------------------------------------------------------------------------------------- |
| 响应解包               | `ApiEnvelope<T>` → 业务模型 `T`，统一 `?? []` / `?? 0` / `?? false` 兜底                  |
| UI 入参 → API 入参转换 | `XxxQuery`（含 `''` 枚举、`dateRange`）→ `XxxListParams`（`undefined` 枚举、`start/end`） |
| DTO 转换（占位）       | 后端原始数据 → 前端业务模型，预留 `transformItem` 钩子，真实后端对接时无需改调用方        |

**禁止**在 views / components / 域内 store 直接 import `defHttp` 或 `@/apis/index`，统一走 `@a/<domain>`。
**禁止**在 `src/views/<domain>/` 下建 `api.ts` 作为视图层薄封装——接口出口唯一，避免双层。

## 生成流程

1. **读取模板**：先读取 `templates/` 下对应文件，理解完整结构
2. **收集业务信息**：确认域名、表格字段、筛选字段、枚举值、API 方法名
3. **按文件逐一生成**：
   - `mock/<domain>/index.ts`（mock 接口）
   - `src/types/<domain>.ts`（跨域共享类型：DTO + 实体 + UI Query + ApiEnvelope）
   - `src/apis/<domain>/index.ts`（业务域唯一接口出口）
   - `src/apis/<domain>/__tests__/index.spec.ts`（接口层单测，mock `@/apis/index` 的 `defHttp`）
   - `src/views/<domain>/types.ts`（re-export `@/types/<domain>`）
   - `src/views/<domain>/constants.ts`
   - `src/views/<domain>/List.vue`
   - `src/views/<domain>/__tests__/constants.spec.ts`
   - `src/views/<domain>/__tests__/List.spec.ts`

## 核心约定

- `mock/<domain>/index.ts`：使用 `vite-plugin-mock` 的 `MockMethod[]` 格式；响应结构统一为 `{ m: 0, e: '', d: <业务数据> }`；根据业务字段生成贴近真实的占位数据；URL 与 `src/apis/<domain>/index.ts` 中的请求路径保持一致
- `src/types/<domain>.ts`：枚举用联合类型不用 enum；查询参数枚举字段加 `| ''`；导出 `ApiEnvelope<T>` 给 apis 层用；禁止跨域 import
- `src/apis/<domain>/index.ts`：用 `defHttp`（来自 `@/apis/index`）发起请求；参数类型用 `src/types/<domain>` 中的 `XxxListParams`；返回类型用 `XxxListResult`；响应解包用 `?? []` / `?? 0`；预留 `transformItem` 做 DTO 转换
- `src/views/<domain>/types.ts`：re-export `@/types/<domain>` 中的类型，保持域内 `import type { XxxItem } from './types'` 路径稳定；不新增类型定义
- `src/views/<domain>/constants.ts`：`toOptions` 在每个文件内部定义不跨域复用；带 tag 用 `{ label; tagType }` 对象
- `List.vue`：
  - 整体布局：单个 `<el-card style="margin: 0 12px">` 包裹所有内容
  - 每个功能区域用 `<h3>` 标题 + `<el-divider />` 分割（标题和分割线必须有）
  - 筛选表单使用 `el-row` / `el-col` 栅格布局（非 inline），`label-width="120px"`
  - 高级筛选用 `v-if="advanced"` 展开/折叠，切换按钮放在查询/重置按钮同一行
  - **el-table 不放在 el-form-item 中**，直接作为 el-card 的子元素
  - 操作按钮区（导出等）与筛选表单之间用 `<el-divider />` 分隔
  - API 调用从 `@a/<domain>` import，**不从 `./api` import**（域内无 `api.ts`）
  - 表格列模板插槽参数**不加类型注解**，使用 `as` 断言：`<template #default="{ row }">` + `(row as XxxItem).field`，避免与 Element Plus 内部插槽类型 `DefaultRow` 冲突导致 TS 报错
  - `handleSearch` / `handleReset` / `handleSizeChange` 均重置 `query.page = DEFAULT_PAGINATION.page`
  - `handleReset` 使用 `formRef.value?.resetFields()` 重置表单
  - 查询/重置按钮使用 `round plain type="primary"` 样式，与项目整体风格保持一致
  - API 调用用 try/catch/finally，finally 重置 loading
  - 用 `definePage` 宏声明路由 name 和 `meta.title`
  - 分页器直接使用 `el-pagination`，保留 `prev-text="上一页" next-text="下一页"` 和 `layout="prev, pager, next, sizes"` 配置，`background` 取自 `DEFAULT_PAGINATION.background`
- 测试：
  - `apis/<domain>/__tests__/index.spec.ts`：mock `@/apis/index` 的 `defHttp`，断言请求参数与响应解包
  - `views/<domain>/__tests__/List.spec.ts`：mock `@a/<domain>` 模块（**不是** `../api`），`@vue/test-utils` mount + 全局注册 `element-plus`
