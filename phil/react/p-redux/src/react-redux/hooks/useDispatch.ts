import { ReactReduxContext } from '../components/Context'
import { createStoreHook, useStore as useDefaultStore } from './useStore'

/**
 * Hook 工厂函数，创建绑定到指定 Context 的 useDispatch
 */
export function createDispatchHook(context = ReactReduxContext) {
  const useStore =
    context === ReactReduxContext ? useDefaultStore : createStoreHook(context)

  const useDispatch = () => {
    const store = useStore()
    return store.dispatch
  }

  return useDispatch
}

/**
 * 获取 Redux dispatch 函数的 hook
 *
 * @example
 * const dispatch = useDispatch()
 * dispatch({ type: 'INCREMENT' })
 */
export const useDispatch = createDispatchHook()