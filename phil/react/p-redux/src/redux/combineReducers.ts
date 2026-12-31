import type { Reducer, Action } from './createStore'

/**
 * combineReducers —— 把多个 reducer 合并成一个
 *
 * 思路很简单：
 *   1. 拿到 { counter: counterReducer, todos: todosReducer }
 *   2. 每次 dispatch 时，遍历每个 reducer，各自管各自的 state 切片
 *   3. 浅比较判断是否有变化，有变化返回新对象，无变化返回原对象（性能优化）
 */
export default function combineReducers(reducers: { [key: string]: Reducer }) {
  const reducerKeys = Object.keys(reducers)

  // 返回一个合并后的 reducer（签名和普通 reducer 一样）
  return function combination(state: any = {}, action: Action) {
    let hasChanged = false
    const nextState: any = {}

    for (let i = 0; i < reducerKeys.length; i++) {
      const key = reducerKeys[i]               // 比如 'counter'
      const reducer = reducers[key]             // 比如 counterReducer
      const previousStateForKey = state[key]    // 该切片的旧值
      const nextStateForKey = reducer(previousStateForKey, action) // 调用子 reducer

      if (typeof nextStateForKey === 'undefined') {
        throw new Error(`Reducer "${key}" returned undefined. 不允许返回 undefined，可以返回 null。`)
      }

      nextState[key] = nextStateForKey
      // 浅比较：只要有一个切片变了就标记 hasChanged
      hasChanged = hasChanged || nextStateForKey !== previousStateForKey
    }

    // key 数量变化也算变了（比如 state 里有多余的 key）
    hasChanged = hasChanged || reducerKeys.length !== Object.keys(state).length

    // 没变就返回原 state 引用（React 依赖引用比较来判断是否更新）
    return hasChanged ? nextState : state
  }
}