# 精通 React 需要具备哪些能力

> 精通 React 不等于记住所有 API，也不等于能回答 Fiber 面试题。
>
> 真正的“精通”是：能够使用 React 稳定交付复杂产品，解释代码为什么这样运行，在出现性能、状态、并发、服务端渲染和工程问题时快速定位原因，并能做出合理的架构取舍。

## 1. 能力全景

一个成熟的 React 工程师通常需要具备以下八类能力：

| 能力层 | 核心问题 |
|---|---|
| JavaScript 与浏览器基础 | React 运行在什么环境中？ |
| React 编程模型 | 如何正确地描述 UI 和组织组件？ |
| 状态与数据流 | 状态应该放在哪里，如何保持一致？ |
| React 运行原理 | 一次更新为什么会产生这样的结果？ |
| 性能优化 | 卡顿和重复渲染发生在哪里？ |
| 工程化与质量保障 | 如何让大型项目长期可维护？ |
| 应用架构能力 | 如何划分模块、边界和职责？ |
| 调试、源码与技术决策 | 如何解决未知问题并选择合适方案？ |

可以将成长过程理解为：

```text
会写组件
  -> 能独立完成业务
  -> 能维护复杂状态
  -> 能定位渲染和性能问题
  -> 能设计大型 React 应用
  -> 能解释原理并做技术决策
```

---

## 2. JavaScript、TypeScript 与浏览器基础

React 是 JavaScript UI 运行时。基础能力不足时，很多被误认为是 React 的问题，实际来自闭包、引用、异步任务或浏览器渲染机制。

### 2.1 JavaScript 核心能力

需要熟练掌握：

- 词法作用域、闭包和函数执行上下文。
- 对象引用、不可变更新与浅比较。
- 原型、类、模块系统和动态导入。
- Promise、`async/await`、微任务和宏任务。
- 数组高阶方法、迭代器和常用数据结构。
- 函数式编程中的纯函数、组合与副作用隔离。

React 中常见的闭包问题：

```jsx
function Counter() {
  const [count, setCount] = useState(0);

  function handleClick() {
    setTimeout(() => {
      // 这里捕获的是创建 handleClick 那次 Render 中的 count。
      console.log(count);
    }, 1000);
  }

  return <button onClick={handleClick}>{count}</button>;
}
```

需要理解：组件每次 Render 都产生一组新的局部变量和事件处理函数，旧函数会保留对应 Render 的闭包。

### 2.2 TypeScript 能力

大型 React 项目至少需要掌握：

- Props、组件返回值和事件类型。
- 泛型组件与泛型 Hook。
- 联合类型、判别联合与类型收窄。
- `unknown`、`never`、类型守卫和断言边界。
- Utility Types、条件类型和映射类型。
- API DTO、领域模型与 UI Model 的类型隔离。

```tsx
type RequestState<T> =
  | {status: 'idle'}
  | {status: 'loading'}
  | {status: 'success'; data: T}
  | {status: 'error'; error: Error};

function UserPanel({state}: {state: RequestState<User>}) {
  switch (state.status) {
    case 'idle':
      return null;
    case 'loading':
      return <Spinner />;
    case 'success':
      return <Profile user={state.data} />;
    case 'error':
      return <ErrorMessage error={state.error} />;
  }
}
```

比起大量可选字段，判别联合更准确地表达 UI 状态机。

### 2.3 浏览器能力

需要理解：

- DOM、事件捕获与冒泡、事件委托。
- Style、Layout、Paint、Composite 渲染流水线。
- 主线程、Web Worker 和任务调度。
- HTTP 缓存、资源优先级与浏览器缓存。
- History、URL、表单、焦点和可访问性。
- Performance、Memory、Network 等开发者工具。

掌握标准：遇到页面卡顿时，能区分它来自 React Render、DOM Commit、样式计算、布局、绘制、网络还是业务计算。

---

## 3. React 编程模型

### 3.1 理解声明式 UI

组件不是“执行 DOM 操作的函数”，而是当前 props、state、context 到 UI 描述的映射。

```jsx
function SubmitButton({status}) {
  return (
    <button disabled={status === 'submitting'}>
      {status === 'submitting' ? '提交中…' : '提交'}
    </button>
  );
}
```

开发者描述不同状态下 UI 应该是什么，React 负责协调前后两次描述。

### 3.2 能设计组件边界

应该能够判断：

- 什么内容应拆成组件。
- 状态和行为应该属于谁。
- 哪些组件负责业务，哪些组件负责展示。
- 何时使用组合，何时传递配置。
- 如何避免“万能组件”和过度抽象。

好的组件通常具有明确职责和稳定接口：

```jsx
function UserPage() {
  const userQuery = useUserQuery();

  return (
    <PageLayout>
      <UserHeader user={userQuery.data} />
      <UserActivity userId={userQuery.data.id} />
    </PageLayout>
  );
}
```

### 3.3 熟练使用 Hooks

不仅要知道 API，还要理解使用边界：

- `useState`：组件本地状态。
- `useReducer`：复杂状态转移与事件驱动状态。
- `useRef`：跨 Render 保存可变值或访问宿主实例。
- `useEffect`：与外部系统同步。
- `useLayoutEffect`：绘制前测量和同步布局。
- `useMemo`、`useCallback`：基于依赖的缓存，不是默认必需品。
- `useContext`：读取组件树中的共享依赖。
- `useTransition`、`useDeferredValue`：区分紧急和非紧急 UI 更新。
- `useSyncExternalStore`：可靠订阅外部 Store。
- `use`、Suspense：读取异步资源或 Context。

### 3.4 能设计自定义 Hook

自定义 Hook 应封装可复用的状态逻辑和外部同步，而不是单纯把若干行代码挪到另一个文件。

```jsx
function useOnlineStatus() {
  return useSyncExternalStore(
    callback => {
      window.addEventListener('online', callback);
      window.addEventListener('offline', callback);
      return () => {
        window.removeEventListener('online', callback);
        window.removeEventListener('offline', callback);
      };
    },
    () => navigator.onLine,
    () => true,
  );
}
```

掌握标准：Hook 的输入、输出、订阅生命周期和错误行为清晰，可以独立测试，不泄露不必要的实现细节。

### 3.5 正确理解 Effect

精通 React 的重要标志之一，是不会把所有逻辑都放进 Effect。

以下内容通常不需要 Effect：

- 根据 props/state 计算派生数据。
- 响应用户点击执行操作。
- 在状态变化后再设置另一个可同步计算的状态。
- 为了“监听变量变化”而模拟其他框架的 watch。

```jsx
// 不需要 Effect。
function Cart({items}) {
  const total = items.reduce((sum, item) => sum + item.price, 0);
  return <span>{total}</span>;
}
```

Effect 应主要用于与 React 外部系统同步，例如网络连接、DOM API、第三方组件、订阅和定时器。

---

## 4. 状态与数据流设计

### 4.1 能判断状态应该放在哪里

需要区分：

| 状态类型 | 常见位置 |
|---|---|
| 临时交互状态 | 当前组件 `useState` |
| 多个兄弟共享状态 | 提升到最近共同父组件 |
| 跨层但更新不频繁的依赖 | Context |
| 复杂业务状态 | Reducer、领域 Store |
| 服务端远程数据 | Query/缓存层 |
| URL 可表达状态 | 路由和查询参数 |
| 表单输入与校验 | 表单状态模型或表单库 |

精通者不会看到“跨组件共享”就立即引入全局状态库。

### 4.2 避免冗余和矛盾状态

```jsx
// 冗余：fullName 可以由另外两个状态计算。
const [firstName, setFirstName] = useState('Ada');
const [lastName, setLastName] = useState('Lovelace');
const [fullName, setFullName] = useState('Ada Lovelace');
```

更合理：

```jsx
const [firstName, setFirstName] = useState('Ada');
const [lastName, setLastName] = useState('Lovelace');
const fullName = `${firstName} ${lastName}`;
```

状态越少，不一致的可能性越低。

### 4.3 使用状态机思维

复杂交互不应由大量互相矛盾的布尔值表达：

```jsx
// 可能出现 loading=true 且 success=true。
const [loading, setLoading] = useState(false);
const [success, setSuccess] = useState(false);
const [failed, setFailed] = useState(false);
```

可以改为互斥状态：

```jsx
const [status, setStatus] = useState('idle');
// idle | submitting | success | error
```

更复杂时使用 Reducer：

```jsx
function reducer(state, event) {
  switch (event.type) {
    case 'SUBMIT':
      return {...state, status: 'submitting'};
    case 'RESOLVE':
      return {...state, status: 'success', data: event.data};
    case 'REJECT':
      return {...state, status: 'error', error: event.error};
    default:
      return state;
  }
}
```

### 4.4 区分客户端状态和服务端状态

远程数据通常具有缓存、过期、请求去重、重试、分页、乐观更新和失效刷新等语义。仅用 `useEffect + useState` 可以完成简单请求，但很难稳定管理大型应用的服务端状态。

需要理解：

- Cache Key 的设计。
- Stale 与 Fresh 的区别。
- 请求竞态与取消。
- 乐观更新和失败回滚。
- 分页、无限列表与预取。
- SSR/Hydration 时缓存如何传递。

---

## 5. React 运行原理

精通不要求每天修改 React 源码，但应能用内部模型解释常见行为。

### 5.1 Element、Component、Fiber 与 DOM

必须区分：

- React Element：一次 UI 描述。
- Component：产生 UI 描述的函数或类。
- Fiber：React 内部持久化的工作单元。
- DOM Node：浏览器中的宿主实例。

它们不是同一个对象，也不是一一等价的生命周期。

### 5.2 Reconciliation 与 key

需要理解 React 主要根据 `key` 和 `type` 判断 Fiber 是否可以复用。

```jsx
{users.map(user => (
  <UserRow key={user.id} user={user} />
))}
```

能够解释：

- 为什么索引 key 在插入、删除、排序后可能串状态。
- 为什么改变 key 可以主动重置组件状态。
- 为什么相同位置由不同 type 替换会丢失原状态。

### 5.3 Render 与 Commit

需要明确：

- Render 阶段计算下一棵 Fiber 树，可以被中断或重做。
- Commit 阶段修改 DOM、绑定 Ref、运行 Layout Effect，不可被中断。
- Passive Effect 通常在提交和绘制之后执行。
- 组件函数执行不等于 DOM 已经更新。

### 5.4 Hook 数据结构与闭包

能够解释：

- Hook 状态为什么依赖固定调用顺序。
- `useState` 状态为什么不会因函数重新执行而丢失。
- `setState` 为什么创建更新而不是直接修改变量。
- 为什么事件处理函数会捕获某一次 Render 的 state。
- 函数式更新为什么能连续处理多次更新。

### 5.5 Lane、批处理与调度

需要建立以下模型：

- Update 携带 Lane。
- Fiber 的 `lanes` 和 `childLanes` 标记节点及子树工作。
- FiberRoot 的 `pendingLanes` 汇总整个 Root 的工作。
- 自动批处理减少重复 Render 和中间状态。
- Scheduler 和并发 WorkLoop 让低优先级 Render 可以让出主线程。
- Transition 改变更新紧迫度，不是让 JavaScript 自动进入另一个线程。

### 5.6 Suspense、Error Boundary 与 Hydration

需要理解三者解决不同问题：

| 机制 | 解决的问题 |
|---|---|
| Suspense | 子树暂时没有准备好 |
| Error Boundary | 子树 Render 或生命周期失败 |
| Hydration | 客户端复用服务端 HTML 并恢复交互 |

能够定位 Hydration mismatch，理解首屏输出、选择性 Hydration、事件重放和流式 SSR 的基本关系。

---

## 6. 性能分析与优化

### 6.1 先测量，再优化

应该熟练使用：

- React DevTools Profiler。
- Browser Performance 面板。
- Network、Memory 和 Coverage 面板。
- User Timing、Web Vitals 和线上监控。

分析性能时至少回答：

1. 哪个用户操作慢？
2. 时间消耗在网络、JavaScript、React Render、Commit 还是浏览器绘制？
3. 哪些组件重新 Render，原因是什么？
4. 优化后指标改善了多少？

### 6.2 理解重新 Render 不等于 DOM 更新

组件函数重新执行后，React 可能发现输出没有宿主差异，因此不修改 DOM。性能分析不能只看“Render 次数”，还要看每次 Render 的成本和 Commit 成本。

### 6.3 正确使用 memoization

需要理解：

- `memo` 缓存组件渲染结果。
- `useMemo` 缓存计算结果。
- `useCallback` 缓存函数引用。
- 缓存本身也有比较、内存和认知成本。
- 每次都变化的对象或函数会破坏依赖引用稳定性。
- Context 更新可以使 Consumer 穿过普通 props bailout。

```jsx
const visibleItems = useMemo(
  () => expensiveFilter(items, query),
  [items, query],
);
```

只有计算确实昂贵，或稳定引用能够避免有意义的下游工作时，缓存才有明确价值。

### 6.4 大数据量 UI

应掌握：

- 长列表虚拟化。
- 分页和增量加载。
- 避免在 Render 中执行重复的重计算。
- 大对象和大型 Context 的拆分。
- 图片、字体和脚本加载优化。
- Web Worker 处理真正的 CPU 密集任务。

### 6.5 并发用户体验

能够使用：

- `startTransition` 保持紧急输入响应。
- `useDeferredValue` 延迟昂贵子树。
- Suspense Boundary 设计渐进加载体验。
- 骨架屏、保留旧内容和 Pending Indicator。

同时要知道：这些机制不能消除昂贵计算，只是改善调度和用户感知；真正过重的计算仍需要减少、拆分或移出主线程。

---

## 7. 工程化与质量保障

### 7.1 项目组织能力

大型项目应按业务领域或功能边界组织，而不是只按技术文件类型堆放：

```text
src/
  features/
    checkout/
      components/
      hooks/
      api/
      model/
      tests/
      index.ts
  shared/
    ui/
    hooks/
    utils/
```

需要控制公共模块边界，避免任意跨层引用和循环依赖。

### 7.2 测试能力

应该能够设计测试金字塔：

- 纯函数、Reducer、数据转换的单元测试。
- 组件和 Hook 的交互测试。
- API 边界的集成测试。
- 关键业务流程的端到端测试。
- 必要的视觉回归和可访问性测试。

组件测试应关注用户可观察行为：

```jsx
it('提交成功后展示结果', async () => {
  render(<OrderForm />);
  await user.type(screen.getByLabelText('商品'), 'React Book');
  await user.click(screen.getByRole('button', {name: '提交'}));
  expect(await screen.findByText('提交成功')).toBeVisible();
});
```

避免测试组件内部 state 或实现细节。

### 7.3 构建、发布与监控

需要理解：

- 开发构建与生产构建的差异。
- ESM、Tree Shaking、Code Splitting 和动态加载。
- Source Map、错误上报和版本关联。
- CI 中的类型检查、Lint、测试和构建。
- 灰度、回滚、Feature Flag 和线上指标。
- Bundle 体积和依赖安全治理。

### 7.4 可访问性和国际化

精通前端不能只关注组件能否显示，还应包括：

- 语义化 HTML。
- 键盘操作和焦点管理。
- 屏幕阅读器标签。
- 对比度和动态内容通知。
- 多语言、时区、数字和日期格式。
- RTL 布局和文本长度变化。

---

## 8. 应用架构能力

### 8.1 能够划分业务边界

需要回答：

- 哪些模块属于同一个业务领域？
- 哪些数据是模块私有，哪些是跨模块契约？
- 页面层、领域层、数据访问层如何依赖？
- 公共组件与业务组件如何区分？
- 一个模块如何被替换、删除或独立测试？

### 8.2 设计稳定组件 API

优先使用表达业务意图的接口：

```jsx
<Dialog
  title="删除订单"
  actions={<DeleteActions orderId={orderId} />}
>
  删除后无法恢复。
</Dialog>
```

避免让调用方控制大量内部实现细节：

```jsx
<Dialog
  headerPadding={12}
  bodyDisplay="flex"
  closeIconTop={8}
  internalMode="danger-v2"
/>
```

### 8.3 掌握常见架构取舍

应该能结合项目规模判断：

- CSR、SSR、SSG、流式 SSR 的选择。
- 单仓库与 Monorepo 的选择。
- Context、Reducer、外部 Store、服务端缓存的边界。
- 微前端是否真的必要。
- 设计系统应做到哪个抽象层级。
- React Server Components 与 Client Components 的边界。

精通不是永远选择最复杂的方案，而是能明确说明收益、成本、风险和退出路径。

### 8.4 安全能力

至少理解：

- XSS 与 `dangerouslySetInnerHTML`。
- CSRF、Cookie、Token 和凭证存储。
- 第三方脚本与依赖供应链风险。
- 前端权限控制不等于服务端鉴权。
- 用户输入、URL 和富文本的校验与转义。

---

## 9. 调试与问题定位能力

### 9.1 建立可重复的定位流程

遇到问题时应遵循：

1. 构造最小复现。
2. 明确期望行为与实际行为。
3. 判断问题属于数据、状态、Render、Effect、事件、DOM、网络还是构建。
4. 使用日志、断点、Profiler 和浏览器面板收集证据。
5. 验证根因，而不是只消除表面症状。
6. 增加测试或监控，防止回归。

### 9.2 能定位常见 React 问题

包括但不限于：

- 无限 Render 或 Effect 循环。
- 陈旧闭包和错误依赖数组。
- 列表 key 导致状态串位。
- Context 引起的大范围更新。
- 竞态请求覆盖新数据。
- 组件卸载后的异步回调。
- Strict Mode 暴露的副作用问题。
- Hydration mismatch。
- Suspense fallback 频繁闪烁。
- 不稳定引用破坏 memoization。

### 9.3 阅读第三方源码和 Issue

精通者不一定记住每个库的实现，但能：

- 从调用栈定位责任包。
- 阅读类型定义和核心源码。
- 搜索变更记录、测试和 Issue。
- 判断问题来自使用方式、版本兼容还是库缺陷。
- 制作最小复现并提交高质量问题报告。

---

## 10. React 源码阅读能力

源码能力的目标不是背函数名，而是建立可验证的运行模型。

### 10.1 建议掌握的源码主线

1. JSX 如何生成 React Element。
2. `createRoot` 如何创建 FiberRoot 和 HostRoot Fiber。
3. Update 如何进入 UpdateQueue。
4. Lane 如何从 Fiber 标记到 Root。
5. Root Scheduler 如何选择任务。
6. WorkLoop 如何执行 `beginWork` 和 `completeWork`。
7. Child Reconciler 如何按 `key`、`type` 复用 Fiber。
8. Commit 如何处理 DOM、Ref 和 Effect。
9. Hooks 如何通过链表绑定到 Fiber。
10. Suspense、错误和 Hydration 如何中断或恢复流程。

### 10.2 源码掌握标准

不是能够逐行解释所有文件，而是能回答并验证：

- 一个 `setState` 从调用到 DOM 更新经过哪些模块？
- 为什么 Render 可以中断而 Commit 不可以？
- Hook 状态存在哪里？
- `memo` 为什么有时仍会重新 Render？
- Context 更新如何找到 Consumer？
- Promise 完成后 Suspense 如何重试？
- FiberRoot 和 HostRoot Fiber 为什么要同时存在？

本项目可配合以下资料阅读：

- [React 核心概念运行手册](./REACT_ARCHITECTURE.md)
- [FiberNode 与 FiberRootNode 字段全解](./fiber-and-fiber-root-fields.md)
- [React 源码由浅入深学习路线](./react-source-learning-guide.md)

---

## 11. 沟通与技术决策能力

高级 React 工程师还需要具备非编码能力：

- 把复杂问题解释为团队能够执行的方案。
- 编写设计文档、迁移计划和故障复盘。
- 评审组件 API、状态模型和依赖边界。
- 对性能、交付速度、维护成本做权衡。
- 指导团队形成一致的 React 心智模型。
- 在缺少完整信息时识别风险并设计验证实验。

优秀的技术方案通常包含：

1. 当前问题和证据。
2. 目标与非目标。
3. 可选方案。
4. 收益、成本和风险。
5. 迁移与回滚方式。
6. 验证指标。

---

## 12. 不同阶段的能力标准

### 12.1 入门：能够正确完成功能

- 会使用 JSX、Props、State 和常用 Hooks。
- 能实现表单、列表、请求和基本路由。
- 知道不可直接修改 state。
- 能处理加载、空数据和错误状态。
- 能编写基础组件测试。

### 12.2 熟练：能够独立维护业务模块

- 能设计组件边界和状态归属。
- 能封装稳定的自定义 Hook。
- 能处理竞态、清理、缓存和复杂表单。
- 能使用 TypeScript 建立可靠业务模型。
- 能定位常见重复渲染和 Effect 问题。
- 能完成代码分割、错误监控和基本性能优化。

### 12.3 高级：能够负责复杂应用

- 能设计跨页面、跨模块的数据流。
- 能治理组件库和设计系统。
- 能分析大型列表、复杂交互和首屏性能。
- 能设计 SSR、Hydration、Suspense 与缓存方案。
- 能建立测试、发布和可观测性体系。
- 能推动重构并控制迁移风险。

### 12.4 精通：能够处理未知问题并做正确取舍

- 能从 JavaScript、浏览器、React 和业务架构多个层面定位根因。
- 能用 Fiber、Lane、Render、Commit 模型解释运行行为。
- 能通过源码和实验验证结论，而不是依赖记忆。
- 能为大型团队制定可持续的 React 架构和工程规范。
- 能判断什么时候不该使用某个 Hook、状态库、优化或架构方案。
- 能把性能、体验、复杂度、交付周期和团队能力放在一起决策。

---

## 13. 自我检查清单

如果下面大多数问题都能结合代码和运行机制回答，可以认为已经接近 React 高级或精通水平。

### 编程模型

- [ ] 能解释组件为什么应该保持 Render 纯粹。
- [ ] 能判断一个值应是 state、ref、派生值还是普通变量。
- [ ] 能判断一段逻辑是否真的需要 Effect。
- [ ] 能设计可复用但不过度抽象的组件和 Hook。

### 状态与数据流

- [ ] 能选择本地状态、Context、Reducer、外部 Store 或服务端缓存。
- [ ] 能识别冗余状态和不合法状态组合。
- [ ] 能实现请求取消、竞态处理和乐观更新。
- [ ] 能让 URL、服务端数据和 UI 状态保持清晰边界。

### 原理

- [ ] 能说清 Element、Fiber、组件实例和 DOM 的区别。
- [ ] 能解释 `key` 如何影响状态保留。
- [ ] 能解释 Hook 调用顺序规则。
- [ ] 能解释 UpdateQueue、Lane、批处理和 Transition。
- [ ] 能解释 Render、Commit、Layout Effect 和 Passive Effect 的顺序。
- [ ] 能解释 Suspense、Error Boundary 和 Hydration 的职责。

### 性能

- [ ] 能用 Profiler 找到真正昂贵的组件。
- [ ] 能区分重新 Render 和 DOM 更新。
- [ ] 能证明一次 memoization 是有效优化。
- [ ] 能处理长列表、大计算、资源加载和主线程阻塞。
- [ ] 能使用线上指标验证优化效果。

### 工程与架构

- [ ] 能设计模块依赖边界和组件 API。
- [ ] 能制定可靠的测试策略。
- [ ] 能处理构建、发布、监控和回滚。
- [ ] 能考虑可访问性、国际化和安全。
- [ ] 能解释技术方案的收益、成本和退出路径。

### 调试与源码

- [ ] 能快速构造最小复现并定位责任层。
- [ ] 能阅读调用栈、第三方源码和类型定义。
- [ ] 能跟踪一次状态更新的源码主链路。
- [ ] 能通过实验或源码验证不确定结论。

---

## 14. 推荐实践项目

仅阅读文档无法达到精通，需要通过有约束的项目验证能力。

### 项目一：复杂后台系统

覆盖：权限、路由、复杂表单、表格、缓存、错误处理、测试和性能治理。

### 项目二：实时协作应用

覆盖：WebSocket、外部 Store、乐观更新、冲突处理、离线恢复和大列表。

### 项目三：SSR 内容或电商应用

覆盖：服务端渲染、流式输出、Hydration、SEO、缓存、Suspense 和 Web Vitals。

### 项目四：组件库或设计系统

覆盖：组件 API、可访问性、主题、受控与非受控模式、文档、测试和版本管理。

### 项目五：简化版 React 实现

至少实现：

- React Element。
- Fiber 树。
- Reconciliation。
- `useState` 与 Hook 链表。
- UpdateQueue 与 Lane。
- Render/Commit 两阶段。
- 基础事件和 Effect。

这个项目适合验证是否真正理解 React 的运行模型，但不能替代真实业务架构与交付能力。

## 15. 最终判断标准

精通 React 的人不一定能背出每个内部函数，却应当能够做到：

> 面对一个复杂 UI 需求，能够设计清晰的数据流和组件边界；面对 Bug 和性能问题，能够跨越业务代码、React 运行时和浏览器找到根因；面对技术选型，能够以证据解释为什么采用或不采用某种方案，并确保项目可测试、可维护、可演进。

这比“会多少 API”更接近精通的本质。
