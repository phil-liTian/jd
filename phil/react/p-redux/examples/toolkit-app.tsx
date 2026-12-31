/**
 * React + Mini Redux Toolkit 示例应用
 * 演示 configureStore / createSlice / createAsyncThunk 的用法
 */
import React, { useState, useEffect, useCallback } from 'react'
import { createRoot } from 'react-dom/client'
import { configureStore, createSlice, createAsyncThunk } from '../src/toolkit'
import type { PayloadAction } from '../src/toolkit'

// ============ 1. 使用 createSlice 定义 Counter ============

interface CounterState {
  value: number
}

const counterSlice = createSlice({
  name: 'counter',
  initialState: { value: 0 } as CounterState,
  reducers: {
    increment: (state) => {
      state.value += 1 // Immer 允许直接修改！
    },
    decrement: (state) => {
      state.value -= 1
    },
    incrementByAmount: (state, action: PayloadAction<number>) => {
      state.value += action.payload
    },
  },
})


// ============ 2. 使用 createAsyncThunk + createSlice 定义 Todos ============

interface Todo {
  id: number
  title: string
  completed: boolean
}

interface TodosState {
  items: Todo[]
  loading: 'idle' | 'pending' | 'succeeded' | 'failed'
  error: string | null
}

// 模拟异步 API
const fetchTodos = createAsyncThunk<Todo[], void>(
  'todos/fetchTodos',
  async (_arg, { signal }) => {
    // 模拟网络延迟
    await new Promise(resolve => setTimeout(resolve, 800))
    if (signal.aborted) throw new Error('Aborted')
    return [
      { id: 1, title: '学习 Redux Toolkit 源码', completed: true },
      { id: 2, title: '实现 createSlice', completed: true },
      { id: 3, title: '实现 createAsyncThunk', completed: false },
    ]
  }
)

const todosSlice = createSlice({
  name: 'todos',
  initialState: {
    items: [],
    loading: 'idle',
    error: null,
  } as TodosState,
  reducers: {
    addTodo: (state, action: PayloadAction<string>) => {
      state.items.push({
        id: Date.now(),
        title: action.payload,
        completed: false,
      })
    },
    toggleTodo: (state, action: PayloadAction<number>) => {
      const todo = state.items.find(t => t.id === action.payload)
      if (todo) todo.completed = !todo.completed
    },
    removeTodo: (state, action: PayloadAction<number>) => {
      state.items = state.items.filter(t => t.id !== action.payload)
    },
  },
  // 处理 createAsyncThunk 生成的 action
  extraReducers: (builder) => {
    builder
      .addCase(fetchTodos.pending, (state) => {
        state.loading = 'pending'
        state.error = null
      })
      .addCase(fetchTodos.fulfilled, (state, action) => {
        state.loading = 'succeeded'
        state.items = action.payload
      })
      .addCase(fetchTodos.rejected, (state, action) => {
        state.loading = 'failed'
        state.error = action.error?.message || 'Failed to fetch'
      })
  },
})

// ============ 3. 使用 configureStore 创建 Store ============

const store = configureStore({
  reducer: {
    counter: counterSlice.reducer,
    todos: todosSlice.reducer,
  },
})

type RootState = ReturnType<typeof store.getState>

// ============ 4. 简易 hooks ============

function useSelector<T>(selector: (state: RootState) => T): T {
  const [value, setValue] = useState(() => selector(store.getState() as RootState))

  useEffect(() => {
    const unsubscribe = store.subscribe(() => {
      const next = selector(store.getState() as RootState)
      setValue(next)
    })
    return unsubscribe
  }, [selector])

  return value
}

function useDispatch() {
  return store.dispatch
}

// ============ 5. React 组件 ============

function Counter() {
  const count = useSelector(useCallback((s: RootState) => s.counter.value, []))
  const dispatch = useDispatch()
  const { increment, decrement, incrementByAmount } = counterSlice.actions

  return (
    <div style={{ marginBottom: 24 }}>
      <h3>🔢 Counter: {count}</h3>
      <button onClick={() => dispatch(decrement())}>-1</button>
      <button onClick={() => dispatch(increment())}>+1</button>
      <button onClick={() => dispatch(incrementByAmount(10))}>+10</button>
      <button onClick={() => dispatch(incrementByAmount(100))}>+100</button>
    </div>
  )
}

function TodoList() {
  const { items, loading, error } = useSelector(useCallback((s: RootState) => s.todos, []))
  const dispatch = useDispatch()
  const [input, setInput] = useState('')

  const { addTodo, toggleTodo, removeTodo } = todosSlice.actions

  const handleAdd = () => {
    if (input.trim()) {
      dispatch(addTodo(input.trim()))
      setInput('')
    }
  }

  return (
    <div style={{ marginBottom: 24 }}>
      <h3>📝 Todos ({items.length})</h3>

      {/* 异步加载按钮 */}
      <button
        onClick={() => dispatch(fetchTodos() as any)}
        disabled={loading === 'pending'}
        style={{ marginBottom: 12 }}
      >
        {loading === 'pending' ? '⏳ 加载中...' : '🔄 异步加载 Todos (createAsyncThunk)'}
      </button>
      {error && <p style={{ color: '#f44' }}>❌ {error}</p>}

      {/* 添加 */}
      <div style={{ marginTop: 8 }}>
        <input
          value={input}
          onChange={(e) => setInput(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && handleAdd()}
          placeholder="输入新待办..."
          style={{ padding: '6px 10px', width: 220, marginRight: 8 }}
        />
        <button onClick={handleAdd}>添加</button>
      </div>

      {/* 列表 */}
      <ul style={{ listStyle: 'none', padding: 0, marginTop: 12 }}>
        {items.map((todo: Todo) => (
          <li key={todo.id} style={{ padding: '4px 0', display: 'flex', alignItems: 'center', gap: 8 }}>
            <input
              type="checkbox"
              checked={todo.completed}
              onChange={() => dispatch(toggleTodo(todo.id))}
            />
            <span style={{ textDecoration: todo.completed ? 'line-through' : 'none', flex: 1 }}>
              {todo.title}
            </span>
            <button onClick={() => dispatch(removeTodo(todo.id))} style={{ fontSize: 12 }}>
              删除
            </button>
          </li>
        ))}
      </ul>
    </div>
  )
}

function StateViewer() {
  const state = useSelector(useCallback((s: RootState) => s, []))
  return (
    <div style={{ marginTop: 16 }}>
      <h3>🗂 当前 State</h3>
      <pre style={{ background: '#2d2d2d', padding: 12, borderRadius: 6, overflow: 'auto', fontSize: 12 }}>
        {JSON.stringify(state, null, 2)}
      </pre>
    </div>
  )
}

function App() {
  return (
    <div style={{ fontFamily: 'monospace', padding: 20, background: '#1e1e1e', color: '#d4d4d4', minHeight: '100vh' }}>
      <h2 style={{ color: '#e5c07b' }}>⚡ React + Mini Redux Toolkit 示例</h2>
      <p style={{ color: '#888', marginBottom: 24 }}>
        使用手写 RTK (configureStore / createSlice / createAsyncThunk) 驱动 React 应用
      </p>
      <Counter />
      <TodoList />
      <StateViewer />
    </div>
  )
}

// ============ 挂载 ============

const root = createRoot(document.getElementById('app')!)
root.render(<App />)

;(window as any).store = store
console.log('💡 RTK 示例已启动')
console.log('📦 counterSlice.actions:', counterSlice.actions)
console.log('📦 todosSlice.actions:', todosSlice.actions)