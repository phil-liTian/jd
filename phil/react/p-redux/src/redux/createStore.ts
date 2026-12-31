/*
 * @Author: phil
 * @Date: 2026-05-25 18:12:43
 */
/**
 * 最简版 createStore —— Redux 的核心就这么几十行
 *
 * 核心思想：
 *   state + reducer + listeners = 可预测的状态容器
 *   dispatch(action) → reducer(state, action) → newState → 通知 listeners
 */

// ============ 类型定义 ============

export interface Action {
  type: string
  [key: string]: any // action 可以携带任意数据
}

export type Reducer<S = any> = (state: S | undefined, action: Action) => S
export type Listener = () => void
export type Unsubscribe = () => void

// enhancer 的类型：接收 createStore，返回增强版 createStore
export type CreateStore = <S>(reducer: Reducer<S>, preloadedState?: S) => Store<S>
export type StoreEnhancer = (next: CreateStore) => CreateStore

export interface Store<S = any> {
  getState(): S
  dispatch(action: Action): Action
  subscribe(listener: Listener): Unsubscribe
}

// ============ 实现 ============

export function createStore<S>(
  reducer: Reducer<S>,
  preloadedState?: S | StoreEnhancer,
  enhancer?: StoreEnhancer
): Store<S> {
  // —— 参数重载处理 ——
  // 支持 createStore(reducer, enhancer) 省略 preloadedState 的写法
  if (typeof preloadedState === 'function' && typeof enhancer === 'undefined') {
    enhancer = preloadedState as unknown as StoreEnhancer
    preloadedState = undefined
  }

  // —— enhancer 模式 ——
  // 有 enhancer 时，把控制权交给 enhancer（如 applyMiddleware）
  // enhancer 会调用 createStore 来创建基础 store，再增强它
  if (typeof enhancer === 'function') {
    return enhancer(createStore)(reducer, preloadedState as S)
  }

  // —— 三个核心变量，就是 Redux 的全部内部状态 ——
  let currentState = preloadedState as S    // 当前状态
  let listeners: Listener[] = []             // 订阅者列表
  let isDispatching = false                  // 锁：防止在 reducer 中再次 dispatch
  console.log('currentState', currentState);
  
  function getState(): S {
    return currentState
  }

  function subscribe(listener: Listener): Unsubscribe {
    listeners.push(listener)

    // 返回取消订阅函数
    let isSubscribed = true
    return function unsubscribe() {
      if (!isSubscribed) return
      isSubscribed = false
      listeners = listeners.filter(l => l !== listener)
    }
  }

  function dispatch(action: Action): Action {
    if (isDispatching) {
      throw new Error('Reducers may not dispatch actions.')
    }

    // 核心三步：加锁 → 调用 reducer 得到新 state → 解锁
    try {
      isDispatching = true
      currentState = reducer(currentState, action)
    } finally {
      isDispatching = false
    }

    // 通知所有订阅者
    listeners.forEach(listener => listener())

    return action
  }

  // 初始化：dispatch 一个内部 action，让 reducer 返回默认 state
  dispatch({ type: '@@redux/INIT' })

  return { getState, dispatch, subscribe }
}