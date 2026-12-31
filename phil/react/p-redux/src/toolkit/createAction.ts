/**
 * createAction —— 类型安全的 action creator 工厂
 *
 * 核心功能：
 * 1. 返回的函数调用后生成 { type, payload } 的 action
 * 2. 附带 .type 属性和 .match 方法
 * 3. toString() 返回 type 字符串，可以当 reducer 的 key
 * 4. 支持 prepare 回调自定义 payload/meta/error
 */

export interface PayloadAction<P = any> {
  type: string
  payload: P
  meta?: any
  error?: any
}

export type PrepareAction<P> = (...args: any[]) => { payload: P; meta?: any; error?: any }

export interface ActionCreatorWithPreparedPayload<P = any> {
  (...args: any[]): PayloadAction<P>
  type: string
  match: (action: any) => action is PayloadAction<P>
  toString: () => string
}

/**
 * 创建 action creator
 * @param type action type 字符串
 * @param prepareAction 可选的 prepare 函数，用于自定义 payload 结构
 */
export function createAction<P = void>(
  type: string,
  prepareAction?: PrepareAction<P>
): ActionCreatorWithPreparedPayload<P> {
  function actionCreator(...args: any[]): PayloadAction<P> {
    if (prepareAction) {
      const prepared = prepareAction(...args)
      if (!prepared) {
        throw new Error('prepareAction did not return an object')
      }
      return {
        type,
        payload: prepared.payload,
        ...('meta' in prepared && { meta: prepared.meta }),
        ...('error' in prepared && { error: prepared.error }),
      }
    }
    return { type, payload: args[0] }
  }

  // 让 actionCreator.toString() 返回 type，这样可以直接当 key 使用
  actionCreator.toString = () => type

  // 静态属性：type
  actionCreator.type = type

  // match 方法：判断一个 action 是否匹配此 creator
  actionCreator.match = (action: any): action is PayloadAction<P> => {
    return (
      action != null &&
      typeof action === 'object' &&
      'type' in action &&
      action.type === type
    )
  }

  return actionCreator as ActionCreatorWithPreparedPayload<P>
}

export function isAction(action: any): action is { type: string } {
  return action != null && typeof action === 'object' && typeof action.type === 'string'
}