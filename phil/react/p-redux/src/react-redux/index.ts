/**
 * Mini React-Redux
 *
 * 核心 API：
 * - Provider: 顶层组件，注入 store 到 Context
 * - useSelector: 从 store 中选取状态
 * - useDispatch: 获取 dispatch 函数
 * - useStore: 获取 store 实例
 */

// Components
export { default as Provider } from './components/Provider'
export type { ProviderProps } from './components/Provider'
export { ReactReduxContext } from './components/Context'
export type { ReactReduxContextValue } from './components/Context'

// Hooks
export { useSelector, createSelectorHook } from './hooks/useSelector'
export { useDispatch, createDispatchHook } from './hooks/useDispatch'
export { useStore, createStoreHook } from './hooks/useStore'
export { useReduxContext, createReduxContextHook } from './hooks/useReduxContext'

// Utils
export { default as shallowEqual } from './utils/shallowEqual'