/**
 * createReducer —— Immer 驱动的 reducer 工厂
 *
 * 核心特点：
 * 1. 使用 builder callback 模式定义 case reducer（addCase / addMatcher / addDefaultCase）
 * 2. 内部集成 Immer，允许在 reducer 中直接"修改" state（实际操作 draft）
 * 3. 也可以返回全新 state（此时忽略 draft 修改）
 */
import { produce, isDraft, freeze } from 'immer'
import type { PayloadAction } from './createAction'

// ============ 类型定义 ============

export type CaseReducer<S = any, A = PayloadAction> = (state: S, action: A) => S | void

export type CaseReducers<S> = Record<string, CaseReducer<S, any>>

export type ActionMatcherDescription<S> = {
  matcher: (action: any) => boolean
  reducer: CaseReducer<S, any>
}

// ============ Builder 类型 ============

export interface ActionReducerMapBuilder<S> {
  addCase(
    typeOrActionCreator: string | { type: string },
    reducer: CaseReducer<S, any>
  ): ActionReducerMapBuilder<S>

  addMatcher(
    matcher: (action: any) => boolean,
    reducer: CaseReducer<S, any>
  ): ActionReducerMapBuilder<S>

  addDefaultCase(reducer: CaseReducer<S, any>): void
}

// ============ Builder 执行函数 ============

export function executeReducerBuilderCallback<S>(
  builderCallback: (builder: ActionReducerMapBuilder<S>) => void
): [CaseReducers<S>, ActionMatcherDescription<S>[], CaseReducer<S, any> | undefined] {
  const actionsMap: CaseReducers<S> = {}
  const actionMatchers: ActionMatcherDescription<S>[] = []
  let defaultCaseReducer: CaseReducer<S, any> | undefined

  const builder: ActionReducerMapBuilder<S> = {
    addCase(typeOrActionCreator: string | { type: string }, reducer: CaseReducer<S, any>) {
      const type = typeof typeOrActionCreator === 'string'
        ? typeOrActionCreator
        : typeOrActionCreator.type
      if (!type) {
        throw new Error('`builder.addCase` cannot be called with an empty action type')
      }
      if (type in actionsMap) {
        throw new Error(`\`builder.addCase\` cannot be called with two reducers for the same action type '${type}'`)
      }
      actionsMap[type] = reducer
      return builder
    },

    addMatcher(matcher: (action: any) => boolean, reducer: CaseReducer<S, any>) {
      actionMatchers.push({ matcher, reducer })
      return builder
    },

    addDefaultCase(reducer: CaseReducer<S, any>) {
      defaultCaseReducer = reducer
    },
  }

  builderCallback(builder)
  return [actionsMap, actionMatchers, defaultCaseReducer]
}

// ============ createReducer ============

export interface ReducerWithInitialState<S> {
  (state: S | undefined, action: any): S
  getInitialState: () => S
}

export function createReducer<S>(
  initialState: S | (() => S),
  builderCallback: (builder: ActionReducerMapBuilder<S>) => void
): ReducerWithInitialState<S> {
  const [actionsMap, actionMatchers, defaultCaseReducer] =
    executeReducerBuilderCallback(builderCallback)

  // 获取初始状态（支持函数形式延迟计算）
  const getInitialState = (): S => {
    const raw = typeof initialState === 'function'
      ? (initialState as () => S)()
      : initialState
    // 冻结初始状态，防止意外修改
    return freeze(raw, true) as S
  }

  function reducer(state: S | undefined = getInitialState(), action: any): S {
    // 收集匹配的 case reducers
    let caseReducers: (CaseReducer<S, any> | undefined)[] = [
      actionsMap[action.type],
      ...actionMatchers
        .filter(({ matcher }) => matcher(action))
        .map(({ reducer }) => reducer),
    ]

    // 如果没有任何匹配，使用 defaultCase
    if (caseReducers.filter(Boolean).length === 0) {
      caseReducers = [defaultCaseReducer]
    }

    // 依次执行匹配的 reducer（通过 Immer 的 produce）
    return caseReducers.filter(Boolean).reduce<S>((previousState, caseReducer) => {
      if (isDraft(previousState)) {
        // 已经在 draft 中，直接执行
        const result = caseReducer!(previousState, action)
        return result === undefined ? previousState : result as S
      }
      // 使用 Immer produce 包裹执行
      return produce(previousState, (draft: any) => {
        return caseReducer!(draft, action)
      }) as S
    }, state)
  }

  reducer.getInitialState = getInitialState

  return reducer as ReducerWithInitialState<S>
}