# FiberNode 与 FiberRootNode 字段全解

> 基于本仓库 React 19.2.1 源码：
>
> - `source/packages/react-reconciler/src/ReactFiber.js`
> - `source/packages/react-reconciler/src/ReactFiberRoot.js`
> - `source/packages/react-reconciler/src/ReactInternalTypes.js`
>
> 本文中的 `FiberNode` 指 `ReactFiber.js` 里的运行时构造函数，`Fiber` 指 `ReactInternalTypes.js` 中对应的 Flow 类型；`FiberRootNode` 与 `FiberRoot` 同理。

## 1. 先看结论

`FiberNode` 表示组件树中的一个工作单元，负责保存单个组件、宿主节点或特殊边界的类型、状态、父子关系、优先级和副作用。

`FiberRootNode` 表示整个 React Root 的全局控制中心，负责连接宿主容器、持有当前 Fiber 树，并汇总整个 Root 的调度、Lane、Suspense、错误、缓存和性能信息。

```text
FiberRootNode
  │
  ├── containerInfo ──────────────> DOM 容器 #root
  │
  └── current ────────────────────> HostRoot FiberNode
                                         │
                                         ├── stateNode ─────> FiberRootNode
                                         └── child ─────────> App FiberNode
                                                                └── child ...
```

两者在根部形成双向引用：

```js
root.current = uninitializedFiber;
uninitializedFiber.stateNode = root;
```

## 2. 从一段 React 代码理解它们

```jsx
import {createRoot} from 'react-dom/client';

function Counter() {
  const [count, setCount] = useState(0);
  const buttonRef = useRef(null);

  return (
    <button ref={buttonRef} onClick={() => setCount(c => c + 1)}>
      {count}
    </button>
  );
}

const root = createRoot(document.getElementById('root'));
root.render(<Counter />);
```

这段代码内部大致形成：

```text
FiberRootNode
└── current: HostRoot Fiber
    └── child: Counter Fiber
        └── child: button Fiber
            └── child: HostText Fiber
```

- `FiberRootNode.containerInfo` 指向 `#root` DOM 容器。
- HostRoot Fiber 的 `stateNode` 指回 `FiberRootNode`。
- Counter Fiber 的 `memoizedState` 指向 `useState`、`useRef` 组成的 Hook 链表。
- Counter Fiber 的 `updateQueue` 可保存 Effect 列表。
- button Fiber 的 `stateNode` 指向真实 `HTMLButtonElement`。
- button Fiber 的 `ref` 保存 `buttonRef`。
- 点击后，Counter Fiber 的 `lanes` 被标记，Lane 再向上汇总到 `FiberRootNode.pendingLanes`。

---

## 3. FiberNode 的完整结构

源码中的核心构造结构可精简为：

```js
function FiberNode(tag, pendingProps, key, mode) {
  this.tag = tag;
  this.key = key;
  this.elementType = null;
  this.type = null;
  this.stateNode = null;

  this.return = null;
  this.child = null;
  this.sibling = null;
  this.index = 0;

  this.ref = null;
  this.refCleanup = null;

  this.pendingProps = pendingProps;
  this.memoizedProps = null;
  this.updateQueue = null;
  this.memoizedState = null;
  this.dependencies = null;

  this.mode = mode;

  this.flags = NoFlags;
  this.subtreeFlags = NoFlags;
  this.deletions = null;

  this.lanes = NoLanes;
  this.childLanes = NoLanes;
  this.alternate = null;
}
```

### 3.1 身份与节点类型字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `tag` | `WorkTag` | 标识 Fiber 的运行时种类，决定 `beginWork`、`completeWork` 和 Commit 如何处理它。常见值包括 `FunctionComponent`、`ClassComponent`、`HostRoot`、`HostComponent`、`HostText`、`SuspenseComponent`。 |
| `key` | `null \| string` | 同级子节点的稳定身份。协调数组子节点时，React 先使用 `key` 匹配旧 Fiber，再检查类型是否兼容。它不作为 props 传给组件。 |
| `elementType` | `any` | 创建 Fiber 时记录的原始 `element.type`，主要用于保持元素身份和判断能否复用。它可能仍是 `memo`、`lazy` 等包装类型。 |
| `type` | `any` | React 解析后的实际执行类型。函数组件通常是组件函数，类组件是类，HostComponent 是 `'div'` 等标签名；对于 `lazy` 等类型，它可能不同于 `elementType`。 |
| `stateNode` | `any` | Fiber 对应的本地实例，具体含义由 `tag` 决定，并不总是 DOM。 |

#### `elementType` 与 `type` 的区别

```jsx
const MemoUser = memo(User);
const element = <MemoUser />;
```

可以把两者理解为：

- `elementType` 更接近 JSX 中写下的 `MemoUser` 包装对象。
- `type` 是协调过程解析后真正需要处理的组件类型。

它们在普通函数组件中经常相同，但在 `memo`、`lazy`、热更新等场景中不能视为同一个字段。

#### `stateNode` 随 Fiber 类型变化

| Fiber `tag` | `stateNode` 通常保存什么 |
|---|---|
| `HostRoot` | `FiberRootNode` |
| `HostComponent` | 真实 DOM 节点，如 `HTMLDivElement` |
| `HostText` | 真实文本节点 |
| `ClassComponent` | 类组件实例 |
| `FunctionComponent` | 通常为 `null`，函数组件状态保存在 Hook 链表中 |
| `SuspenseComponent` | 通常不把业务实例放在这里，Suspense 状态主要在 `memoizedState` |

### 3.2 Fiber 树结构字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `return` | `Fiber \| null` | 当前工作完成后应该返回的 Fiber，通常可视为父节点。名称来自栈帧的 return address，而不是 JavaScript 的返回值。 |
| `child` | `Fiber \| null` | 第一个子 Fiber。React 只保存第一个子节点，后续子节点通过 `sibling` 串联。 |
| `sibling` | `Fiber \| null` | 下一个兄弟 Fiber。多个子节点形成单向链表。 |
| `index` | `number` | Fiber 在当前兄弟列表中的索引。列表协调时用于判断节点是否需要移动。 |

React 没有在 Fiber 上保存 `children: Fiber[]`，而是使用“第一个孩子 + 兄弟链表”：

```text
Parent.child
   │
   v
Child A ──sibling──> Child B ──sibling──> Child C
   ^                    ^                    ^
   └──── return ────────┴──── return ───────┘
```

这种结构允许 WorkLoop 用很少的指针完成深度优先遍历，并在任意 Fiber 处暂停和恢复。

### 3.3 Ref 字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `ref` | 回调 Ref、RefObject 或 `null` | 保存最近一次用于绑定该节点的 ref。Commit 阶段根据 `Ref` Flag 执行解绑和重新绑定。 |
| `refCleanup` | `null \| (() => void)` | 保存回调 ref 返回的清理函数。节点卸载或 ref 改变时执行。React 19 支持回调 ref 返回 cleanup。 |

示例：

```jsx
function Input() {
  return (
    <input
      ref={node => {
        console.log('attach', node);
        return () => console.log('cleanup');
      }}
    />
  );
}
```

此时 HostComponent Fiber 的 `ref` 保存回调，回调返回值写入 `refCleanup`。

### 3.4 Props、State 与更新字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `pendingProps` | `any` | 本轮 Render 准备处理的新 props，是 Fiber 的输入。创建 workInProgress 时由新 Element 或父组件传入。 |
| `memoizedProps` | `any` | 上一次已完成 Render 使用的 props。React 比较 `pendingProps` 与 `memoizedProps`，辅助判断是否可以 bailout。 |
| `updateQueue` | `mixed` | 更新队列，具体结构随 Fiber 类型变化。可保存类组件/HostRoot 的 Update 链表、函数组件 Effect 链表、HostComponent 的更新信息等。 |
| `memoizedState` | `any` | 上一次完成 Render 后保留的状态。函数组件中是 Hook 链表头，类组件中是 state，HostRoot 中是 RootState，Suspense 中是挂起状态。 |
| `dependencies` | `Dependencies \| null` | 当前 Fiber 订阅的外部依赖，最典型的是 Context。Context 变化时，React 用它找到真正依赖该 Context 的 Fiber。 |

#### `pendingProps` 与 `memoizedProps`

```jsx
<UserCard name="Ada" />
```

更新为：

```jsx
<UserCard name="Grace" />
```

Render 开始时可能是：

```text
pendingProps  = {name: 'Grace'}
memoizedProps = {name: 'Ada'}
```

本轮完成后，workInProgress Fiber 的 `memoizedProps` 会记录 `{name: 'Grace'}`。

#### `memoizedState` 随 Fiber 类型变化

| Fiber 类型 | `memoizedState` |
|---|---|
| 函数组件 | 第一个 Hook，后续 Hook 通过 `hook.next` 相连 |
| 类组件 | 已计算完成的组件 state |
| HostRoot | `{element, isDehydrated, cache}` |
| Suspense | `null` 表示展示主内容；非空对象通常表示边界处于挂起/降级状态 |
| Offscreen | Offscreen 可见性、缓存池等状态 |

函数组件示例：

```jsx
function Example() {
  const [count] = useState(0);
  const ref = useRef(null);
  useEffect(() => {}, []);
  return <div ref={ref}>{count}</div>;
}
```

对应关系不是“Fiber 上一个字段对应一个 Hook”，而是：

```text
FunctionComponent Fiber.memoizedState
  -> useState Hook
  -> useRef Hook
  -> useEffect Hook
```

### 3.5 运行模式字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `mode` | `TypeOfMode` | 描述该 Fiber 及子树启用的运行模式，是位掩码。可包含并发、Strict Mode、Profiler 等模式信息。子 Fiber 创建时通常继承父 Fiber 的 mode。 |

`mode` 是“这棵子树以什么规则运行”，`tag` 是“当前节点是什么类型”，不要混淆。

### 3.6 Commit 副作用字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `flags` | `Flags` | 当前 Fiber 自身需要在 Commit 中执行的操作。常见语义包括插入、更新、删除、Ref、Layout Effect、Passive Effect。 |
| `subtreeFlags` | `Flags` | 当前 Fiber 整个子树中 `flags` 的聚合。CompleteWork 自底向上冒泡，Commit 可用它快速跳过没有相关副作用的子树。 |
| `deletions` | `Array<Fiber> \| null` | 本轮协调中需要删除的直接子 Fiber 列表。删除节点已不在新 child 链中，所以单独保存在父 Fiber 上供 Commit 使用。 |

示例：

```jsx
function List({show}) {
  return <section>{show ? <p>内容</p> : null}</section>;
}
```

从 `show=true` 更新到 `false` 时：

- `p` 不会进入新的 child 链。
- 父 Fiber 的 `deletions` 记录旧 `p` Fiber。
- 父 Fiber 被标记删除相关 Flag。
- Commit 阶段执行 DOM 移除和卸载清理。

### 3.7 Lane 优先级字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `lanes` | `Lanes` | 当前 Fiber 自身仍有待处理的更新 Lane。React 用它判断本轮 `renderLanes` 是否包含当前节点的工作。 |
| `childLanes` | `Lanes` | 所有后代 Fiber 待处理 Lane 的聚合。即使当前 Fiber 自身 props 未变，只要 `childLanes` 与本轮 Lane 相交，React 仍需进入子树。 |

```jsx
function Parent() {
  return <Child />;
}

function Child() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}
```

Child 更新时：

```text
Child.lanes       |= updateLane
Parent.childLanes |= updateLane
HostRoot.childLanes |= updateLane
root.pendingLanes |= updateLane
```

父组件本身可能 bailout，但不能跳过包含更新的 Child 子树。

### 3.8 双缓冲字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `alternate` | `Fiber \| null` | 指向另一棵树中代表同一组件实例的 Fiber。current Fiber 与 workInProgress Fiber 互为 alternate。 |

```text
current Fiber <──────── alternate ────────> workInProgress Fiber
  已提交状态                                  正在计算的新状态
```

第一次创建节点时可能没有 `alternate`。节点经历更新后通常形成一对 Fiber，并在后续更新中复用，避免每次都分配新对象。

### 3.9 Profiler 条件字段

仅在 `enableProfilerTimer` 开启时创建：

| 字段 | 作用 |
|---|---|
| `actualDuration` | 本次更新中该 Fiber 及后代实际花费的 Render 时间。发生 bailout 的子树不会像重新 Render 那样累计。 |
| `actualStartTime` | 当前 Fiber 在本轮 Render 中开始工作的时间。未开始时使用特殊初始值。 |
| `selfBaseDuration` | 最近一次完整 Render 中 Fiber 自身的基准耗时，不包含子树。用于估算没有 memo 优化时的成本。 |
| `treeBaseDuration` | 当前 Fiber 与所有后代基准耗时之和，在 Complete 阶段向上冒泡。 |

这些字段支持 React Profiler，不参与 UI 正确性判断。

### 3.10 开发模式调试字段

仅在 `__DEV__` 下创建：

| 字段 | 作用 |
|---|---|
| `_debugInfo` | 附加调试信息，例如服务端组件或异步来源提供的调试元数据。 |
| `_debugOwner` | 记录创建当前元素的 Owner 信息，用于组件栈、警告和 DevTools。 |
| `_debugStack` | 保存与元素创建位置相关的 Error/Stack 信息，帮助输出开发警告。 |
| `_debugTask` | 与调试控制台任务相关的信息，用于更清晰地组织异步或组件日志。 |
| `_debugNeedsRemount` | 热更新等开发流程要求强制重新挂载该 Fiber 时使用。 |
| `_debugHookTypes` | 记录上一次 Render 的 Hook 类型顺序，用于检测 Hook 调用顺序发生变化。 |

开发模式还会在条件允许时调用 `Object.preventExtensions(this)`，帮助避免运行中随意给 Fiber 增加未声明字段，并稳定对象形状。

---

## 4. FiberRootNode 的完整结构

`FiberRootNode` 不是组件树中的普通节点，而是整个 Root 的控制对象。其字段可以分为宿主连接、Root 调度、Lane 状态、Suspense、缓存、错误、Transition 和开发工具几类。

### 4.1 Root 身份与宿主连接

| 字段 | 类型 | 作用 |
|---|---|---|
| `tag` | `RootTag` | Root 类型。当前特性配置禁用 Legacy Mode 时会强制使用 `ConcurrentRoot`。 |
| `containerInfo` | `Container` | Renderer 提供的宿主根容器。React DOM 中通常是 DOM Element、Document 或 DocumentFragment。 |
| `pendingChildren` | `any` | Persistent Renderer 使用的待提交子树。React DOM 采用 Mutation 模式时通常不依赖它。 |
| `current` | `Fiber` | 当前已经提交并代表屏幕内容的 HostRoot Fiber，是整棵 current Fiber 树的入口。 |

注意 `createRoot()` 返回给业务代码的 `ReactDOMRoot` 包装对象并不等于 `FiberRootNode`。公共对象内部持有 internal root，真正的调度状态保存在这里。

### 4.2 Suspense 唤醒与延迟提交

| 字段 | 类型 | 作用 |
|---|---|---|
| `pingCache` | `WeakMap/Map<Wakeable, Set<...>> \| null` | 记录已经给 Promise/Thenable 注册过的 ping listener 及对应 Lane，避免重复订阅。资源完成时用来唤醒 Root。 |
| `timeoutHandle` | Timeout Handle | 保存延迟 fallback 或延迟 Commit 使用的定时器句柄。新工作取代旧延迟任务时可取消。 |
| `cancelPendingCommit` | `null \| (() => void)` | 某些宿主环境把 Commit 推迟到资源准备后执行；该函数用于取消已安排但尚未发生的 Commit。 |
| `shellSuspendCounter` | `number` | 统计 Root Shell 连续挂起情况，用于检测反复因未缓存 Promise 等原因造成的无限挂起。 |

Suspense 示例：

```jsx
<Suspense fallback={<Spinner />}>
  <Profile userPromise={promise} />
</Suspense>
```

`promise` 挂起后会进入 Root 的 ping 管理；完成时对应 Lane 从“挂起但不可运行”变成可重试状态。

### 4.3 顶层 Context 字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `context` | `Object \| null` | Root 当前生效的顶层旧 Context，主要服务于兼容 API，如 `renderSubtreeIntoContainer`。 |
| `pendingContext` | `Object \| null` | 下一次 Render 准备采用的新顶层 Context；进入 HostRoot BeginWork 时转为当前 Context。 |

这里主要是 Legacy Context 兼容状态，不等同于现代 `createContext` Consumer 依赖；现代 Context 依赖主要记录在各 Fiber 的 `dependencies` 中。

### 4.4 Root 调度链与 Scheduler 字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `next` | `FiberRoot \| null` | 把所有有待处理工作的 Root 串成链表。Root Scheduler 在微任务中遍历该链表。 |
| `callbackNode` | `any` | Scheduler 为该 Root 安排的当前回调任务节点。用于复用或取消已有任务。同步任务通常不一定对应普通 Scheduler Node。 |
| `callbackPriority` | `Lane` | `callbackNode` 对应的调度优先级。若新工作的优先级没有变化，可复用现有回调。 |

多 Root 页面示例：

```jsx
createRoot(headerContainer).render(<Header />);
createRoot(mainContainer).render(<App />);
```

Header Root 和 Main Root 各自拥有独立的 FiberRootNode；当二者都有工作时，可通过 `next` 进入同一轮 Root 调度扫描。

### 4.5 Root Lane 总账

| 字段 | 类型 | 作用 |
|---|---|---|
| `expirationTimes` | `LaneMap<number>` | 每个 Lane 的过期时间。等待过久的工作会被标记为 expired，避免低优先级任务长期饥饿。 |
| `pendingLanes` | `Lanes` | Root 上所有尚未完成的 Lane 集合，是 Root 当前“还有哪些工作”的总账。 |
| `suspendedLanes` | `Lanes` | 因 Suspense/资源等待而被阻塞的 Lane。没有 ping 前通常不能直接重试。 |
| `pingedLanes` | `Lanes` | 原本 suspended，但对应 Promise 已完成、现在可重试的 Lane。 |
| `warmLanes` | `Lanes` | 已经尝试过或被预热的挂起 Lane，帮助 React 在选择下一批工作时避免无意义地反复立即重试冷/热状态相同的任务。 |
| `expiredLanes` | `Lanes` | 已超过过期时间的 Lane。调度时会被提升为必须尽快同步完成的工作。 |
| `indicatorLanes` | `Lanes` | 开启默认 Transition Indicator 时，记录需要显示默认 pending 指示器的 Transition Lane。 |
| `errorRecoveryDisabledLanes` | `Lanes` | 标记不应继续使用某些并发错误恢复路径的 Lane，避免恢复流程反复失败或产生循环。 |
| `hiddenUpdates` | `LaneMap<Array<ConcurrentUpdate> \| null>` | 按 Lane 保存发生在隐藏 Offscreen 子树中的更新。隐藏期间可降级/推迟，重新显示时再恢复正确优先级。 |

一次更新的 Lane 传播：

```text
dispatchSetState
  -> update.lane
  -> sourceFiber.lanes
  -> ancestor.childLanes
  -> root.pendingLanes
  -> getNextLanes(root)
```

Root 上的这些字段不是某个组件的状态，而是整个应用根的调度视图。

### 4.6 Lane 纠缠字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `entangledLanes` | `Lanes` | Root 上所有存在关联约束的 Lane 集合。选中其中一个 Lane 时，可能必须同时处理与它纠缠的 Lane。 |
| `entanglements` | `LaneMap<Lanes>` | 按单个 Lane 记录它与哪些其他 Lane 纠缠。用于扩展本轮真正需要一起 Render 的 Lane 集合。 |

“纠缠”表示两个更新虽然属于不同 Lane，但为了状态一致性不能独立提交。常见于 Transition 或同一异步动作中的相关更新。

### 4.7 Cache 字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `pooledCache` | `Cache \| null` | Render 期间供新挂载边界临时使用的 Root 级缓存池。它与 HostRoot `memoizedState.cache` 生命周期不同。 |
| `pooledCacheLanes` | `Lanes` | 仍在使用 `pooledCache` 的 Lane 集合。当相关 Lane 全部完成或放弃后，Root 才能释放缓存引用。 |

创建 Root 时，同一个初始 Cache 会分别被 RootState 与 pooled cache retain；后续根据 Render/Commit 结果转移或释放。

### 4.8 ID、表单与错误处理字段

| 字段 | 类型 | 作用 |
|---|---|---|
| `identifierPrefix` | `string` | 为 `useId`、View Transition 等生成的 ID 增加 Root 前缀。多 Root 或多服务端流页面可用它避免 ID 冲突。 |
| `formState` | `ReactFormState \| null` | Hydration 时提供给 Action/Form State Hook 的服务端表单状态，用于把服务端提交结果与客户端 Hook 对齐。 |
| `onUncaughtError` | 函数 | 处理未被 Error Boundary 捕获、最终到达 Root 的错误。 |
| `onCaughtError` | 函数 | 处理已被 Error Boundary 捕获的错误，并携带组件栈和边界信息。 |
| `onRecoverableError` | 函数 | 处理 React 可以自动恢复的错误，例如某些 Hydration mismatch。 |

示例：

```jsx
createRoot(container, {
  identifierPrefix: 'main-',
  onUncaughtError(error, info) {
    reportFatal(error, info.componentStack);
  },
  onCaughtError(error, info) {
    reportBoundaryError(error, info.componentStack);
  },
  onRecoverableError(error, info) {
    reportRecoverable(error, info.componentStack);
  },
});
```

这些回调最终存入 FiberRootNode，而不是普通 Fiber。

### 4.9 默认 Transition Indicator 条件字段

仅在 `enableDefaultTransitionIndicator` 开启时创建：

| 字段 | 作用 |
|---|---|
| `onDefaultTransitionIndicator` | Renderer/Root 提供的回调，用于启动默认 Transition 等待指示器。 |
| `pendingIndicator` | 保存指示器对应的清理函数；相关 Indicator Lane 全部完成时执行并清空。 |

### 4.10 Hydration 回调条件字段

仅在 `enableSuspenseCallback` 开启时创建：

| 字段 | 作用 |
|---|---|
| `hydrationCallbacks` | 保存 `onHydrated`、`onDeleted` 等 Suspense Hydration 回调，在边界完成 Hydration 或被删除时通知宿主。 |

### 4.11 View Transition 与 Gesture Transition 字段

| 字段 | 启用条件 | 作用 |
|---|---|---|
| `transitionTypes` | `enableViewTransition` | 暂存当前 Root 收集到的 View Transition 类型，Commit/View Transition 流程消费后清空。 |
| `pendingGestures` | `enableGestureTransition` | 等待执行的手势 Transition 链表或任务。 |
| `stoppingGestures` | `enableGestureTransition` | 正在停止或收尾的手势 Transition。 |
| `gestureClone` | `enableGestureTransition` | 手势驱动 View Transition 时使用的宿主克隆实例。 |

这些属于 React 19.2 源码中的实验性能力，字段存在性由 Feature Flag 决定，不应作为稳定公共 API 理解。

### 4.12 Transition Tracing 字段

| 字段 | 作用 |
|---|---|
| `incompleteTransitions` | 从 Transition 映射到 Tracing Marker 状态，记录仍有 Suspense Boundary 未完成的 Transition。构造器中始终初始化为 `Map`。 |
| `transitionCallbacks` | 开启 `enableTransitionTracing` 时保存 Transition 开始、进度、完成和不完整等追踪回调。 |
| `transitionLanes` | `LaneMap<Set<Transition> \| null>`，记录每个 Lane 包含哪些被追踪的 Transition。 |

它们服务于性能追踪和可观测性，不负责决定组件最终渲染内容。

### 4.13 Profiler Commit 字段

仅在 `enableProfilerTimer && enableProfilerCommitHooks` 时创建：

| 字段 | 作用 |
|---|---|
| `effectDuration` | Root 本次 Commit 中 Layout/相关 Effect 的累计耗时。 |
| `passiveEffectDuration` | Root 本次 Passive Effect Flush 的累计耗时。 |

Fiber 上的 Profiler 字段主要统计 Render，Root 上这两个字段主要汇总 Commit Effect。

### 4.14 DevTools Updater Tracking 字段

仅在 `enableUpdaterTracking` 时创建：

| 字段 | 作用 |
|---|---|
| `memoizedUpdaters` | 保存与最近一次提交相关的更新来源 Fiber，供 DevTools Profiler 展示“哪些组件触发了更新”。 |
| `pendingUpdatersLaneMap` | 按 Lane 保存触发该 Lane 更新的 Fiber 集合；Lane 被选中或提交时再转入追踪结果。 |

### 4.15 开发模式字段

| 字段 | 作用 |
|---|---|
| `_debugRootType` | 仅 `__DEV__` 使用，标记 Root 来自 `createRoot()`、`hydrateRoot()` 或旧的 `render()`/`hydrate()`。 |

---

## 5. 当前版本没有 `finishedWork` 与 `finishedLanes`

许多旧版 React 源码文章会列出：

```js
root.finishedWork
root.finishedLanes
```

但本仓库 React 19.2.1 的 `FiberRootNode` 构造器和 `FiberRoot` 类型中没有这两个字段。

当前实现中，完成树可直接从下面的位置取得：

```js
const finishedWork = root.current.alternate;
```

随后 `finishedWork`、`finishedLanes` 作为局部变量或函数参数传入 `commitRootWhenReady`、`commitRoot` 等流程，而不是长期挂在 Root 对象上。

阅读源码时应以当前 `ReactInternalTypes.js` 和构造器实际初始化字段为准，不要把旧版本字段表直接套到 React 19.2.1。

---

## 6. FiberRootNode 与 FiberNode 的核心区别

| 对比维度 | FiberNode | FiberRootNode |
|---|---|---|
| 表示对象 | 一个组件、DOM 节点、文本、Suspense 边界或其他工作单元 | 一个完整 React Root |
| 数量 | 组件树中通常有大量 Fiber | 每次 `createRoot`/`hydrateRoot` 对应一个 |
| 是否位于 Fiber 树中 | 是，通过 `return/child/sibling` 组成树 | 否，它是 Fiber 树外部的控制对象 |
| 树入口 | 普通 Fiber 不负责持有整个树入口 | `current` 指向 HostRoot Fiber |
| 宿主实例 | `stateNode` 按 tag 指向 DOM、类实例或 Root | `containerInfo` 指向宿主根容器 |
| 状态范围 | 当前组件或节点的 props、state、Hook、Context 依赖 | 整个 Root 的 Lane、Scheduler、Suspense、错误、缓存和追踪状态 |
| 优先级字段 | `lanes`、`childLanes` | `pendingLanes`、`suspendedLanes`、`pingedLanes`、`expiredLanes` 等全局 Lane 总账 |
| 副作用字段 | `flags`、`subtreeFlags`、`deletions` | 不保存单节点 DOM 副作用，负责决定何时 Render/Commit 整棵完成树 |
| 双缓冲 | `alternate` 连接 current 与 workInProgress Fiber | Root 自身没有 alternate；它通过 `current` 指向当前树 |
| 调度任务 | 不直接持有 Scheduler Task | `callbackNode`、`callbackPriority` 持有 Root 级调度任务 |
| 生命周期 | 可随协调新增、复用、删除 | 通常从创建 Root 持续到 Root 卸载 |

一句话概括：

> FiberNode 是“一个节点要做什么工作”，FiberRootNode 是“整个应用根还有哪些工作、先做什么、何时提交”。

## 7. 为什么需要 HostRoot Fiber，不能让 FiberRootNode 直接当树根

FiberRootNode 和 HostRoot Fiber 分工不同：

1. FiberRootNode 保存 Renderer 容器和全局调度状态。
2. HostRoot Fiber 参与统一的 Fiber WorkLoop。
3. 根更新也需要 `updateQueue`、`memoizedState`、`lanes`、`flags` 和 `alternate`。
4. 如果 FiberRootNode 直接充当 Fiber，就会把 Root 全局控制状态与节点 Render 状态混在一起。

创建 Root 时的关键源码关系：

```js
const root = new FiberRootNode(...);
const uninitializedFiber = createHostRootFiber(tag, isStrictMode);

root.current = uninitializedFiber;
uninitializedFiber.stateNode = root;

uninitializedFiber.memoizedState = {
  element: initialChildren,
  isDehydrated: hydrate,
  cache: initialCache,
};

initializeUpdateQueue(uninitializedFiber);
```

因此：

- `root.render(<App />)` 的更新进入 HostRoot Fiber 的 `updateQueue`。
- HostRoot Fiber 像其他 Fiber 一样参加 BeginWork、CompleteWork 和双缓冲。
- WorkLoop 到达顶部后，可通过 HostRoot Fiber 的 `stateNode` 找回 FiberRootNode。
- FiberRootNode 再负责登记 Lane、安排 Scheduler Task 和控制 Commit。

## 8. 一次 setState 中字段如何协作

```jsx
function Counter() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}
```

点击后的字段变化可以按下面理解：

```text
1. 创建 Hook Update
   update.action = c => c + 1
   update.lane   = 本次更新 Lane

2. 标记来源 Fiber
   CounterFiber.lanes |= lane

3. 向祖先冒泡
   ancestor.childLanes |= lane

4. 到达 HostRoot Fiber
   HostRoot.stateNode === FiberRootNode

5. 标记 Root
   root.pendingLanes |= lane

6. 安排任务
   root.callbackPriority = 选中的 Lane 优先级
   root.callbackNode     = Scheduler Task

7. Render workInProgress
   current.alternate <-> workInProgress
   pendingProps、updateQueue、memoizedState 被处理
   flags、subtreeFlags 记录提交工作

8. Commit
   执行 DOM 更新、Ref、Effect
   root.current = finishedWork
```

## 9. 字段速查表

### FiberNode 核心字段分组

| 分组 | 字段 |
|---|---|
| 身份 | `tag`、`key`、`elementType`、`type`、`stateNode` |
| 树结构 | `return`、`child`、`sibling`、`index` |
| Ref | `ref`、`refCleanup` |
| 输入与状态 | `pendingProps`、`memoizedProps`、`updateQueue`、`memoizedState`、`dependencies` |
| 模式 | `mode` |
| Commit | `flags`、`subtreeFlags`、`deletions` |
| 优先级 | `lanes`、`childLanes` |
| 双缓冲 | `alternate` |
| Profiler | `actualDuration`、`actualStartTime`、`selfBaseDuration`、`treeBaseDuration` |
| DEV | `_debugInfo`、`_debugOwner`、`_debugStack`、`_debugTask`、`_debugNeedsRemount`、`_debugHookTypes` |

### FiberRootNode 字段分组

| 分组 | 字段 |
|---|---|
| Root 与宿主 | `tag`、`containerInfo`、`pendingChildren`、`current` |
| Suspense/延迟 | `pingCache`、`timeoutHandle`、`cancelPendingCommit`、`shellSuspendCounter` |
| Context | `context`、`pendingContext` |
| Root 调度 | `next`、`callbackNode`、`callbackPriority` |
| Lane 总账 | `expirationTimes`、`hiddenUpdates`、`pendingLanes`、`suspendedLanes`、`pingedLanes`、`warmLanes`、`expiredLanes`、`indicatorLanes`、`errorRecoveryDisabledLanes` |
| Lane 纠缠 | `entangledLanes`、`entanglements` |
| Cache | `pooledCache`、`pooledCacheLanes` |
| ID/表单/错误 | `identifierPrefix`、`formState`、`onUncaughtError`、`onCaughtError`、`onRecoverableError` |
| 默认 Indicator | `onDefaultTransitionIndicator`、`pendingIndicator` |
| Hydration | `hydrationCallbacks` |
| View/Gesture Transition | `transitionTypes`、`pendingGestures`、`stoppingGestures`、`gestureClone` |
| Transition Tracing | `incompleteTransitions`、`transitionCallbacks`、`transitionLanes` |
| Profiler Commit | `effectDuration`、`passiveEffectDuration` |
| DevTools 更新追踪 | `memoizedUpdaters`、`pendingUpdatersLaneMap` |
| DEV | `_debugRootType` |

## 10. 推荐源码阅读顺序

1. `source/packages/react-reconciler/src/ReactInternalTypes.js`：先看 `Fiber` 与 `FiberRoot` 的完整类型。
2. `source/packages/react-reconciler/src/ReactFiber.js`：看 Fiber 构造、`createWorkInProgress` 和各种 `createFiberFrom*`。
3. `source/packages/react-reconciler/src/ReactFiberRoot.js`：看 Root 创建和 HostRoot 双向绑定。
4. `source/packages/react-reconciler/src/ReactFiberConcurrentUpdates.js`：看 Lane 如何从 Fiber 向 Root 传播。
5. `source/packages/react-reconciler/src/ReactFiberLane.js`：看 Root 上各 Lane 字段如何变化。
6. `source/packages/react-reconciler/src/ReactFiberRootScheduler.js`：看 `next`、`callbackNode`、`callbackPriority`。
7. `source/packages/react-reconciler/src/ReactFiberWorkLoop.js`：看 Render、Suspense、Commit 如何消费这些字段。
