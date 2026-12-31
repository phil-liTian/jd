/**
 * createAsyncThunk —— 异步操作标准化
 *
 * 核心功能：
 * 1. 自动生成 pending / fulfilled / rejected 三个 action creator
 * 2. 返回一个 thunk action creator，dispatch 后返回 Promise
 * 3. 支持 AbortController 中止、condition 条件跳过
 * 4. thunkAPI: dispatch, getState, extra, requestId, signal, rejectWithValue
 */
import { createAction } from './createAction'
import { nanoid } from './nanoid'
import type { ActionCreatorWithPreparedPayload } from './createAction'

// ============ 类型定义 ============

export interface SerializedError {
  name?: string
  message?: string
  stack?: string
  code?: string
}

export interface AsyncThunkOptions<ThunkArg = void> {
  condition?: (arg: ThunkArg, api: { getState: () => any; extra?: any }) => boolean | undefined
  dispatchConditionRejection?: boolean
  idGenerator?: (arg: ThunkArg) => string
}

/**
 * 序列化错误对象，只保留安全的字符串属性
 */
export function miniSerializeError(value: any): SerializedError {
  if (typeof value === 'object' && value !== null) {
    const simpleError: SerializedError = {}
    const props: (keyof SerializedError)[] = ['name', 'message', 'stack', 'code']
    for (const prop of props) {
      if (typeof value[prop] === 'string') {
        simpleError[prop] = value[prop]
      }
    }
    return simpleError
  }
  return { message: String(value) }
}

// 内部类，用于区分 rejectWithValue 和普通错误
class RejectWithValue<T> {
  constructor(public readonly payload: T) {}
}

// ============ createAsyncThunk ============

export interface AsyncThunk<Returned, ThunkArg> {
  (arg: ThunkArg): (dispatch: Function, getState: () => any, extra?: any) => Promise<any>
  pending: ActionCreatorWithPreparedPayload<any>
  fulfilled: ActionCreatorWithPreparedPayload<any>
  rejected: ActionCreatorWithPreparedPayload<any>
  typePrefix: string
}

export function createAsyncThunk<Returned = void, ThunkArg = void>(
  typePrefix: string,
  payloadCreator: (
    arg: ThunkArg,
    thunkAPI: {
      dispatch: Function
      getState: () => any
      extra?: any
      requestId: string
      signal: AbortSignal
      rejectWithValue: (value: any) => any
    }
  ) => Promise<Returned> | Returned,
  options?: AsyncThunkOptions<ThunkArg>
): AsyncThunk<Returned, ThunkArg> {
  // 创建三个 action creators
  const pending = createAction(
    `${typePrefix}/pending`,
    (requestId: string, arg: ThunkArg) => ({
      payload: undefined,
      meta: { arg, requestId, requestStatus: 'pending' as const },
    })
  )

  const fulfilled = createAction(
    `${typePrefix}/fulfilled`,
    (payload: Returned, requestId: string, arg: ThunkArg) => ({
      payload,
      meta: { arg, requestId, requestStatus: 'fulfilled' as const },
    })
  )

  const rejected = createAction(
    `${typePrefix}/rejected`,
    (error: any, requestId: string, arg: ThunkArg, payload?: any) => ({
      payload,
      error: miniSerializeError(error || 'Rejected'),
      meta: {
        arg,
        requestId,
        requestStatus: 'rejected' as const,
        aborted: error?.name === 'AbortError',
        condition: error?.name === 'ConditionError',
      },
    })
  )

  // thunk action creator
  function actionCreator(arg: ThunkArg) {
    return (dispatch: Function, getState: () => any, extra?: any) => {
      const requestId = options?.idGenerator ? options.idGenerator(arg) : nanoid()
      const abortController = new AbortController()

      const promise = (async () => {
        // condition 检查
        if (options?.condition?.(arg, { getState, extra }) === false) {
          const err = { name: 'ConditionError', message: 'Aborted due to condition callback returning false.' }
          if (!options.dispatchConditionRejection) return
          dispatch(rejected(err, requestId, arg))
          return
        }

        dispatch(pending(requestId, arg))

        try {
          const result = await payloadCreator(arg, {
            dispatch,
            getState,
            extra,
            requestId,
            signal: abortController.signal,
            rejectWithValue: (value: any) => new RejectWithValue(value),
          })

          if (result instanceof RejectWithValue) {
            dispatch(rejected(null, requestId, arg, result.payload))
            return rejected(null, requestId, arg, result.payload)
          }

          dispatch(fulfilled(result, requestId, arg))
          return fulfilled(result, requestId, arg)
        } catch (err: any) {
          dispatch(rejected(err, requestId, arg))
          return rejected(err, requestId, arg)
        }
      })()

      return Object.assign(promise, {
        abort: () => abortController.abort(),
        requestId,
        arg,
        unwrap: () => promise.then((action: any) => {
          if (action && rejected.match(action)) throw action.error
          return action?.payload
        }),
      })
    }
  }

  return Object.assign(actionCreator, { pending, fulfilled, rejected, typePrefix })
}