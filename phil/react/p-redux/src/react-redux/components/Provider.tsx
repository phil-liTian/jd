import React, { useMemo } from 'react'
import type { ReactNode, Context } from 'react'
import type { Store } from '../../redux'
import { createSubscription } from '../utils/Subscription'
import { useIsomorphicLayoutEffect } from '../utils/useIsomorphicLayoutEffect'
import { ReactReduxContext } from './Context'
import type { ReactReduxContextValue } from './Context'

export interface ProviderProps {
  /** Redux store 实例 */
  store: Store
  /** 可选的服务端状态快照，用于 SSR hydration */
  serverState?: any
  /** 自定义 Context，用于多 store 场景 */
  context?: Context<ReactReduxContextValue | null>
  children: ReactNode
}

/**
 * Provider 组件
 *
 * 核心职责：
 * 1. 创建 Subscription 实例
 * 2. 通过 Context.Provider 向下传递 store 和 subscription
 * 3. 在 layoutEffect 中初始化订阅，确保 store 变更能通知到子组件
 */
function Provider({ store, serverState, context, children }: ProviderProps) {
  // 创建 contextValue，包含 store 和 subscription
  // 只有 store 变化时才重新创建（通常不会变）
  const contextValue = useMemo(() => {
    const subscription = createSubscription(store)
    return {
      store,
      subscription,
      getServerState: serverState ? () => serverState : undefined,
    }
  }, [store, serverState])

  // 缓存 previousState 用于检测是否有遗漏的更新
  const previousState = useMemo(() => store.getState(), [store])

  useIsomorphicLayoutEffect(() => {
    const { subscription } = contextValue

    // 当 store state 变化时，通知所有嵌套的子订阅
    subscription.onStateChange = subscription.notifyNestedSubs
    subscription.trySubscribe()

    // 如果在 render 和 effect 之间有 state 变化，立即通知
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

export default Provider