# Redux 面试问题汇总

本文档整理了 Redux 在前端面试中的常见问题，涵盖基础概念、核心原理、进阶特性等维度。

---

## 一、基础概念

### 1.1 什么是 Redux？它的核心原则是什么？

**Redux** 是一个用于 JavaScript 应用的状态管理库，主要与 React 配合使用。

**三大核心原则：**

1. **单一数据源（Single Source of Truth）**
   - 整个应用的 state 存储在一个唯一的 store 中
   - 便于调试和持久化

2. **状态只读（State is Read-Only）**
   - 唯一改变 state 的方式是触发 action
   - action 是一个描述"发生了什么"的普通对象

3. **使用纯函数修改（Changes are Made with Pure Functions）**
   - 使用纯函数 reducer 来描述状态如何变化
   - reducer 是 `(state, action) => newState` 的纯函数

---

### 1.2 Redux 的核心组件有哪些？

| 组件 | 作用 | 对应文件 |
|------|------|----------|
| **Store** | 存储状态的容器 | [`createStore.ts`](src/createStore.ts:1) |
| **Action** | 描述"发生了什么"的对象 | - |
| **Reducer** | 根据 action 计算新状态 | - |
| **Dispatch** | 触发 action 的唯一方式 | [`createStore.ts:280`](src/createStore.ts:280) |
| **Middleware** | 扩展 dispatch 的钩子 | [`applyMiddleware.ts`](src/applyMiddleware.ts:1) |

---

### 1.3 Action 和 Action Creator 的区别？

**Action（动作）：**
```typescript
// Action 是一个普通对象，包含 type 字段
{ type: 'ADD_TODO', payload: 'Learn Redux' }
```

**Action Creator（动作创建者）：**
```typescript
// Action Creator 是一个函数，返回 action 对象
const addTodo = (text) => ({
  type: 'ADD_TODO',
  payload: text
})
```

---

### 1.4 Reducer 的特点是什么？

1. **纯函数**：相同输入永远产生相同输出
2. **不可变更新**：不直接修改 state，而是返回新对象
3. **无副作用**：不进行 API 调用、不使用 Date.now() 等

```typescript
// ❌ 错误 - 直接修改 state
const reducer = (state, action) => {
  state.count++
  return state
}

// ✅ 正确 - 返回新对象
const reducer = (state, action) => {
  return { ...state, count: state.count + 1 }
}
```

---

### 1.5 为什么 Redux 要用纯函数 reducer？

- **可预测性**：相同状态 + 相同 action = 相同结果
- **可测试性**：不需要 mock 外部依赖
- **时间旅行调试**：可以准确回放和重放 action
- **Redux DevTools**：支持状态快照和回退

---

## 二、核心原理

### 2.1 createStore 的实现原理？

**核心代码结构：**
```typescript
function createStore(reducer, preloadedState) {
  let currentState = preloadedState
  let currentListeners = []
  
  return {
    getState,      // 获取当前状态
    dispatch,     // 派发 action
    subscribe,    // 订阅状态变化
    replaceReducer // 替换 reducer
  }
}
```

**dispatch 的核心流程：**
```typescript
function dispatch(action) {
  // 1. 校验 action 是普通对象
  if (!isPlainObject(action)) throw Error()
  
  // 2. 校验 action.type 存在
  if (typeof action.type === 'undefined') throw Error()
  
  // 3. 防止 reducer 嵌套调用
  if (isDispatching) throw Error()
  
  // 4. 调用 reducer 计算新状态
  currentState = currentReducer(currentState, action)
  
  // 5. 通知所有订阅者
  listeners.forEach(listener => listener())
  
  return action
}
```

---

### 2.2 Redux 数据流是怎样的？

```
┌─────────────────────────────────────────────────────┐
│                    UI Component                      │
│  ┌─────────────────────────────────────────────┐   │
│  │  user interaction (click, input, etc.)      │   │
│  └─────────────────────────────────────────────┘   │
└─────────────────────┬───────────────────────────────┘
                      │ dispatch(action)
                      ▼
┌─────────────────────────────────────────────────────┐
│                     STORE                            │
│  ┌─────────────────────────────────────────────┐   │
│  │              Middleware Chain                │   │
│  │  [logger] → [thunk] → [persist] → ...       │   │
│  └─────────────────────────────────────────────┘   │
│                      │                              │
│                      ▼                              │
│  ┌─────────────────────────────────────────────┐   │
│  │               Reducer (纯函数)                │   │
│  │  (currentState, action) => newState          │   │
│  └─────────────────────────────────────────────┘   │
│                      │                              │
│                      ▼                              │
│  ┌─────────────────────────────────────────────┐   │
│  │              New State Tree                  │   │
│  └─────────────────────────────────────────────┘   │
└─────────────────────┬───────────────────────────────┘
                      │ notify
                      ▼
┌─────────────────────────────────────────────────────┐
│                  Subscribers                         │
│              (React Components)                      │
│         UI 自动重新渲染                              │
└─────────────────────────────────────────────────────┘
```

---

### 2.3 为什么 reducer 内部不能 dispatch？

```typescript
function dispatch(action) {
  // 标记正在 dispatch
  isDispatching = true
  
  try {
    currentState = currentReducer(currentState, action)
  } finally {
    isDispatching = false
  }
  
  // 通知订阅者
  listeners.forEach(listener => listener())
}
```

**原因：**
- dispatch 时会设置 `isDispatching = true`
- 如果在 reducer 中再次 dispatch，会造成无限循环
- Redux 通过检查 `isDispatching` 标志来防止这种情况

---

### 2.4 subscribe 的实现原理？如何避免订阅时的竞态？

**核心实现：**
```typescript
function subscribe(listener) {
  // 每次订阅创建新的 listeners 副本
  ensureCanMutateNextListeners()
  nextListeners.set(listenerId, listener)
  
  // 返回取消订阅函数
  return function unsubscribe() {
    isSubscribed = false
    nextListeners.delete(listenerId)
  }
}
```

**竞态保护机制：**
```typescript
function dispatch(action) {
  // 先拷贝一份当前的 listeners
  const listeners = currentListeners = nextListeners.slice()
  
  // 通知时遍历的是快照
  listeners.forEach(listener => listener())
}
```

**为什么这样设计？**
- 防止在 dispatch 过程中 subscribe/unsubscribe 导致问题
- nextListeners 临时副本确保订阅列表稳定

---

### 2.5 Store Enhancer 是什么？和 Middleware 有什么区别？

**Store Enhancer（Store 增强器）：**
```typescript
const enhancer = createStore => (reducer, preloadedState) => {
  // 完全替换 createStore 的行为
  const store = createStore(reducer, preloadedState)
  return {
    ...store,
    newMethod: () => {}
  }
}
```

**Middleware（中间件）：**
```typescript
const middleware = storeAPI => next => action => {
  // 在 dispatch 前后添加逻辑
  return next(action)
}
```

| 区别 | Store Enhancer | Middleware |
|------|---------------|------------|
| 作用层级 | 整个 createStore | 仅 dispatch |
| 执行时机 | Store 创建时 | 每次 dispatch 时 |
| 能力 | 替换/增强整个 Store | 拦截和增强 dispatch |
| 典型用途 | Redux DevTools | thunk, logger, 分析等 |

---

## 三、进阶特性

### 3.1 Middleware 的实现原理？【TODO】

**洋葱模型：**
```typescript
// 多个 middleware 组合
const chain = middlewares.map(middleware => middleware(middlewareAPI))

// 使用 compose 组装
dispatch = compose(...chain)(store.dispatch)
```

**中间件结构：**
```typescript
// middleware 本质是三层嵌套函数
const middleware = storeAPI => next => action => {
  // 1. 在这里可以做 dispatch 前的处理
  console.log('before', action)
  
  // 2. 调用 next 传递给下一个中间件或 dispatch
  const result = next(action)
  
  // 3. 在这里可以做 dispatch 后的处理
  console.log('after', storeAPI.getState())
  
  return result
}
```

**典型中间件实现 - Redux Thunk：**
```typescript
const thunkMiddleware = ({ dispatch, getState }) => 
  next => action => {
    // 如果 action 是函数，调用它并传入 dispatch 和 getState
    if (typeof action === 'function') {
      return action(dispatch, getState)
    }
    // 否则直接传递给下一个
    return next(action)
  }
```

---

### 3.2 combineReducers 的工作原理？

**核心逻辑：**
```typescript
function combineReducers(reducers) {
  const reducerKeys = Object.keys(reducers)
  
  return function combination(state = {}, action) {
    let hasChanged = false
    const nextState = {}
    
    // 遍历所有子 reducer
    for (let i = 0; i < reducerKeys.length; i++) {
      const key = reducerKeys[i]
      const reducer = reducers[key]
      const previousStateForKey = state[key]
      const nextStateForKey = reducer(previousStateForKey, action)
      
      nextState[key] = nextStateForKey
      // 引用比较优化
      hasChanged = hasChanged || nextStateForKey !== previousStateForKey
    }
    
    // 如果状态没变，返回原对象（保持引用）
    return hasChanged ? nextState : state
  }
}
```

**hasChanged 优化：**
- 使用引用比较 `!==` 而非深比较
- 只有当至少一个子 reducer 返回新引用时才返回新对象
- 这对 React 的 shouldComponentUpdate 优化很重要

---

### 3.3 compose 的实现原理？

```typescript
function compose(...funcs) {
  if (funcs.length === 0) return arg => arg
  if (funcs.length === 1) return funcs[0]
  
  // reduce 实现函数组合
  return funcs.reduce((a, b) => (...args) => a(b(...args)))
}

// compose(f, g, h)(x) 等价于 f(g(h(x)))
```

**执行顺序：** 从右到左
```typescript
compose(
  applyMiddleware(thunk, logger),
  devToolsEnhancer,
  compose
)(createStore)(rootReducer, preloadedState)
```

---

### 3.4 Redux 是如何初始化状态的？

```typescript
function createStore(reducer, preloadedState) {
  // ...初始化代码
  
  // 创建 store 后，立即 dispatch INIT action
  dispatch({ type: ActionTypes.INIT })
  
  return store
}
```

**INIT action 的作用：**
- 让每个 reducer 返回初始状态
- 填充完整的 state 树

---

### 3.5 bindActionCreators 的作用？

**解决的问题：** 省去每次手动 dispatch

```typescript
// 不使用 bindActionCreators
dispatch(addTodo('Learn'))
dispatch(removeTodo(1))

// 使用 bindActionCreators
const actions = bindActionCreators({ addTodo, removeTodo }, dispatch)
actions.addTodo('Learn')
actions.removeTodo(1)
```

**实现原理：**
```typescript
function bindActionCreator(actionCreator, dispatch) {
  return function(...args) {
    return dispatch(actionCreator.apply(this, args))
  }
}
```

---

## 四、React-Redux

### 4.1 useSelector 的工作原理？

```typescript
function useSelector(selector, equalityFn) {
  // 1. 获取最新状态
  const newSelectedState = selector(store.getState())
  
  // 2. 比较是否变化（默认用 === 引用比较）
  const selectedState = useRef(newSelectedState)
  
  if (!equalityFn(selectedState.current, newSelectedState)) {
    selectedState.current = newSelectedState
    forceRender() // 触发组件重新渲染
  }
  
  return selectedState.current
}
```

**为什么需要 equalityFn？**
- 防止对象每次都创建新引用导致不必要的重渲染
- 常用：`shallowEqual`、`deepEqual`

---

### 4.2 useDispatch 的注意事项？

```typescript
const dispatch = useDispatch()
// dispatch 引用在 store 创建后不会改变
```

**注意事项：**
- 返回的 dispatch 引用是稳定的
- 不需要将 dispatch 放入 useCallback
- 子组件默认不会因为父组件的 dispatch 引用而重渲染

---

### 4.3 React-Redux 如何实现性能优化？

1. **Provider 和 Context**：减少不必要的 props 传递
2. **Selector 优化**：
   - 保持 selector 稳定（useCallback）
   - 返回新引用时使用 shallowEqual
3. **Memoized Selector**：
   ```typescript
   const selectTodos = createSelector(
     [state => state.todos, filter => state.filter],
     (todos, filter) => filteredTodos
   )
   ```

---

## 五、Redux Toolkit

### 5.1 Redux Toolkit 解决了什么问题？

1. **样板代码过多**：每个 action/type/reducer 都要单独定义
2. **难以正确实现不可变更新**：容易忘记展开运算符
3. **配置复杂**：中间件、DevTools 等需要手动配置

**对比：**

```typescript
// 传统 Redux
const ADD = 'todos/ADD'
const addTodo = (text) => ({ type: ADD, payload: text })
const todosReducer = (state = [], action) => {
  switch (action.type) {
    case ADD: return [...state, { text: action.payload }]
    default: return state
  }
}

// Redux Toolkit
const todosSlice = createSlice({
  name: 'todos',
  initialState: [],
  reducers: {
    addTodo: (state, action) => {
      state.push({ text: action.payload })
    }
  }
})
```

---

### 5.2 createSlice 做了什么？

1. 自动生成 action creators 和 action types
2. 使用 Immer 库实现"可变"语法写不可变更新
3. 生成的 reducer 自动处理 INI/REPLACE 等内部 action

---

### 5.3 configureStore 相比 createStore 做了什么增强？

```typescript
configureStore({
  reducer: rootReducer,
  middleware: (getDefaultMiddleware) => 
    getDefaultMiddleware().concat(customMiddleware),
  devTools: process.env.NODE_ENV !== 'production',
  preloadedState: {},
  enhancers: []
})
```

**自动配置：**
- Redux Thunk 中间件
- Redux DevTools 扩展集成
- 开发环境的防误用检查

---

## 六、常见面试题

### 6.1 手写简易版 Redux

```typescript
function createStore(reducer) {
  let state
  let listeners = []
  
  function getState() {
    return state
  }
  
  function dispatch(action) {
    state = reducer(state, action)
    listeners.forEach(listener => listener())
    return action
  }
  
  function subscribe(listener) {
    listeners.push(listener)
    return () => {
      listeners = listeners.filter(l => l !== listener)
    }
  }
  
  // 初始化
  dispatch({ type: '@@INIT' })
  
  return { getState, dispatch, subscribe }
}

// 使用
const counterReducer = (state = 0, action) => {
  switch (action.type) {
    case 'INCREMENT': return state + 1
    case 'DECREMENT': return state - 1
    default: return state
  }
}

const store = createStore(counterReducer)
store.subscribe(() => console.log(store.getState()))
store.dispatch({ type: 'INCREMENT' }) // 1
store.dispatch({ type: 'INCREMENT' }) // 2
```

---

### 6.2 手写 applyMiddleware

```typescript
function applyMiddleware(...middlewares) {
  return (createStore) => (reducer, preloadedState) => {
    const store = createStore(reducer, preloadedState)
    let dispatch = () => {
      throw new Error('Not initialized')
    }
    
    const middlewareAPI = {
      getState: store.getState,
      dispatch: (action, ...args) => dispatch(action, ...args)
    }
    
    // 给每个中间件传入 store API
    const chain = middlewares.map(m => m(middlewareAPI))
    
    // 组合中间件链
    dispatch = compose(...chain)(store.dispatch)
    
    return { ...store, dispatch }
  }
}
```

---

### 6.3 Redux 与 MobX 的区别？

| 方面 | Redux | MobX |
|------|-------|------|
| 范式 | 函数式 | 面向对象 |
| 状态 | 不可变 | 可变 |
| 代码量 | 多（样板代码） | 少（装饰器） |
| 学习曲线 | 陡峭 | 平缓 |
| 调试 | 时间旅行友好 | 需要工具支持 |
| 适用场景 | 大型复杂应用 | 中小型应用 |

---

### 6.4 Redux 适合什么场景？不适合什么场景？

**适合的场景：**
- 大型单页应用，状态逻辑复杂
- 多个组件需要共享状态
- 需要时间旅行调试
- 需要状态持久化/回放

**不适合的场景：**
- 简单的 UI 状态（useState 足够）
- 大量实时数据流（考虑 RxJS）
- 团队不熟悉函数式编程

---

### 6.5 Redux 中间件链的执行顺序？

```typescript
// 中间件 A
const A = storeAPI => next => action => {
  console.log('A before')
  const result = next(action)
  console.log('A after')
  return result
}

// 中间件 B
const B = storeAPI => next => action => {
  console.log('B before')
  const result = next(action)
  console.log('B after')
  return result
}

// applyMiddleware(A, B) 组合后的执行顺序：
// dispatch(action) 
//   → A.before 
//     → B.before 
//       → store.dispatch(action)
//     → B.after
//   → A.after
```

---

### 6.6 如何在 Redux 中处理异步操作？

**方式一：redux-thunk**
```typescript
// action creator 返回函数
const fetchUser = (id) => (dispatch) => {
  dispatch({ type: 'FETCH_START' })
  fetch(`/api/user/${id}`)
    .then(res => dispatch({ type: 'FETCH_SUCCESS', payload: res }))
    .catch(err => dispatch({ type: 'FETCH_ERROR', payload: err }))
}
```

**方式二：redux-saga**
```typescript
function* fetchUserSaga(action) {
  try {
    yield put({ type: 'FETCH_START' })
    const user = yield call(fetchUserAPI, action.payload)
    yield put({ type: 'FETCH_SUCCESS', payload: user })
  } catch (err) {
    yield put({ type: 'FETCH_ERROR', payload: err })
  }
}
```

**方式三：redux-observable (RxJS)**
```typescript
const fetchUserEpic = action$ =>
  action$.pipe(
    filter(action.type === 'FETCH_USER'),
    switchMap(action =>
      from(fetchUserAPI(action.payload)).pipe(
        map(user => ({ type: 'FETCH_SUCCESS', payload: user })),
        catchError(error => ({ type: 'FETCH_ERROR', payload: error }))
      )
    )
  )
```

---

### 6.7 Redux 的缺点有哪些？

1. **样板代码多**：即使使用 Redux Toolkit 仍有学习成本
2. **函数式编程门槛**：需要理解不可变数据、纯函数等概念
3. **性能考虑**：选择器设计不当可能导致过度渲染
4. **包体积**：相比 Context + useReducer 增加了依赖

---

## 七、编码测试题

### 7.1 实现 combineReducers

```typescript
function combineReducers(reducers) {
  const reducerKeys = Object.keys(reducers)
  
  return function combination(state = {}, action) {
    const nextState = {}
    let hasChanged = false
    
    for (const key of reducerKeys) {
      const reducer = reducers[key]
      const previousState = state[key]
      const nextStateForKey = reducer(previousState, action)
      nextState[key] = nextStateForKey
      hasChanged = hasChanged || nextStateForKey !== previousState
    }
    
    return hasChanged ? nextState : state
  }
}
```

### 7.2 实现 compose

```typescript
function compose(...funcs) {
  if (funcs.length === 0) return arg => arg
  if (funcs.length === 1) return funcs[0]
  
  return funcs.reduce((a, b) => (...args) => a(b(...args)))
}
```

### 7.3 实现不可变更新工具函数

```typescript
// 深层更新
function update(state, path, value) {
  return produce(state, draft => {
    const keys = path.split('.')
    let current = draft
    for (let i = 0; i < keys.length - 1; i++) {
      current = current[keys[i]]
    }
    current[keys[keys.length - 1]] = value
  })
}

// 数组添加
function addToArray(arr, item) {
  return [...arr, item]
}

// 数组删除
function removeFromArray(arr, index) {
  return [...arr.slice(0, index), ...arr.slice(index + 1)]
}

// 对象更新
function updateObject(obj, updates) {
  return { ...obj, ...updates }
}
```

---

## 八、答案要点速查

| 问题 | 核心关键词 |
|------|-----------|
| Redux 三原则 | 单一数据源、状态只读、纯函数 reducer |
| dispatch 流程 | 校验 → 调用 reducer → 通知订阅者 |
| 中间件原理 | 三层嵌套函数、洋葱模型 |
| 不可变更新 | 展开运算符、immer |
| Redux 适用场景 | 大型复杂应用、需要时间旅行调试 |
| thunk vs saga | thunk 简单、saga 强大（基于生成器） |
| RTK 优势 | 减少样板代码、自动配置、immer 支持 |

---

## 九、完整使用示例

### 9.1 基础计数器示例

```typescript
import { createStore } from 'redux'

// 1. 定义 Action Types
const INCREMENT = 'counter/INCREMENT'
const DECREMENT = 'counter/DECREMENT'
const RESET = 'counter/RESET'

// 2. 定义 Action Creators
const increment = (amount = 1) => ({ type: INCREMENT, payload: amount })
const decrement = (amount = 1) => ({ type: DECREMENT, payload: amount })
const reset = () => ({ type: RESET })

// 3. 定义 Reducer
const counterReducer = (state = { count: 0 }, action) => {
  switch (action.type) {
    case INCREMENT:
      return { ...state, count: state.count + action.payload }
    case DECREMENT:
      return { ...state, count: state.count - action.payload }
    case RESET:
      return { ...state, count: 0 }
    default:
      return state
  }
}

// 4. 创建 Store
const store = createStore(counterReducer)

// 5. 订阅状态变化
const unsubscribe = store.subscribe(() => {
  console.log('当前状态:', store.getState())
})

// 6. 派发 Action
store.dispatch(increment())      // { count: 1 }
store.dispatch(increment(5))     // { count: 6 }
store.dispatch(decrement(2))     // { count: 4 }
store.dispatch(reset())          // { count: 0 }

// 7. 取消订阅
unsubscribe()
```

---

### 9.2 多模块状态管理（combineReducers）

```typescript
import { createStore, combineReducers } from 'redux'

// ============ Todos 模块 ============
const ADD_TODO = 'todos/ADD'
const TOGGLE_TODO = 'todos/TOGGLE'
const DELETE_TODO = 'todos/DELETE'

const addTodo = (text) => ({ type: ADD_TODO, payload: { id: Date.now(), text, completed: false } })
const toggleTodo = (id) => ({ type: TOGGLE_TODO, payload: id })
const deleteTodo = (id) => ({ type: DELETE_TODO, payload: id })

const todosReducer = (state = [], action) => {
  switch (action.type) {
    case ADD_TODO:
      return [...state, action.payload]
    case TOGGLE_TODO:
      return state.map(todo =>
        todo.id === action.payload ? { ...todo, completed: !todo.completed } : todo
      )
    case DELETE_TODO:
      return state.filter(todo => todo.id !== action.payload)
    default:
      return state
  }
}

// ============ Filter 模块 ============
const SET_FILTER = 'filter/SET'

const setFilter = (filter) => ({ type: SET_FILTER, payload: filter })

const filterReducer = (state = 'ALL', action) => {
  switch (action.type) {
    case SET_FILTER:
      return action.payload
    default:
      return state
  }
}

// ============ 合并 Reducer ============
const rootReducer = combineReducers({
  todos: todosReducer,
  filter: filterReducer
})

// ============ 创建 Store ============
const store = createStore(rootReducer)

// 使用
store.dispatch(addTodo('学习 Redux'))
store.dispatch(addTodo('写单元测试'))
store.dispatch(setFilter('ACTIVE'))

console.log(store.getState())
// {
//   todos: [
//     { id: 1716..., text: '学习 Redux', completed: false },
//     { id: 1716..., text: '写单元测试', completed: false }
//   ],
//   filter: 'ACTIVE'
// }
```

---

### 9.3 使用中间件（applyMiddleware）

```typescript
import { createStore, applyMiddleware, compose } from 'redux'

// ============ 自定义 Logger 中间件 ============
const logger = (storeAPI) => (next) => (action) => {
  console.group(action.type)
  console.log('prev state:', storeAPI.getState())
  console.log('action:', action)
  const result = next(action)
  console.log('next state:', storeAPI.getState())
  console.groupEnd()
  return result
}

// ============ 自定义 Thunk 中间件（处理异步） ============
const thunk = (storeAPI) => (next) => (action) => {
  if (typeof action === 'function') {
    return action(storeAPI.dispatch, storeAPI.getState)
  }
  return next(action)
}

// ============ 异步 Action Creator ============
const fetchUsers = () => async (dispatch, getState) => {
  dispatch({ type: 'users/FETCH_START' })
  try {
    const response = await fetch('/api/users')
    const data = await response.json()
    dispatch({ type: 'users/FETCH_SUCCESS', payload: data })
  } catch (error) {
    dispatch({ type: 'users/FETCH_ERROR', payload: error.message })
  }
}

// ============ Reducer ============
const usersReducer = (state = { list: [], loading: false, error: null }, action) => {
  switch (action.type) {
    case 'users/FETCH_START':
      return { ...state, loading: true, error: null }
    case 'users/FETCH_SUCCESS':
      return { ...state, loading: false, list: action.payload }
    case 'users/FETCH_ERROR':
      return { ...state, loading: false, error: action.payload }
    default:
      return state
  }
}

// ============ 创建带中间件的 Store ============
const store = createStore(
  usersReducer,
  applyMiddleware(thunk, logger)
)

// 派发异步 Action
store.dispatch(fetchUsers())
```

---

### 9.4 使用 bindActionCreators

```typescript
import { createStore, bindActionCreators } from 'redux'

// Reducer
const counterReducer = (state = 0, action) => {
  switch (action.type) {
    case 'INCREMENT': return state + 1
    case 'DECREMENT': return state - 1
    default: return state
  }
}

const store = createStore(counterReducer)

// Action Creators
const actionCreators = {
  increment: () => ({ type: 'INCREMENT' }),
  decrement: () => ({ type: 'DECREMENT' })
}

// 绑定 dispatch —— 适合传递给不感知 Redux 的子组件
const actions = bindActionCreators(actionCreators, store.dispatch)

// 直接调用，无需手动 dispatch
actions.increment() // state: 1
actions.increment() // state: 2
actions.decrement() // state: 1
```

---

### 9.5 在 React 中使用 Redux（react-redux）

```tsx
import React from 'react'
import ReactDOM from 'react-dom'
import { createStore } from 'redux'
import { Provider, useSelector, useDispatch } from 'react-redux'

// ============ Redux 部分 ============
const counterReducer = (state = { count: 0 }, action) => {
  switch (action.type) {
    case 'INCREMENT': return { ...state, count: state.count + 1 }
    case 'DECREMENT': return { ...state, count: state.count - 1 }
    default: return state
  }
}

const store = createStore(counterReducer)

// ============ React 组件 ============
function Counter() {
  const count = useSelector((state) => state.count)
  const dispatch = useDispatch()

  return (
    <div>
      <h1>计数器: {count}</h1>
      <button onClick={() => dispatch({ type: 'INCREMENT' })}>+1</button>
      <button onClick={() => dispatch({ type: 'DECREMENT' })}>-1</button>
    </div>
  )
}

// ============ 入口 ============
ReactDOM.render(
  <Provider store={store}>
    <Counter />
  </Provider>,
  document.getElementById('root')
)
```

---

### 9.6 完整项目结构推荐

```
src/
├── store/
│   ├── index.ts              # 创建并导出 store
│   ├── rootReducer.ts        # combineReducers 合并所有 reducer
│   └── middleware.ts         # 中间件配置
├── features/
│   ├── counter/
│   │   ├── counterSlice.ts   # reducer + action creators
│   │   └── Counter.tsx       # UI 组件
│   └── todos/
│       ├── todosSlice.ts
│       ├── todosSelectors.ts # 选择器（reselect）
│       └── TodoList.tsx
├── App.tsx
└── index.tsx
```

**store/index.ts：**
```typescript
import { createStore, applyMiddleware } from 'redux'
import rootReducer from './rootReducer'
import thunk from 'redux-thunk'

const store = createStore(
  rootReducer,
  applyMiddleware(thunk)
)

export type RootState = ReturnType<typeof store.getState>
export type AppDispatch = typeof store.dispatch
export default store
```

**store/rootReducer.ts：**
```typescript
import { combineReducers } from 'redux'
import counterReducer from '../features/counter/counterSlice'
import todosReducer from '../features/todos/todosSlice'

const rootReducer = combineReducers({
  counter: counterReducer,
  todos: todosReducer
})

export default rootReducer
```

---

*祝你面试成功！*