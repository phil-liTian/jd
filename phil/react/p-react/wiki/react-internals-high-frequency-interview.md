# React 框架原理岗位：高频面试题与参考答案

> 适用岗位：高级 React 前端工程师、前端架构师、React 基础设施/框架方向工程师。
>
> 本文聚焦能够检验 React 核心心智模型的高频问题，不追求冷门源码细节。答案基于本仓库 `source/packages` 中的 React 19.2.1 源码，并结合 React 官方文档中的现代语义整理。

## 1. 面试官真正考察什么

“精通 React 原理”岗位通常不只是考函数名，而是考察候选人能否建立完整因果链：

```text
用户事件
  -> 状态更新
  -> UpdateQueue
  -> Lane
  -> Root 调度
  -> Render
  -> Reconciliation
  -> Commit
  -> DOM / Ref / Effect
```

回答源码题建议遵循四步：

1. 先给一句明确结论。
2. 说明关键数据结构。
3. 串联运行流程。
4. 补充边界条件和常见误区。

如果一开始就堆内部函数名，通常不能证明真正理解。

## 2. 高频程度说明

| 标记 | 含义 |
|---|---|
| S | 几乎所有深入 React 原理的面试都会覆盖 |
| A | 高级岗位高频，常作为追问 |
| B | 框架、SSR 或性能方向岗位高频 |

---

## 一、核心对象与 Fiber 架构

### 1. React Element、Component、Fiber 和 DOM 有什么区别？【S】

#### 参考答案

- React Element 是 JSX 编译后产生的普通对象，主要包含 `type`、`key`、`props`，用于描述期望 UI。
- Component 是产生 React Element 的函数或类。
- Fiber 是 React 内部持久化的工作单元，保存组件状态、树结构、优先级、副作用和双缓冲关系。
- DOM 是 React DOM Renderer 最终创建和操作的浏览器宿主实例。

它们的关系是：

```text
JSX
 -> React Element
 -> Reconciler 创建或复用 Fiber
 -> Commit 阶段操作 DOM
```

Element 每次 Render 都可以重新创建；Fiber 会跨 Render 保存状态；DOM 只在 Commit 阶段被修改。

#### 常见误区

虚拟 DOM 不是某个独立、固定的数据结构名称。面试中更准确的表达是：React Element 描述期望 UI，Fiber 树承载 React 的运行时工作和状态。

#### 源码入口

- `source/packages/react/src/jsx/ReactJSXElement.js`
- `source/packages/react-reconciler/src/ReactFiber.js`
- `source/packages/react-reconciler/src/ReactInternalTypes.js`

### 2. React 为什么从递归 Stack Reconciler 演进为 Fiber？【S】

#### 参考答案

同步递归一旦开始就很难暂停。大型组件树计算时间过长时，会持续占用主线程，阻塞输入、动画和浏览器绘制。

Fiber 把组件树中的每个节点变成一个可单独处理的工作单元，并使用 `child`、`sibling`、`return` 指针显式表示遍历过程。React 因此可以：

- 在 Fiber 边界暂停工作。
- 保存当前进度并在之后恢复。
- 放弃过时的 workInProgress。
- 给不同更新分配不同优先级。
- 在完成整棵新树后统一 Commit。

Fiber 的核心价值不是“链表比递归快”，而是把隐式调用栈改造成 React 可控制的工作结构，从而支持优先级和可中断 Render。

#### 典型追问

为什么 Commit 阶段仍然不可中断？因为 Commit 会修改 DOM、Ref 和用户可观察状态，中断后可能让页面处于部分提交的不一致状态。

### 3. FiberNode 中最重要的字段有哪些？【S】

#### 参考答案

可以按职责分类回答：

| 类别 | 关键字段 | 作用 |
|---|---|---|
| 身份 | `tag`、`key`、`elementType`、`type` | 判断节点类型和复用身份 |
| 树结构 | `return`、`child`、`sibling`、`index` | 构成可遍历 Fiber 树 |
| 实例 | `stateNode` | 指向 DOM、类实例或 FiberRoot |
| 输入状态 | `pendingProps`、`memoizedProps`、`memoizedState`、`updateQueue` | 保存本轮输入、上次结果和更新 |
| 依赖 | `dependencies` | 保存 Context 等依赖 |
| 优先级 | `lanes`、`childLanes` | 标记自身和子树的待处理工作 |
| 副作用 | `flags`、`subtreeFlags`、`deletions` | 告诉 Commit 要执行什么 |
| 双缓冲 | `alternate` | 连接 current 与 workInProgress |

函数组件的 Hook 链表头保存在 `memoizedState`；Effect 环形链表通常通过函数组件 Fiber 的 `updateQueue` 保存。

详细字段说明见 [FiberNode 与 FiberRootNode 字段全解](./fiber-and-fiber-root-fields.md)。

### 4. FiberRootNode 和 HostRoot Fiber 有什么区别？为什么都需要？【S】

#### 参考答案

FiberRootNode 是整个 React Root 的控制中心，位于 Fiber 树之外，保存：

- 宿主容器 `containerInfo`。
- 当前树入口 `current`。
- Root 级 Lane 总账。
- Scheduler 回调。
- Suspense、错误、缓存和追踪状态。

HostRoot Fiber 是 Fiber 树中的根节点，像其他 Fiber 一样参与：

- UpdateQueue。
- 双缓冲。
- BeginWork/CompleteWork。
- Lane 和 Flags 处理。

两者形成双向引用：

```js
root.current = hostRootFiber;
hostRootFiber.stateNode = root;
```

如果只保留 FiberRootNode，根更新无法统一进入 Fiber WorkLoop；如果只保留 HostRoot Fiber，又没有合适的位置保存整个 Root 的宿主和调度状态。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberRoot.js`
- `source/packages/react-reconciler/src/ReactFiber.js`

### 5. current 与 workInProgress 双缓冲是什么？【S】

#### 参考答案

React 同时维护两个版本的 Fiber：

- current：已经 Commit，代表当前页面。
- workInProgress：本轮 Render 正在计算的候选树。

两者通过 `alternate` 互相引用。Render 只修改 workInProgress，不直接破坏 current。Render 完成后，Commit 修改 DOM，并将 `root.current` 切换为完成树。

```text
current Fiber <── alternate ──> workInProgress Fiber
```

双缓冲带来三个关键能力：

1. Render 被中断或放弃时，页面仍由 current 保持稳定。
2. Fiber 对象可以在两棵树之间复用，减少分配。
3. Commit 可以一次性切换到完整的新结果。

#### 典型追问

第一次挂载时所有 Fiber 都有 alternate 吗？不一定。首次创建的节点通常只有 workInProgress 版本，经过提交和后续更新后才形成稳定配对。

---

## 二、Reconciliation 与状态保留

### 6. React Diff/Reconciliation 的核心规则是什么？【S】

#### 参考答案

React 协调的目标不是求任意两棵树的理论最小编辑距离，而是在常见 UI 结构下高效判断 Fiber 是否能够复用。

核心判断可以概括为：

1. 同层比较，不跨层搜索任意节点。
2. 先根据 `key` 判断业务身份。
3. 再根据 `type` 判断节点类型是否兼容。
4. `key` 和 `type` 都匹配时复用 Fiber 和状态。
5. 不匹配时删除旧 Fiber，创建新 Fiber。

复用不意味着什么都不做。React 会复用 Fiber 的身份和状态，但仍使用新 props 继续 BeginWork，并可能产生 DOM Update。

#### 源码入口

- `source/packages/react-reconciler/src/ReactChildFiber.js`

### 7. key 的真正作用是什么？为什么不推荐使用 index？【S】

#### 参考答案

key 是同一父节点下子 Fiber 的稳定身份。它帮助 React 判断新列表中的元素对应哪一个旧 Fiber，从而决定状态应该跟随哪个业务实体。

使用 index 作为 key 时，如果列表发生头部插入、删除或排序，位置虽然相同，但对应业务数据已经变化。React 可能错误复用原位置 Fiber，导致输入框值、选中状态或组件本地 state 串到其他数据上。

```jsx
{todos.map(todo => (
  <TodoItem key={todo.id} todo={todo} />
))}
```

index key 不是绝对禁止。如果列表完全静态、不会排序、插入和删除，而且项目没有稳定 ID，使用 index 不一定产生实际问题；但它表达的是“位置身份”，而不是“数据身份”。

### 8. React 如何决定保留还是重置组件状态？【S】

#### 参考答案

状态绑定的是 Fiber 在 UI 树中的身份，不是 JSX 文本位置或组件函数变量名。

通常满足以下条件时状态会保留：

- 位于同一父 Fiber 下。
- `key` 相同。
- `type` 兼容。

改变 `type` 或 `key` 会让 React 创建新 Fiber，从而重置该组件及其子树状态。

```jsx
<Editor key={documentId} document={document} />
```

当 `documentId` 变化时，使用 key 可以明确告诉 React：这是一个新 Editor，应重置旧编辑状态。

#### 典型追问

为什么不要在组件内部定义另一个组件？因为每次 Render 都会创建新的函数引用作为 type，React 可能把它识别为不同组件类型，导致子树重复卸载和挂载。

---

## 三、State、UpdateQueue 与 Hooks

### 9. 为什么说 state 是一次 Render 的快照？setState 是同步还是异步？【S】

#### 参考答案

组件每次 Render 都获得该次 Render 的 props 和 state 快照。调用 setState 不会修改当前函数作用域里的 state 变量，而是创建更新并请求下一次 Render。

因此：

```jsx
function handleClick() {
  setCount(count + 1);
  console.log(count); // 仍然是当前 Render 的 count
}
```

“setState 是同步还是异步”并不是最准确的问法：

- dispatch 调用和 Update 入队本身是同步发生的。
- 新状态的计算、Render 和 Commit 由 React 调度，不保证在调用后立即完成。
- 某些同步优先级或 `flushSync` 场景可以立即刷新，但不会改变当前闭包中的旧快照。

优秀回答应避免简单说“setState 是异步的”。

### 10. React 为什么需要 UpdateQueue？【S】

#### 参考答案

React 不能直接把新值写进 Fiber，因为一个组件可能同时收到多个不同优先级的更新，并且并发 Render 可能被中断、重启或放弃。

UpdateQueue 主要解决：

- 保存尚未处理的状态更新。
- 按调用顺序归约多个更新。
- 根据 `renderLanes` 跳过本轮不应处理的更新。
- 保留被跳过的更新，之后从正确 base state 重放。
- 在并发 Render 失败后保持更新不丢失。

Hook 更新通常组成环形 pending 链表；Render 时 pending queue 与 base queue 合并，符合本轮 Lane 的更新参与计算，不符合的被克隆保留。

### 11. 连续调用多次 setState，结果如何计算？【S】

#### 参考答案

```jsx
setCount(count + 1);
setCount(count + 1);
setCount(count + 1);
```

三个表达式都读取当前 Render 的同一个 `count` 快照，因此通常等价于连续入队三次“替换为同一个值”。

```jsx
setCount(c => c + 1);
setCount(c => c + 1);
setCount(c => c + 1);
```

函数式更新会在队列归约时依次接收前一个结果，因此最终增加三次。

关键点：批处理决定何时统一 Render，UpdateQueue 决定多个更新如何按顺序计算。二者不是同一个机制。

### 12. Hooks 为什么不能写在条件语句中？【S】

#### 参考答案

函数组件 Fiber 的 `memoizedState` 指向 Hook 链表。React 没有通过变量名识别 Hook，而是依靠每次 Render 中固定的调用顺序，让第 N 次 Hook 调用对应上一次的第 N 个 Hook 节点。

```text
fiber.memoizedState
 -> useState Hook
 -> useRef Hook
 -> useEffect Hook
```

如果某次 Render 跳过了第一个 Hook，后续调用就会错误读取前一个位置的 Hook 状态。开发模式可以检测 Hook 数量或类型顺序变化，但正确性仍依赖稳定调用顺序。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberHooks.js`

### 13. useState 的状态和 dispatch 分别存在哪里？【A】

#### 参考答案

首次调用 `useState` 时，React 会：

1. 创建 Hook 节点。
2. 把状态写入 `hook.memoizedState` 和 `hook.baseState`。
3. 创建 Hook UpdateQueue。
4. 创建绑定当前 Fiber 和 Queue 的 dispatch。
5. 把 dispatch 保存到 Queue，并返回 `[state, dispatch]`。

更新时 React 根据 Hook 调用位置复用对应 Hook，合并并处理 UpdateQueue，得到新的 memoizedState。

dispatch 的身份通常保持稳定，因为它绑定的是 Fiber 和 Queue，而不是每次都依赖当前 state 值。状态读取则来自当前 Render 处理后的 Hook。

### 14. 闭包陈旧问题的本质是什么？如何解决？【S】

#### 参考答案

每次 Render 都创建新的函数和变量绑定。旧事件处理器、定时器或订阅回调会保留创建它们那次 Render 的闭包，因此可能读取旧 props/state。

解决方式取决于需求：

- 根据旧状态计算新状态：使用函数式更新。
- Effect 需要响应某个值：正确声明依赖。
- 只想读取最新值但不触发 Render：使用 ref，并明确承担可变状态语义。
- 逻辑本质是用户事件：放在事件处理器，不要用 Effect 模拟事件。
- 外部 Store：使用 `useSyncExternalStore` 建立一致订阅。

不能把“所有函数都包 useCallback”当作陈旧闭包的通用解决方案；`useCallback` 只是缓存函数引用，依赖不正确时仍然会捕获旧值。

---

## 四、Lane、Scheduler 与并发 Render

### 15. Lane 是什么？为什么使用位掩码？【S】

#### 参考答案

Lane 是 React 表示更新优先级和工作集合的位掩码模型。一个 Lane 通常对应一个 bit，多组工作可以通过位运算快速合并、判断交集和移除。

关键位置：

- Update 携带 `lane`。
- Fiber 的 `lanes` 表示自身待处理工作。
- Fiber 的 `childLanes` 表示子树待处理工作。
- FiberRoot 的 `pendingLanes` 汇总整个 Root 未完成工作。

```text
Update.lane
 -> sourceFiber.lanes
 -> ancestor.childLanes
 -> root.pendingLanes
```

React 通过 `getNextLanes` 综合 pending、suspended、pinged、expired 和 entangled 等状态，选择下一批工作。

位掩码的优势是能高效表达“优先级 + 集合”，但 Lane 不是简单从 1 到 N 的普通数值等级。

### 16. Lane 优先级和 Scheduler 优先级有什么区别？【A】

#### 参考答案

Lane 属于 Reconciler，描述 React 更新是什么工作、哪些更新应该一起处理以及哪些工作仍未完成。

Scheduler Priority 属于 Scheduler，描述一个 JavaScript 回调应该以什么紧迫程度被执行。

Root Scheduler 会根据下一批 Lane：

- 对同步 Lane 安排同步刷新。
- 对并发 Lane 映射到适当 Scheduler Priority，并创建 Scheduler Task。

因此两者有关联，但不是同一种枚举，也不是一一永久绑定。Lane 贯穿 Update、Fiber 和 Root；Scheduler Priority 主要服务于任务执行。

### 17. React 的时间切片是怎么实现的？【A】

#### 参考答案

并发 WorkLoop 每处理一个 Fiber 单元后检查 `shouldYield`。时间片耗尽时，React 暂停本次 Render，把控制权交还浏览器，让浏览器处理输入和绘制。

如果任务尚未完成，Scheduler 回调返回 continuation，后续 Host Callback 再继续执行。

重要边界：

- 让步发生在 Fiber 工作单元之间，不会在任意 JavaScript 表达式中间暂停。
- 一个组件函数本身如果执行 100ms，React 无法从函数内部自动切开。
- 时间切片只用于可并发 Render，Commit 仍同步执行。
- 它不会创建 Web Worker，代码仍主要运行在浏览器主线程。

### 18. 自动批处理解决什么问题？和防抖有什么区别？【S】

#### 参考答案

自动批处理把同一批同步逻辑或现代 React 支持的异步上下文中的多个状态更新集中到较少的 Render/Commit 中，避免产生无意义的中间 UI。

它与防抖不同：

- 批处理不会为了等待更多输入而人为延迟固定时间。
- 每个 Update 仍然会进入队列，并按顺序计算。
- 防抖通常只保留一段时间内最后一次业务调用。
- 批处理是 React 渲染调度机制，防抖是业务事件频率控制。

如果确实需要在更新后同步读取 DOM，可以使用 `flushSync`，但它会破坏并发调度和批处理收益，应谨慎使用。

### 19. startTransition 的原理是什么？和 setTimeout、防抖有什么区别？【A】

#### 参考答案

`startTransition` 会在执行作用域内建立 Transition 上下文，使其中同步触发的状态更新获得 Transition Lane。它不是延迟调用回调；回调会立即执行，但更新被标记为非紧急。

Transition Render 可以被更高优先级更新打断，并在之后恢复或重做。这适合昂贵列表、页面切换等可延后显示的 UI。

区别：

- `setTimeout` 只是把回调放到未来任务，不提供 React 更新优先级和可中断语义。
- 防抖减少业务调用次数，Transition 不一定减少 Render 次数。
- Transition 仍在主线程执行，不会让昂贵计算凭空变快。
- 控制文本输入的 state 应保持紧急，不能依赖 Transition 更新输入值。

---

## 五、Render、Commit 与 Effect

### 20. React 的 Render Phase 和 Commit Phase 有什么区别？【S】

#### 参考答案

Render Phase 负责计算下一棵 Fiber 树：

- 执行组件函数。
- 处理 UpdateQueue。
- Reconciliation 子节点。
- 创建/复用 workInProgress。
- 收集 Flags。

Render 不应产生不可回滚外部副作用，因为它可能被中断、重做或放弃。

Commit Phase 负责把完成结果作用到宿主环境：

- DOM 插入、更新、删除。
- 切换 `root.current`。
- Ref 解绑和绑定。
- Layout Effect 和生命周期。
- 安排 Passive Effect。

Commit 是同步且不可中断的，以避免页面进入部分提交状态。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`
- `source/packages/react-reconciler/src/ReactFiberCompleteWork.js`
- `source/packages/react-reconciler/src/ReactFiberCommitWork.js`

### 21. beginWork 和 completeWork 分别做什么？【A】

#### 参考答案

`beginWork` 是向下阶段，核心任务包括：

- 根据 Fiber `tag` 选择更新逻辑。
- 执行函数组件或类组件 Render。
- 处理 Hooks、Context 和状态队列。
- 调用 Child Reconciler 生成/复用子 Fiber。
- 返回下一个需要处理的 child。

`completeWork` 是向上阶段，核心任务包括：

- 为 Host Fiber 创建或准备宿主实例。
- 计算 Host 属性更新。
- 组装首次挂载的宿主子树。
- 冒泡 `subtreeFlags`、`childLanes` 和 Profiler 信息。
- 完成后回到 sibling 或 parent。

可以简化记忆为：BeginWork 展开和计算子树，CompleteWork 收尾并把子树结果向上汇总。

### 22. useEffect、useLayoutEffect 和 useInsertionEffect 的区别？【S】

#### 参考答案

| Hook | 大致时机 | 典型用途 |
|---|---|---|
| `useInsertionEffect` | Commit 中、Layout Effect 之前 | CSS-in-JS 插入样式，普通业务很少使用；不要依赖此时 DOM 一定已更新或尚未更新 |
| `useLayoutEffect` | DOM Mutation 后、浏览器绘制前 | 测量布局、同步修正 DOM，可能阻塞绘制 |
| `useEffect` | Commit 后，通常在浏览器有机会绘制之后 | 网络连接、订阅、日志、第三方系统同步 |

Effect 的本质是让 React 状态与外部系统保持同步，不是通用的“变量变化监听器”。

依赖变化时通常遵循：先执行上一次 cleanup，再运行新的 setup；组件卸载时执行 cleanup。

### 23. 为什么 Effect 依赖不能随便省略？【S】

#### 参考答案

Effect 中读取的 props、state 和组件体内声明的值都是 reactive values。依赖数组描述 Effect 同步逻辑依赖哪些 Render 快照。

漏掉依赖会让 Effect 继续使用旧闭包，造成订阅未更新、请求使用旧参数或清理错对象。

正确解决依赖问题的方法通常是重构逻辑：

- 不需要 Effect 的派生值直接在 Render 中计算。
- 用户事件逻辑放回事件处理器。
- 状态更新使用函数式写法，减少对旧 state 的读取。
- 把稳定配置移到组件外。
- 拆分职责不同的 Effect。

不应该默认通过关闭 ESLint 或随意使用空数组来“修复”重复执行。

### 24. StrictMode 为什么会让组件或 Effect 看起来执行两次？【A】

#### 参考答案

开发模式下，StrictMode 会额外执行某些 Render 和 Effect 流程，用于暴露不纯 Render、缺少 cleanup、依赖可变外部状态等问题。

这不是生产环境“真的会重复提交所有操作”，也不是 React 的 Bug。正确做法是让：

- Render 保持纯粹。
- Effect 能正确 setup 和 cleanup。
- 请求或订阅具备取消、去重或忽略旧结果能力。
- 不依赖“Effect 只运行一次”来保证正确性。

如果移除 StrictMode 才能工作，通常说明代码本身隐藏了生命周期问题。

---

## 六、Context、memo 与性能

### 25. Context 更新为什么能穿过 React.memo？【A】

#### 参考答案

`memo` 主要比较 props。组件调用 `useContext` 时，React 会把 Context 依赖记录到当前 Fiber 的 `dependencies` 中。

Provider value 变化后，React 会传播 Context 变化，为依赖该 Context 的 Fiber 标记 Lane，并沿祖先路径更新 `childLanes`。

因此即使 props 浅比较相同，只要组件依赖的 Context 发生变化，它仍必须重新 Render。否则 Consumer 会显示旧值。

优化 Context 不应只依赖 `memo`，可以：

- 拆分更新频率不同的 Context。
- 避免 Provider value 每次产生无意义的新对象。
- 将读取 Context 的薄组件与昂贵纯展示组件分开。
- 高频复杂状态考虑支持 selector 的外部 Store。

### 26. React.memo、useMemo、useCallback 分别缓存什么？【S】

#### 参考答案

- `React.memo`：在满足 bailout 条件时复用组件已经完成的 Fiber 工作，主要根据 props 比较决定是否跳过组件执行。
- `useMemo`：缓存一次计算结果。
- `useCallback`：缓存函数引用，本质可理解为 `useMemo(() => fn, deps)` 的语义形式。

它们都不是无成本优化：

- 需要保存缓存值和依赖。
- 每次 Render 仍需比较依赖或 props。
- 一个总变化的依赖会让缓存失效。
- Context、自身更新和子树 Lane 仍可能要求继续处理。

正确顺序是先用 Profiler 找到瓶颈，再判断稳定引用或跳过 Render 是否能降低真实成本。

### 27. 父组件重新 Render，子组件一定重新 Render 吗？DOM 一定更新吗？【S】

#### 参考答案

默认情况下，父组件重新执行并产生子 Element 后，普通函数子组件通常会再次进入 Render；但存在 `memo`、已完成工作复用、Lane bailout 等跳过路径。

即使子组件重新 Render，也不代表 DOM 一定更新。React 会协调新旧 Element/Fiber，只有 Host 节点属性、文本或结构产生差异并形成相应 Flag，Commit 才修改 DOM。

必须区分三个层次：

1. 组件函数是否执行。
2. Fiber 是否产生实际变更。
3. DOM 是否 Commit 更新。

性能面试中只回答“父组件更新会导致全部子 DOM 更新”是不准确的。

---

## 七、Suspense、错误与服务端渲染

### 28. Suspense 的基本原理是什么？【A】

#### 参考答案

当组件在 Render 中读取尚未完成的 Thenable 时，React 会通过内部机制抛出 Suspense 信号。WorkLoop 捕获后沿 Fiber `return` 链寻找最近 Suspense Boundary。

找到边界后：

1. 标记边界需要捕获。
2. 当前 Render 切换到 fallback 或保留合适的旧内容。
3. 给 Thenable 注册 ping listener。
4. Promise 完成后标记 Root 对应 Lane 可重试。
5. React 重新 Render 主内容。

Suspense 不是普通的 `try/catch` 组件，也不是自动请求库。它负责协调“Render 当前无法完成”的 UI 边界。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberThenable.js`
- `source/packages/react-reconciler/src/ReactFiberThrow.js`
- `source/packages/react-reconciler/src/ReactFiberSuspenseComponent.js`

### 29. Suspense 和 Error Boundary 有什么区别？【A】

#### 参考答案

| 对比 | Suspense | Error Boundary |
|---|---|---|
| 处理对象 | 暂时未完成的异步依赖/Thenable | Render、构造函数、生命周期和部分 Commit 错误 |
| UI | fallback，资源就绪后重试主内容 | error fallback，通常需要重试或状态重置 |
| 恢复触发 | Promise ping、Lane 重试 | Capture Update、用户重试或边界状态变化 |
| 是否表示失败 | 不一定，只是暂时未准备好 | 是，出现了异常 |

Error Boundary 不自动捕获普通事件处理器、`setTimeout` 或脱离 React 调用栈的 Promise 回调错误；这些错误需要业务自己处理或上报。

### 30. createRoot 和 hydrateRoot 有什么区别？Hydration 做了什么？【B】

#### 参考答案

`createRoot` 用于客户端从零管理容器内容。`hydrateRoot` 用于接管已经由 React 服务端输出的 HTML。

Hydration 不只是“给静态 HTML 绑定事件”。React 需要：

- 创建 Fiber 树。
- 将 Fiber 与已有 DOM 节点逐个匹配。
- 恢复组件状态和 Context。
- 建立事件系统。
- 处理 Suspense Boundary 和选择性 Hydration。
- 检测服务端与客户端首次输出是否一致。

如果结构不匹配，React 会报告 recoverable hydration error，并可能放弃局部或整个边界的服务端 DOM，切换为客户端渲染。

#### 常见 mismatch 原因

- Render 中直接使用当前时间或随机数。
- 服务端和客户端数据不同。
- 在 Render 中使用 `window` 条件产生不同结构。
- 非法 HTML 嵌套被浏览器自动修正。
- Locale、时区或格式化结果不同。

#### 源码入口

- `source/packages/react-dom/src/client/ReactDOMRoot.js`
- `source/packages/react-reconciler/src/ReactFiberHydrationContext.js`
- `source/packages/react-dom-bindings/src/events/ReactDOMEventReplaying.js`

---

## 八、完整链路压轴题

### 31. 请完整描述一次点击 setState 到 DOM 更新的过程。【S】

#### 参考答案

可以按十二步回答：

1. 浏览器原生事件到达 React Root 委托监听器。
2. React 根据 DOM 节点找到目标 Fiber，事件插件收集并执行 Handler。
3. Handler 调用 Hook dispatch 或类组件 updater。
4. React 根据事件优先级、Transition 上下文等选择 Lane。
5. 创建 Update，并进入对应 UpdateQueue。
6. Lane 标记到来源 Fiber 的 `lanes`，向上合并到祖先 `childLanes`。
7. 到达 HostRoot 后更新 FiberRoot 的 `pendingLanes`。
8. Root Scheduler 确保 Root 被加入调度，并在微任务中选择下一批 Lane。
9. 同步工作直接进入同步 WorkLoop；并发工作通过 Scheduler Task 执行。
10. Render 基于 current 创建 workInProgress，执行组件、Hooks 和 Reconciliation，收集 Flags。
11. Render 完成后进入 Commit，执行 DOM Mutation、切换 `root.current`、绑定 Ref、运行 Layout Effect。
12. Commit 后 React 再安排 Passive Effect Flush，`useEffect` 可在其中执行并产生新更新。

#### 面试加分点

- 说明 Render 可被中断或重做，Commit 不可中断。
- 说明 state 是当前 Render 的快照。
- 说明 Lane 决定本轮处理哪些 Update，被跳过更新会保留。
- 说明组件 Render 不等于 DOM 更新。
- 说明事件系统、Reconciler、Scheduler 和 Renderer 是不同模块。

#### 核心源码路径

```text
ReactDOMEventListener.js
 -> DOMPluginEventSystem.js
 -> ReactFiberHooks.js / ReactFiberClassUpdateQueue.js
 -> ReactFiberWorkLoop.js
 -> ReactFiberConcurrentUpdates.js
 -> ReactFiberRootScheduler.js
 -> ReactFiberWorkLoop.js
 -> ReactFiberBeginWork.js
 -> ReactChildFiber.js
 -> ReactFiberCompleteWork.js
 -> ReactFiberCommitWork.js
```

---

## 九、常见追问题速答

### 32. useRef 修改为什么不触发 Render？

`useRef` 返回一个跨 Render 保持身份的普通可变对象。修改 `ref.current` 不会创建 Update、不会获得 Lane，也不会安排 Root，因此 React 不知道需要重新计算 UI。

### 33. 为什么不能直接修改 state 对象？

React 的更新和优化依赖新旧值的身份与 Render 快照。原地修改会污染旧快照，可能让浅比较无法检测变化，并破坏并发 Render 对历史状态的假设。

### 34. key 会传给组件吗？

不会。`key` 和 `ref` 是 React 用于协调和实例连接的特殊字段，不作为普通 props 传入。需要业务 ID 时应单独传递，如 `<Item key={id} id={id} />`。

### 35. useMemo 能保证缓存永远不丢失吗？

不能把 `useMemo` 当作语义保证或持久存储。它用于性能优化，React 在特定情况下可能丢弃缓存并重新计算。业务正确性不应依赖 useMemo 只执行一次。

### 36. 为什么函数组件没有实例还能保存状态？

状态不保存在函数对象或调用栈中，而是保存在该组件对应 Fiber 的 Hook 链表中。函数每次重新执行，React 按调用顺序读取对应 Hook。

### 37. React 并发模式是否多线程？

不是。主要 Render 工作仍在 JavaScript 主线程上。并发表示 React 可以按优先级组织工作，在 Fiber 边界暂停、恢复、重启或放弃 Render。

### 38. 为什么组件 Render 必须纯粹？

因为并发 Render 可能执行多次、被中断或不提交。如果 Render 修改外部系统，就可能产生重复或无法回滚的副作用。外部同步应放在事件或 Effect 中。

### 39. useEffect 为什么会无限循环？

通常同时满足两个条件：Effect 更新状态，并且该状态更新导致 Effect 的依赖再次变化。还可能是依赖中包含每次 Render 都创建的新对象或函数。

### 40. React.memo 为什么有时仍然会 Render？

可能因为 props 不同、ref 改变、自身 state 更新、读取的 Context 更新、对应 Lane 有工作、开发模式检查，或父子树需要继续处理。memo 只是一种 bailout 优化，不是禁止 Render 的语义契约。

---

## 十、面试回答质量分级

以“为什么 setState 后不能立即读到新值”为例：

### 普通回答

> 因为 setState 是异步的。

问题：结论过度简化，不能解释闭包、批处理、UpdateQueue 和同步刷新场景。

### 合格回答

> setState 会触发下一次 Render，当前函数里的 state 是本次 Render 的快照，所以调用后当前闭包仍读取旧值。

### 优秀回答

> dispatch 会同步创建 Update 并入队，同时为更新选择 Lane 和调度 Root；但当前事件处理函数捕获的是当前 Render 的 state 快照。新状态要等 React 在后续 Render 中处理 UpdateQueue 后才成为新 Fiber 的 memoizedState。即使使用 flushSync 让 Commit 更早发生，也不会改变当前闭包中已经绑定的旧 state。

面试中的目标是达到“优秀回答”层次，但不必在每题都主动展开全部源码。先回答结论，再根据追问逐层深入。

## 十一、建议优先背熟的 15 题

如果时间有限，优先掌握：

1. Element、Fiber、Component、DOM 的区别。
2. Fiber 解决了什么问题。
3. FiberRoot 与 HostRoot Fiber 的区别。
4. current/workInProgress 双缓冲。
5. Reconciliation 与 `key/type`。
6. 状态保留和重置规则。
7. state 快照与 setState 行为。
8. UpdateQueue 和函数式更新。
9. Hook 链表与调用顺序。
10. Lane 与 Scheduler 的区别。
11. Render 与 Commit 的区别。
12. Effect 三种时机和依赖。
13. Context 与 memo/bailout。
14. Suspense 挂起和重试。
15. 点击 setState 到 DOM 更新的完整链路。

## 十二、自测方式

每道题按下面标准检查：

- [ ] 能在 30 秒内先给结论。
- [ ] 能说出至少一个关键数据结构。
- [ ] 能串联完整运行流程。
- [ ] 能指出一个常见误区。
- [ ] 能回答一个追问。
- [ ] 能定位到对应源码文件。
- [ ] 能写最小 React 代码验证结论。

## 十三、配套资料

- [React 理论精通：30 天学习计划](./react-one-month-mastery-plan.md)
- [React 核心概念运行手册](./REACT_ARCHITECTURE.md)
- [FiberNode 与 FiberRootNode 字段全解](./fiber-and-fiber-root-fields.md)
- [React 源码由浅入深学习路线](./react-source-learning-guide.md)
- [React 源码深度面试题](./react-source-interview.md)
- [React 19.2 核心原理与面试高频考点](./react19-core-interview.md)
