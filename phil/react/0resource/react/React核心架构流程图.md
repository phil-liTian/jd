# React 核心代码架构流程图

## 目录

1. [整体架构概览](#整体架构概览)
2. [核心包结构](#核心包结构)
3. [Fiber 数据结构](#fiber-数据结构)
4. [Lane 优先级模型](#lane-优先级模型)
5. [完整渲染流程](#完整渲染流程)
6. [调度阶段 (Scheduling)](#调度阶段-scheduling)
7. [协调阶段 (Reconciliation / Render Phase)](#协调阶段-reconciliation--render-phase)
8. [提交阶段 (Commit Phase)](#提交阶段-commit-phase)
9. [Hooks 机制](#hooks-机制)
10. [并发特性 (Concurrent Features)](#并发特性-concurrent-features)

---

## 整体架构概览

```
┌──────────────────────────────────────────────────────────────────────────┐
│                         用户代码 (Your App)                               │
│                  setState() / useState() / render()                       │
└────────────────────────────────┬─────────────────────────────────────────┘
                                 │
                                 ▼
┌──────────────────────────────────────────────────────────────────────────┐
│                        react 包 (API 层)                                  │
│         ReactHooks.js / ReactBaseClasses.js / createElement              │
│         提供: useState, useEffect, Component, createElement 等           │
└────────────────────────────────┬─────────────────────────────────────────┘
                                 │
                                 ▼
┌──────────────────────────────────────────────────────────────────────────┐
│                   react-reconciler 包 (核心引擎)                          │
│                                                                          │
│  ┌─────────────┐  ┌──────────────┐  ┌──────────────┐  ┌─────────────┐  │
│  │  Scheduler  │  │  Work Loop   │  │  BeginWork   │  │ CompleteWork │  │
│  │  (调度器)    │  │  (工作循环)   │  │  (递阶段)     │  │  (归阶段)    │  │
│  └─────────────┘  └──────────────┘  └──────────────┘  └─────────────┘  │
│                                                                          │
│  ┌─────────────┐  ┌──────────────┐  ┌──────────────┐                   │
│  │ CommitWork  │  │  Fiber Hooks │  │    Lanes     │                   │
│  │ (提交阶段)   │  │  (Hooks实现) │  │  (优先级模型) │                   │
│  └─────────────┘  └──────────────┘  └──────────────┘                   │
└────────────────────────────────┬─────────────────────────────────────────┘
                                 │
                                 ▼
┌──────────────────────────────────────────────────────────────────────────┐
│                react-dom-bindings 包 (宿主平台层)                          │
│            ReactFiberConfigDOM.js — DOM 操作的具体实现                      │
│     createElement, appendChild, removeChild, commitUpdate 等              │
└──────────────────────────────────────────────────────────────────────────┘
```

---

## 核心包结构

| 包名 | 路径 | 职责 |
|------|------|------|
| `react` | `packages/react/src/` | 暴露公共 API（hooks, createElement, Component） |
| `react-reconciler` | `packages/react-reconciler/src/` | **核心引擎**：Fiber 架构、调度、协调、提交 |
| `react-dom` | `packages/react-dom/` | DOM 渲染器入口（createRoot, render） |
| `react-dom-bindings` | `packages/react-dom-bindings/` | DOM 操作具体实现（Host Config） |
| `scheduler` | `packages/scheduler/src/` | 时间切片调度器（优先级队列、shouldYield） |
| `shared` | `packages/shared/` | 跨包共享工具（ReactFeatureFlags 等） |

### 核心文件速查表

```
react-reconciler/src/
├── ReactFiberWorkLoop.js        ← 工作循环主入口（最核心）
├── ReactFiberRootScheduler.js   ← 根调度器（ensureRootIsScheduled）
├── ReactFiberBeginWork.js       ← "递"阶段：处理各类组件
├── ReactFiberCompleteWork.js    ← "归"阶段：创建/更新 DOM 实例
├── ReactFiberCommitWork.js      ← 提交阶段：实际 DOM 变更
├── ReactFiberHooks.js           ← Hooks 完整实现
├── ReactFiber.js                ← Fiber 节点创建
├── ReactFiberLane.js            ← Lane 优先级系统
├── ReactFiberFlags.js           ← 副作用标记位
├── ReactInternalTypes.js        ← 核心类型定义
├── ReactChildFiber.js           ← Diff 算法（子节点协调）
├── ReactFiberConcurrentUpdates.js ← 并发更新队列
└── ReactEventPriorities.js      ← 事件优先级映射
```

---

## Fiber 数据结构

Fiber 是 React 的核心工作单元，每个 React 元素对应一个 Fiber 节点。

```
┌──────────────────────────────── Fiber Node ────────────────────────────────┐
│                                                                            │
│  【身份信息】                                                                │
│  ├── tag: WorkTag            // 节点类型 (FunctionComponent, HostComponent) │
│  ├── key: string | null      // 唯一标识，用于 Diff                          │
│  ├── elementType: any        // React 元素类型                              │
│  ├── type: any               // 解析后的组件函数/类                           │
│  └── stateNode: any          // 对应的真实 DOM 节点 或 类组件实例              │
│                                                                            │
│  【树结构】（单链表 + 父指针）                                                 │
│  ├── return: Fiber | null    // 父节点                                      │
│  ├── child: Fiber | null     // 第一个子节点                                 │
│  ├── sibling: Fiber | null   // 下一个兄弟节点                               │
│  └── index: number           // 在兄弟中的索引                               │
│                                                                            │
│  【工作数据】                                                                │
│  ├── pendingProps: any       // 新的 props（待处理）                          │
│  ├── memoizedProps: any      // 上次渲染的 props                             │
│  ├── memoizedState: any      // 上次渲染的 state（Hooks 链表头）              │
│  ├── updateQueue: mixed      // 更新队列                                     │
│  └── dependencies: Deps      // Context 依赖                                │
│                                                                            │
│  【副作用】                                                                  │
│  ├── flags: Flags            // 本节点的副作用标记                            │
│  ├── subtreeFlags: Flags     // 子树的副作用聚合（冒泡优化）                   │
│  └── deletions: Fiber[]      // 待删除的子节点                               │
│                                                                            │
│  【调度】                                                                    │
│  ├── lanes: Lanes            // 本节点上挂起的更新优先级                       │
│  ├── childLanes: Lanes       // 子树中挂起的更新优先级                        │
│  └── alternate: Fiber | null // 双缓存：current ↔ workInProgress            │
│                                                                            │
│  【模式】                                                                    │
│  └── mode: TypeOfMode        // ConcurrentMode | StrictMode 等              │
│                                                                            │
└────────────────────────────────────────────────────────────────────────────┘
```

### 双缓存 (Double Buffering) 机制

```
        ┌─────────────────┐              ┌─────────────────┐
        │  current Tree   │  alternate   │ workInProgress  │
        │  (当前屏幕显示)  │◄────────────►│  Tree (构建中)   │
        └─────────────────┘              └─────────────────┘
                │                                  │
                │  FiberRootNode.current           │
                │  指向当前树的 rootFiber           │
                ▼                                  ▼
         ┌──────────┐                      ┌──────────┐
         │ rootFiber│                      │ rootFiber│
         └────┬─────┘                      └────┬─────┘
              │                                  │
         ┌────▼────┐                       ┌────▼────┐
         │  App    │                       │  App    │
         └────┬────┘                       └────┬────┘
              │                                  │
         ┌────▼────┐                       ┌────▼────┐
         │ Child   │                       │ Child   │  ← 正在 reconcile
         └─────────┘                       └─────────┘

  提交完成后 FiberRootNode.current 指针切换 → workInProgress 变为新的 current
```

---

## Lane 优先级模型

React 使用 31 位位图(bitmask) 表示优先级，越低位 = 越高优先级。

```
位图优先级（从高到低）:
────────────────────────────────────────────────────────────────────────

0b0000000000000000000000000000001  │ SyncHydrationLane     (最高 - 同步水合)
0b0000000000000000000000000000010  │ SyncLane              (同步更新 - click 等)
0b0000000000000000000000000000100  │ InputContinuousHydrationLane
0b0000000000000000000000000001000  │ InputContinuousLane   (连续输入 - drag/scroll)
0b0000000000000000000000000010000  │ DefaultHydrationLane
0b0000000000000000000000000100000  │ DefaultLane           (默认优先级 - setTimeout)
0b0000000000000000000000001000000  │ GestureLane           (手势)
0b0000000000000000000000010000000  │ TransitionHydrationLane
0b0000000001111111111111100000000  │ TransitionLanes (×14) (useTransition)
0b0011111110000000000000000000000  │ RetryLanes (×5)       (Suspense 重试)
0b0100000000000000000000000000000  │ SelectiveHydrationLane
0b1000000000000000000000000000000  │ IdleLane              (最低 - 空闲任务)

────────────────────────────────────────────────────────────────────────
```

### Lane 到 Scheduler 优先级的映射

```
Lane Priority              →  Scheduler Priority       →  时间切片行为
─────────────────────────────────────────────────────────────────────
SyncLane                   →  (microtask 同步刷新)       →  不可中断
InputContinuousLane        →  UserBlockingPriority      →  可中断
DefaultLane                →  NormalPriority            →  可中断
TransitionLanes            →  NormalPriority            →  可中断，25ms 让出
IdleLane                   →  IdlePriority              →  可中断，5ms 让出
```

---

## 完整渲染流程

```
 ┌─────────────────────── 触发更新 ───────────────────────────────────────┐
 │                                                                        │
 │  setState() / useState dispatch / props change / forceUpdate()         │
 │                                                                        │
 └────────────────────────────────┬───────────────────────────────────────┘
                                  │
                                  ▼
 ┌────────────────────── ① 调度阶段 (Schedule) ──────────────────────────┐
 │                                                                        │
 │  1. requestUpdateLane()         → 根据上下文确定 Lane 优先级            │
 │  2. scheduleUpdateOnFiber()     → 向上冒泡 childLanes                  │
 │  3. ensureRootIsScheduled()     → 确保根节点被调度                      │
 │  4. scheduleTaskForRootDuringMicrotask() → 选择 Scheduler 优先级       │
 │  5. Scheduler_scheduleCallback()  → 注册异步任务                       │
 │                                                                        │
 └────────────────────────────────┬───────────────────────────────────────┘
                                  │
                                  ▼
 ┌────────────────────── ② 协调阶段 (Render) ────────────────────────────┐
 │                                                                        │
 │  performWorkOnRoot()                                                   │
 │    ├── renderRootSync()        (同步路径 - SyncLane)                    │
 │    │     └── workLoopSync()     不可中断循环                            │
 │    └── renderRootConcurrent()  (并发路径 - 其他 Lanes)                  │
 │          └── workLoopConcurrent()  可中断循环                           │
 │                                                                        │
 │  工作循环核心:                                                           │
 │  ┌─────────────────────────────────────────────────────────────────┐   │
 │  │  while (workInProgress !== null) {                              │   │
 │  │    performUnitOfWork(workInProgress)                            │   │
 │  │      ├── beginWork()   → 处理当前 Fiber，返回 child              │   │
 │  │      └── if (child === null)                                    │   │
 │  │            completeUnitOfWork() → 向上归并                       │   │
 │  │  }                                                              │   │
 │  └─────────────────────────────────────────────────────────────────┘   │
 │                                                                        │
 └────────────────────────────────┬───────────────────────────────────────┘
                                  │
                                  ▼
 ┌────────────────────── ③ 提交阶段 (Commit) ────────────────────────────┐
 │                                                                        │
 │  commitRoot()                                                          │
 │    ├── ❶ BeforeMutation 阶段  (getSnapshotBeforeUpdate)                │
 │    ├── ❷ Mutation 阶段        (真实 DOM 操作: 增/删/改)                 │
 │    ├── 🔄 切换 current 指针   (fiberRoot.current = finishedWork)       │
 │    ├── ❸ Layout 阶段          (componentDidMount/Update, useLayoutEffect)│
 │    └── ❹ Passive Effects      (异步: useEffect cleanup + setup)       │
 │                                                                        │
 └────────────────────────────────────────────────────────────────────────┘
```

---

## 调度阶段 (Scheduling)

### 从 setState 到调度的完整链路

```
                        用户调用 setState(newValue)
                                  │
                                  ▼
                    ┌──────────────────────────────┐
                    │  dispatchSetState()           │
                    │  (ReactFiberHooks.js)         │
                    │                              │
                    │  1. 创建 Update 对象          │
                    │  2. 计算 eagerState (优化)    │
                    │  3. 入队 concurrentQueue      │
                    └──────────────┬───────────────┘
                                   │
                                   ▼
                    ┌──────────────────────────────┐
                    │  scheduleUpdateOnFiber()      │
                    │  (ReactFiberWorkLoop.js)      │
                    │                              │
                    │  1. markUpdateLaneFromFiberToRoot() │
                    │     向上遍历设置 childLanes    │
                    │  2. ensureRootIsScheduled()   │
                    └──────────────┬───────────────┘
                                   │
                                   ▼
                    ┌──────────────────────────────┐
                    │  ensureRootIsScheduled()      │
                    │  (ReactFiberRootScheduler.js) │
                    │                              │
                    │  1. 将 root 加入调度链表       │
                    │  2. 触发微任务调度             │
                    │     scheduleImmediateRootScheduleTask() │
                    └──────────────┬───────────────┘
                                   │
                                   ▼ (微任务执行)
                    ┌──────────────────────────────┐
                    │ processRootScheduleInMicrotask() │
                    │                              │
                    │  遍历所有 root:                │
                    │  → scheduleTaskForRootDuringMicrotask() │
                    │    1. markStarvedLanesAsExpired() │
                    │    2. getNextLanes() 确定工作  │
                    │    3. 根据优先级选择调度方式:   │
                    │       - Sync → microtask 结束时刷新 │
                    │       - 其他 → Scheduler_scheduleCallback() │
                    └──────────────┬───────────────┘
                                   │
                                   ▼
                    ┌──────────────────────────────┐
                    │  performWorkOnRoot()          │
                    │  → 进入协调阶段                │
                    └──────────────────────────────┘
```

---

## 协调阶段 (Reconciliation / Render Phase)

### performUnitOfWork 的"递归"遍历

React 使用 **深度优先遍历**，但不是真正的函数递归，而是通过链表指针模拟：

```
                         ┌────── App ──────┐
                         │                 │
                    ┌── Header ──┐    ┌── Main ──┐
                    │            │    │          │
                  Logo        Nav   Content   Footer


遍历顺序 (beginWork ↓ + completeWork ↑):

① beginWork(App)      → 返回 child: Header
② beginWork(Header)   → 返回 child: Logo
③ beginWork(Logo)     → 返回 null (叶子节点)
   completeWork(Logo) → sibling: Nav
④ beginWork(Nav)      → 返回 null
   completeWork(Nav)  → sibling: null → 回到 parent
   completeWork(Header) → sibling: Main
⑤ beginWork(Main)     → 返回 child: Content
⑥ beginWork(Content)  → 返回 null
   completeWork(Content) → sibling: Footer
⑦ beginWork(Footer)   → 返回 null
   completeWork(Footer) → sibling: null → 回到 parent
   completeWork(Main)   → sibling: null → 回到 parent
   completeWork(App)    → 到达 root → 完成
```

### beginWork 详解 (`ReactFiberBeginWork.js`)

```
beginWork(current, workInProgress, renderLanes)
    │
    ├── current !== null ?  (是否为更新)
    │     ├── Yes: 检查是否可以 bailout (跳过)
    │     │    ├── props 和 type 没变 → attemptEarlyBailoutIfNoScheduledUpdate()
    │     │    └── 有 pendingLanes 匹配 → 继续处理
    │     └── No: 首次挂载
    │
    ▼
    根据 workInProgress.tag 分发处理:
    │
    ├── FunctionComponent    → renderWithHooks() → 执行函数组件
    │                           内部调用 useState/useEffect 等 hooks
    │                           返回 children → reconcileChildren()
    │
    ├── ClassComponent       → 调用 render()
    │                           处理生命周期 (getDerivedStateFromProps)
    │                           返回 children → reconcileChildren()
    │
    ├── HostComponent (div)  → reconcileChildren()
    │                           处理 DOM 属性变更标记
    │
    ├── HostRoot             → processUpdateQueue()
    │                           返回 children → reconcileChildren()
    │
    ├── SuspenseComponent    → 处理 fallback/primary 切换
    │
    ├── MemoComponent        → 浅比较 props 决定是否 bailout
    │
    └── ...其他类型 (ForwardRef, LazyComponent, ContextProvider 等)


reconcileChildren() → ReactChildFiber.js (Diff 算法):
    │
    ├── 单节点 Diff: key + type 相同 → 复用
    │                key 或 type 不同 → 删除旧的，创建新的
    │
    └── 多节点 Diff (数组):
         第1轮: 从左到右比较，key 相同则复用
         第2轮: 处理新增/删除/移动
         使用 Map(key → oldFiber) 优化查找
```

### completeWork 详解 (`ReactFiberCompleteWork.js`)

```
completeWork(current, workInProgress, renderLanes)
    │
    ├── HostComponent (div/span 等):
    │     ├── current === null (首次挂载):
    │     │     1. createInstance() → 创建真实 DOM 节点
    │     │     2. appendAllChildren() → 将子 DOM 挂载到当前节点
    │     │     3. finalizeInitialChildren() → 设置 DOM 属性
    │     │
    │     └── current !== null (更新):
    │           1. diffProperties() → 对比新旧属性
    │           2. 标记 Update flag
    │           3. 记录 updatePayload (属性变更列表)
    │
    ├── HostText:
    │     └── 创建/更新文本节点
    │
    └── 其他组件: 不需要创建实例，主要做 flags 冒泡
         └── bubbleProperties() → 将子树的 flags/lanes 冒泡到 subtreeFlags/childLanes
```

### Flags (副作用标记) 一览

```
NoFlags          = 0b000000000000000  // 无副作用
Placement        = 0b000000000000010  // 新增: 需要插入 DOM
Update           = 0b000000000000100  // 更新: 需要更新 DOM 属性
ChildDeletion    = 0b000000000010000  // 子节点删除
ContentReset     = 0b000000000100000  // 文本内容重置
Callback         = 0b000000001000000  // setState 回调
Ref              = 0b000001000000000  // ref 变更
Snapshot         = 0b000010000000000  // getSnapshotBeforeUpdate
Passive          = 0b000100000000000  // useEffect
Visibility       = 0b010000000000000  // show/hide (Suspense)
```

---

## 提交阶段 (Commit Phase)

提交阶段是**同步且不可中断**的，分为三个子阶段：

```
commitRoot(root, finishedWork, lanes)
    │
    │  1. 刷新所有 pending passive effects (来自上一次更新)
    │
    ├──────────────── ❶ Before Mutation ────────────────────┐
    │  commitBeforeMutationEffects()                         │
    │  • 调用 getSnapshotBeforeUpdate (Class 组件)           │
    │  • 调度 useEffect (异步, 标记需要执行)                  │
    │  • 遍历: 只访问有 Snapshot flag 的节点 (subtreeFlags 优化) │
    └───────────────────────────────────────────────────────┘
    │
    ├──────────────── ❷ Mutation ───────────────────────────┐
    │  commitMutationEffects()                               │
    │  • 执行 DOM 操作:                                      │
    │    - Placement: insertBefore / appendChild             │
    │    - Update: commitUpdate (更新属性)                    │
    │    - Deletion: removeChild (递归清理)                   │
    │  • 执行 useInsertionEffect cleanup + setup             │
    │  • 执行 useLayoutEffect cleanup (更新时)               │
    │  • 解绑旧 ref                                          │
    └───────────────────────────────────────────────────────┘
    │
    │  🔄 fiberRoot.current = finishedWork
    │  (此时 workInProgress 树变为新的 current 树)
    │
    ├──────────────── ❸ Layout ─────────────────────────────┐
    │  commitLayoutEffects()                                 │
    │  • componentDidMount / componentDidUpdate              │
    │  • useLayoutEffect setup                              │
    │  • 绑定新 ref (ref callback / ref.current 赋值)        │
    │  • 此时可以读取新的 DOM 布局                            │
    └───────────────────────────────────────────────────────┘
    │
    ├──────────────── ❹ Passive Effects (异步) ─────────────┐
    │  commitPassiveUnmountEffects() → useEffect cleanup    │
    │  commitPassiveMountEffects()   → useEffect setup      │
    │  • 通过 Scheduler 异步调度 (不阻塞绘制)               │
    │  • 在下一次渲染之前保证执行完毕                         │
    └───────────────────────────────────────────────────────┘
```

---

## Hooks 机制

### Hook 链表结构

```
FunctionComponent Fiber
  │
  └── memoizedState (链表头)
        │
        ▼
  ┌──────────────┐    ┌──────────────┐    ┌──────────────┐
  │   Hook #1    │───►│   Hook #2    │───►│   Hook #3    │───► null
  │  (useState)  │    │  (useEffect) │    │ (useMemo)    │
  ├──────────────┤    ├──────────────┤    ├──────────────┤
  │memoizedState │    │memoizedState │    │memoizedState │
  │  = count     │    │  = effect    │    │  = value     │
  │queue =       │    │              │    │              │
  │ {pending,    │    │              │    │              │
  │  dispatch}   │    │              │    │              │
  └──────────────┘    └──────────────┘    └──────────────┘
```

### useState 内部流程

```
                     ┌─ Mount 阶段 ─────────────────────────────┐
                     │                                           │
                     │  mountState(initialState)                 │
                     │    1. 创建 Hook 对象 {                     │
                     │         memoizedState: initialState,      │
                     │         queue: { pending: null, ... },    │
                     │         next: null                        │
                     │       }                                   │
                     │    2. 挂到 Fiber.memoizedState 链表       │
                     │    3. 返回 [state, dispatch]              │
                     └───────────────────────────────────────────┘

                     ┌─ Update 阶段 ────────────────────────────┐
                     │                                           │
                     │  updateState() → updateReducer()          │
                     │    1. 取出 hook.queue.pending (环形链表)   │
                     │    2. 遍历 Update 链表:                    │
                     │       newState = reducer(state, action)   │
                     │    3. 比较 newState vs 旧 state           │
                     │       - 相同 → bailout (跳过重新渲染)      │
                     │       - 不同 → markWorkInProgressReceivedUpdate() │
                     │    4. hook.memoizedState = newState       │
                     │    5. 返回 [newState, dispatch]           │
                     └───────────────────────────────────────────┘

                     ┌─ dispatch 触发更新 ──────────────────────┐
                     │                                           │
                     │  dispatchSetState(fiber, queue, action)   │
                     │    1. requestUpdateLane() → 确定优先级     │
                     │    2. 创建 Update { lane, action, ... }   │
                     │    3. Eager State 优化:                    │
                     │       如果队列为空，提前计算新状态          │
                     │       如果状态不变 → 直接返回 (不调度)      │
                     │    4. enqueueConcurrentHookUpdate()        │
                     │    5. scheduleUpdateOnFiber() → 进入调度   │
                     └───────────────────────────────────────────┘
```

### useEffect 生命周期

```
┌────────── Render Phase ──────────┐
│                                   │
│  renderWithHooks()                │
│    ├── Mount: mountEffect()       │
│    │   创建 effect = {            │
│    │     tag: HookPassive,        │
│    │     create: setup函数,        │
│    │     destroy: undefined,      │
│    │     deps: [dep1, dep2],      │
│    │   }                          │
│    │   标记 Fiber flags |= Passive │
│    │                              │
│    └── Update: updateEffect()     │
│        比较 deps:                  │
│        - 相同 → 不标记 (跳过)      │
│        - 不同 → 标记 HookHasEffect │
│                  Fiber |= Passive │
└────────────────┬──────────────────┘
                 │
                 ▼ (异步, commit 后)
┌────────── Passive Effects ───────┐
│                                   │
│  1. Unmount 阶段 (cleanup):       │
│     遍历标记了 HookHasEffect 的    │
│     effect, 调用 destroy()        │
│                                   │
│  2. Mount 阶段 (setup):           │
│     调用 create(), 保存返回值      │
│     到 effect.destroy             │
│                                   │
└───────────────────────────────────┘
```

---

## 并发特性 (Concurrent Features)

### 时间切片 (Time Slicing)

```
workLoopConcurrent(nonIdle):
┌──────────────────────────────────────────────────────────────┐
│                                                              │
│  const yieldAfter = now() + (nonIdle ? 25ms : 5ms);         │
│                                                              │
│  do {                                                        │
│    performUnitOfWork(workInProgress);  // 处理一个 Fiber      │
│  } while (workInProgress !== null && now() < yieldAfter);    │
│                                                              │
│  // 时间到 → 让出主线程                                       │
│  // Scheduler 会在下一帧继续调度                               │
│                                                              │
└──────────────────────────────────────────────────────────────┘

时间线:
─── 渲染 ─── │ 让出 │ ─── 渲染 ─── │ 让出 │ ─── 渲染 ─── │ commit │
   25ms       浏览器      25ms       浏览器      25ms
              绘制/交互              绘制/交互
```

### 可中断与恢复

```
高优先级更新打断低优先级:

时间 ──────────────────────────────────────────────────────────►

     Transition 渲染 (Lane=TransitionLane1)
     ┌──────────┐
     │ 处理中... │
     └────┬─────┘
          │  ← 用户点击！(SyncLane, 高优先级)
          │
          ▼
     中断当前渲染 → 保留 workInProgress
          │
          ▼
     ┌───────────────────┐
     │ SyncLane 渲染+提交 │  ← 立即处理点击
     └─────────┬─────────┘
               │
               ▼
     恢复 Transition 渲染 (从 prepareFreshStack 或上次中断处)
     ┌──────────────────┐
     │ 继续/重新处理...   │
     └──────────────────┘
```

### Suspense 工作流

```
                   <Suspense fallback={<Loading/>}>
                     <AsyncComponent />
                   </Suspense>

     ┌─── beginWork(AsyncComponent) ───┐
     │                                  │
     │  组件内部 throw Promise          │
     │  (use(fetch) / React.lazy)       │
     └────────────────┬─────────────────┘
                      │
                      ▼
     ┌─── throwAndUnwindWorkLoop() ────┐
     │                                  │
     │  1. 标记 SuspendedOnData         │
     │  2. 找到最近的 Suspense boundary │
     │  3. 标记 boundary 需要 fallback  │
     │  4. 注册 Promise.then(ping)      │
     └────────────────┬─────────────────┘
                      │
                      ▼
     ┌─── 渲染 fallback ──────────────┐
     │  显示 <Loading/> 组件           │
     └────────────────┬────────────────┘
                      │
                      ▼ (Promise resolve)
     ┌─── ping → 标记 RetryLane ──────┐
     │  重新调度 → 渲染真正内容         │
     └─────────────────────────────────┘
```

---

## 附录：关键函数调用链速查

### A. 首次挂载 (Mount)

```
createRoot(container)
  → createFiberRoot() → 创建 FiberRootNode + HostRoot Fiber
  
root.render(<App />)
  → updateContainer()
    → requestUpdateLane() → SyncLane
    → createUpdate({element: <App/>})
    → enqueueUpdate(rootFiber, update)
    → scheduleUpdateOnFiber(rootFiber, SyncLane)
      → ensureRootIsScheduled()
        → processRootScheduleInMicrotask()
          → performSyncWorkOnRoot()
            → renderRootSync()
              → workLoopSync()
                → performUnitOfWork() × N (遍历整棵树)
            → commitRoot()
```

### B. 状态更新 (Update)

```
setCount(newValue)  // useState dispatch
  → dispatchSetState(fiber, queue, newValue)
    → requestUpdateLane() → 根据上下文决定 Lane
    → 创建 Update 入队
    → scheduleUpdateOnFiber(fiber, lane)
      → markUpdateLaneFromFiberToRoot() → 冒泡 childLanes
      → ensureRootIsScheduled()
        → (微任务) scheduleTaskForRootDuringMicrotask()
          → getNextLanes() → 确定最高优先级工作
          → scheduleCallback(priority, performWorkOnRootViaSchedulerTask)
            → (Scheduler 调度)
              → performWorkOnRoot(root, lanes, forceSync)
                → renderRootConcurrent() / renderRootSync()
                  → workLoop → beginWork → completeWork
                → commitRoot()
```

### C. 文件关系图谱

```
ReactFiberRootScheduler.js ──── 管理调度 ──────────────┐
        │                                               │
        │ ensureRootIsScheduled()                       │
        │ scheduleTaskForRootDuringMicrotask()          │
        │                                               │
        ▼                                               │
ReactFiberWorkLoop.js ──── 工作循环 ─────────────────────┤
        │                                               │
        │ renderRootSync/Concurrent()                   │
        │ performUnitOfWork()                           │
        │ completeUnitOfWork()                          │
        │ commitRoot()                                  │
        │                                               │
        ├──►  ReactFiberBeginWork.js (递 - beginWork)   │
        │       ├── renderWithHooks() → ReactFiberHooks.js
        │       └── reconcileChildren() → ReactChildFiber.js (Diff)
        │                                               │
        ├──►  ReactFiberCompleteWork.js (归 - completeWork)
        │       └── createInstance() → ReactFiberConfig(DOM)
        │                                               │
        └──►  ReactFiberCommitWork.js (提交)             │
                ├── commitMutationEffects() → DOM 变更   │
                ├── commitLayoutEffects() → 生命周期      │
                └── commitPassiveEffects() → useEffect   │
                                                        │
Scheduler (packages/scheduler/) ◄───────────────────────┘
        │
        │ scheduleCallback() / shouldYield() / now()
        │ 基于最小堆的任务优先级队列
        └── SchedulerMinHeap.js (小顶堆实现)
```

---

## 总结

React 的核心渲染流程可以概括为：

1. **触发** — 状态变更产生 Update，分配 Lane 优先级
2. **调度** — ensureRootIsScheduled 通过微任务批处理，根据 Lane 选择 Scheduler 优先级
3. **协调** — Work Loop 深度优先遍历 Fiber 树（beginWork 递 + completeWork 归）
4. **提交** — 同步执行 DOM 变更（Mutation），运行 Layout Effects，异步清理 Passive Effects

核心设计思想：
- **Fiber 架构**：将递归变为可中断的链表遍历
- **双缓存**：current/workInProgress 无闪烁切换
- **Lane 模型**：位图表达多优先级，支持批处理和饥饿检测
- **时间切片**：每 25ms 让出主线程，保持页面响应
- **增量渲染**：通过 subtreeFlags 跳过无副作用子树
