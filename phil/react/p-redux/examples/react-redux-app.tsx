/**
 * React + Mini Redux Toolkit + React-Redux 示例应用
 *
 * 演示如何使用手写的 Redux Toolkit（configureStore / createSlice / createAsyncThunk）
 * 配合 react-redux（Provider / useSelector / useDispatch）驱动 React 应用
 */
import React, { useState } from 'react'
import { createRoot } from 'react-dom/client'
import { configureStore, createSlice, createAsyncThunk } from '../src/toolkit'
import type { PayloadAction } from '../src/toolkit'
import { Provider, useSelector, useDispatch, useStore, shallowEqual } from '../src/react-redux'

// ============ Counter Slice ============

// 异步 thunk：模拟异步加 100
const asyncAdd = createAsyncThunk('counter/asyncAdd', async (amount: number) => {
  await new Promise((resolve) => setTimeout(resolve, 1000))
  return amount
})

const counterSlice = createSlice({
  name: 'counter',
  initialState: { value: 0 },
  reducers: {
    increment(state) {
      state.value += 1
    },
    decrement(state) {
      state.value -= 1
    },
    addByAmount(state, action: PayloadAction<number>) {
      state.value += action.payload
    },
  },
  extraReducers: (builder) => {
    builder.addCase(asyncAdd.fulfilled, (state, action) => {
      state.value += action.payload
    })
  },
})

const { increment, decrement, addByAmount } = counterSlice.actions

// ============ Todos Slice ============

interface Todo {
  id: number
  text: string
  completed: boolean
}

interface TodosState {
  items: Todo[]
}

const todosSlice = createSlice({
  name: 'todos',
  initialState: { items: [] } as TodosState,
  reducers: {
    addTodo: {
      reducer(state, action: PayloadAction<Todo>) {
        state.items.push(action.payload)
      },
      prepare(text: string) {
        return { payload: { id: Date.now(), text, completed: false } }
      },
    },
    toggleTodo(state, action: PayloadAction<number>) {
      const todo = state.items.find((t) => t.id === action.payload)
      if (todo) {
        todo.completed = !todo.completed
      }
    },
    removeTodo(state, action: PayloadAction<number>) {
      state.items = state.items.filter((t) => t.id !== action.payload)
    },
    clearTodos(state) {
      state.items = []
    },
  },
})

const { addTodo, toggleTodo, removeTodo, clearTodos } = todosSlice.actions

// ============ 创建 Store（使用 configureStore） ============

const store = configureStore({
  reducer: {
    counter: counterSlice.reducer,
    todos: todosSlice.reducer,
  },
  middleware: (getDefaultMiddleware) => {
    const defaults = getDefaultMiddleware()
    // 添加自定义 logger 中间件
    const logger = (store: any) => (next: any) => (action: any) => {
      console.group(`%c📦 dispatch: ${action?.type || 'unknown'}`, 'color: #61dafb')
      console.log('%cprev state', 'color: #9e9e9e', store.getState())
      const result = next(action)
      console.log('%cnext state', 'color: #4caf50', store.getState())
      console.groupEnd()
      return result
    }
    return [...defaults, logger]
  },
})

type RootState = ReturnType<typeof store.getState>
type AppDispatch = typeof store.dispatch

// ============ React 组件 ============

function Counter() {
  const counter = useSelector((state: RootState) => state.counter.value)
  const dispatch = useDispatch()

  const handleAsyncAdd = () => {
    console.log('⏳ createAsyncThunk: 模拟异步，1秒后 +100...')
    dispatch(asyncAdd(100) as any)
  }

  return (
    <div style={{ marginBottom: 24 }}>
      <h3>🔢 Counter: {counter}</h3>
      <button onClick={() => dispatch(decrement())}>-1</button>
      <button onClick={() => dispatch(increment())}>+1</button>
      <button onClick={() => dispatch(addByAmount(10))}>+10</button>
      <button onClick={handleAsyncAdd}>异步 +100 (createAsyncThunk)</button>
    </div>
  )
}

function TodoList() {
  const todos = useSelector((state: RootState) => state.todos.items, shallowEqual)
  const dispatch = useDispatch()
  const [input, setInput] = useState('')

  const handleAdd = () => {
    if (input.trim()) {
      dispatch(addTodo(input.trim()))
      setInput('')
    }
  }

  return (
    <div style={{ marginBottom: 24 }}>
      <h3>📝 Todos ({todos.length})</h3>
      <div>
        <input
          value={input}
          onChange={(e) => setInput(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && handleAdd()}
          placeholder="输入待办事项..."
          style={{ padding: '6px 10px', width: 220, marginRight: 8 }}
        />
        <button onClick={handleAdd}>添加</button>
        <button onClick={() => dispatch(clearTodos())}>清空</button>
      </div>
      <ul style={{ listStyle: 'none', padding: 0, marginTop: 12 }}>
        {todos.map((todo: Todo) => (
          <li key={todo.id} style={{ padding: '4px 0', display: 'flex', alignItems: 'center', gap: 8 }}>
            <span
              onClick={() => dispatch(toggleTodo(todo.id))}
              style={{
                textDecoration: todo.completed ? 'line-through' : 'none',
                color: todo.completed ? '#888' : '#d4d4d4',
                cursor: 'pointer',
              }}
            >
              {todo.completed ? '✅' : '⬜'} {todo.text}
            </span>
            <button
              onClick={() => dispatch(removeTodo(todo.id))}
              style={{ fontSize: 12, padding: '2px 6px' }}
            >
              删除
            </button>
          </li>
        ))}
      </ul>
    </div>
  )
}

function StoreInfo() {
  const store = useStore()
  const state = useSelector((state: RootState) => state)

  return (
    <div style={{ marginTop: 16 }}>
      <h3>🗂 当前 State (via useStore)</h3>
      <pre style={{ background: '#2d2d2d', padding: 12, borderRadius: 6, overflow: 'auto' }}>
        {JSON.stringify(state, null, 2)}
      </pre>
    </div>
  )
}

function App() {
  return (
    <div style={{ fontFamily: 'monospace', padding: 20, background: '#1e1e1e', color: '#d4d4d4', minHeight: '100vh' }}>
      <h2 style={{ color: '#61dafb', marginBottom: 8 }}>⚛️ React + Mini Redux Toolkit 示例</h2>
      <p style={{ color: '#888', marginBottom: 24 }}>
        使用手写 Redux Toolkit（configureStore / createSlice / createAsyncThunk）+ React-Redux 驱动应用
      </p>
      <Counter />
      <TodoList />
      <StoreInfo />
    </div>
  )
}

// ============ 挂载：使用 Provider 包裹 ============

const root = createRoot(document.getElementById('app')!)
root.render(
  <Provider store={store}>
    <App />
  </Provider>
)

// 方便调试
;(window as any).store = store
console.log('💡 Redux Toolkit 示例已启动！使用 configureStore / createSlice / createAsyncThunk 构建应用')