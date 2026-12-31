# Redux 项目目录结构分析

## 根目录结构

这是一个标准的JavaScript/TypeScript开源项目，主要目录和文件：

```
.
├── .codesandbox/          # CodeSandbox配置
├── .github/               # GitHub配置（工作流、Issue模板、PR模板）
├── docs/                  # 文档源码
├── examples/              # 官方使用示例
├── logo/                  # Logo资源文件
├── scripts/               # 构建脚本
├── src/                   # Redux核心源代码
├── test/                  # 单元测试
├── website/               # Docusaurus构建的官方网站
├── .editorconfig          # 编辑器配置
├── .eslintrc.cjs          # ESLint配置
├── .prettierrc.json       # Prettier配置
├── CHANGELOG.md           # 变更日志
├── CODE_OF_CONDUCT.md     # 行为准则
├── CONTRIBUTING.md        # 贡献指南
├── LICENSE.md             # 许可证
├── README.md              # 项目说明
├── package.json           # 项目依赖配置
├── tsconfig*.json         # TypeScript配置
├── vitest.config.mts      # Vitest测试配置
└── yarn.lock              # Yarn依赖锁定文件
```

## 核心源代码(src/)结构

Redux源代码非常精简，核心API只有几个模块：

```
src/
├── types/                 # TypeScript类型定义
├── utils/                 # 工具函数
├── applyMiddleware.ts     # 中间件应用功能
├── bindActionCreators.ts  # action创建者绑定工具
├── combineReducers.ts     # reducers合并工具
├── compose.ts             # 函数组合工具
├── createStore.ts         # 创建store的核心功能
└── index.ts               # 主导出入口
```

### 核心导出API

从 [`src/index.ts`](src/index.ts) 可以看到，Redux对外暴露的主要API：

**核心函数：**
- `createStore` / `legacy_createStore` - 创建Redux store
- `combineReducers` - 合并多个reducer
- `bindActionCreators` - 将action creators与dispatch绑定
- `applyMiddleware` - 应用中间件扩展Redux
- `compose` - 函数组合工具

**工具函数：**
- `isAction` - 判断是否为标准action
- `isPlainObject` - 判断是否为普通对象
- `__DO_NOT_USE__ActionTypes` - 内部使用的action类型常量

**TypeScript类型：**
- `Store`, `Dispatch`, `Reducer` 等核心类型定义

## 示例项目(examples/)

包含12个官方示例，覆盖不同使用场景：

```
examples/
├── counter-vanilla/       # 原生JavaScript计数器示例
├── counter/               # React计数器示例
├── counter-ts/            # React+TypeScript计数器示例
├── todos/                 # React Todo列表示例
├── todos-with-undo/       # 支持撤销/重做的Todo列表示例
├── async/                 # 异步操作示例
├── shopping-cart/         # React购物车示例
├── real-world/            # 实际复杂应用示例
├── todomvc/               # 完整TodoMVC应用
├── tree-view/             # 递归树形视图示例
├── universal/             # 同构/服务端渲染示例
└── README.md              # 示例说明
```

## 测试目录(test/)

```
test/
├── helpers/               # 测试帮助工具
├── typescript/            # TypeScript类型测试
├── utils/                 # 工具函数测试
├── applyMiddleware.spec.ts
├── bindActionCreators.spec.ts
├── combineReducers.spec.ts
├── compose.spec.ts
└── createStore.spec.ts
```

每个核心模块都有对应的单元测试，保证代码质量。

## 项目整体架构

这是一个**极简核心**设计的Redux库项目：

1. **体积轻巧**：源代码只有不到30KB，核心功能精简
2. **模块化设计**：每个核心功能单独文件，职责清晰
3. **完整的TypeScript支持**：所有API都有完整的类型定义
4. **丰富示例**：包含多种使用场景的官方示例，便于学习
5. **现代工具链**：使用Vitest进行测试，tsup打包，ESLint+Prettier保证代码质量
6. **生态友好**：核心稳定，易于扩展，支持中间件生态