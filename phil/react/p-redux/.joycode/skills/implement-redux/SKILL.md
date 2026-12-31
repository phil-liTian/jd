---
name: implement-redux
description: "根据 source/redux 中的 Redux 源码，指导和辅助实现 Redux 核心功能。当用户要求实现 Redux 核心代码、手写 Redux、理解 Redux 源码、或者在项目中创建 Redux 实现时，使用此 skill。包括 createStore、combineReducers、applyMiddleware、bindActionCreators、compose 等核心 API 的实现。"
metadata:
  short-description: "基于 source/redux 源码实现 Redux 核心功能"
---

# 实现 Redux 核心功能

本 skill 指导你根据 `source/redux/` 目录中的 Redux 源码，逐步实现 Redux 的核心内容。源码是完整的参考实现，你的目标是理解并重新实现这些核心模块。

## 项目结构

实现代码应放在项目根目录下合适的位置（如 `redux/`），参考源码位于 `source/redux/`。

核心模块清单：

| 模块 | 源码路径 | 职责 |
|------|----------|------|
| createStore | `source/redux/createStore.ts` | 创建 store，管理状态、订阅、dispatch |
| combineReducers | `source/redux/combineReducers.ts` | 合并多个 reducer 为单一 reducer |
| applyMiddleware | `source/redux/applyMiddleware.ts` | 中间件机制，增强 dispatch |
| bindActionCreators | `source/redux/bindActionCreators.ts` | 将 action creators 绑定到 dispatch |
| compose | `source/redux/compose.ts` | 函数组合工具 |
| 类型定义 | `source/redux/types/` | TypeScript 类型 |
| 工具函数 | `source/redux/utils/` | actionTypes, isPlainObject, kindOf 等 |

## 实现顺序

建议按以下顺序实现（依赖关系从底向上）：

1. **工具函数** (`utils/`) — 基础设施，无依赖
   - `isPlainObject`: 判断是否为纯对象（通过原型链检测）
   - `kindOf`: 获取值的类型描述字符串
   - `actionTypes`: Redux 内部 action 类型常量
   - `warning`: 开发环境警告输出
   - `isAction`: 判断是否为合法 action
   - `symbol-observable`: observable 符号兼容

2. **compose** — 纯函数组合，从右到左执行
   - 关键：`funcs.reduce((a, b) => (...args) => a(b(...args)))`

3. **createStore** — Redux 核心，状态管理引擎
   - `getState()`: 返回当前 state
   - `dispatch(action)`: 校验 action → 调用 reducer → 通知 listeners
   - `subscribe(listener)`: 注册监听，返回 unsubscribe
   - `replaceReducer(nextReducer)`: 热替换 reducer
   - `[$$observable]()`: Observable 互操作
   - 参数重载：`(reducer, preloadedState?, enhancer?)`
   - enhancer 模式：`enhancer(createStore)(reducer, preloadedState)`

4. **combineReducers** — 将 reducer 映射组合为单一 reducer
   - 遍历所有子 reducer，收集结果到 nextState
   - 浅比较检测变化，无变化返回原 state
   - 开发模式下进行 shape 校验和警告

5. **applyMiddleware** — 中间件增强器
   - 返回 StoreEnhancer
   - 中间件签名：`api => next => action => ...`
   - 用 compose 串联中间件链

6. **bindActionCreators** — dispatch 绑定
   - 单函数：包装为 `(...args) => dispatch(actionCreator(...args))`
   - 对象：对每个值递归绑定

## 核心设计模式

### createStore 中的关键模式

```typescript
// 监听器快照机制（防止 dispatch 中途 subscribe/unsubscribe 影响当前轮次）
let currentListeners = new Map()
let nextListeners = currentListeners

function ensureCanMutateNextListeners() {
  if (nextListeners === currentListeners) {
    nextListeners = new Map()
    currentListeners.forEach((listener, key) => {
      nextListeners.set(key, listener)
    })
  }
}

// dispatch 锁（防止 reducer 中再次 dispatch）
let isDispatching = false
```

### compose 的核心实现

```typescript
function compose(...funcs: Function[]) {
  if (funcs.length === 0) return <T>(arg: T) => arg
  if (funcs.length === 1) return funcs[0]
  return funcs.reduce((a, b) => (...args: any) => a(b(...args)))
}
```

### applyMiddleware 的核心实现

```typescript
function applyMiddleware(...middlewares: Middleware[]): StoreEnhancer {
  return createStore => (reducer, preloadedState) => {
    const store = createStore(reducer, preloadedState)
    let dispatch: Dispatch = () => { throw new Error('构建中不可 dispatch') }
    const middlewareAPI = {
      getState: store.getState,
      dispatch: (action, ...args) => dispatch(action, ...args)
    }
    const chain = middlewares.map(m => m(middlewareAPI))
    dispatch = compose(...chain)(store.dispatch)
    return { ...store, dispatch }
  }
}
```

## 实现要点

### 类型安全
- 源码使用 TypeScript 泛型实现类型推导
- `Reducer<S, A, PreloadedState>` 三参数泛型
- `StoreEnhancer` 使用高阶类型来组合扩展
- 如果不需要完整类型，可先用简化类型实现核心逻辑

### 错误处理
- `createStore`: 校验 reducer 是函数、enhancer 是函数、action 是纯对象且有 type
- `combineReducers`: 校验子 reducer 不返回 undefined
- `dispatch`: 禁止 reducer 中再次 dispatch（isDispatching 锁）

### 开发模式警告
- 使用 `process.env.NODE_ENV !== 'production'` 条件
- combineReducers 中检测未预期的 state key
- kindOf 在开发模式提供更详细的类型描述

## 实现策略

根据用户需求选择合适的策略：

- **完整实现**：完整复刻所有模块，包含完整类型定义和错误处理
- **核心实现**：只实现 createStore + compose + applyMiddleware，省略边界检查
- **最小实现**：只实现 createStore 核心（getState/dispatch/subscribe），约 50 行代码
- **学习导向**：先阅读源码，然后逐行添加注释讲解，再尝试自己实现

实现时先读取 `source/redux/` 中对应的源文件作为参考，然后根据理解进行实现。
