---
name: implement-toolkit
description: "根据 source/toolkit 中的 Redux Toolkit 源码，指导和辅助实现 Redux Toolkit 核心功能。当用户要求实现 RTK 核心代码、手写 Redux Toolkit、理解 RTK 源码、或者在项目中创建 Redux Toolkit 实现时，使用此 skill。包括 configureStore、createSlice、createAction、createReducer、createAsyncThunk、createEntityAdapter、createListenerMiddleware 等核心 API 的实现。即使用户只提到 configureStore、createSlice、createAsyncThunk 等单个 API，也应使用此 skill。"
metadata:
  short-description: "基于 source/toolkit 源码实现 Redux Toolkit 核心功能"
---

# 实现 Redux Toolkit 核心功能

本 skill 指导你根据 `source/toolkit/` 目录中的 Redux Toolkit 源码，逐步实现 RTK 的核心内容。源码是完整的参考实现，你的目标是理解并重新实现这些核心模块。

## 项目结构

实现代码应放在项目的 `src/toolkit/` 目录下，参考源码位于 `source/toolkit/src/`。

核心模块清单：

| 模块 | 源码路径 | 职责 |
|------|----------|------|
| configureStore | `source/toolkit/src/configureStore.ts` | 简化 store 创建，自动配置中间件和增强器 |
| createAction | `source/toolkit/src/createAction.ts` | 创建类型安全的 action creator |
| createReducer | `source/toolkit/src/createReducer.ts` | 使用 Immer 简化 reducer 编写 |
| createSlice | `source/toolkit/src/createSlice.ts` | 自动生成 action creators 和 reducer |
| createAsyncThunk | `source/toolkit/src/createAsyncThunk.ts` | 简化异步逻辑，自动生成 pending/fulfilled/rejected actions |
| createEntityAdapter | `source/toolkit/src/entities/` | 规范化实体数据管理 |
| createListenerMiddleware | `source/toolkit/src/listenerMiddleware/` | 副作用管理中间件 |
| getDefaultMiddleware | `source/toolkit/src/getDefaultMiddleware.ts` | 默认中间件配置（thunk + 开发检查） |
| getDefaultEnhancers | `source/toolkit/src/getDefaultEnhancers.ts` | 默认增强器配置 |
| matchers | `source/toolkit/src/matchers.ts` | action 匹配工具（isAnyOf, isAllOf 等） |
| nanoid | `source/toolkit/src/nanoid.ts` | 轻量级唯一 ID 生成器 |
| mapBuilders | `source/toolkit/src/mapBuilders.ts` | builder callback 模式实现 |
| Tuple | `source/toolkit/src/utils.ts` | 不可变元组工具类 |
| combineSlices | `source/toolkit/src/combineSlices.ts` | 动态 slice 注入的 combineReducers |
| autoBatchEnhancer | `source/toolkit/src/autoBatchEnhancer.ts` | 自动批量更新增强器 |
| devtoolsExtension | `source/toolkit/src/devtoolsExtension.ts` | DevTools 集成 |

## 实现顺序

建议按以下顺序实现（依赖关系从底向上）：

### 第一阶段：基础工具

1. **nanoid** — 唯一 ID 生成器
   - 用于 createAsyncThunk 的 requestId
   - 源码极短，约 10 行

2. **Tuple** (`utils.ts`) — 不可变元组
   - 继承 Array，覆写 concat/prepend 返回新 Tuple
   - 用于 middleware 和 enhancer 的类型安全配置

3. **matchers** — action 匹配工具
   - `isAnyOf(...matchers)`: 任一匹配
   - `isAllOf(...matchers)`: 全部匹配
   - `isPending / isFulfilled / isRejected / isAsyncThunkAction`: 异步 thunk 状态匹配

### 第二阶段：Action 和 Reducer

4. **createAction** — 类型安全的 action creator 工厂
   - 返回附带 `type` 属性和 `match` 方法的函数
   - 支持 `prepare` 回调自定义 payload 结构
   - FSA (Flux Standard Action) 兼容

5. **mapBuilders** — builder callback 模式
   - `ActionReducerMapBuilder`: 提供 `addCase / addMatcher / addDefaultCase`
   - `executeReducerBuilderCallback`: 执行 builder 回调收集映射

6. **createReducer** — Immer 驱动的 reducer 工厂
   - 使用 builder callback 模式定义 case reducer
   - Immer `produce` 集成，支持直接修改 draft state
   - 自动冻结初始状态

### 第三阶段：核心 API

7. **createSlice** — RTK 最核心的 API
   - 自动根据 `name` + reducer key 生成 action type
   - 自动创建对应的 action creators
   - 支持 `extraReducers` builder 处理外部 action
   - 支持 `selectors` 定义 slice 级别选择器
   - 支持 `reducerPath` 自定义 state 路径

8. **createAsyncThunk** — 异步操作标准化
   - 自动生成 `pending / fulfilled / rejected` 三个 action
   - 支持 `condition` 取消、`AbortController` 中断
   - thunkAPI: dispatch, getState, extra, rejectWithValue, fulfillWithValue
   - 序列化错误处理 (`miniSerializeError`)

### 第四阶段：Store 配置

9. **getDefaultMiddleware** — 默认中间件集
   - thunk 中间件（可配置 extraArgument）
   - 开发模式：immutableCheck + serializableCheck + actionCreatorCheck

10. **getDefaultEnhancers** — 默认增强器集
    - middleware enhancer (applyMiddleware)
    - autoBatchEnhancer

11. **configureStore** — 简化版 createStore
    - reducer: 支持单个 reducer 或 reducersMap（自动 combineReducers）
    - middleware: 回调函数接收 getDefaultMiddleware
    - enhancers: 回调函数接收 getDefaultEnhancers
    - devTools: 自动集成 Redux DevTools

### 第五阶段：进阶功能（可选）

12. **createEntityAdapter** — 实体管理
    - 规范化状态结构 `{ ids: [], entities: {} }`
    - CRUD 操作：addOne/addMany/setOne/setAll/removeOne/updateOne/upsertOne
    - `getSelectors`: selectAll, selectById, selectIds, selectTotal
    - 支持自定义排序

13. **createListenerMiddleware** — 副作用中间件
    - 替代 redux-saga/redux-observable 的轻量方案
    - `startListening({ actionCreator, effect })`: 监听特定 action
    - effect 签名: `(action, listenerApi) => void`
    - listenerApi: dispatch, getState, condition, take, fork, cancel 等
    - 支持 fork 创建子任务

14. **combineSlices** — 动态 slice 注入
    - 支持 `withLazyLoadedSlices<...>()` 声明懒加载 slice 类型
    - `.inject(slice)` 动态注入
    - 配合 createSlice 的 `injectInto` 使用

## 核心设计模式

### createAction 的核心实现

```typescript
function createAction(type, prepareAction?) {
  function actionCreator(...args) {
    if (prepareAction) {
      const prepared = prepareAction(...args)
      return { type, payload: prepared.payload,
        ...('meta' in prepared && { meta: prepared.meta }) }
    }
    return { type, payload: args[0] }
  }
  actionCreator.type = type
  actionCreator.toString = () => type
  actionCreator.match = (action) => isAction(action) && action.type === type
  return actionCreator
}
```

### createReducer 的核心实现

```typescript
function createReducer(initialState, builderCallback) {
  const [actionsMap, actionMatchers, defaultCaseReducer] =
    executeReducerBuilderCallback(builderCallback)
  const getInitialState = typeof initialState === 'function'
    ? initialState : () => freezeDraftable(initialState)

  return function reducer(state = getInitialState(), action) {
    let caseReducers = [
      actionsMap[action.type],
      ...actionMatchers.filter(m => m.matcher(action)).map(m => m.reducer)
    ]
    if (!caseReducers.filter(Boolean).length && defaultCaseReducer) {
      caseReducers = [defaultCaseReducer]
    }
    return caseReducers.filter(Boolean).reduce((s, cr) => {
      if (isDraft(s)) { cr(s, action); return s }
      return createNextState(s, (draft) => cr(draft, action))
    }, state)
  }
}
```

### createSlice 的核心实现

```typescript
function createSlice(options) {
  const { name, initialState, reducers, extraReducers, selectors } = options
  const reducerPath = options.reducerPath || name

  const actionCreators = {}
  const sliceCaseReducers = {}

  Object.keys(reducers).forEach(key => {
    const type = `${name}/${key}`
    const reducerDef = reducers[key]
    if (typeof reducerDef === 'function') {
      actionCreators[key] = createAction(type)
      sliceCaseReducers[type] = reducerDef
    } else {
      // { reducer, prepare } 格式
      actionCreators[key] = createAction(type, reducerDef.prepare)
      sliceCaseReducers[type] = reducerDef.reducer
    }
  })

  const reducer = createReducer(initialState, (builder) => {
    for (const [type, cr] of Object.entries(sliceCaseReducers)) {
      builder.addCase(type, cr)
    }
    if (extraReducers) extraReducers(builder)
  })

  return {
    name, reducerPath, reducer,
    actions: actionCreators,
    caseReducers: sliceCaseReducers,
    getInitialState: reducer.getInitialState,
  }
}
```

### createAsyncThunk 的核心实现

```typescript
function createAsyncThunk(typePrefix, payloadCreator, options = {}) {
  const pending = createAction(typePrefix + '/pending',
    (requestId, arg) => ({
      payload: undefined,
      meta: { arg, requestId, requestStatus: 'pending' },
    }))
  const fulfilled = createAction(typePrefix + '/fulfilled',
    (payload, requestId, arg) => ({
      payload,
      meta: { arg, requestId, requestStatus: 'fulfilled' },
    }))
  const rejected = createAction(typePrefix + '/rejected',
    (error, requestId, arg) => ({
      payload: undefined,
      error: miniSerializeError(error),
      meta: { arg, requestId, requestStatus: 'rejected',
        aborted: error?.name === 'AbortError' },
    }))

  function actionCreator(arg) {
    return (dispatch, getState, extra) => {
      const requestId = nanoid()
      const abortController = new AbortController()
      const promise = (async () => {
        if (options.condition?.(arg, { getState, extra }) === false) return
        dispatch(pending(requestId, arg))
        try {
          const result = await payloadCreator(arg, {
            dispatch, getState, extra, requestId,
            signal: abortController.signal,
            rejectWithValue: (v) => new RejectWithValue(v),
            fulfillWithValue: (v) => v,
            abort: () => abortController.abort(),
          })
          return dispatch(fulfilled(result, requestId, arg))
        } catch (err) {
          return dispatch(rejected(err, requestId, arg))
        }
      })()
      return Object.assign(promise, {
        abort: () => abortController.abort(),
        requestId, arg,
        unwrap: () => promise.then(unwrapResult),
      })
    }
  }
  return Object.assign(actionCreator, {
    pending, fulfilled, rejected, typePrefix,
  })
}
```

### configureStore 的核心实现

```typescript
function configureStore(options) {
  const { reducer, middleware, enhancers, devTools = true, preloadedState } = options

  const rootReducer = typeof reducer === 'function'
    ? reducer : combineReducers(reducer)

  const defaultMiddleware = buildGetDefaultMiddleware()
  const finalMiddleware = typeof middleware === 'function'
    ? middleware(defaultMiddleware) : defaultMiddleware()
  const middlewareEnhancer = applyMiddleware(...finalMiddleware)

  const defaultEnhancers = buildGetDefaultEnhancers(middlewareEnhancer)
  const storeEnhancers = typeof enhancers === 'function'
    ? enhancers(defaultEnhancers) : defaultEnhancers()

  const composedEnhancer = devTools
    ? composeWithDevTools(
        typeof devTools === 'object' ? devTools : {}
      )(...storeEnhancers)
    : compose(...storeEnhancers)

  return createStore(rootReducer, preloadedState, composedEnhancer)
}
```

## 关键技术要点

### Immer 集成
- `createReducer` 和 `createSlice` 内部使用 Immer 的 `produce`（即 `createNextState`）
- 允许在 reducer 中直接修改 state（实际操作 draft proxy）
- 也可以返回全新状态（不修改 draft 时）
- `isDraft` / `isDraftable` 用于检测 draft 状态
- 初始状态自动冻结（`freezeDraftable`）

### TypeScript 类型推导
- `createAction<Payload>(type)` 自动推导 PayloadAction 类型
- `createSlice` 从 reducers 定义推导 actions 类型
- `configureStore` 推导 store 的 dispatch 和 getState 类型
- `PayloadAction<T>` 是所有 action 的基础类型

### Builder Callback 模式
- `createReducer(initialState, (builder) => { builder.addCase(...).addMatcher(...) })`
- builder 链式调用，收集 case/matcher/defaultCase 映射
- 比 object notation 更灵活，支持 TypeScript 推导

### Thunk 中间件
- RTK 默认包含 redux-thunk
- `createAsyncThunk` 基于 thunk 模式工作
- `configureStore` 自动配置 thunk 中间件

### 开发模式检查
- `serializableStateInvariantMiddleware`: 检测 state/action 中的非序列化值
- `immutableStateInvariantMiddleware`: 检测 reducer 外的 state 直接修改
- `actionCreatorInvariantMiddleware`: 防止误将 action creator 而非 action 传给 dispatch
- 仅在 `process.env.NODE_ENV !== 'production'` 时启用

## 实现策略

根据用户需求选择合适的策略：

- **完整实现**：复刻所有核心模块，包含完整类型定义和开发检查中间件
- **核心实现**：configureStore + createSlice + createAction + createReducer + createAsyncThunk（推荐，覆盖日常 90% 用法）
- **最小实现**：createSlice + configureStore 精简版，约 150 行，体验核心理念
- **学习导向**：先阅读源码，逐模块添加注释讲解，再尝试自己实现

实现时先读取 `source/toolkit/src/` 中对应的源文件作为参考，然后根据理解进行实现。