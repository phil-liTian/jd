# MobX 学习指南

> 简单、可扩展的状态管理库

## 目录

- [快速入门](#快速入门)
- [核心概念](#核心概念)
- [创建可观察状态](#创建可观察状态)
- [Actions（动作）](#actions动作)
- [Computed（计算值）](#computed计算值)
- [Reactions（响应式）](#reactions响应式)
- [React 集成](#react-集成)
- [最佳实践](#最佳实践)
- [资源推荐](#资源推荐)

---

## 快速入门

### 安装

```bash
# 核心库
npm install mobx

# React 集成（推荐轻量版）
npm install mobx-react-lite

# 或者完整版（包含更多功能）
npm install mobx-react
```

### 快速示例

```javascript
import React from "react"
import ReactDOM from "react-dom"
import { makeAutoObservable } from "mobx"
import { observer } from "mobx-react-lite"

// 1. 定义应用状态
function createTimer() {
    return makeAutoObservable({
        secondsPassed: 0,
        increase() {
            this.secondsPassed += 1
        },
        reset() {
            this.secondsPassed = 0
        }
    })
}

const myTimer = createTimer()

// 2. 构建响应式 UI
const TimerView = observer(({ timer }) => (
    <button onClick={() => timer.reset()}>
        Seconds passed: {timer.secondsPassed}
    </button>
))

ReactDOM.render(<TimerView timer={myTimer} />, document.body)

// 3. 更新状态
setInterval(() => {
    myTimer.increase()
}, 1000)
```

---

## 核心概念

MobX 围绕三个核心概念构建：

```
┌─────────────┐     改变      ┌───────────┐     触发      ┌─────────────┐
│   State     │ ───────────▶ │   Action   │ ───────────▶ │  Derivation  │
│  (状态)      │              │   (动作)    │              │  (派生值)    │
└─────────────┘              └───────────┘              └─────────────┘
```

### 1. State（状态）
应用的数据驱动来源，存储在可观察对象中。

### 2. Action（动作）
任何修改状态的代码片段。用户事件、后端推送、定时事件等。

### 3. Derivation（派生值）
从状态派生出来的任何数据，包括：
- 用户界面（UI）
- 派生数据（如剩余待办事项数量）
- 后端集成（如发送到服务器）

---

## 创建可观察状态

### makeAutoObservable（推荐）

自动推断所有属性的注解，最简洁：

```javascript
import { makeAutoObservable } from "mobx"

class Todo {
    title = ""
    finished = false

    constructor(title) {
        makeAutoObservable(this)
        this.title = title
    }

    toggle() {
        this.finished = !this.finished
    }
}
```

### makeObservable

显式指定注解，更精确控制：

```javascript
import { makeObservable, observable, action, computed } from "mobx"

class TodoList {
    todos = []
    
    constructor() {
        makeObservable(this, {
            todos: observable,
            unfinishedTodoCount: computed,
            addTodo: action
        })
    }
    
    get unfinishedTodoCount() {
        return this.todos.filter(todo => !todo.finished).length
    }
    
    addTodo(title) {
        this.todos.push({ title, finished: false })
    }
}
```

### observable

直接创建可观察对象（返回 Proxy）：

```javascript
import { observable } from "mobx"

const todoStore = observable({
    todos: [],
    addTodo(title) {
        this.todos.push({ title, finished: false })
    }
})
```

---

## Actions（动作）

### 定义 Actions

```javascript
import { makeAutoObservable, action } from "mobx"

class Store {
    count = 0
    
    constructor() {
        makeAutoObservable(this, {
            increment: action,
            decrement: action,
            reset: action
        })
    }
    
    increment() {
        this.count++
    }
    
    decrement() {
        this.count--
    }
    
    reset() {
        this.count = 0
    }
}
```

### 异步 Actions（Flow）

处理异步操作：

```javascript
import { makeAutoObservable, flow } from "mobx"

class UserStore {
    users = []
    loading = false
    
    constructor() {
        makeAutoObservable(this, {
            fetchUsers: flow
        })
    }
    
    *fetchUsers() {
        this.loading = true
        try {
            const users = yield fetch('/api/users').then(r => r.json())
            this.users = users
        } finally {
            this.loading = false
        }
    }
}
```

---

## Computed（计算值）

根据现有状态自动计算派生值：

```javascript
import { makeAutoObservable, computed } from "mobx"

class Order {
    items = []
    taxRate = 0.1
    
    constructor() {
        makeAutoObservable(this, {
            subtotal: computed,
            tax: computed,
            total: computed
        })
    }
    
    get subtotal() {
        return this.items.reduce((sum, item) => sum + item.price, 0)
    }
    
    get tax() {
        return this.subtotal * this.taxRate
    }
    
    get total() {
        return this.subtotal + this.tax
    }
}
```

**特点：**
- 惰性计算，只在需要时才计算
- 自动缓存结果，依赖不变时不重新计算
- 纯函数，不修改状态

---

## Reactions（响应式）

### autorun

自动响应可观察对象变化：

```javascript
import { autorun } from "mobx"

const timer = { secondsPassed: 0 }

autorun(() => {
    console.log(`已过去 ${timer.secondsPassed} 秒`)
})

// 输出: "已过去 0 秒"
// 每次 timer.secondsPassed 变化都会触发
```

### reaction

更精细控制，只在特定数据变化时触发：

```javascript
import { reaction } from "mobx"

reaction(
    () => todoStore.todos.length,  // 追踪函数
    (count) => console.log(`待办事项数量: ${count}`)  // 回调
)
```

### when

条件响应，当条件满足时执行一次：

```javascript
import { when } from "mobx"

when(
    () => userStore.isLoggedIn,  // 条件
    () => console.log("用户已登录")  // 执行
)
```

---

## React 集成

### observer 高阶组件

将 React 组件转换为响应式组件：

```javascript
import { observer } from "mobx-react-lite"

const Counter = observer(({ store }) => {
    return (
        <div>
            <span>计数: {store.count}</span>
            <button onClick={() => store.increment()}>+1</button>
        </div>
    )
})
```

### React Context 共享状态

```javascript
import React, { createContext, useContext } from "react"
import { observer } from "mobx-react-lite"
import { makeAutoObservable } from "mobx"

// 创建 Store
class Store {
    count = 0
    constructor() {
        makeAutoObservable(this)
    }
    increment() { this.count++ }
}

// 创建 Context
const StoreContext = createContext(null)

// Provider
const StoreProvider = ({ children }) => (
    <StoreContext.Provider value={new Store()}>
        {children}
    </StoreContext.Provider>
)

// 组件中使用
const Counter = observer(() => {
    const store = useContext(StoreContext)
    return <button onClick={() => store.increment()}>{store.count}</button>
})
```

### useLocalObservable（本地状态）

```javascript
import { observer, useLocalObservable } from "mobx-react-lite"

const Counter = observer(() => {
    const store = useLocalObservable(() => ({
        count: 0,
        increment() { this.count++ }
    }))
    
    return <button onClick={() => store.increment()}>{store.count}</button>
})
```

---

## 最佳实践

### 1. Store 组织

```javascript
// stores/rootStore.js
import { makeAutoObservable } from "mobx"

class RootStore {
    constructor() {
        this.userStore = new UserStore(this)
        this.orderStore = new OrderStore(this)
    }
}

// stores/userStore.js
class UserStore {
    constructor(root) {
        this.root = root
        makeAutoObservable(this)
    }
}
```

### 2. 避免在 render 外读取 observables

```javascript
// ❌ 不推荐
const TimerView = observer(({ seconds }) => <span>{seconds}</span>)
<TimerView seconds={timer.seconds} /> // 在 observer 外读取

// ✅ 推荐
const TimerView = observer(({ timer }) => <span>{timer.seconds}</span>)
<TimerView timer={timer} /> // 传入整个对象
```

### 3. 合理使用 computed

```javascript
// ❌ 过度使用
const data = computed(() => expensiveCalculation(store.data))

// ✅ 适度使用
get fullName() {
    return `${this.firstName} ${this.lastName}`
}
```

### 4. 启用严格模式（开发环境）

```javascript
import { configure } from "mobx"

configure({
    enforceActions: "always",  // 强制在 actions 中修改状态
    computedConfigurable: true
})
```

---

## 资源推荐

### 官方文档
- [MobX 官网](https://mobx.js.org/)
- [官方文档中文版](https://zh.mobx.js.org/)

### 学习资源
| 资源 | 链接 |
|------|------|
| 10 分钟交互式入门 | https://mobx.js.org/getting-started |
| Egghead.io 课程 | https://egghead.io/courses/manage-complex-state-in-react-apps-with-mobx |
| MobX Quick Start Guide | https://www.packtpub.com/product/mobx-quick-start-guide/9781789344837 |

### 视频教程
- [Introduction to MobX & React in 2020](https://www.youtube.com/watch?v=pnhIJA64ByY) - 17分钟
- [React Amsterdam 2016: State Management Is Easy](https://www.youtube.com/watch?v=ApmSsu3qnf0) - 20分钟

### 相关工具
- [mobx-react](https://github.com/mobxjs/mobx-react) - React 集成（完整版）
- [mobx-react-lite](https://github.com/mobxjs/mobx-react-lite) - React 集成（轻量版）
- [mobx-utils](https://github.com/mobxjs/mobx-utils) - 工具函数集合
- [eslint-plugin-mobx](https://github.com/mobxjs/eslint-plugin-mobx) - ESLint 插件

---

## 常见问题

### Q: 组件没有重新渲染？
1. 检查是否忘记使用 `observer` 包裹组件
2. 确认读取的是可观察属性
3. 查看 [官方故障排除指南](https://mobx.js.org/react-integration.html#troubleshooting)

### Q: 如何调试 MobX？
使用 `trace()` 函数：
```javascript
import { trace } from "mobx"

const MyComponent = observer(() => {
    trace(true) // 开启追踪
    // ... 渲染代码
})
```

### Q: MobX 和 Redux 的区别？

| 特性 | MobX | Redux |
|------|------|------|
| 代码风格 | 面向对象 | 函数式 |
| 样板代码 | 较少 | 较多 |
| 学习曲线 | 平缓 | 陡峭 |
| 灵活性 | 高 | 中 |
| 适用场景 | 中小型应用 | 大型复杂应用 |

---

## 贡献指南

如果你想为 MobX 贡献代码：

1. Fork 并克隆仓库
2. 安装依赖：`yarn install`
3. 运行测试：`yarn test`
4. 创建功能分支并提交 PR

更多信息请查看 [CONTRIBUTING.md](./CONTRIBUTING.md)

---

*本文档基于 MobX 6.x 版本编写*