/**
 * createSlice —— RTK 最核心的 API
 *
 * 自动根据 name + reducer key 生成 action type 和 action creator
 * 支持 extraReducers builder 处理外部 action
 * 内部使用 createReducer（Immer 驱动）
 */
import { createAction } from './createAction'
import { createReducer } from './createReducer'
import type { PayloadAction, ActionCreatorWithPreparedPayload } from './createAction'
import type { CaseReducer, ActionReducerMapBuilder, ReducerWithInitialState } from './createReducer'

// ============ 类型定义 ============

export interface SliceReducerDefinition<S, P = any> {
  reducer: CaseReducer<S, PayloadAction<P>>
  prepare: (...args: any[]) => { payload: P; meta?: any; error?: any }
}

export interface CreateSliceOptions<S, Name extends string = string> {
  name: Name
  initialState: S | (() => S)
  reducers: Record<string, CaseReducer<S, any> | SliceReducerDefinition<S, any>>
  extraReducers?: (builder: ActionReducerMapBuilder<S>) => void
}

export interface Slice<S = any, Name extends string = string> {
  name: Name
  reducer: ReducerWithInitialState<S>
  actions: Record<string, ActionCreatorWithPreparedPayload<any>>
  caseReducers: Record<string, CaseReducer<S, any>>
  getInitialState: () => S
}

// ============ 实现 ============

export function createSlice<S, Name extends string = string>(
  options: CreateSliceOptions<S, Name>
): Slice<S, Name> {
  const { name, initialState, reducers, extraReducers } = options

  if (!name) {
    throw new Error('`name` is a required option for createSlice')
  }

  // 收集 action creators 和 case reducers
  const actionCreators: Record<string, ActionCreatorWithPreparedPayload<any>> = {}
  const sliceCaseReducers: Record<string, CaseReducer<S, any>> = {}

  // 遍历 reducers 定义，自动生成 action type 和 action creator
  Object.keys(reducers).forEach((key) => {
    const type = `${name}/${key}` // 如 'counter/increment'
    const reducerDef = reducers[key]

    if (typeof reducerDef === 'function') {
      // 简单形式：reducers: { increment: (state) => { state.value++ } }
      actionCreators[key] = createAction(type)
      sliceCaseReducers[type] = reducerDef
    } else {
      // prepare 形式：reducers: { addTodo: { reducer, prepare } }
      const { reducer, prepare } = reducerDef as SliceReducerDefinition<S, any>
      actionCreators[key] = createAction(type, prepare)
      sliceCaseReducers[type] = reducer
    }
  })

  // 使用 createReducer 创建最终的 reducer
  const reducer = createReducer(initialState, (builder) => {
    // 注册 slice 内部定义的 case reducers
    const types = Object.keys(sliceCaseReducers)
    for (let i = 0; i < types.length; i++) {
      builder.addCase(types[i], sliceCaseReducers[types[i]])
    }
    // 注册 extraReducers（处理外部 action，如 createAsyncThunk 的 pending/fulfilled/rejected）
    if (extraReducers) {
      extraReducers(builder)
    }
  })

  return {
    name,
    reducer,
    actions: actionCreators,
    caseReducers: sliceCaseReducers,
    getInitialState: reducer.getInitialState,
  }
}

// ============ 辅助类型 ============

/**
 * 从 Slice中提取 actions 类型
 * 使用示例：type CounterActions = SliceActions<typeof counterSlice>
 */
export type SliceActions<T> = T extends Slice<any, any>
  ? T['actions']
  : never

/**
 * 从 Slice 中提取 state 类型
 */
export type SliceState<T> = T extends Slice<infer S, any>
  ? S
  : never