/**
 * configureStore —— 简化版 createStore
 *
 * 核心功能：
 * 1. reducer: 支持单个 reducer 或 reducersMap（自动 combineReducers）
 * 2. middleware: 回调函数方式配置中间件（默认包含 thunk）
 * 3. devTools: 自动集成 Redux DevTools（如果可用）
 * 4. preloadedState: 预加载状态
 */
import { createStore, combineReducers, applyMiddleware, compose } from '../redux'
import type { Store, Reducer } from '../redux'

// ============ 内置 thunk 中间件 ============

const thunkMiddleware = (extra?: any) =>
  (store: { dispatch: Function; getState: Function }) =>
    (next: Function) =>
      (action: any) => {
        if (typeof action === 'function') {
          return action(store.dispatch, store.getState, extra)
        }
        return next(action)
      }

// ============ 类型定义 ============

export interface ConfigureStoreOptions<S = any> {
  /** 单个 reducer 或 { key: reducer } map */
  reducer: Reducer<S> | Record<string, Reducer<any>>
  /** 中间件配置回调，接收 getDefaultMiddleware */
  middleware?: (getDefaultMiddleware: () => any[]) => any[]
  /** 是否开启 DevTools，默认 true */
  devTools?: boolean
  /** 预加载状态 */
  preloadedState?: any
  /** thunk 中间件的 extraArgument */
  extraArgument?: any
}

// ============ 实现 ============

export function configureStore<S = any>(options: ConfigureStoreOptions<S>): Store<S> {
  const {
    reducer,
    middleware,
    devTools = true,
    preloadedState,
    extraArgument,
  } = options

  // 处理 reducer：如果是对象则自动 combineReducers
  let rootReducer: Reducer<S>
  if (typeof reducer === 'function') {
    rootReducer = reducer
  } else if (typeof reducer === 'object' && reducer !== null) {
    rootReducer = combineReducers(reducer) as unknown as Reducer<S>
  } else {
    throw new Error('`reducer` is a required argument, and must be a function or an object of functions')
  }

  // 默认中间件：thunk
  const getDefaultMiddleware = () => [thunkMiddleware(extraArgument)]

  // 最终中间件列表
  const finalMiddleware = typeof middleware === 'function'
    ? middleware(getDefaultMiddleware)
    : getDefaultMiddleware()

  // compose：优先使用 DevTools 的 compose
  let finalCompose = compose
  if (devTools && typeof window !== 'undefined') {
    const devToolsCompose = (window as any).__REDUX_DEVTOOLS_EXTENSION_COMPOSE__
    if (devToolsCompose) {
      finalCompose = devToolsCompose
    }
  }

  // 创建 enhancer
  const middlewareEnhancer = applyMiddleware(...finalMiddleware)
  const composedEnhancer = finalCompose(middlewareEnhancer) as any

  // 创建 store
  if (preloadedState !== undefined) {
    return createStore(rootReducer, preloadedState, composedEnhancer)
  }

  return createStore(rootReducer, composedEnhancer)
}