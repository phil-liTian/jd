/**
 * React + Mini Redux 示例应用
 * 演示如何在 React 中使用手写的 Redux
 */
import React, { useState, useEffect, useCallback } from 'react'
import { createRoot } from 'react-dom/client'
import { createStore, combineReducers, applyMiddleware, bindActionCreators } from '../src/redux'
import type { Middleware } from '../src/redux'

// ============ Reducers ============

function counterReducer(state = 0, action: { type: string; payload?: number }) {
  switch (action.type) {
    case 'INCREMENT': return state + 1
    case 'DECREMENT': return state - 1
    case 'ADD': return state + (action.payload || 0)
    default: return state
  }
}

function todosReducer(state: string[] = [], action: { type: string; payload?: string }) {
  switch (action.type) {
    case 'ADD_TODO': return [...state, action.payload!]
    case 'REMOVE_TODO': return state.filter((_, i) => i !== Number(action.payload))
    case 'CLEAR_TODOS': return []
    default: return state
  }
}

// ============ Middleware ============

const logger: Middleware = (store) => (next) => (action) => {
  console.log('logger===action', action);
  console.group(`%c📦 dispatch: ${action.type}`, 'color: #61dafb')
  console.log('%cprev state', 'color: #9e9e9e', store.getState())
  const result = next(action)
  console.log('%cnext state', 'color: #4caf50', store.getState())
  console.groupEnd()
  return result
}

const thunk: Middleware = (store) => (next) => (action) => {
  if (typeof action === 'function') {
    return action(store.dispatch, store.getState)
  }
  return next(action)
}

// ============ 创建 Store ============

const rootReducer = combineReducers({
  counter: counterReducer,
  todos: todosReducer,
})
// , applyMiddleware(logger, thunk)
const store = createStore(rootReducer, applyMiddleware(logger, thunk))

// ============ 自定义 Hook: useSelector / useDispatch ============

function useSelector<T>(selector: (state: ReturnType<typeof store.getState>) => T): T {
  const [value, setValue] = useState(() => selector(store.getState()))

  useEffect(() => {
    const unsubscribe = store.subscribe(() => {
      const next = selector(store.getState())
      setValue(next)
    })
    return unsubscribe
  }, [selector])

  return value
}

function useDispatch() {
  return store.dispatch
}

// ============ React 组件 ============

function Counter() {
  const counter = useSelector(useCallback((s: any) => s.counter, []))
  const dispatch = useDispatch()

  const handleAsyncAdd = () => {
    const asyncAction = (dispatch: Function) => {
      console.log('⏳ thunk: 模拟异步，1秒后 +100...')
      setTimeout(() => {
        dispatch({ type: 'ADD', payload: 100 })
      }, 1000)
    }
    dispatch(asyncAction as any)
  }

  return (
    <div style={{ marginBottom: 24 }}>
      <h3>🔢 Counter: {counter}</h3>
      <button onClick={() => dispatch({ type: 'DECREMENT' })}>-1</button>
      <button onClick={() => dispatch({ type: 'INCREMENT' })}>+1</button>
      <button onClick={() => dispatch({ type: 'ADD', payload: 10 })}>+10</button>
      <button onClick={handleAsyncAdd}>异步 +100 (thunk)</button>
    </div>
  )
}

// ============ Action Creators ============

const counterActions = {
  increment: () => ({ type: 'INCREMENT' as const }),
  decrement: () => ({ type: 'DECREMENT' as const }),
  add: (amount: number) => ({ type: 'ADD' as const, payload: amount }),
}

// ============ bindActionCreators 示例组件 ============

function BoundCounter() {
  const counter = useSelector(useCallback((s: any) => s.counter, []))
  const dispatch = useDispatch()

  // 使用 bindActionCreators 绑定 action creators
  // 绑定后直接调用方法即可 dispatch action，无需手动 dispatch
  const actions = bindActionCreators(counterActions, dispatch)

  return (
    <div style={{ marginBottom: 24, borderLeft: '3px solid #e5c07b', paddingLeft: 16 }}>
      <h3>🔗 bindActionCreators 示例 (Counter: {counter})</h3>
      <p style={{ color: '#888', fontSize: 13, margin: '4px 0 12px' }}>
        使用 bindActionCreators 绑定后，直接调用 actions.increment() 即可，无需手动 dispatch
      </p>
      <button onClick={() => actions.decrement()}>-1</button>
      <button onClick={() => actions.increment()}>+1</button>
      <button onClick={() => actions.add(5)}>+5</button>
      <button onClick={() => actions.add(50)}>+50</button>
    </div>
  )
}

function TodoList() {
  const todos = useSelector(useCallback((s: any) => s.todos, []))
  const dispatch = useDispatch()
  const [input, setInput] = useState('')

  const handleAdd = () => {
    if (input.trim()) {
      dispatch({ type: 'ADD_TODO', payload: input.trim() })
      setInput('')
    }
  }

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter') handleAdd()
  }

  return (
    <div style={{ marginBottom: 24 }}>
      <h3>📝 Todos ({todos.length})</h3>
      <div>
        <input
          value={input}
          onChange={(e) => setInput(e.target.value)}
          onKeyDown={handleKeyDown}
          placeholder="输入待办事项..."
          style={{ padding: '6px 10px', width: 220, marginRight: 8 }}
        />
        <button onClick={handleAdd}>添加</button>
        <button onClick={() => dispatch({ type: 'CLEAR_TODOS' })}>清空</button>
      </div>
      <ul style={{ listStyle: 'none', padding: 0, marginTop: 12 }}>
        {todos.map((todo: string, i: number) => (
          <li key={i} style={{ padding: '4px 0', display: 'flex', alignItems: 'center', gap: 8 }}>
            <span>• {todo}</span>
            <button
              onClick={() => dispatch({ type: 'REMOVE_TODO', payload: String(i) })}
              style={{ fontSize: 12, padding: '2px 6px', cursor: 'pointer' }}
            >
              删除
            </button>
          </li>
        ))}
      </ul>
    </div>
  )
}

function StateViewer() {
  const state = useSelector(useCallback((s: any) => s, []))
  return (
    <div style={{ marginTop: 16 }}>
      <h3>🗂 当前 State</h3>
      <pre style={{ background: '#2d2d2d', padding: 12, borderRadius: 6, overflow: 'auto' }}>
        {JSON.stringify(state, null, 2)}
      </pre>
    </div>
  )
}

function App() {
  return (
    <div style={{ fontFamily: 'monospace', padding: 20, background: '#1e1e1e', color: '#d4d4d4', minHeight: '100vh' }}>
      <h2 style={{ color: '#61dafb' }}>⚛️ React + Mini Redux 示例</h2>
      <p style={{ color: '#888', marginBottom: 24 }}>
        使用手写 Redux 驱动 React 应用，包含 useSelector / useDispatch / bindActionCreators 示例
      </p>
      <Counter />
      <BoundCounter />
      <TodoList />
      <StateViewer />
    </div>
  )
}

// ============ 挂载 ============

const root = createRoot(document.getElementById('app')!)
root.render(<App />)

// 方便调试
;(window as any).store = store
console.log('💡 React 示例已启动，可在 Console 中使用 store.dispatch({ type: "INCREMENT" }) 调试')