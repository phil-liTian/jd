# Redux Toolkit 项目结构

## 项目概述

Redux Toolkit 是 Redux 的官方工具包，提供了一系列实用工具来简化 Redux 开发，是编写 Redux 逻辑的标准方式。

---

## 目录结构

```
redux-toolkit/
├── _artifacts/          # 技能工件目录
├── .codesandbox/        # CodeSandbox CI 配置
├── .github/             # GitHub 配置
│   └── workflows/       # GitHub Actions 工作流
├── .joycode/            # JoyCode 记忆和规则配置
├── .yarn/               # Yarn 包管理器配置
│   ├── patches/         # 补丁文件
│   └── releases/        # Yarn 发布版本
├── docs/                # 文档目录
├── examples/            # 示例项目
├── packages/            # 核心包源码
├── skills/              # 技能文档
└── website/             # Docusaurus 网站源码
```

---

## 核心目录详解

### 1. `packages/` - 核心包

| 包名 | 说明 |
|------|------|
| `toolkit/` | Redux Toolkit 核心库 |
| `rtk-codemods/` | Redux Toolkit 代码转换工具 |
| `rtk-query-codegen-openapi/` | OpenAPI 自动生成 RTK Query 类型 |
| `rtk-query-graphql-request-base-query/` | GraphQL 请求基础查询 |

### 2. `docs/` - 文档目录

```
docs/
├── api/                 # API 文档
│   ├── createAction.mdx
│   ├── createAsyncThunk.mdx
│   ├── createEntityAdapter.mdx
│   ├── createReducer.mdx
│   ├── createSlice.mdx
│   └── ...
├── introduction/        # 入门介绍
├── rtk-query/          # RTK Query 文档
│   ├── api/            # API 文档
│   ├── usage/          # 使用指南
│   └── internal/       # 内部实现
├── tutorials/          # 教程文档
├── usage/              # 使用指南
├── components/         # React 组件
└── assets/            # 静态资源
```

### 3. `examples/` - 示例项目

| 示例 | 说明 |
|------|------|
| `action-listener/` | 演示 `createListenerMiddleware` 用法 |
| `publish-ci/` | CI/CD 发布流程示例 |
| `query/` | RTK Query 使用示例 |
| `type-portability/` | TypeScript 类型可移植性示例 |

### 4. `website/` - 文档网站

基于 Docusaurus 构建的官方文档网站。

### 5. `skills/` - 技能文档

| 技能 | 说明 |
|------|------|
| `redux-toolkit/` | Redux Toolkit 使用技能 |
| `rtk-query-codegen-openapi/` | OpenAPI 代码生成技能 |

### 6. `._github/workflows/` - CI/CD 工作流

| 文件 | 说明 |
|------|------|
| `publish.yml` | 发布工作流 |
| `tests.yml` | 测试工作流 |
| `size.yml` | 包大小检查 |
| `test-codegen.yml` | 代码生成测试 |

---

## 配置文件

| 文件 | 说明 |
|------|------|
| `.eslintrc.js` | ESLint 代码检查配置 |
| `.prettierrc.json` | Prettier 代码格式化配置 |
| `yarn.lock` | Yarn 依赖锁定文件 |
| `package.json` | 项目依赖配置 |
| `errors.json` | 错误码定义 |
| `CONTRIBUTING.md` | 贡献指南 |

---

## 技术栈

- **包管理器**: Yarn 4.4.1
- **主要框架**: React, Redux, TypeScript
- **文档工具**: Docusaurus
- **测试工具**: Jest
- **代码规范**: ESLint, Prettier

---

## Redux 封装分布

Redux Toolkit 对 Redux 的封装主要分布在 `packages/toolkit/src/` 目录下：

### 1. 核心 API 封装

| 文件 | 说明 |
|------|------|
| `createAction.ts` | Action 创建器封装 |
| `createReducer.ts` | Reducer 创建函数封装 |
| `createSlice.ts` | Slice 封装 (集成 createAction + createReducer) |
| `createAsyncThunk.ts` | 异步 Action 封装 |
| `configureStore.ts` | Store 配置和创建封装 |
| `combineSlices.ts` | 多 Slice 动态组合封装 |
| `createDraftSafeSelector.ts` | Immer draft 安全的选择器 |
| `matchers.ts` | Reducer 匹配工具 |

### 2. 中间件封装

| 文件 | 说明 |
|------|------|
| `immutableStateInvariantMiddleware.ts` | 不可变状态检查中间件 |
| `serializableStateInvariantMiddleware.ts` | 可序列化数据检查中间件 |
| `actionCreatorInvariantMiddleware.ts` | Action 创建器不变性检查 |
| `autoBatchEnhancer.ts` | 自动批量更新增强器 |
| `getDefaultEnhancers.ts` | 默认 Enhancer 列表 |
| `getDefaultMiddleware.ts` | 默认中间件列表 |

### 3. 实体封装 (`entities/`)

| 文件 | 说明 |
|------|------|
| `create_adapter.ts` | 实体适配器工厂函数 |
| `entity_state.ts` | 实体状态类型定义 |
| `sorted_state_adapter.ts` | 有序实体状态适配器 |
| `unsorted_state_adapter.ts` | 无序实体状态适配器 |
| `state_selectors.ts` | 实体状态选择器工具 |

### 4. 监听器中间件封装 (`listenerMiddleware/`)

| 文件 | 说明 |
|------|------|
| `index.ts` | 监听器中间件核心实现 |
| `types.ts` | 类型定义 |
| `task.ts` | 异步任务处理 |
| `exceptions.ts` | 异常处理 |

### 5. 动态中间件封装 (`dynamicMiddleware/`)

| 目录 | 说明 |
|------|------|
| `index.ts` | 动态中间件注册核心 |
| `types.ts` | 类型定义 |
| `react/` | React 集成 |

### 6. RTK Query 数据获取封装 (`query/`)

| 目录 | 说明 |
|------|------|
| `createApi.ts` | API 创建入口 |
| `fetchBaseQuery.ts` | 基于 fetch 的基础查询 |
| `endpointDefinitions.ts` | 端点定义类型 |
| `retry.ts` | 重试机制实现 |
| `core/` | 核心实现 |
| `core/buildSlice.ts` | 查询状态 Slice 构建 |
| `core/buildThunks.ts` | Thunk 异步操作构建 |
| `core/buildMiddleware/` | 中间件构建 |
| `core/buildMiddleware/invalidationByTags.ts` | 标签失效机制 |
| `core/buildMiddleware/cacheCollection.ts` | 缓存收集机制 |
| `core/buildMiddleware/cacheLifecycle.ts` | 缓存生命周期 |
| `core/buildMiddleware/polling.ts` | 轮询机制 |
| `react/` | React Hooks 实现 |
| `react/buildHooks.ts` | 核心 Hooks 构建 |

### 7. 导出入口

| 文件 | 说明 |
|------|------|
| `index.ts` | 主导出入口 |
| `reduxImports.ts` | Redux 原始导入 |
| `reselectImports.ts` | Reselect 选择器导入 |
| `immerImports.ts` | Immer 不可变操作导入 |