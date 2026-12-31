import { ReactReduxContext } from '../components/Context'
import {
  createReduxContextHook,
  useReduxContext as useDefaultReduxContext,
} from './useReduxContext'

/**
 * Hook 工厂函数，创建绑定到指定 Context 的 useStore
 */
export function createStoreHook(context = ReactReduxContext) {
  const useReduxContext =
    context === ReactReduxContext
      ? useDefaultReduxContext
      : createReduxContextHook(context)

  const useStore = () => {
    const { store } = useReduxContext()
    return store
  }

  return useStore
}

/**
 * 获取 Redux store 实例的 hook
 */
export const useStore = createStoreHook()