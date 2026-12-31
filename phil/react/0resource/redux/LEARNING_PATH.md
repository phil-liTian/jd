# Redux 源码学习路径指南

本指南旨在帮助你系统性地学习 Redux 源码，理解其核心原理和设计思想。

## 目录结构概览

```
redux/
├── src/                      # 核心源代码
│   ├── createStore.ts        # 创建 Store 的核心功能
│   ├── combineReducers.ts    # Reducer 合并工具
│   ├── bindActionCreators.ts # Action Creator 绑定工具
│   ├── applyMiddleware.ts    # 中间件应用功能
│   ├── compose.ts            # 函数组合工具
│   ├── types/                # TypeScript 类型定义
│   └── utils/                # 工具函数
├── examples/                 # 官方示例项目
├── test/                     # 单元测试
└── docs/                     # 文档
```

## 推荐学习顺序

### 第一阶段：核心概念入门

#### 1. 函数组合工具 - [`compose.ts`](src/compose.ts:1)

**为什么先学这个？**
- `compose` 是 Redux 数据流的数学基础
- 理解函数组合有助于理解中间件机制
- 这是最简单的模块，没有外部依赖

**核心概念：**
```typescript
// compose(f, g, h) 等价于 (...args) => f(g(h(...args)))
compose(f, g, h)(x)  // 等于 f(g(h(x)))
```

**学习要点：**
- 理解函数从右到左组合的执行顺序
- 体会函数式编程的优雅之处
- 注意空函数和单函数的边界处理

---

#### 2. Store 创建 - [`createStore.ts`](src/createStore.ts:1)

**这是 Redux 最核心的模块！**

**核心概念：**
- **单一数据源**：整个应用的状态存储在一个对象树中
- **状态只读**：只能通过触发 Action 来改变状态
- **纯函数修改**：Reducer 根据 Action 计算新状态

**学习要点：**
```
createStore(reducer, [preloadedState], [enhancer])
                     ↓
              返回 { dispatch, subscribe, getState, replaceReducer }
```

关键方法：
1. **getState()** - 读取当前状态树
2. **dispatch(action)** - 触发状态变化的唯一方式
3. **subscribe(listener)** - 订阅状态变化通知
4. **replaceReducer(nextReducer)** - 热替换Reducer

**数据流图解：**
```
Action → Dispatch → Reducer → New State → Subscribers
              ↑
         dispatch(action)
```

---

#### 3. Reducer 合并 - [`combineReducers.ts`](src/combineReducers.ts:1)

**为什么需要这个？**
- 大型应用需要拆分状态到多个 reducer
- 每个 reducer 负责管理状态树的一个分支

**核心概念：**
```typescript
// 状态结构对应 reducer 结构
{
  todos: todosReducer,
  filters: filtersReducer
}
```

**学习要点：**
- 理解状态树与 reducer 键名的映射关系
- 理解 `hasChanged` 优化 - 引用相等性检查
- 注意 reducer 返回 `undefined` 的错误处理

---

### 第二阶段：进阶概念

#### 4. Action Creator 绑定 - [`bindActionCreators.ts`](src/bindActionCreators.ts:1)

**作用：** 自动将 action creator 与 dispatch 绑定

**使用场景：**
```typescript
// 之前
store.dispatch(addTodo('Learn Redux'))

// 使用 bindActionCreators 后
const actions = bindActionCreators({ addTodo }, store.dispatch)
actions.addTodo('Learn Redux')
```

---

#### 5. 中间件机制 - [`applyMiddleware.ts`](src/applyMiddleware.ts:1)

**这是 Redux 最精妙的扩展机制！**

**洋葱模型理解中间件：**
```typescript
// middleware 的签名
const middleware = storeAPI => next => action => {
  // 在处理 action 之前做一些事
  const result = next(action)  // 调用下一个 middleware 或 dispatch
  // 在处理 action 之后做一些事
  return result
}
```

**应用多个中间件的流程：**
```
Action → middleware1 → middleware2 → ... → dispatch → Reducer
              ↑                                              ↓
              ←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←←
```

**学习要点：**
- 理解中间件如何拦截和增强 dispatch
- 理解 `compose` 在中间件组合中的应用
- 理解 thunk / logger 等常见中间件的实现原理

---

### 第三阶段：配套资源

#### 6. 阅读官方示例

| 示例 | 路径 | 学习目标 |
|------|------|----------|
| counter-vanilla | [`examples/counter-vanilla/`](examples/counter-vanilla) | 理解 Redux 最基础用法，无需构建工具 |
| todos | [`examples/todos/`](examples/todos) | 学习 Reducer 拆分和 Action 设计 |
| async | [`examples/async/`](examples/async) | 学习异步中间件使用 |
| shopping-cart | [`examples/shopping-cart/`](examples/shopping-cart) | 真实场景的完整示例 |

#### 7. 查看单元测试

测试文件路径：[`test/`](test/)

```bash
# 运行测试
yarn test
```

**推荐的测试阅读顺序：**
1. [`test/createStore.spec.ts`](test/createStore.spec.ts) - Store 核心功能测试
2. [`test/combineReducers.spec.ts`](test/combineReducers.spec.ts) - Reducer 合并测试
3. [`test/applyMiddleware.spec.ts`](test/applyMiddleware.spec.ts) - 中间件测试

---

### 第四阶段：类型系统

#### 8. TypeScript 类型定义

类型文件路径：[`src/types/`](src/types/)

```
types/
├── store.ts      # Store, Dispatch, Subscribe 等核心类型
├── reducers.ts  # Reducer, State 相关类型
├── actions.ts   # Action, ActionCreator 类型
└── middleware.ts # Middleware 类型
```

**学习要点：**
- 理解泛型在 Redux 类型系统中的应用
- 理解 `Action`, `AnyAction`, `UnknownAction` 的区别
- 理解 `StoreEnhancer` 的类型签名

---

## 学习时间规划建议

| 阶段 | 内容 | 建议时间 |
|------|------|----------|
| 第一阶段 | compose, createStore, combineReducers | 2-3 天 |
| 第二阶段 | bindActionCreators, applyMiddleware | 2 天 |
| 第三阶段 | 示例项目 + 单元测试 | 2-3 天 |
| 第四阶段 | TypeScript 类型系统 | 1-2 天 |

**总计：约 1-2 周完成基础学习**

---

## 核心源码阅读顺序（直接跳转）

| 顺序 | 文件 | 行数 | 重要性 | 难度 |
|------|------|------|--------|------|
| 1 | [`compose.ts`](src/compose.ts:1) | 62 | ⭐⭐⭐ | ⭐ |
| 2 | [`createStore.ts`](src/createStore.ts:1) | 500 | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ |
| 3 | [`combineReducers.ts`](src/combineReducers.ts:1) | 202 | ⭐⭐⭐⭐ | ⭐⭐ |
| 4 | [`bindActionCreators.ts`](src/bindActionCreators.ts:1) | 84 | ⭐⭐⭐ | ⭐ |
| 5 | [`applyMiddleware.ts`](src/applyMiddleware.ts:1) | 78 | ⭐⭐⭐⭐ | ⭐⭐⭐ |

---

## 调试技巧

### 1. 使用 Redux DevTools
查看示例 [real-world](examples/real-world) 了解集成方式

### 2. 添加日志中间件
```typescript
const logger = storeAPI => next => action => {
  console.log('dispatching:', action)
  const result = next(action)
  console.log('next state:', storeAPI.getState())
  return result
}
```

### 3. 单步调试 createStore
在 [`createStore.ts`](src/createStore.ts:280) 的 `dispatch` 函数处设置断点

---

## 延伸学习

### 官方文档
- [Redux 官方文档](https://redux.js.org)
- [Redux Essentials 教程](https://redux.js.org/tutorials/essentials)
- [Redux Fundamentals 教程](https://redux.js.org/tutorials/fundamentals)

### Redux Toolkit
学习完 Redux 核心后，推荐了解：
- `createSlice` - 简化 reducer 和 action 创建
- `configureStore` - 现代化的 store 配置
- RTK Query - 数据获取和缓存

---

## 自检清单

学完一个模块后，尝试回答以下问题：

### createStore
- [ ] Store 的三大核心方法是什么？
- [ ] 为什么 reducer 不能 dispatch action？
- [ ] subscribe 返回的 unsubscribe 函数有什么作用？
- [ ] dispatch 为什么要用浅拷贝保护 listeners？

### combineReducers
- [ ] 状态树如何与 reducers 键名对应？
- [ ] hasChanged 优化的原理是什么？
- [ ] 为什么 reducer 不能返回 undefined？

### applyMiddleware
- [ ] 中间件的函数签名是什么？
- [ ] 中间件链是如何组装的？
- [ ] 为什么在构建中间件链时 dispatch 会报错？

---

*祝你学习愉快！*