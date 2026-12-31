# Redux Toolkit 学习指南

## 项目简介

Redux Toolkit (RTK) 是 Redux 的官方推荐工具集，提供了一系列实用工具来简化 Redux 开发。它是编写 Redux 逻辑的标准方式，通过封装和最佳实践的集成，让开发者能够更高效地构建 Redux 应用。

### 核心特性

- **简化 Redux 配置**: 通过 `configureStore` 简化 store 创建
- **Immer 集成**: 使用直观的命令式语法进行不可变状态更新
- **RTK Query**: 强大的数据获取和缓存解决方案
- **createSlice**: 自动生成 action creators 和 reducers
- **createAsyncThunk**: 简化异步逻辑处理
- **实体适配器**: 规范化管理实体数据

---

## 目录结构

```
redux-toolkit/
├── packages/           # 核心包源码
│   ├── toolkit/        # Redux Toolkit 核心库
│   ├── rtk-codemods/   # 代码转换工具
│   ├── rtk-query-codegen-openapi/  # OpenAPI 类型生成
│   └── rtk-query-graphql-request-base-query/  # GraphQL 基础查询
├── docs/              # 文档目录 (Docusaurus)
├── examples/          # 示例项目
├── website/           # 官方文档网站
└── skills/            # 技能文档
```

---

## 核心模块详解

### 1. createSlice

`createSlice` 是 Redux Toolkit 最核心的 API，它自动生成 action creators 和 reducers：

```typescript
const counterSlice = createSlice({
  name: 'counter',
  initialState: { value: 0 },
  reducers: {
    increment: (state) => { state.value += 1 },
    decrement: (state) => { state.value -= 1 },
    incrementByAmount: (state, action: PayloadAction<number>) => {
      state.value += action.payload
    }
  }
})

export const { increment, decrement, incrementByAmount } = counterSlice.actions
export default counterSlice.reducer
```

### 2. configureStore

简化 store 配置，自动集成常用中间件：

```typescript
const store = configureStore({
  reducer: {
    counter: counterSlice.reducer,
    posts: postsSlice.reducer
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware({
      serializableCheck: false
    })
})
```

### 3. createAsyncThunk

处理异步逻辑的简洁方式：

```typescript
const fetchUserById = createAsyncThunk(
  'users/fetchById',
  async (userId: string) => {
    const response = await userAPI.fetchById(userId)
    return response.data
  }
)
```

### 4. RTK Query

强大的数据获取和缓存解决方案：

```typescript
const api = createApi({
  baseQuery: fetchBaseQuery({ baseUrl: '/api' }),
  endpoints: (builder) => ({
    getUser: builder.query({
      query: (id) => `users/${id}`
    }),
    getPosts: builder.query({
      query: () => 'posts',
      providesTags: ['Posts']
    })
  })
})
```

### 5. createEntityAdapter

规范化管理实体集合：

```typescript
const usersAdapter = createEntityAdapter<User>()

const usersSlice = createSlice({
  name: 'users',
  initialState: usersAdapter.getInitialState(),
  reducers: {
    addOne: usersAdapter.addOne,
    addMany: usersAdapter.addMany,
    updateOne: usersAdapter.updateOne,
    removeOne: usersAdapter.removeOne
  }
})
```

### 6. createListenerMiddleware

用于监听和响应 actions 的中间件：

```typescript
const listenerMiddleware = createListenerMiddleware()

listenerMiddleware.startListening({
  actionCreator: increment,
  effect: async (action, listenerApi) => {
    console.log('Incremented:', action.payload)
    await saveToStorage(listenerApi.getState())
  }
})
```

---

## RTK Query 高级特性

### 缓存失效策略

```typescript
const api = createApi({
  endpoints: (builder) => ({
    getPost: builder.query({
      query: (id) => `posts/${id}`,
      providesTags: (result, error, id) => [{ type: 'Post', id }]
    }),
    updatePost: builder.mutation({
      query: ({ id, ...patch }) => ({
        url: `posts/${id}`,
        method: 'PATCH',
        body: patch
      }),
      invalidatesTags: (result, error, { id }) => [{ type: 'Post', id }]
    })
  })
})
```

### 自动重试机制

```typescript
const api = createApi({
  baseQuery: fetchBaseQuery({ baseUrl: '/api' }),
  retry: { count: 3, backoff: (retryCount) => retryCount * 1000 },
  endpoints: (builder) => ({
    // ...
  })
})
```

### 轮询

```typescript
const { data } = useGetUserQuery(userId, {
  pollingInterval: 3000  // 每 3 秒轮询一次
})
```

---

## 开发环境设置

### 安装依赖

```bash
# 安装所有依赖
yarn

# 构建所有包
yarn build

# 运行测试
yarn test
```

### 项目结构

```
packages/toolkit/src/
├── index.ts           # 主导出入口
├── configureStore.ts # Store 配置
├── createSlice.ts    # Slice 创建
├── createAsyncThunk.ts  # 异步 Thunk
├── createAction.ts   # Action 创建
├── createReducer.ts  # Reducer 创建
├── entities/         # 实体管理
├── query/           # RTK Query 核心
│   ├── createApi.ts
│   ├── fetchBaseQuery.ts
│   └── react/       # React Hooks
├── listenerMiddleware/  # 监听器中间件
└── dynamicMiddleware/   # 动态中间件
```

### 测试

```bash
# 运行所有测试
yarn test

# 监听模式运行测试
yarn test --watch

# 测试特定包
yarn workspace @reduxjs/toolkit test
```

---

## 学习路径建议

### 入门阶段

1. **理解 Redux 基础概念**: Action、Reducer、Store
2. **学习 createSlice**: 核心的状态切片定义
3. **掌握 configureStore**: Store 配置和中间件
4. **实践 TypeScript 类型定义**: RTK 对 TypeScript 的良好支持

### 进阶阶段

1. **深入 createAsyncThunk**: 异步逻辑处理
2. **学习 RTK Query**: 数据获取和缓存管理
3. **掌握实体适配器**: 规范化实体管理
4. **理解中间件系统**: 自定义中间件开发

### 高级阶段

1. **createListenerMiddleware**: 高级响应式编程
2. **动态中间件**: 运行时中间件管理
3. **RTK Query 高级特性**: 缓存失效、轮询、重试
4. **性能优化**: 选择器优化、批量更新

---

## 相关资源

- [官方文档](https://redux-toolkit.js.org/)
- [GitHub 仓库](https://github.com/reduxjs/redux-toolkit)
- [RTK Query 文档](https://redux-toolkit.js.org/rtk-query/overview)
- [API 参考](./docs/api/)

---

## 贡献指南

欢迎贡献代码！请参阅 [CONTRIBUTING.md](./CONTRIBUTING.md) 了解详情。

### 提交 PR 前请确保

- 所有测试通过
- 没有 ESLint 错误
- 更新了相关类型定义
- 添加了必要的测试用例