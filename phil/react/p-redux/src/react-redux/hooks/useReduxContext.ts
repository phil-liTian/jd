import { useContext } from 'react'
import { ReactReduxContext } from '../components/Context'
import type { ReactReduxContextValue } from '../components/Context'

/**
 * Hook 工厂函数，创建绑定到指定 Context 的 useReduxContext
 */
export function createReduxContextHook(context = ReactReduxContext) {
  return function useReduxContext(): ReactReduxContextValue {
    const contextValue = useContext(context)

    if (process.env.NODE_ENV !== 'production' && !contextValue) {
      throw new Error(
        'could not find react-redux context value; please ensure the component is wrapped in a <Provider>',
      )
    }

    return contextValue!
  }
}

/**
 * 获取 ReactReduxContext 值的底层 hook
 * 通常不需要直接使用，useSelector/useDispatch 内部会调用
 */
export const useReduxContext = createReduxContextHook()