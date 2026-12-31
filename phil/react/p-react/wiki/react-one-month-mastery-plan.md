# React 理论精通：30 天学习计划

> 适用对象：有高级前端工程经验、熟悉 Vue、做过 React 项目，并正在阅读 React 源码。
>
> 目标：在 30 天内建立完整、可推导、可讲解的 React 理论体系。计划暂不以生产项目实战为考核重点，但要求通过源码阅读、最小实验、画图和简化实现验证结论。
>
> 建议投入：每天 3～5 小时，总计约 100～130 小时。

## 1. 一个月后的目标

完成计划后，应当能够脱离文档讲清楚：

1. JSX、React Element、Component、Fiber 和 DOM 的区别。
2. `createRoot` 如何建立 FiberRoot 与 HostRoot Fiber。
3. 一次 `setState` 如何经过 UpdateQueue、Lane、Scheduler、Render 和 Commit。
4. Reconciliation 如何根据 `key`、`type` 决定状态复用。
5. Hooks 如何通过链表绑定到 Fiber，为什么必须保持调用顺序。
6. Render 为什么可以被中断，Commit 为什么必须同步完成。
7. `useEffect`、`useLayoutEffect`、Ref 和生命周期的执行顺序。
8. `memo`、Context、Transition 和 Suspense 如何影响更新路径。
9. React DOM 事件如何找到 Fiber，并为更新赋予优先级。
10. SSR、Streaming、Hydration 和选择性 Hydration 如何协作。
11. Error Boundary、Suspense 与普通异步错误的边界。
12. 如何从公开 API 快速定位到对应源码主链路。

## 2. 每天的固定学习方法

每天按以下结构执行，避免只读源码：

| 环节 | 建议时间 | 要求 |
|---|---:|---|
| 概念预习 | 30～45 分钟 | 阅读本项目 Wiki，先形成问题清单 |
| 源码主线 | 60～90 分钟 | 只追当前主题的关键函数，不无限扩散 |
| 最小实验 | 45～60 分钟 | 用 React 代码验证行为 |
| 简化实现 | 30～60 分钟 | 阅读或修改项目 `packages/` 教学实现 |
| 输出复盘 | 30 分钟 | 画流程、写总结、脱稿讲解 |

每天必须产生至少一种可检查产出：

- 一张调用链或数据结构图。
- 一份不超过一页的概念总结。
- 一个最小 React 验证案例。
- 一次简化实现的代码修改。
- 一段 5～10 分钟的脱稿讲解。

## 3. 阅读约束

### 3.1 源码范围

官方 React 19.2.1 源码统一以以下目录为准：

```text
source/packages/
```

项目中的教学实现位于：

```text
packages/
```

不要把教学版实现细节误认为官方 React 的完整行为。

### 3.2 三条停止规则

阅读源码时满足以下任一条件就先停止继续跳转：

1. 已经能够画出当前主题的输入、核心状态和输出。
2. 新跳转的函数与当天问题没有直接关系。
3. 连续阅读 20 分钟仍说不清它解决什么问题。

遇到第三种情况，应退回公开 API 或最小实验重新建立问题，而不是继续堆调用栈。

---

## 第一周：建立 Fiber 核心模型

第一周目标：能够清楚解释 React “描述 UI、保存状态、构造下一棵树”的基础结构。

### Day 1：JSX、React Element 与组件执行

#### 学习内容

- JSX 编译后的 `jsx`/`jsxs` 调用。
- React Element 的 `type`、`key`、`props`。
- Element 为什么不是 DOM，也不是 Fiber。
- 函数组件何时真正执行。
- Render 纯函数与状态快照。

#### 源码入口

- `source/packages/react/src/jsx/ReactJSXElement.js`
- `source/packages/react/src/jsx/ReactJSX.js`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`

#### 最小实验

```jsx
function Child({value}) {
  console.log('Child render', value);
  return <span>{value}</span>;
}

const element = <Child value={1} />;
console.log(element);
```

观察 Element 创建与组件执行发生在不同时间。

#### 当日产出

- 画出 `JSX → Element → Fiber → DOM` 图。
- 用自己的话解释 `type`、`key`、`props`。

#### 验收问题

- `<Child />` 为什么不等于 `Child()`？
- React Element 为什么适合被重新创建？
- `key` 为什么不会出现在组件 props 中？

### Day 2：FiberNode 字段与树结构

#### 学习内容

- Fiber 是可恢复的工作单元。
- `tag`、`elementType`、`type`、`stateNode`。
- `return`、`child`、`sibling`、`index`。
- `pendingProps`、`memoizedProps`、`memoizedState`。
- `flags`、`lanes`、`alternate` 的整体位置。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiber.js`
- `source/packages/react-reconciler/src/ReactInternalTypes.js`
- [FiberNode 与 FiberRootNode 字段全解](./fiber-and-fiber-root-fields.md)

#### 当日产出

- 手画一个包含父子、兄弟和 return 指针的 Fiber 树。
- 给 Fiber 字段按“身份、结构、状态、优先级、副作用”分类。

#### 验收问题

- FunctionComponent 和 HostComponent 的 `stateNode` 有什么区别？
- React 为什么使用 child/sibling 链表，而不是 children 数组？
- `memoizedState` 在函数组件和 Suspense 中分别表示什么？

### Day 3：FiberRoot、HostRoot 与 createRoot

#### 学习内容

- 公共 `ReactDOMRoot` 与内部 FiberRootNode 的区别。
- FiberRoot 为什么不直接参与 Fiber WorkLoop。
- `root.current` 与 HostRoot Fiber `stateNode` 的双向引用。
- HostRoot 的 `memoizedState` 和 `updateQueue`。
- 多个 Root 为什么可以独立调度。

#### 源码入口

- `source/packages/react-dom/src/client/ReactDOMRoot.js`
- `source/packages/react-reconciler/src/ReactFiberRoot.js`
- `source/packages/react-reconciler/src/ReactFiberReconciler.js`

#### 当日产出

- 画出 `DOM Container ↔ FiberRoot ↔ HostRoot Fiber → App Fiber`。
- 对照源码写出 Root 创建的五个关键步骤。

#### 验收问题

- FiberRoot 和 HostRoot Fiber 为什么都需要存在？
- `root.render()` 为什么最终形成 HostRoot Update？
- FiberRoot 的 `pendingLanes` 与 Fiber 的 `lanes` 有何区别？

### Day 4：current、workInProgress 与双缓冲

#### 学习内容

- current 树和 workInProgress 树。
- `alternate` 的创建与复用。
- 为什么 React 不直接修改 current Fiber。
- `createWorkInProgress` 复制什么、重置什么、保留什么。
- Commit 后 `root.current` 如何切换。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiber.js`：`createWorkInProgress`
- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`

#### 最小实验

让组件 Render 中执行较慢计算，观察页面不会展示 Render 中间状态。

#### 当日产出

- 列出 workInProgress 创建时字段的三类处理：复制、重置、共享。
- 画出两棵树在一次更新前后的切换过程。

#### 验收问题

- 为什么不是每次更新都创建两棵全新的 Fiber 树？
- `alternate === null` 说明什么？
- Render 被放弃后，current 树为什么仍然安全？

### Day 5：Reconciliation 基础

#### 学习内容

- Reconciliation 的输入和输出。
- Mount 与 Update 的差别。
- 单节点协调。
- `key + type` 如何决定 Fiber 复用。
- 新增、更新、删除对应的 Flags。

#### 源码入口

- `source/packages/react-reconciler/src/ReactChildFiber.js`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`：`reconcileChildren`

#### 最小实验

```jsx
function Demo({mode}) {
  return mode === 'input'
    ? <input defaultValue="A" />
    : <textarea defaultValue="A" />;
}
```

观察 type 改变后宿主实例和内部状态如何重置。

#### 当日产出

- 写出“旧 Fiber 能否复用”的判断流程。
- 解释 Mount 阶段为什么不必为所有子节点都标记 Placement。

### Day 6：列表 Diff 与 key

#### 学习内容

- `reconcileChildrenArray` 的两阶段思路。
- 顺序扫描、Map 查找和剩余节点删除。
- `lastPlacedIndex` 与移动判断。
- 索引 key 的状态错位问题。
- 使用 key 主动重置组件状态。

#### 源码入口

- `source/packages/react-reconciler/src/ReactChildFiber.js`

#### 最小实验

构造带输入框的列表，分别使用 ID key 和 index key，在头部插入、排序和删除节点。

#### 当日产出

- 记录三种操作下的 Fiber 复用情况：头部插入、尾部插入、反转。
- 脱稿解释为什么 key 只需要在兄弟节点之间唯一。

### Day 7：第一周整合与闭卷验收

#### 上午：完整复盘

不看文档画出：

```text
JSX
 -> React Element
 -> FiberRoot/HostRoot
 -> current/workInProgress
 -> beginWork
 -> Child Reconciliation
 -> 完成的新 Fiber 树
```

#### 下午：闭卷讲解

每题控制在 5 分钟内：

1. Element、Fiber、组件和 DOM 的区别。
2. FiberRoot 与 FiberNode 的区别。
3. 双缓冲如何保证页面一致性。
4. `key` 如何决定状态保留。
5. 一棵 Fiber 树如何被遍历。

#### 本周通过标准

- 能正确画出核心对象关系。
- 不把 Element 当 Fiber，不把 FiberRoot 当 HostRoot Fiber。
- 能通过 `key/type` 推导组件状态是否保留。
- 能从 `createRoot` 找到 Root 创建和初始更新入口。

---

## 第二周：状态、Hooks、Lane 与调度

第二周目标：完整解释状态更新如何产生、排队、选择优先级并被调度。

### Day 8：Update 与 UpdateQueue

#### 学习内容

- 更新为什么不是直接赋值。
- Update 中的 `lane`、`action/payload`。
- pending 环形队列与 base queue。
- 为什么被跳过的低优先级更新需要保留。
- Hook、Class、HostRoot UpdateQueue 的异同。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberHooks.js`
- `source/packages/react-reconciler/src/ReactFiberClassUpdateQueue.js`
- `source/packages/react-reconciler/src/ReactFiberConcurrentUpdates.js`

#### 最小实验

```jsx
setCount(count + 1);
setCount(count + 1);
setCount(c => c + 1);
```

推导最终结果，并用状态快照和 UpdateQueue 解释。

#### 验收问题

- 为什么函数式更新可以连续累积？
- base queue 解决了什么并发问题？
- UpdateQueue 为什么需要环形链表？

### Day 9：useState 与 useReducer

#### 学习内容

- 公共 Hook 如何转发到当前 Dispatcher。
- Mount Dispatcher 与 Update Dispatcher。
- `mountState`、`updateState`、`dispatchSetState`。
- eager state 优化。
- `useState` 与 `useReducer` 的内部关系。

#### 源码入口

- `source/packages/react/src/ReactHooks.js`
- `source/packages/react-reconciler/src/ReactFiberHooks.js`

#### 当日产出

- 画出 `useState → dispatcher → mount/update Hook`。
- 画出 `dispatch → Update → queue → scheduleUpdateOnFiber`。

### Day 10：Hook 链表与调用顺序

#### 学习内容

- `fiber.memoizedState` 为什么是 Hook 链表头。
- `currentHook` 与 `workInProgressHook`。
- Mount、Update 和 Render Phase Update。
- 条件调用 Hook 为什么会错位。
- `_debugHookTypes` 的开发期校验。

#### 最小实验

写一个条件调用 Hook 的错误案例，解释它如何让后续 Hook 对应到错误节点。

#### 当日产出

- 画出包含 `useState`、`useRef`、`useEffect` 的 Hook 链表。
- 不使用“React 靠魔法记住状态”之类模糊表述。

### Day 11：Effect 数据结构与依赖比较

#### 学习内容

- Effect 为什么同时涉及 Hook 链表和 Fiber UpdateQueue。
- Effect 环形链表。
- `HookHasEffect`、Passive、Layout。
- 依赖数组的 `Object.is` 比较。
- cleanup 的注册与执行时机。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberHooks.js`
- `source/packages/react-reconciler/src/ReactFiberCommitEffects.js`

#### 最小实验

记录父子组件 Layout Effect、Passive Effect 的创建和清理顺序。

#### 验收问题

- 依赖未变化时 Effect 节点是否完全不存在？
- Effect 为什么不能在 Render 中直接执行？
- Hook 链表和 Effect 链表分别解决什么问题？

### Day 12：Lane 模型

#### 学习内容

- Lane 为什么使用位掩码。
- `requestUpdateLane` 如何选择 Lane。
- `lanes`、`childLanes`、`pendingLanes`。
- `suspendedLanes`、`pingedLanes`、`expiredLanes`。
- `getNextLanes` 如何选下一批工作。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberLane.js`
- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`requestUpdateLane`
- `source/packages/react-reconciler/src/ReactFiberConcurrentUpdates.js`

#### 当日产出

- 画出 Lane 从 Update 到 FiberRoot 的传播图。
- 用二进制位演示 Lane 的合并、包含和移除。

### Day 13：Root Scheduler、自动批处理与 Scheduler

#### 学习内容

- FiberRoot 调度链表。
- 为什么 React 使用微任务统一处理 Root。
- `callbackNode` 与 `callbackPriority`。
- 同步 Lane 与并发 Lane 的调度差异。
- Scheduler Task、优先级、时间片和 continuation。
- 自动批处理与 `flushSync`。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberRootScheduler.js`
- `source/packages/scheduler/src/forks/Scheduler.js`
- `source/packages/react-dom/src/shared/ReactDOMFlushSync.js`

#### 最小实验

比较事件、Promise、定时器中的多次 `setState`，再对比 `flushSync`。

#### 验收问题

- Lane 优先级和 Scheduler 优先级为什么不是同一个概念？
- 自动批处理为什么不意味着 UpdateQueue 只产生一个 Update？
- Scheduler 如何让未完成任务下次继续？

### Day 14：第二周完整更新链路验收

从下面代码开始，不看文档讲完整链路：

```jsx
function Counter() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}
```

必须覆盖：

```text
dispatchSetState
 -> requestUpdateLane
 -> 创建 Update
 -> concurrent queue
 -> markUpdateLaneFromFiberToRoot
 -> root.pendingLanes
 -> ensureRootIsScheduled
 -> microtask
 -> Scheduler/同步入口
 -> Render
```

#### 本周通过标准

- 能解释状态快照和闭包，而不是只说 setState 异步。
- 能画出 Hook 和 UpdateQueue 数据结构。
- 能区分 Fiber Lane、Root Lane 和 Scheduler Priority。
- 能说明批处理、优先级和时间切片分别解决什么问题。

---

## 第三周：Render、Commit 与跨组件机制

第三周目标：理解 React 如何完成整棵树计算、提交宿主变更，并处理 Context、memo、事件和错误。

### Day 15：WorkLoop 与 BeginWork

#### 学习内容

- `prepareFreshStack`。
- 同步 WorkLoop 与并发 WorkLoop。
- `performUnitOfWork`。
- `beginWork` 如何按 WorkTag 分发。
- bailout 的前置判断。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`

#### 当日产出

- 画出 WorkLoop 深度优先遍历。
- 列出函数组件在 BeginWork 中的关键步骤。

### Day 16：CompleteWork 与 HostConfig

#### 学习内容

- `completeUnitOfWork` 如何向上返回。
- `completeWork` 如何创建或更新 Host 实例。
- Mount 时子 DOM 如何组装。
- `bubbleProperties` 如何汇总 Flags 和 childLanes。
- Reconciler 与 Renderer 的 HostConfig 边界。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberCompleteWork.js`
- `source/packages/react-dom-bindings/src/client/ReactFiberConfigDOM.js`

#### 验收问题

- BeginWork 和 CompleteWork 分别向下、向上完成什么？
- DOM 节点是在 BeginWork 还是 CompleteWork 创建？
- React Reconciler 为什么可以同时支持 DOM 和 Native Renderer？

### Day 17：Commit Phase

#### 学习内容

- Before Mutation、Mutation、Layout、Passive。
- Placement、Update、ChildDeletion。
- `root.current` 的切换时机。
- Ref detach/attach。
- Layout Effect 和 Passive Effect。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`commitRoot`
- `source/packages/react-reconciler/src/ReactFiberCommitWork.js`
- `source/packages/react-reconciler/src/ReactFiberCommitHostEffects.js`
- `source/packages/react-reconciler/src/ReactFiberCommitEffects.js`

#### 当日产出

- 画出 Commit 子阶段顺序。
- 对每个阶段注明哪些用户代码可能执行。

#### 验收问题

- Commit 为什么不能像 Render 一样让步？
- DOM 更新后、浏览器绘制前应该使用哪种 Effect？
- Passive Effect 为什么可能触发下一次更新？

### Day 18：Context 传播

#### 学习内容

- `createContext` 创建的数据结构。
- Provider 值的 push/pop。
- Consumer 如何通过 `readContext` 记录依赖。
- Context 变化如何传播到依赖 Fiber。
- Context 为什么可能穿过 `memo`。

#### 源码入口

- `source/packages/react/src/ReactContext.js`
- `source/packages/react-reconciler/src/ReactFiberNewContext.js`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`

#### 最小实验

构造一个被 `memo` 包裹但读取 Context 的组件，分别更新无关父状态与 Provider value。

### Day 19：memo、Bailout 与性能模型

#### 学习内容

- `React.memo` 包装类型。
- props 浅比较和自定义 compare。
- `bailoutOnAlreadyFinishedWork`。
- `lanes`、`childLanes` 为什么影响 bailout。
- `useMemo`、`useCallback` 与 `memo` 的边界。

#### 源码入口

- `source/packages/react/src/ReactMemo.js`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`

#### 当日产出

- 写出 memo 无法跳过 Render 的至少五种情况。
- 解释“父组件 Render”不等于“子 DOM 更新”。

### Day 20：React DOM 事件系统

#### 学习内容

- Root 事件委托。
- DOM 节点如何关联 Fiber。
- SyntheticEvent 与插件系统。
- capture/bubble 监听器收集。
- 离散、连续、默认事件优先级。
- 事件更新如何获得 Lane。

#### 源码入口

- `source/packages/react-dom-bindings/src/events/ReactDOMEventListener.js`
- `source/packages/react-dom-bindings/src/events/DOMPluginEventSystem.js`
- `source/packages/react-dom-bindings/src/events/SyntheticEvent.js`

#### 验收问题

- React 为什么不简单地给每个 DOM 节点直接注册全部事件？
- SyntheticEvent 和原生事件是什么关系？
- 点击事件为何通常产生高优先级更新？

### Day 21：错误处理与第三周验收

#### 学习内容

- Render 错误如何沿 Fiber return 链查找边界。
- Capture Update 与 fallback Render。
- Commit Phase 错误处理。
- Error Boundary 捕获范围。
- 事件和普通异步错误为什么不自动被边界捕获。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberThrow.js`
- `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：`captureCommitPhaseError`

#### 本周闭卷验收

完整讲解：

```text
Render 向下 BeginWork
 -> Child Reconciliation
 -> 向上 CompleteWork
 -> finishedWork
 -> Before Mutation
 -> Mutation
 -> 切换 current
 -> Layout
 -> Passive
```

#### 本周通过标准

- 能说明每个阶段是否允许用户代码、DOM 操作和中断。
- 能解释 Context 和 memo 如何共同影响 bailout。
- 能从浏览器事件追踪到 React Handler 和 Lane。
- 能区分 Error Boundary 可捕获与不可捕获错误。

---

## 第四周：并发、Suspense、SSR 与体系整合

第四周目标：完成 React 现代异步 UI、服务端渲染和 Hydration 理论闭环。

### Day 22：Transition 与 Deferred Value

#### 学习内容

- 紧急更新与 Transition 更新。
- `startTransition` 如何设置 Transition 上下文。
- Transition Lane 的分配。
- `useTransition` 的 pending 状态。
- `useDeferredValue` 的延迟值模型。
- Transition 能被更高优先级工作打断的原因。

#### 源码入口

- `source/packages/react/src/ReactStartTransition.js`
- `source/packages/react-reconciler/src/ReactFiberHooks.js`
- `source/packages/react-reconciler/src/ReactFiberLane.js`
- `source/packages/react-reconciler/src/ReactFiberTransition.js`

#### 最小实验

实现输入框与昂贵列表过滤，比较普通更新、`startTransition` 和 `useDeferredValue`。

#### 验收问题

- Transition 是否让计算进入其他线程？
- Transition 与防抖有什么根本区别？
- 为什么 Transition 不适合控制文本输入的 value？

### Day 23：Suspense 与 Thenable

#### 学习内容

- `use(promise)` 如何读取 Thenable。
- pending Promise 为什么表现为抛出。
- Suspense Boundary 如何捕获。
- fallback 与主内容 Fiber 结构。
- ping listener 与 Retry Lane。
- Transition 下 Suspense 的体验差异。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberThenable.js`
- `source/packages/react-reconciler/src/ReactFiberThrow.js`
- `source/packages/react-reconciler/src/ReactFiberSuspenseComponent.js`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`

#### 当日产出

- 画出 `读取 Promise → 挂起 → fallback → ping → retry → content`。
- 对比 Suspense 与 Error Boundary 的捕获对象和恢复方式。

### Day 24：Offscreen、隐藏子树与状态保留

#### 学习内容

- Suspense 为什么需要隐藏主内容或展示 fallback。
- Offscreen Fiber 的基本职责。
- 隐藏状态下的更新与 hidden updates。
- 隐藏子树状态保留和 Effect 连接/断开。
- Activity/Offscreen 与普通条件渲染的模型差异。

#### 源码入口

- `source/packages/react-reconciler/src/ReactFiberOffscreenComponent.js`
- `source/packages/react-reconciler/src/ReactFiberBeginWork.js`
- `source/packages/react-reconciler/src/ReactFiberCommitWork.js`
- `source/packages/react-reconciler/src/ReactFiberLane.js`

#### 验收问题

- “隐藏”与“卸载”为什么不是同一件事？
- 隐藏子树的更新为什么需要独立优先级处理？

### Day 25：SSR 与 Fizz

#### 学习内容

- SSR 解决什么问题，不解决什么问题。
- `renderToPipeableStream` 的 Shell、Task、Segment、Boundary。
- Suspense 如何让 HTML 分段输出。
- Shell Ready 与 All Ready。
- abort 与错误处理。

#### 源码入口

- `source/packages/react-dom/src/server/ReactDOMFizzServerNode.js`
- `source/packages/react-dom-bindings/src/server/ReactFizzConfigDOM.js`

#### 当日产出

- 画出服务端 Shell、fallback、异步内容流向浏览器的时间线。
- 解释 Streaming SSR 与客户端请求后再 Render 的差别。

### Day 26：Hydration 与事件重放

#### 学习内容

- `hydrateRoot` 与 `createRoot` 的区别。
- Fiber 如何匹配现有 DOM。
- Hydration mismatch 与客户端恢复。
- Suspense Boundary 的选择性 Hydration。
- 用户事件如何提升边界 Hydration 优先级。
- 事件阻塞与重放。

#### 源码入口

- `source/packages/react-dom/src/client/ReactDOMRoot.js`
- `source/packages/react-reconciler/src/ReactFiberHydrationContext.js`
- `source/packages/react-dom-bindings/src/events/ReactDOMEventReplaying.js`

#### 验收问题

- Hydration 是给 HTML 绑定事件这么简单吗？
- 服务端和客户端首次输出不一致时 React 如何处理？
- 为什么尚未 Hydrate 的区域也可能响应用户优先级？

### Day 27：React 19 现代能力整合

#### 学习内容

- `use` 的统一读取模型。
- Actions、`useActionState`、`useOptimistic`。
- Form Action 与 pending 状态。
- Ref cleanup。
- Cache 与异步边界的关系。
- 哪些属于稳定公共能力，哪些属于实验性 Feature Flag。

#### 源码入口

- `source/packages/react/src/ReactHooks.js`
- `source/packages/react-reconciler/src/ReactFiberHooks.js`
- `source/packages/react-reconciler/src/ReactFiberTransition.js`
- `source/packages/react-dom-bindings/src/client/ReactFiberConfigDOM.js`

#### 当日产出

- 以表格区分 React 19 中 Action、Transition、Suspense、Optimistic UI 的职责。
- 说明它们如何复用 Update、Lane 和 Thenable 基础设施。

### Day 28：完整架构串联

选择以下场景并画出完整流程：

```jsx
function SearchPage() {
  const [query, setQuery] = useState('');
  const [isPending, startTransition] = useTransition();

  return (
    <>
      <input
        value={query}
        onChange={event => {
          const value = event.target.value;
          setQuery(value);
          startTransition(() => updateResults(value));
        }}
      />
      <Suspense fallback={<Spinner />}>
        <SearchResults query={query} />
      </Suspense>
      {isPending && <PendingIndicator />}
    </>
  );
}
```

流程必须包含：

- 事件委托与事件优先级。
- 两类 Update 和不同 Lane。
- UpdateQueue 与 Root 调度。
- 高优先级工作打断低优先级 Render。
- Suspense 挂起、fallback 或保留旧内容。
- Promise ping 与重试。
- Commit、Ref 和 Effect。

#### 当日产出

- 一张完整但分层清晰的架构图。
- 一篇不超过 2000 字的完整链路说明。

### Day 29：源码定位闭卷考试

不预先打开文件，完成以下定位任务：

1. 从 `useState` 找到 Hook Dispatcher。
2. 从 dispatch 找到 Lane 选择。
3. 从 Lane 标记找到 FiberRoot。
4. 从 Root 调度找到并发 WorkLoop。
5. 从 `beginWork` 找到函数组件执行。
6. 从 children 找到数组协调。
7. 从完成树找到 Commit Mutation。
8. 从 `useEffect` 找到 Passive Effect Flush。
9. 从 pending Promise 找到 Suspense Boundary 捕获。
10. 从 `hydrateRoot` 找到 Hydration Context。

#### 要求

- 每条路径记录关键文件和函数。
- 不要求记住行号。
- 每条路径应解释输入、核心状态和输出。
- 如果定位错误，记录错误心智模型，而不仅是正确答案。

### Day 30：最终理论考核与后续计划

#### 第一部分：90 分钟闭卷输出

画出 React 完整运行架构，至少包含：

```text
JSX/Element
Fiber/FiberRoot
Update/UpdateQueue
Lane
Root Scheduler/Scheduler
Render WorkLoop
BeginWork/Reconciliation/CompleteWork
Commit
Effect/Ref
Context/memo
Transition/Suspense
Event
SSR/Hydration
```

#### 第二部分：口述考核

每题 5 分钟：

1. 一次点击更新 DOM 的完整链路。
2. Hooks 如何保存状态。
3. React 如何决定复用还是重建组件。
4. 并发 Render 为什么不会破坏已显示页面。
5. Lane 与 Scheduler 如何协作。
6. Context 更新为什么会影响 memo 组件。
7. Suspense 如何暂停和恢复工作。
8. SSR 到可交互页面经历了什么。

#### 第三部分：反向推导

看到以下现象，分别给出至少三个可能原因和验证办法：

- 组件重复 Render。
- Effect 无限执行。
- 输入框在列表排序后内容错位。
- Transition 中仍然卡顿。
- Suspense fallback 频繁闪烁。
- Hydration mismatch。

#### 最终通过标准

- 主要流程可以脱稿讲解，不依赖背诵单个函数名。
- 能从公开 API 定位到源码核心模块。
- 能解释数据结构为什么这样设计。
- 能区分稳定结论、版本差异和实验性实现。
- 遇到不确定问题时，知道如何设计最小实验验证。

---

## 4. 每周成果清单

### 第一周

- [ ] Element、Fiber、FiberRoot 关系图。
- [ ] Fiber 字段分类说明。
- [ ] current/workInProgress 双缓冲图。
- [ ] key 与状态保留实验。

### 第二周

- [ ] Hook 链表图。
- [ ] UpdateQueue 数据结构图。
- [ ] Lane 传播图。
- [ ] `setState` 到 Root 调度流程图。

### 第三周

- [ ] BeginWork/CompleteWork 遍历图。
- [ ] Commit 四阶段图。
- [ ] Context 传播与 memo bailout 图。
- [ ] DOM Event 到 Update 的流程图。

### 第四周

- [ ] Transition 抢占流程图。
- [ ] Suspense 挂起与重试图。
- [ ] Streaming SSR 时间线。
- [ ] Hydration 与事件重放图。
- [ ] React 完整运行架构图。

## 5. 每日记录模板

每天完成后复制以下模板：

````md
## Day N：主题

### 今天解决的问题

- 

### 核心数据结构

- 

### 关键调用链

```text

```

### 最小实验结论

- 

### 我能脱稿回答的问题

- 

### 仍然不确定的问题

- 

### 明天开始前需要复习

- 
````

## 6. 时间不足时的优先级

如果某天只能学习 1～2 小时，按以下顺序保留：

1. 先明确当天必须回答的三个问题。
2. 阅读核心类型和主入口。
3. 完成一个最小实验。
4. 画主流程图。
5. 暂时跳过边缘分支、DEV 逻辑和 Feature Flag。

绝对不要取消输出复盘。少读一些源码，也比读完却无法复述更有效。

## 7. 理论精通的边界

完成这个月计划，可以达到较强的 React 理论水平和源码主线理解，但需要诚实地区分：

- 理论上能解释，不等于生产中处理过所有边界问题。
- 能读懂源码，不等于能为大型团队设计最合适的架构。
- 会使用 Profiler，不等于经历过真实线上性能治理。
- 理解 SSR/Hydration，不等于完成过复杂服务端部署和故障恢复。

因此，一个月后的合理定位是：

> 已建立接近精通级别的 React 理论体系，能够独立阅读核心源码、推导主要运行行为，并具备进入复杂实战验证阶段所需的完整心智模型。

## 8. 配套文档

- [React 核心概念运行手册](./REACT_ARCHITECTURE.md)
- [FiberNode 与 FiberRootNode 字段全解](./fiber-and-fiber-root-fields.md)
- [React 源码由浅入深学习路线](./react-source-learning-guide.md)
- [精通 React 需要具备哪些能力](./mastering-react-capability-map.md)
- [React 19.2 核心原理与面试高频考点](./react19-core-interview.md)
