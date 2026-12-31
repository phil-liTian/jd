---
name: implement-react-redux
description: "根据 source/react-redux 中的 React-Redux 源码，指导和辅助实现 React-Redux 核心功能。当用户要求实现 React-Redux 核心代码、手写 React-Redux、理解 React-Redux 源码、或者在项目中创建 React-Redux 实现时，使用此 skill。包括 Provider、useSelector、useDispatch、useStore、connect 等核心 API 的实现。"
metadata:
  short-description: "基于 source/react-redux 源码实现 React-Redux 核心功能"
---

# 实现 React-Redux 核心功能

本 skill 指你根据 `source/react-redux/` 目录中的 React-Redux 源码，逐步实现 React-Redux 的核心内容。源码是完整的参考实现，你的目标是理解并重新实现这些核心模块。

## 项目结构

实现代码应放在项目的 `src/react-redux/` 目录下，参考源码位于 `source/react-redux/`。

核心模块清单：

| 模块 | 源码路径 | 职责 |
|------|----------|------|
| Context | `source/react-redux/components/Context.ts` | 创建 React Context，存储 store 和 subscription |
| Provider | `source/react-redux/components/Provider.tsx` | 顶层组件，注入 store 到 Context |
| useReduxContext | `source/react-redux/hooks/useReduxContext.ts` | 获取 Redux Context 值的底层 hook |
| useStore | `source/react-redux/hooks/useStore.ts` | 获取 store 实例的 hook |
| useDispatch | `source/react-redux/hooks/useDispatch.ts` | 获取 dispatch 函数的 hook |
| useSelector | `source/react-redux/hooks/useSelector.ts` | 从 store 中选取状态的 hook |
| connect | `source/react-redux/components/connect.tsx` | 高阶组件，连接组件到 store |
| Subscription | `source/react-redux/utils/Subscription.ts` | 订阅管理，确保父组件先于子组件更新 |
| shallowEqual | `source/react-redux/utils/shallowEqual.ts` | 浅比较工具 |

## 实现顺序

建议按以下顺序实现（依赖关系从底向上）：

1. **工具函数** (`utils/`) — 基础设施，无依赖
   - `shallowEqual`: 浅比较两个对象
   - `batch`: 批量更新（React 18+ 默认启用，现为 no-op）
   - `useIsomorphicLayoutEffect`: 兼容 SSR 的 useLayoutEffect

2. **Subscription** — 订阅管理系统
   - 链表结构的监听器集合
   - 嵌套订阅机制（确保父组件先更新）
   - `trySubscribe` / `tryUnsubscribe` 生命周期管理

3. **Context** — React Context 创建
   - `ReactReduxContext`: 全局 Context 实例
   - `ReactReduxContextValue`: 包含 store + subscription

4. **Provider** — 顶层组件
   - 创建 subscription 实例
   - 通过 Context.Provider 向下传递 store 和 subscription
   - 在 layoutEffect 中初始化订阅

5. **useReduxContext** — 底层 hook
   - 消费 ReactReduxContext
   - 开发模式下检测是否在 Provider 内

6. **useStore** — 获取 store
   - 基于 useReduxContext 获取 store 实例

7. **useDispatch** — 获取 dispatch
   - 基于 useStore 获取 dispatch 方法

8. **useSelector** — 状态选取（核心 hook）
   - 使用 `useSyncExternalStoreWithSelector` 进行状态订阅
   - 支持自定义 equalityFn（默认引用比较）
   - 开发模式下进行 selector 稳定性检查

9. **connect** — 高阶组件（可选进阶）
   - mapStateToProps / mapDispatchToProps / mergeProps
   - selectorFactory 模式
   - 使用 useSyncExternalStore 订阅更新

## 核心设计模式

### Subscription 订阅机制

```typescript
// 链表结构的 Listener
type Listener = {
  callback: VoidFunc
  next: Listener | null
  prev: Listener | null
}

// 嵌套订阅：父级先收到通知，再通知子级
function createSubscription(store, parentSub?) {
  // 如果有 parentSub，订阅到父级（嵌套）
  // 否则直接订阅 store（顶级 Provider）
  unsubscribe = parentSub
    ? parentSub.addNestedSub(handleChangeWrapper)
    : store.subscribe(handleChangeWrapper)
}
```

### Provider 核心实现

```tsx
function Provider({ store, children, context }) {
  const contextValue = useMemo(() => {
    const subscription = createSubscription(store)
    return { store, subscription }
  }, [store])

  const previousState = useMemo(() => store.getState(), [store])

  useIsomorphicLayoutEffect(() => {
    const { subscription } = contextValue
    subscription.onStateChange = subscription.notifyNestedSubs
    subscription.trySubscribe()

    if (previousState !== store.getState()) {
      subscription.notifyNestedSubs()
    }
    return () => {
      subscription.tryUnsubscribe()
      subscription.onStateChange = undefined
    }
  }, [contextValue, previousState])

  const Context = context || ReactReduxContext
  return <Context.Provider value={contextValue}>{children}</Context.Provider>
}
```

### useSelector 核心实现

```typescript
function useSelector(selector, equalityFnOrOptions = {}) {
  const { equalityFn = refEquality } = typeof equalityFnOrOptions === 'function'
    ? { equalityFn: equalityFnOrOptions }
    : equalityFnOrOptions

  const { store, subscription, getServerState } = useReduxContext()

  const selectedState = useSyncExternalStoreWithSelector(
    subscription.addNestedSub,  // subscribe
    store.getState,             // getSnapshot
    getServerState || store.getState, // getServerSnapshot
    selector,                   // selector
    equalityFn,                 // isEqual
  )

  return selectedState
}
```

### useDispatch 核心实现

```typescript
function useDispatch() {
  const store = useStore()
  return store.dispatch
}
```

### shallowEqual 核心实现

```typescript
function shallowEqual(objA: any, objB: any) {
  if (Object.is(objA, objB)) return true
  if (typeof objA !== 'object' || !objA || typeof objB !== 'object' || !objB) return false

  const keysA = Object.keys(objA)
  const keysB = Object.keys(objB)
  if (keysA.length !== keysB.length) return false

  for (let i = 0; i < keysA.length; i++) {
    if (!Object.prototype.hasOwnProperty.call(objB, keysA[i]) ||
        !Object.is(objA[keysA[i]], objB[keysA[i]])) {
      return false
    }
  }
  return true
}
```

## 关键技术要点

### useSyncExternalStoreWithSelector
- React 18+ 提供的官方外部 store 订阅 API
- 避免 tearing（撕裂）问题
- 支持 selector + equalityFn 避免不必要的重渲染
- 来自 `use-sync-external-store/with-selector` polyfill

### 嵌套订阅（Nested Subscription）
- Provider 直接订阅 store
- 子组件通过 parentSub.addNestedSub 嵌套订阅
- 保证更新顺序：父组件 → 子组件
- 防止子组件读到「过期」的 props（zombie children 问题）

### SSR 兼容
- `useIsomorphicLayoutEffect`: 服务端用 useEffect，客户端用 useLayoutEffect
- `getServerState`: 服务端渲染时的快照

### withTypes 模式
- 所有 hook 支持 `.withTypes<AppState>()` 创建预类型化版本
- 简化 TypeScript 使用

## 实现策略

根据用户需求选择合适的策略：

- **完整实现**：完整复刻所有模块，包含 Provider + hooks + connect + Subscription
- **核心实现**：Provider + useSelector + useDispatch + useStore（推荐，覆盖现代 React 用法）
- **最小实现**：Provider + useSelector + useDispatch，省略 Subscription 嵌套逻辑，约 80 行
- **学习导向**：先阅读源码，然后逐行添加注释讲解，再尝试自己实现

实现时先读取 `source/react-redux/` 中对应的源文件作为参考，然后根据理解进行实现。

## connect 高阶组件（进阶）

connect 是较复杂的模块，核心思路：

1. **mapStateToProps**: 从 state 映射到 props
2. **mapDispatchToProps**: 将 action creators 绑定到 dispatch
3. **mergeProps**: 合并 stateProps + dispatchProps + ownProps
4. **selectorFactory**: 生产最终 selector，包含浅比较优化
5. 内部同样使用 Subscription 机制订阅 store 变化
6. 使用 `hoistStatics` 提升被包裹组件的静态方法

对于现代 React 应用，推荐使用 hooks API（useSelector/useDispatch），connect 主要用于兼容 Class 组件。