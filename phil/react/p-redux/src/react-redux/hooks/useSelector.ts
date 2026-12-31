import { useCallback, useDebugValue, useRef } from 'react'
import { useSyncExternalStoreWithSelector } from 'use-sync-external-store/with-selector.js'
import { ReactReduxContext } from '../components/Context'
import {
  createReduxContextHook,
  useReduxContext as useDefaultReduxContext,
} from './useReduxContext'

export type EqualityFn<T> = (a: T, b: T) => boolean

export interface UseSelectorOptions<Selected = unknown> {
  equalityFn?: EqualityFn<Selected>
}

const refEquality: EqualityFn<any> = (a, b) => a === b

/**
 * Hook 工厂函数，创建绑定到指定 Context 的 useSelector
 *
 * 内部使用 useSyncExternalStoreWithSelector 订阅 store：
 * - 避免 tearing（撕裂）问题
 * - 通过 selector + equalityFn 避免不必要的重渲染
 */
export function createSelectorHook(context = ReactReduxContext) {
  const useReduxContext =
    context === ReactReduxContext
      ? useDefaultReduxContext
      : createReduxContextHook(context)

  const useSelector = <TState = unknown, Selected = unknown>(
    selector: (state: TState) => Selected,
    equalityFnOrOptions:
      | EqualityFn<Selected>
      | UseSelectorOptions<Selected> = {},
  ): Selected => {
    // 支持传入函数或选项对象
    const { equalityFn = refEquality } =
      typeof equalityFnOrOptions === 'function'
        ? { equalityFn: equalityFnOrOptions }
        : equalityFnOrOptions

    if (process.env.NODE_ENV !== 'production') {
      if (!selector) {
        throw new Error('You must pass a selector to useSelector')
      }
      if (typeof selector !== 'function') {
        throw new Error('You must pass a function as a selector to useSelector')
      }
      if (typeof equalityFn !== 'function') {
        throw new Error(
          'You must pass a function as an equality function to useSelector',
        )
      }
    }

    const { store, subscription, getServerState } = useReduxContext()

    // 使用 useSyncExternalStoreWithSelector 订阅外部 store
    // 这是 React 官方推荐的外部 store 订阅方式
    const selectedState = useSyncExternalStoreWithSelector(
      // subscribe: 订阅函数，使用 subscription 的嵌套订阅
      subscription.addNestedSub,
      // getSnapshot: 获取当前 state
      store.getState,
      // getServerSnapshot: SSR 时获取 state
      getServerState || store.getState,
      // selector: 从 state 中选取数据
      selector,
      // isEqual: 比较函数，决定是否触发重渲染
      equalityFn,
    )

    useDebugValue(selectedState)

    return selectedState
  }

  return useSelector
}

/**
 * 从 Redux store 中选取状态的 hook
 *
 * @param selector - 选择器函数，从 state 中提取需要的数据
 * @param equalityFn - 可选的比较函数，默认使用引用比较 (===)
 *
 * @example
 * const counter = useSelector((state) => state.counter)
 * const todos = useSelector((state) => state.todos, shallowEqual)
 */
export const useSelector = createSelectorHook()