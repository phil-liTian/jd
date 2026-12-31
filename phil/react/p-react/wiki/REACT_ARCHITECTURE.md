# React 核心概念运行手册

> 基于本仓库 `source/packages` 中的 React 19.2.1 源码整理。本文从开发者实际写下的 React 代码出发，逐个解释核心概念如何运行，以及它们最终怎样连接成完整的 React 更新链路。
>
> 推荐运行 `npm run architecture`，访问 `http://127.0.0.1:4173/REACT_ARCHITECTURE_VIEWER.html`。点击任意流程图即可进入大图模式，并支持浏览器全屏、滚轮缩放、拖拽和平移。

## 阅读地图

| 层次 | 核心概念 | 回答的问题 |
|---|---|---|
| 声明层 | Element、JSX、组件纯函数 | React 得到了什么描述？ |
| 实例层 | Fiber、FiberRoot、双缓冲 | React 把描述保存在哪里？ |
| 计算层 | Reconciliation、key、Render | React 如何算出最小变更？ |
| 状态层 | UpdateQueue、useState、Hooks | 状态如何保存并参与下一次渲染？ |
| 调度层 | Lane、批处理、Scheduler | 多个更新先做谁、何时做？ |
| 提交层 | Commit、Effect | 计算结果何时真正影响页面？ |
| 跨树能力 | Context、memo、Transition | 数据和性能策略如何穿过组件树？ |
| 异常与异步 | Suspense、Error Boundary | 等待或失败时如何切换 UI？ |
| 平台层 | Event、Hydration、Fizz | React 如何连接浏览器与服务端？ |

---

## 1. React Element 与 JSX：UI 的不可变描述

### 解决什么问题

JSX 让开发者用接近 HTML 的方式声明 UI。它不是 DOM，也不是组件实例；编译后得到的是一个普通的 React Element 对象，用来描述“期望出现什么”。

### React 代码示例

```jsx
function Greeting({name}) {
  return <h1 className="title">Hello, {name}</h1>;
}

const element = <Greeting name="Ada" />;
```

大致等价于：

```js
const element = jsx(Greeting, {name: 'Ada'});
```

### 运行时发生了什么

1. JSX 编译器把标签转换为 `jsx`/`jsxs` 调用。
2. React 创建带有 `type`、`key`、`props` 的 Element。
3. `type` 是 `Greeting`，`props` 是 `{name: 'Ada'}`。
4. Element 只描述下一步要渲染的内容，真正执行组件发生在 Render 阶段。

### 内部模型

```js
{
  $$typeof: Symbol.for('react.transitional.element'),
  type: Greeting,
  key: null,
  props: {name: 'Ada'},
  _owner: null
}
```

```mermaid
flowchart LR
  JSX[JSX 源码] --> Compile[JSX 编译]
  Compile --> Runtime[jsx 函数]
  Runtime --> Element[React Element<br/>type key props]
  Element --> Reconciler[交给 Reconciler]
```

### 源码入口

- `source/packages/react/src/jsx/ReactJSXElement.js`：`jsxProd`、`jsxDEVImpl`、`createElement`、`ReactElement`
- `source/packages/react/src/jsx/ReactJSX.js`：JSX Runtime 出口

### 与下一个概念的关系

Element 的 `type` 如果是函数，React 就会把它当作函数组件执行；组件执行后返回下一层 Element。

---

## 2. 组件与 Render 纯函数：Props/State 到 UI 的映射

### 解决什么问题

组件把复杂 UI 拆成可复用单元。React 要求 Render 尽量保持纯粹：相同的 props、state、context 应产生相同的 UI 描述，Render 中不直接修改外部世界。

### React 代码示例

```jsx
function Price({amount}) {
  const formatted = new Intl.NumberFormat('zh-CN', {
    style: 'currency',
    currency: 'CNY',
  }).format(amount);

  return <strong>{formatted}</strong>;
}
```

不要在 Render 中这样做：

```jsx
function BadCounter() {
  document.title = 'rendering'; // 外部副作用
  return <p>...</p>;
}
```

### 运行时发生了什么

React 在 `beginWork` 中识别函数组件，通过 Hooks Dispatcher 执行组件函数。返回的 Element 会继续进入子节点协调。并发渲染可能暂停、重启或放弃一次 Render，因此 Render 不能依赖“只执行一次”。

```mermaid
flowchart LR
  Input[props state context] --> Call[执行组件函数]
  Call --> Output[返回 React Element]
  Output --> Reconcile[协调 children]
  Reconcile -. 可中断或重做 .-> Call
```

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`：`updateFunctionComponent`
- `source/packages/react-reconciler/src/ReactFiberHooks.js`：`renderWithHooks`

### 与下一个概念的关系

Element 是一次性的描述，而 React 需要一个可持续保存状态、父子关系和副作用的运行时节点，这就是 Fiber。

---

## 3. Fiber：组件的运行时工作单元

### 解决什么问题

Element 不保存组件上一次状态，也不能表达任务是否完成。Fiber 把组件树转换成可遍历、可暂停、可恢复的工作树；一个 Fiber 通常对应一个组件、DOM 节点或特殊边界。

### React 代码示例

```jsx
function App() {
  return (
    <main>
      <Header />
      <Article />
    </main>
  );
}
```

它会形成类似 `App → main → Header/Article` 的 Fiber 关系。

### 运行时发生了什么

Fiber 通过 `child`、`sibling`、`return` 表示树，同时保存 `memoizedProps`、`memoizedState`、`updateQueue`、`lanes`、`flags`。React 以 Fiber 为最小工作单元执行 `beginWork` 和 `completeWork`。

```mermaid
flowchart TB
  App[App Fiber]
  Main[main Fiber]
  Header[Header Fiber]
  Article[Article Fiber]
  App -->|child| Main
  Main -->|child| Header
  Header -->|sibling| Article
  Article -. return .-> Main
```

### 关键字段

| 字段 | 含义 |
|---|---|
| `tag` / `type` | 节点种类与组件类型 |
| `return` / `child` / `sibling` | 树结构 |
| `pendingProps` / `memoizedProps` | 新旧输入 |
| `memoizedState` | Hook 链表或类组件状态 |
| `updateQueue` | 待处理更新/Effect |
| `lanes` / `childLanes` | 自身及子树优先级 |
| `flags` / `subtreeFlags` | Commit 阶段要执行的操作 |
| `alternate` | current 与 workInProgress 的对应节点 |

### 源码入口

- `source/packages/react-reconciler/src/ReactFiber.js`：Fiber 结构、`createFiber`、`createFiberFromElement`
- `source/packages/react-reconciler/src/ReactWorkTags.js`：Fiber 类型标记

### 与下一个概念的关系

Fiber 树必须挂在一个根对象上，由根对象统一保存待处理优先级、完成树和宿主容器。

---

## 4. FiberRoot 与 createRoot：应用的调度中心

### 解决什么问题

`createRoot` 把浏览器容器接入 React。FiberRoot 不代表某个组件，而代表整个应用根的运行状态，是调度、并发、错误和提交的汇总点。

### React 代码示例

```jsx
import {createRoot} from 'react-dom/client';

const container = document.getElementById('root');
const root = createRoot(container);
root.render(<App />);
```

### 运行时发生了什么

1. `createRoot(container)` 创建 FiberRoot 和一个 HostRoot Fiber。
2. 两者通过 `root.current` 和 `hostRoot.stateNode` 互相引用。
3. `root.render(<App />)` 创建根更新并入队。
4. 更新的 Lane 被标记到 FiberRoot，Root Scheduler 安排工作。

```mermaid
flowchart LR
  API[createRoot container] --> FiberRoot[FiberRoot]
  FiberRoot -->|current| HostRoot[HostRoot Fiber]
  HostRoot -->|stateNode| FiberRoot
  Render[root.render App] --> Update[根 Update]
  Update --> HostRoot
  HostRoot --> Schedule[调度 FiberRoot]
```

### FiberRoot 关键状态

`pendingLanes`、`suspendedLanes`、`pingedLanes`、`finishedWork`、`finishedLanes`、`callbackNode`、`callbackPriority` 共同描述“还有什么工作、被什么阻塞、已经算完什么”。

### 源码入口

- `source/packages/react-dom/src/client/ReactDOMRoot.js`：`createRoot`、`ReactDOMRoot.prototype.render`
- `source/packages/react-reconciler/src/ReactFiberRoot.js`：`createFiberRoot`
- `source/packages/react-reconciler/src/ReactFiberReconciler.js`：`updateContainer`

### 与下一个概念的关系

React 不会直接修改当前正在展示的 Fiber 树，而是为它构造一棵 workInProgress 树。

---

## 5. current 与 workInProgress：双缓冲 Fiber 树

### 解决什么问题

页面正在展示时，新 UI 仍需在内存中计算。双缓冲让 React 保留稳定的 current 树，同时在 workInProgress 树上完成下一帧，成功后再一次性切换。

### React 代码示例

```jsx
function Counter() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}
```

点击时，屏幕上的 `0` 不会随 Render 的中间过程逐步变化；完成后直接提交为 `1`。

### 运行时发生了什么

`createWorkInProgress(current, pendingProps)` 首次创建对应 Fiber，后续复用 `alternate`。Render 写入 workInProgress；Commit 完成 DOM 变更后，把 `root.current` 指向完成树。

```mermaid
flowchart LR
  Current[current 树<br/>页面正在使用] <-->|alternate| WIP[workInProgress 树<br/>内存中计算]
  WIP --> Render[完成 Render]
  Render --> Commit[Commit DOM]
  Commit --> Switch[root.current 切换]
  Switch --> Next[完成树成为新 current]
```

### 源码入口

- `source/packages/react-reconciler/src/ReactFiber.js`：`createWorkInProgress`
- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`prepareFreshStack`、`commitRoot`

### 与下一个概念的关系

构造 workInProgress 子树时，React 必须判断旧 Fiber 能否复用，这个过程就是 Reconciliation。

---

## 6. Reconciliation：把新 Element 与旧 Fiber 对齐

### 解决什么问题

组件每次 Render 都产生新 Element。协调算法判断哪些旧 Fiber 可以复用、哪些要新增、删除或移动，从而避免重建整棵 DOM。

### React 代码示例

```jsx
function Profile({editing}) {
  return editing
    ? <input defaultValue="Ada" />
    : <p>Ada</p>;
}
```

当 `editing` 改变时，节点类型从 `p` 变成 `input`，旧 Fiber 不能复用：React 删除 `p`，创建 `input`。

### 运行时发生了什么

React 主要比较 Element 的 `key` 和 `type`：两者匹配时复用 Fiber 和状态；不匹配时创建新 Fiber，并给旧节点标记删除、新节点标记放置。

```mermaid
flowchart TD
  New[新 Element] --> Key{key 相同吗}
  Key -->|否| Replace[删除旧 Fiber<br/>创建新 Fiber]
  Key -->|是| Type{type 相同吗}
  Type -->|是| Reuse[复用 Fiber 与状态]
  Type -->|否| Replace
  Reuse --> Children[继续协调 children]
```

### 源码入口

- `source/packages/react-reconciler/src/ReactChildFiber.js`：`reconcileChildFibersImpl`、`reconcileChildrenArray`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`：`reconcileChildren`

### 与下一个概念的关系

数组子节点中，React 需要一个跨位置稳定的身份，这就是 `key`。

---

## 7. key：列表项的稳定身份

### 解决什么问题

`key` 告诉 React “新列表中的这个元素对应旧列表中的哪一个”。它决定 Fiber 及其本地状态是否跟随业务实体，而不是跟随数组位置。

### React 代码示例

```jsx
function TodoList({todos}) {
  return (
    <ul>
      {todos.map(todo => (
        <TodoItem key={todo.id} todo={todo} />
      ))}
    </ul>
  );
}
```

危险写法：

```jsx
{todos.map((todo, index) => (
  <TodoItem key={index} todo={todo} />
))}
```

如果在头部插入项目，索引 key 会让原第 0 个 Fiber 被误认为新的第 0 项，输入框状态等本地状态可能对应错数据。

### 运行时发生了什么

```mermaid
flowchart LR
  Old[旧列表<br/>A B C] --> Map[按 key 建立映射]
  New[新列表<br/>X A B C] --> Match[逐项按 key 查找]
  Map --> Match
  Match --> X[创建 X]
  Match --> ABC[复用 A B C]
  ABC --> Move[必要时标记移动]
```

`lastPlacedIndex` 用于判断复用节点是否需要移动；未匹配的旧 Fiber 会进入删除列表。

### 源码入口

- `source/packages/react-reconciler/src/ReactChildFiber.js`：`updateSlot`、`mapRemainingChildren`、`placeChild`、`reconcileChildrenArray`

### 与下一个概念的关系

Fiber 身份稳定后，组件的状态更新才能持续写入同一个 Fiber 的 UpdateQueue。

---

## 8. Update 与 UpdateQueue：状态更新不是立即赋值

### 解决什么问题

React 需要保存多个更新、按优先级选择更新、在并发渲染失败时重放更新。因此 `setState` 不是直接修改变量，而是创建 Update 并进入队列。

### React 代码示例

```jsx
function Counter() {
  const [count, setCount] = useState(0);

  function addThree() {
    setCount(c => c + 1);
    setCount(c => c + 1);
    setCount(c => c + 1);
  }

  return <button onClick={addThree}>{count}</button>;
}
```

函数式更新会按顺序把前一个结果交给下一个，因此一次点击从 `0` 得到 `3`。

### 运行时发生了什么

每次调用创建携带 `action` 和 `lane` 的 Update。Hook Queue 的 `pending` 指向一个环形链表尾部；Render 时 pending Queue 与 base Queue 合并，符合本轮 `renderLanes` 的更新被执行，不符合的被克隆并留待以后。

```mermaid
flowchart LR
  Set1[setCount +1] --> U1[Update 1]
  Set2[setCount +1] --> U2[Update 2]
  Set3[setCount +1] --> U3[Update 3]
  U1 --> Queue[环形 pending Queue]
  U2 --> Queue
  U3 --> Queue
  Queue --> Reduce[Render 中依次归约]
  Reduce --> State[新 state = 3]
```

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberHooks.js`：Hook UpdateQueue、`dispatchSetStateInternal`、`updateReducerImpl`
- `source/packages/react-reconciler/src/ReactFiberConcurrentUpdates.js`：并发更新暂存与入队
- `source/packages/react-reconciler/src/ReactFiberClassUpdateQueue.js`：类组件 UpdateQueue

### 与下一个概念的关系

`useState` 是开发者最常用的 UpdateQueue 入口，同时还负责在 Fiber 上创建 Hook 节点。

---

## 9. useState：状态如何绑定到 Fiber

### 解决什么问题

函数每次 Render 都会重新执行，普通局部变量无法跨 Render 保留。`useState` 把状态存入当前函数组件 Fiber 的 Hook 链表。

### React 代码示例

```jsx
function NameEditor() {
  const [name, setName] = useState('Ada');

  return (
    <input
      value={name}
      onChange={event => setName(event.target.value)}
    />
  );
}
```

### 运行时发生了什么

首次渲染使用 Mount Dispatcher：创建 Hook、计算初始值、创建 Queue，并把 dispatch 绑定到当前 Fiber 和 Queue。更新渲染使用 Update Dispatcher：找到同位置 Hook，处理 Queue，返回新状态。

```mermaid
flowchart TD
  Call[调用 useState] --> Phase{首次渲染吗}
  Phase -->|是| Mount[创建 Hook 与 Queue]
  Phase -->|否| Update[复用对应 Hook]
  Mount --> Pair[返回 state 和 dispatch]
  Update --> Process[处理 UpdateQueue]
  Process --> Pair
  Pair --> Click[dispatch 创建 Update]
  Click --> Schedule[调度所属 FiberRoot]
```

### 源码入口

- `source/packages/react/src/ReactHooks.js`：公共 `useState`，转发到当前 Dispatcher
- `source/packages/react-reconciler/src/ReactFiberHooks.js`：`mountState`、`updateState`、`dispatchSetState`

### 与下一个概念的关系

React 靠 Hook 的调用顺序定位状态，而不是靠变量名定位，因此 Hooks 必须稳定调用。

---

## 10. Hooks 链表与调用顺序

### 解决什么问题

同一个组件可以调用多个 Hook。React 需要在下一次 Render 中让每个 Hook 对应到上一次的同一份状态。

### React 代码示例

正确：

```jsx
function Profile({userId}) {
  const [name, setName] = useState('');
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    // 根据 userId 加载数据
  }, [userId]);

  return loading ? <Spinner /> : <input value={name} onChange={e => setName(e.target.value)} />;
}
```

错误：

```jsx
if (userId) {
  const [name, setName] = useState(''); // 条件变化会打乱后续 Hook 位置
}
```

### 运行时发生了什么

`fiber.memoizedState` 指向第一个 Hook，每个 Hook 通过 `next` 相连。Render 时维护 `currentHook` 和 `workInProgressHook` 两个游标，组件每调用一次 Hook 就向后移动一次。

```mermaid
flowchart LR
  Fiber[Fiber.memoizedState] --> H1[Hook 1<br/>useState name]
  H1 --> H2[Hook 2<br/>useState loading]
  H2 --> H3[Hook 3<br/>useEffect]
  Render[下一次 Render] --> Cursor[按调用顺序移动游标]
  Cursor --> H1
  Cursor --> H2
  Cursor --> H3
```

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberHooks.js`：`mountWorkInProgressHook`、`updateWorkInProgressHook`、Hooks Dispatcher
- `source/packages/react-reconciler/src/ReactFiberHooks.js` 中的 Hook 数量与顺序校验会在运行时开发模式下报告不一致；静态调用规则由仓库外配套的 ESLint 插件提供

### 与下一个概念的关系

Update 入队时还必须带上优先级；React 使用 Lane 表示优先级和工作集合。

---

## 11. Lane：更新优先级与工作集合

### 解决什么问题

用户输入、动画、普通数据刷新、Transition 不应具有相同紧迫度。Lane 用位掩码表示更新属于哪类工作，并允许 React 合并、筛选和跳过更新。

### React 代码示例

```jsx
function SearchPage() {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState([]);
  const [isPending, startTransition] = useTransition();

  function handleChange(event) {
    const value = event.target.value;
    setQuery(value); // 紧急：输入框立即响应

    startTransition(() => {
      setResults(expensiveSearch(value)); // 非紧急：结果可稍后完成
    });
  }

  return <><input value={query} onChange={handleChange} />{isPending && '搜索中'}<Results items={results} /></>;
}
```

### 运行时发生了什么

`requestUpdateLane` 根据当前 Transition、事件优先级和执行上下文选择 Lane。Lane 从 Fiber 向上合并进 `childLanes`，最终进入 `root.pendingLanes`；`getNextLanes` 选出下一批工作。

```mermaid
flowchart LR
  Input[输入更新] --> Urgent[高优先级 Lane]
  Results[结果更新] --> Transition[Transition Lane]
  Urgent --> Root[root.pendingLanes]
  Transition --> Root
  Root --> Pick[getNextLanes]
  Pick --> First[先处理输入]
  First --> Later[再处理结果]
```

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberLane.js`：Lane 常量与集合运算、`getNextLanes`
- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`requestUpdateLane`、`scheduleUpdateOnFiber`
- `source/packages/react-reconciler/src/ReactFiberConcurrentUpdates.js`：`markUpdateLaneFromFiberToRoot`

### 与下一个概念的关系

同一段同步代码可能产生多个 Lane 更新；自动批处理会把它们集中到较少的 Render 中完成。

---

## 12. 自动批处理：多个 setState 为什么只 Render 一次

### 解决什么问题

连续状态更新如果每次都立即 Render，会产生不必要的中间 UI 和重复计算。React 把同一批更新收集起来，再统一调度 Root。

### React 代码示例

```jsx
function Form() {
  const [name, setName] = useState('');
  const [submitted, setSubmitted] = useState(false);

  async function handleSubmit() {
    await saveForm();
    setName('');
    setSubmitted(true);
  }

  return <button onClick={handleSubmit}>{submitted ? '完成' : name || '提交'}</button>;
}
```

在现代 Root 中，Promise 回调里的多个更新也会被统一调度。若确实需要同步读取更新后的 DOM，可谨慎使用 `flushSync`。

### 运行时发生了什么

更新先进入并发更新暂存区，FiberRoot 被加入调度链表。React 通过微任务统一处理已安排的 Root，而不是每次 dispatch 都立刻完整 Render。

```mermaid
flowchart LR
  A[setName] --> Queue[暂存 Updates]
  B[setSubmitted] --> Queue
  Queue --> Microtask[安排一次微任务]
  Microtask --> Root[处理已调度 Root]
  Root --> Render[一次主要 Render]
  Render --> Commit[一次 Commit]
```

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberRootScheduler.js`：`ensureRootIsScheduled`、微任务 Root 调度
- `source/packages/react-reconciler/src/ReactFiberConcurrentUpdates.js`：`finishQueueingConcurrentUpdates`
- `source/packages/react-dom/src/shared/ReactDOMFlushSync.js`：`flushSync`

### 与下一个概念的关系

批处理解决“何时统一安排”，Scheduler 进一步解决并发任务“执行多久、何时让出主线程”。

---

## 13. Scheduler 与时间切片：让主线程保持可响应

### 解决什么问题

大型组件树一次计算到底会阻塞输入和绘制。并发 Render 把工作拆成 Fiber 单元，Scheduler 在时间片耗尽时让出主线程，之后从断点继续。

### React 代码示例

```jsx
function ProductSearch({products}) {
  const [query, setQuery] = useState('');
  const deferredQuery = useDeferredValue(query);

  const visible = products.filter(product =>
    product.name.includes(deferredQuery)
  );

  return <><input value={query} onChange={e => setQuery(e.target.value)} /><ProductList products={visible} /></>;
}
```

输入可以先更新，较重的列表 Render 使用延迟值在后台计算。

### 运行时发生了什么

Root Scheduler 为并发工作创建 Scheduler Task。`performWorkUntilDeadline` 驱动任务；WorkLoop 每完成一个 Fiber 检查是否应让步。任务未完成会返回 continuation，稍后继续。

```mermaid
flowchart TD
  Task[Scheduler Task] --> Unit[处理一个 Fiber]
  Unit --> Yield{时间片耗尽吗}
  Yield -->|否| Unit
  Yield -->|是| Browser[让浏览器处理输入和绘制]
  Browser --> Continue[下一次回调继续]
  Continue --> Unit
```

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberRootScheduler.js`：Root 到 Scheduler Task 的桥接
- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：并发 WorkLoop、`shouldYield`
- `source/packages/scheduler/src/forks/Scheduler.js`：任务队列、Host Loop、时间片

### 与下一个概念的关系

Scheduler 只决定何时执行；真正逐 Fiber 计算下一棵树的是 Render Phase。

---

## 14. Render Phase：BeginWork 与 CompleteWork

### 解决什么问题

Render 阶段在内存中计算下一棵 Fiber 树，并收集未来要提交的操作。它必须可中断，因此不能执行不可回滚的 DOM 副作用。

### React 代码示例

```jsx
function Card({title, selected}) {
  return (
    <article className={selected ? 'selected' : ''}>
      <h2>{title}</h2>
    </article>
  );
}
```

### 运行时发生了什么

向下阶段 `beginWork` 执行组件、处理状态、协调 children；没有子节点后向上执行 `completeWork`，为 Host Fiber 创建/准备 DOM 实例，并把子树 Flags 冒泡到父节点。

```mermaid
flowchart TD
  Root[HostRoot] -->|beginWork 向下| App[App]
  App --> Card[Card]
  Card --> Article[article]
  Article --> H2[h2]
  H2 -->|completeWork 向上| Article
  Article --> Card
  Card --> App
  App --> Finished[finishedWork]
```

### Render 的产物

- 完成的 workInProgress Fiber 树
- Host 节点或属性更新信息
- `Placement`、`Update`、`ChildDeletion`、`Ref`、Effect 等 Flags
- 本轮未处理的剩余 Lanes

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`performUnitOfWork`、`completeUnitOfWork`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`：`beginWork`
- `source/packages/react-reconciler/src/ReactFiberCompleteWork.js`：`completeWork`、Flags 冒泡

### 与下一个概念的关系

Render 只计算“应该改什么”，Commit 才会真正修改 DOM 并切换 current 树。

---

## 15. Commit Phase：把计算结果一次性作用到页面

### 解决什么问题

完成树必须以确定顺序作用到宿主环境。Commit 是同步且不可中断的，确保 DOM、ref 和组件观察到的是一致结果。

### React 代码示例

```jsx
function Toggle() {
  const [open, setOpen] = useState(false);
  return <button onClick={() => setOpen(v => !v)}>{open ? '收起' : '展开'}</button>;
}
```

点击后，文字变更发生在 Commit 的 Mutation 阶段，而不是组件函数执行的瞬间。

### 运行时发生了什么

```mermaid
flowchart LR
  Ready[finishedWork] --> Before[Before Mutation<br/>读取提交前信息]
  Before --> Mutation[Mutation<br/>插入 更新 删除 DOM]
  Mutation --> Switch[切换 root.current]
  Switch --> Layout[Layout<br/>ref layout effect]
  Layout --> Paint[浏览器绘制]
  Paint --> Passive[Passive<br/>useEffect]
```

Mutation 根据 Flags 调用 Renderer HostConfig；DOM Renderer 最终执行 `appendChild`、属性设置、文本更新或节点删除。Layout 阶段运行 ref、Layout Effect 和相关生命周期。

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`commitRoot`、`commitRootWhenReady`
- `source/packages/react-reconciler/src/ReactFiberCommitWork.js`：`commitMutationEffects`、`commitLayoutEffects`
- `source/packages/react-reconciler/src/ReactFiberCommitHostEffects.js`：宿主节点插入、删除、更新
- `source/packages/react-dom-bindings/src/client/ReactFiberConfigDOM.js`：DOM HostConfig

### 与下一个概念的关系

Effect 用于在 Commit 的不同时间点同步 React 与浏览器或外部系统。

---

## 16. useEffect 与 useLayoutEffect：副作用的执行时机

### 解决什么问题

组件需要订阅服务、发请求、修改标题或测量布局。这些行为不能放在可重做的 Render 中，必须延迟到 Commit。

### React 代码示例

```jsx
function Panel({count}) {
  const ref = useRef(null);
  const [height, setHeight] = useState(0);

  useLayoutEffect(() => {
    setHeight(ref.current.getBoundingClientRect().height);
  }, []);

  useEffect(() => {
    document.title = `Count: ${count}`;
    return () => console.log('清理旧 effect');
  }, [count]);

  return <section ref={ref}>高度：{height}，数量：{count}</section>;
}
```

### 运行时发生了什么

Hook 把 Effect 节点组成组件 UpdateQueue 中的环形链表。依赖数组通过 `Object.is` 逐项比较；依赖未变时跳过创建/销毁。Layout Effect 在 DOM 变更后、绘制前同步执行；Passive Effect 通常在绘制后异步 flush。

```mermaid
flowchart LR
  Render[Render 注册 Effect] --> List[Effect 环形链表]
  List --> Mutation[DOM Mutation]
  Mutation --> Layout[useLayoutEffect]
  Layout --> Paint[浏览器绘制]
  Paint --> Passive[useEffect]
  Passive --> Cleanup[下次执行前或卸载时 cleanup]
```

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberHooks.js`：`mountEffect`、`updateEffect`、`pushEffect`
- `source/packages/react-reconciler/src/ReactFiberCommitEffects.js`：Effect mount/unmount
- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`flushPassiveEffects`

### 与下一个概念的关系

Effect 处理组件与外部系统的同步；Context 则处理组件树内部的跨层数据读取。

---

## 17. Context：跨层传值与依赖传播

### 解决什么问题

主题、语言、登录用户等数据常被深层组件读取。Context 避免每一层都手动转发 props，并让 React 知道哪些 Consumer 依赖某个 Provider。

### React 代码示例

```jsx
const ThemeContext = createContext('light');

function App() {
  const [theme, setTheme] = useState('dark');
  return (
    <ThemeContext value={theme}>
      <Toolbar />
      <button onClick={() => setTheme(t => t === 'dark' ? 'light' : 'dark')}>切换主题</button>
    </ThemeContext>
  );
}

function Toolbar() {
  const theme = useContext(ThemeContext);
  return <div className={theme}>工具栏</div>;
}
```

### 运行时发生了什么

进入 Provider 时 React 把新值压入 Context 栈，离开时恢复旧值。Consumer 调用 `readContext` 时，把 Context 记录到当前 Fiber 的 dependencies。Provider 值变化后，React 遍历子树寻找依赖者，并把对应 Lane 标记到消费 Fiber 及祖先路径。

```mermaid
flowchart TD
  Provider[Theme Provider 值变化] --> Propagate[传播 Context 变化]
  Propagate --> A[普通子节点<br/>无依赖]
  Propagate --> Consumer[Toolbar Fiber<br/>记录了依赖]
  Consumer --> Lane[标记更新 Lane]
  Lane --> Render[重新 Render Consumer]
```

### 源码入口

- `source/packages/react/src/ReactContext.js`：`createContext`
- `source/packages/react-reconciler/src/ReactFiberNewContext.js`：`readContext`、`propagateContextChange`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`：Provider/Consumer 更新逻辑

### 与下一个概念的关系

Context 更新可能穿透普通 props 优化；`memo` 的 bailout 还必须检查 Context 和 Lane 是否允许跳过。

---

## 18. React.memo 与 Bailout：跳过无意义子树计算

### 解决什么问题

父组件重新 Render 不代表每个子组件的输入都变化。`memo` 在 props 相等、ref 不变且没有自身/Context 工作时跳过组件执行和子树协调。

### React 代码示例

```jsx
const Avatar = memo(function Avatar({user}) {
  console.log('Avatar render');
  return <img src={user.avatarUrl} alt={user.name} />;
});

function Profile({user}) {
  const [tab, setTab] = useState('posts');
  return <><Avatar user={user} /><button onClick={() => setTab('likes')}>{tab}</button></>;
}
```

如果 `user` 引用保持不变，仅 `tab` 更新时，Avatar 可以跳过 Render。

### 运行时发生了什么

`memo` 创建带 `REACT_MEMO_TYPE` 的包装类型。`updateMemoComponent` 使用自定义 `compare` 或浅比较。满足条件时进入 `bailoutOnAlreadyFinishedWork`；但如果子树 `childLanes` 与本轮 `renderLanes` 相交，仍需继续处理子树。

```mermaid
flowchart TD
  Parent[父组件更新] --> Compare[比较旧新 props]
  Compare -->|不同| Render[执行 Memo 组件]
  Compare -->|相同| More{ref Context Lane<br/>也无变化吗}
  More -->|否| Render
  More -->|是| Bailout[复用已有 Fiber 子树]
```

### 源码入口

- `source/packages/react/src/ReactMemo.js`：`memo`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`：`updateMemoComponent`、`updateSimpleMemoComponent`、`bailoutOnAlreadyFinishedWork`

### 与下一个概念的关系

`memo` 减少不必要工作；Transition 则允许必要但不紧急的工作延后，并被紧急更新打断。

---

## 19. startTransition 与 useTransition：区分紧急和非紧急更新

### 解决什么问题

有些更新必须立即反馈，例如输入；有些更新计算量大但可以稍后显示，例如搜索结果。Transition 把后者标记为非紧急工作。

### React 代码示例

```jsx
function Tabs() {
  const [tab, setTab] = useState('home');
  const [isPending, startTransition] = useTransition();

  function selectTab(nextTab) {
    startTransition(() => setTab(nextTab));
  }

  return (
    <>
      <nav><button onClick={() => selectTab('reports')}>报表</button></nav>
      {isPending && <span>切换中…</span>}
      <SlowTab name={tab} />
    </>
  );
}
```

### 运行时发生了什么

`startTransition` 临时设置当前 Transition 上下文。作用域内的 dispatch 请求 Transition Lane。`useTransition` 还维护 pending 状态；Transition Render 可被更高优先级更新打断，完成后再 Commit。

```mermaid
sequenceDiagram
  participant U as 用户
  participant R as React
  participant T as Transition Render
  U->>R: 点击报表
  R->>R: 分配 Transition Lane
  R->>T: 后台计算 SlowTab
  U->>R: 继续输入或点击
  R-->>T: 暂停低优先级工作
  R->>U: 先提交紧急更新
  R->>T: 恢复或重做
  T->>U: 提交报表界面
```

### 源码入口

- `source/packages/react/src/ReactStartTransition.js`：公共 `startTransition`
- `source/packages/react-reconciler/src/ReactFiberHooks.js`：Hook 版 `startTransition`、`mountTransition`、`updateTransition`
- `source/packages/react-reconciler/src/ReactFiberLane.js`：Transition Lane 分配

### 与下一个概念的关系

Transition 经常与 Suspense 配合：低优先级页面尚未准备好时，可以保留旧 UI 或展示边界 fallback。

---

## 20. Suspense：用 Promise 表达“暂时无法完成 Render”

### 解决什么问题

组件依赖的代码或数据尚未就绪时，React 需要暂停当前子树，并在资源准备好后重试，而不是把等待逻辑散落到每个组件。

### React 代码示例

```jsx
function UserPage({userPromise}) {
  return (
    <Suspense fallback={<p>正在加载用户…</p>}>
      <UserDetails userPromise={userPromise} />
    </Suspense>
  );
}

function UserDetails({userPromise}) {
  const user = use(userPromise);
  return <h1>{user.name}</h1>;
}
```

### 运行时发生了什么

`use(promise)` 遇到 pending thenable 时抛出内部 Suspense 异常。WorkLoop 捕获后向上寻找最近 Suspense 边界，标记捕获并切换到 fallback；同时给 thenable 注册 ping listener。Promise resolve 后 Root 对应 Lane 被 ping，React 重试主内容。

```mermaid
flowchart TD
  Child[子组件读取 Promise] --> Pending{Promise 状态}
  Pending -->|fulfilled| Content[渲染主内容]
  Pending -->|pending| Throw[抛出 Suspense 信号]
  Throw --> Boundary[最近 Suspense 边界捕获]
  Boundary --> Fallback[渲染 fallback]
  Throw --> Listen[注册 ping listener]
  Listen --> Resolve[Promise 完成]
  Resolve --> Retry[标记 Root 并重试]
  Retry --> Content
```

### 源码入口

- `source/packages/react/src/ReactHooks.js`：公共 `use`
- `source/packages/react-reconciler/src/ReactFiberThenable.js`：跟踪 thenable 状态
- `source/packages/react-reconciler/src/ReactFiberThrow.js`：`throwException`、Suspense 捕获与 ping
- `source/packages/react-reconciler/src/ReactFiberSuspenseComponent.js`：Suspense 状态

### 与下一个概念的关系

Suspense 处理“还没准备好”；真正的异常则交给 Error Boundary。

---

## 21. Error Boundary：隔离 Render 与生命周期错误

### 解决什么问题

一个子树发生错误时，不应让整个应用留下不一致 UI。Error Boundary 捕获下层 Render、构造函数和生命周期错误，并切换到错误界面。

### React 代码示例

```jsx
class ErrorBoundary extends React.Component {
  state = {error: null};

  static getDerivedStateFromError(error) {
    return {error};
  }

  componentDidCatch(error, info) {
    reportError(error, info.componentStack);
  }

  render() {
    if (this.state.error) {
      return <button onClick={() => this.setState({error: null})}>重试</button>;
    }
    return this.props.children;
  }
}

function App() {
  return <ErrorBoundary><RiskyWidget /></ErrorBoundary>;
}
```

### 运行时发生了什么

Render 错误会沿 `return` 链向上寻找 HostRoot 或具备错误处理能力的 ClassComponent。React 创建 Capture Update，给边界标记 `ShouldCapture`，重新 Render fallback。Commit/Layout 错误通过 `captureCommitPhaseError` 寻找边界。

```mermaid
flowchart TD
  Error[RiskyWidget 抛错] --> Climb[沿 Fiber.return 向上]
  Climb --> Boundary{找到 Error Boundary 吗}
  Boundary -->|是| Capture[创建 Capture Update]
  Capture --> Fallback[重新 Render 错误 UI]
  Boundary -->|否| Root[Root 处理并卸载或报告]
```

Error Boundary 不自动捕获普通事件处理器和任意异步回调中的错误；这些代码已经不在 React Render/Commit 调用栈中。

### 源码入口

- `source/packages/react-reconciler/src/ReactFiberThrow.js`：Render 阶段异常捕获、Capture Update
- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`captureCommitPhaseError`
- `source/packages/react-reconciler/src/ReactFiberClassUpdateQueue.js`：错误更新进入类组件队列

### 与下一个概念的关系

用户事件是大多数状态更新的入口；React DOM 通过统一事件系统把浏览器事件映射到 Fiber。

---

## 22. React DOM 事件系统：从原生事件到状态更新

### 解决什么问题

React 需要跨浏览器规范化事件、支持捕获/冒泡、给事件分配更新优先级，并在 Hydration 阻塞时重放事件。

### React 代码示例

```jsx
function SaveButton() {
  const [saving, setSaving] = useState(false);

  async function handleClick(event) {
    event.preventDefault();
    setSaving(true);
    await save();
    setSaving(false);
  }

  return <button onClick={handleClick} disabled={saving}>{saving ? '保存中' : '保存'}</button>;
}
```

### 运行时发生了什么

React 通常把监听器委托到 Root 容器。原生事件到达后，根据 DOM 节点找到最近 Fiber，事件插件提取 SyntheticEvent 和监听器队列，然后按捕获或冒泡顺序调用。离散事件会使用较高事件优先级，dispatch 中的状态更新继承相应优先级。

```mermaid
flowchart LR
  Native[浏览器原生 click] --> Root[Root 委托监听器]
  Root --> Fiber[从 DOM 找目标 Fiber]
  Fiber --> Plugin[事件插件提取]
  Plugin --> Queue[收集 capture 与 bubble 监听器]
  Queue --> Handler[执行 handleClick]
  Handler --> Update[setState 创建高优先级更新]
```

### 源码入口

- `source/packages/react-dom-bindings/src/events/ReactDOMEventListener.js`：`dispatchEvent`、事件优先级包装
- `source/packages/react-dom-bindings/src/events/DOMPluginEventSystem.js`：插件派发与监听器队列
- `source/packages/react-dom-bindings/src/events/SyntheticEvent.js`：SyntheticEvent

### 与下一个概念的关系

服务端 HTML 在 Hydration 完成前也可能收到事件，因此事件系统需要与 Hydration 阻塞和重放协作。

---

## 23. Hydration：复用服务端已有 DOM

### 解决什么问题

服务端已经输出 HTML，客户端不应删除后重新创建。Hydration 让 React Fiber 与现有 DOM 对齐，补上事件与客户端状态，使页面变为可交互应用。

### React 代码示例

```jsx
import {hydrateRoot} from 'react-dom/client';

hydrateRoot(
  document.getElementById('root'),
  <App initialUser={window.__INITIAL_USER__} />,
);
```

服务端和客户端首次 Render 必须产生一致结构；时间、随机数、环境分支等差异需要显式处理。

### 运行时发生了什么

React 进入 Hydration 状态后，不创建新 DOM，而是沿服务端节点寻找可 Hydrate 的实例，并把 Fiber 连接到它。若结构不匹配，React 记录 Hydration 错误，并可能放弃该边界的服务端节点，切换为客户端 Render。

```mermaid
flowchart TD
  HTML[服务端 DOM] --> Hydrate[hydrateRoot]
  Element[客户端 Element] --> Hydrate
  Hydrate --> Match{节点可匹配吗}
  Match -->|是| Attach[复用 DOM<br/>连接 Fiber 与事件]
  Match -->|否| Recover[记录 mismatch<br/>客户端恢复渲染]
  Attach --> Interactive[页面可交互]
  Recover --> Interactive
```

### 选择性 Hydration 与事件

如果用户点击尚未 Hydrate 的 Suspense 边界，事件系统会识别阻塞节点，提升该区域 Hydration 优先级，并在可用时重放需要重放的事件。

### 源码入口

- `source/packages/react-dom/src/client/ReactDOMRoot.js`：`hydrateRoot`
- `source/packages/react-reconciler/src/ReactFiberHydrationContext.js`：进入、匹配、退出 Hydration
- `source/packages/react-dom-bindings/src/events/ReactDOMEventReplaying.js`：阻塞事件与重放

### 与下一个概念的关系

Hydration 的 DOM 通常由 Fizz 流式服务端渲染产生；Fizz 与 Suspense 协作分段发送 HTML。

---

## 24. Streaming SSR / Fizz：按 Suspense 边界流式输出 HTML

### 解决什么问题

传统 SSR 必须等待全部数据完成才能发送整页。Fizz 允许先发送 Shell 和 fallback，再在各 Suspense 边界完成后发送后续内容，缩短首字节与首屏等待。

### React 代码示例

```jsx
import {renderToPipeableStream} from 'react-dom/server';

const {pipe, abort} = renderToPipeableStream(<App />, {
  bootstrapScripts: ['/client.js'],
  onShellReady() {
    response.statusCode = 200;
    response.setHeader('content-type', 'text/html');
    pipe(response);
  },
  onError(error) {
    console.error(error);
  },
});

setTimeout(abort, 10_000);
```

组件中仍可使用 Suspense：

```jsx
function App() {
  return (
    <html>
      <body>
        <Header />
        <Suspense fallback={<ArticleSkeleton />}>
          <Article />
        </Suspense>
      </body>
    </html>
  );
}
```

### 运行时发生了什么

Fizz 创建 Request，把工作拆成 Task、Segment 和 Suspense Boundary。Shell 可用时先写入目标流；被 Promise 阻塞的 Task 等待恢复，完成 Segment 后再把边界内容及客户端替换指令 flush 出去。

```mermaid
sequenceDiagram
  participant S as Server Fizz
  participant B as Browser
  participant D as Async Data
  S->>S: Render Shell
  S->>B: HTML Shell 加 fallback
  S->>D: 等待 Suspense 数据
  B->>B: 提前展示首屏骨架
  D-->>S: 数据完成
  S->>S: 完成 Boundary Segment
  S->>B: 流式发送边界内容
  B->>B: 替换 fallback
  B->>B: 客户端选择性 Hydration
```

### 源码入口

- `source/packages/react-dom/src/server/ReactDOMFizzServerNode.js`：Node.js `renderToPipeableStream`
- `source/packages/react-dom-bindings/src/server/ReactFizzConfigDOM.js`：DOM 流格式与指令
当前仓库快照没有包含 `react-server` 的 Fizz 核心实现，可从 `ReactDOMFizzServerNode.js` 的导入边界观察 React DOM 如何接入 Fizz；本文不把 React Server Components/Flight 与 Fizz 混为同一机制。

### 与完整链路的关系

Fizz 负责生成可渐进到达的 HTML，Hydration 把它接回 Fiber，事件系统恢复交互；之后所有更新重新进入 Lane → Scheduler → Render → Commit 链路。

---

## 25. 把概念连接起来：一次点击更新的完整链路

前面的概念可以组合成下面这条主线。它不是新的“大模块架构”，而是用于检查每个独立概念在一次真实更新中的位置。

### React 代码示例

```jsx
function Counter() {
  const [count, setCount] = useState(0);
  useEffect(() => {
    document.title = String(count);
  }, [count]);

  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}
```

```mermaid
flowchart LR
  Click[1 浏览器 click] --> Event[2 React 事件系统]
  Event --> Dispatch[3 setCount dispatch]
  Dispatch --> Update[4 创建 Update 与 Lane]
  Update --> Queue[5 进入 Hook Queue]
  Queue --> Root[6 标记 FiberRoot]
  Root --> Schedule[7 Root Scheduler 与 Scheduler]
  Schedule --> Render[8 Render WIP 树]
  Render --> Reconcile[9 协调 button 文本]
  Reconcile --> Commit[10 Commit DOM]
  Commit --> Current[11 切换 root.current]
  Current --> Effect[12 flush useEffect]
```

逐步对应：

1. Root 容器上的委托监听器收到原生点击。
2. 事件插件找到 Button Fiber 的 `onClick`。
3. `dispatchSetState` 创建包含函数 action 的 Update。
4. `requestUpdateLane` 根据事件优先级选择 Lane。
5. Update 进入 Hook 环形队列，Lane 从 Counter Fiber 向 FiberRoot 传播。
6. Root Scheduler 在微任务中统一处理待调度 Root。
7. WorkLoop 基于 current 创建/复用 workInProgress。
8. `renderWithHooks` 处理 UpdateQueue，得到 `count = 1`。
9. Child Reconciler 复用 button Fiber；CompleteWork 标记文本更新。
10. Commit Mutation 修改 DOM 文本，并把完成树切换为 current。
11. 浏览器可绘制新数字。
12. Passive Effect 更新 `document.title`。

## 源码阅读建议

建议按“公共 API → 数据结构 → 调度 → Render → Commit”的方向阅读，而不是从某个巨大入口一路跳转：

1. `ReactJSXElement.js`：先理解 Element。
2. `ReactFiber.js`、`ReactFiberRoot.js`：理解运行时树和根。
3. `ReactFiberHooks.js`、`ReactFiberLane.js`：理解状态与优先级。
4. `ReactFiberRootScheduler.js`、`ReactFiberWorkLoop.js`：理解调度和主循环。
5. `ReactFiberBeginWork.js`、`ReactChildFiber.js`、`ReactFiberCompleteWork.js`：理解 Render。
6. `ReactFiberCommitWork.js`、`ReactFiberCommitEffects.js`：理解 Commit。
7. 最后按兴趣阅读 Context、Suspense、Hydration、Event 和 Fizz。

## 版本与范围说明

- 本文以仓库 `source/packages` 的 React 19.2.1 快照为准。
- 示例强调公开 React API；内部函数名用于建立源码映射，不建议业务代码依赖内部实现。
- React Native 等 Renderer 复用 Reconciler 核心，但 HostConfig 和宿主提交操作不同；本文的平台示例集中在 React DOM。
- 文中的 Mermaid 图均可在 `REACT_ARCHITECTURE_VIEWER.html` 中点击打开、缩放、拖拽及全屏查看。
