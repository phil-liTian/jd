import { createContext } from 'react'
import type { Context } from 'react'
import type { Store } from '../../redux'
import type { Subscription } from '../utils/Subscription'

/**
 * ReactReduxContext 的值类型
 * 包含 store 实例和 subscription 订阅管理器
 */
export interface ReactReduxContextValue<SS = any> {
  store: Store<SS>
  subscription: Subscription
  getServerState?: () => SS
}

/**
 * 创建全局唯一的 ReactReduxContext
 *
 * 使用 Symbol.for 和 globalThis 确保在多个 React-Redux 实例共存时
 * 使用同一个 Context（例如 monorepo 或 微前端场景）
 */
const ContextKey = Symbol.for('react-redux-context')
const gT: {
  [key: symbol]: Map<
    typeof createContext,
    Context<ReactReduxContextValue | null>
  >
} = (typeof globalThis !== 'undefined' ? globalThis : {}) as any

function getContext(): Context<ReactReduxContextValue | null> {
  if (!createContext) return {} as any

  const contextMap = (gT[ContextKey] ??= new Map())
  let realContext = contextMap.get(createContext)
  if (!realContext) {
    realContext = createContext<ReactReduxContextValue | null>(null)
    if (process.env.NODE_ENV !== 'production') {
      realContext.displayName = 'ReactRedux'
    }
    contextMap.set(createContext, realContext)
  }
  return realContext
}

export const ReactReduxContext = getContext()

export type ReactReduxContextInstance = typeof ReactReduxContext