import {useState} from 'react';
import {
  ContextMemoExperiment,
  EffectTimingExperiment,
  HooksOrderExperiment,
  HydrationExperiment,
  ReconciliationKeyExperiment,
  StateUpdateExperiment,
  SuspenseExperiment,
  TransitionExperiment,
} from './experiments';

export type ExperimentDefinition = {
  id: string;
  shortTitle: string;
  title: string;
  question: string;
  principle: string;
  chain: string[];
  sources: string[];
  snippet: string;
  component: () => React.ReactNode;
};

const experiments: ExperimentDefinition[] = [
  {
    id: 'state-update',
    shortTitle: 'State 更新',
    title: 'State 快照、更新队列与自动批处理',
    question: '连续调用三次 setCount，为什么有时只加 1，有时能加 3？',
    principle: '每次 render 看到的是固定状态快照。普通值更新会基于同一个快照计算；函数式更新会按顺序消费队列中的前一个结果。',
    chain: ['点击事件', 'dispatchSetState', 'enqueueConcurrentHookUpdate', 'scheduleUpdateOnFiber', 'renderRoot → beginWork', 'processUpdateQueue', 'commitRoot'],
    sources: [
      'source/packages/react-reconciler/src/ReactFiberHooks.js:3599',
      'source/packages/react-reconciler/src/ReactFiberConcurrentUpdates.js',
      'source/packages/react-reconciler/src/ReactFiberWorkLoop.js:916',
    ],
    snippet: `// 三次都捕获当前 render 的 count
setCount(count + 1);
setCount(count + 1);
setCount(count + 1);

// updater 依次消费上一次计算结果
setCount(c => c + 1);
setCount(c => c + 1);
setCount(c => c + 1);`,
    component: StateUpdateExperiment,
  },
  {
    id: 'hooks-order',
    shortTitle: 'Hooks 顺序',
    title: 'Hooks 链表与调用顺序',
    question: '为什么 Hook 不能写在条件语句中？',
    principle: '函数组件没有按变量名保存 Hook。React 在 Fiber.memoizedState 上维护 Hook 链表，并用调用顺序把本次 Hook 与上次 Hook 对齐。',
    chain: ['renderWithHooks', 'currentlyRenderingFiber', 'mount/updateWorkInProgressHook', '按调用顺序读取 Hook 链表', '数量或顺序不一致 → 报错'],
    sources: [
      'source/packages/react-reconciler/src/ReactFiberHooks.js（renderWithHooks）',
      'source/packages/react-reconciler/src/ReactFiberHooks.js（mountWorkInProgressHook）',
      'source/packages/react-reconciler/src/ReactFiberHooks.js（updateWorkInProgressHook）',
    ],
    snippet: `function Broken({showExtra}) {
  const [name] = useState('React');
  if (showExtra) {
    // 下一次 render 若条件改变，后续 Hook 全部错位
    const [extra] = useState('Fiber');
  }
  const [count] = useState(0);
}`,
    component: HooksOrderExperiment,
  },
  {
    id: 'reconciliation',
    shortTitle: '协调与 Key',
    title: 'Reconciliation、元素身份与 Key',
    question: '为什么使用 index 作为 key，列表调整后输入框内容会“串位”？',
    principle: 'state 属于 Fiber 在树中的位置。key 与 type 共同决定旧 Fiber 能否复用；index key 描述的是位置，不是业务实体身份。',
    chain: ['父组件更新', 'reconcileChildrenArray', '按 key/type 匹配旧 Fiber', '复用 alternate 或创建 Fiber', '标记 Placement/Deletion', 'commit DOM 变更'],
    sources: [
      'source/packages/react-reconciler/src/ReactChildFiber.js:1124',
      'source/packages/react-reconciler/src/ReactFiberBeginWork.js:4091',
      'source/packages/react-reconciler/src/ReactFiberCompleteWork.js:1049',
    ],
    snippet: `{items.map((item, index) => (
  <EditableRow
    key={mode === 'stable' ? item.id : index}
    item={item}
  />
))}`,
    component: ReconciliationKeyExperiment,
  },
  {
    id: 'effects',
    shortTitle: 'Effect 时序',
    title: 'Render、Commit、Layout Effect 与 Passive Effect',
    question: 'useLayoutEffect、useEffect、浏览器绘制的先后关系是什么？',
    principle: 'render 阶段只计算；commit 同步修改 DOM。layout effect 在 DOM 变更后、浏览器绘制前同步执行；passive effect 通常在绘制后异步刷新。',
    chain: ['render phase', 'commitBeforeMutationEffects', 'commitMutationEffects', 'commitLayoutEffects', '浏览器获得绘制机会', 'flushPassiveEffects'],
    sources: [
      'source/packages/react-reconciler/src/ReactFiberHooks.js:2615',
      'source/packages/react-reconciler/src/ReactFiberCommitWork.js',
      'source/packages/react-reconciler/src/ReactFiberWorkLoop.js:3416',
    ],
    snippet: `useLayoutEffect(() => {
  log('layout setup');
  return () => log('layout cleanup');
}, [value]);

useEffect(() => {
  log('passive setup');
  return () => log('passive cleanup');
}, [value]);`,
    component: EffectTimingExperiment,
  },
  {
    id: 'context-memo',
    shortTitle: 'Context / memo',
    title: 'Context 传播与 memo 的边界',
    question: '组件已经 memo，为什么 Context 更新后仍然重新渲染？',
    principle: 'memo 只比较 props。读取 Context 会让 Fiber 记录 context dependency；Provider 值变化时，React 会沿依赖传播并调度 Consumer。',
    chain: ['Provider value 改变', 'propagateContextChange', '找到 context dependency', '为 Consumer 标记 lanes', 'beginWork', 'memo props 相同也需读取新 Context'],
    sources: [
      'source/packages/react-reconciler/src/ReactFiberNewContext.js',
      'source/packages/react-reconciler/src/ReactFiberBeginWork.js:3634',
      'source/packages/react/src/ReactMemo.js',
    ],
    snippet: `const MemoChild = memo(function Child() {
  const theme = useContext(ThemeContext);
  // props 没变，但 context 是另一条更新通道
  return <span>{theme}</span>;
});`,
    component: ContextMemoExperiment,
  },
  {
    id: 'transition',
    shortTitle: 'Transition',
    title: '更新优先级、Lane 与 Transition',
    question: 'startTransition 为什么能让输入保持响应？',
    principle: 'Transition 不会让计算消失，而是把非紧急更新放到较低优先级 Lane。更高优先级输入更新可以打断并先提交。',
    chain: ['input 事件', '紧急更新 query', 'startTransition', 'requestUpdateLane → TransitionLane', '并发 render 可被打断', '完成后 commit'],
    sources: [
      'source/packages/react/src/ReactStartTransition.js:45',
      'source/packages/react-reconciler/src/ReactFiberHooks.js:3090',
      'source/packages/react-reconciler/src/ReactFiberLane.js',
    ],
    snippet: `const [isPending, startTransition] = useTransition();

setInput(next);               // 紧急：立刻反映输入
startTransition(() => {
  setQuery(next);             // 非紧急：可被打断
});`,
    component: TransitionExperiment,
  },
  {
    id: 'suspense',
    shortTitle: 'Suspense',
    title: 'Suspense、Thenable 与重试',
    question: '组件“抛出 Promise”后，React 是如何显示 fallback 并恢复的？',
    principle: '读取未完成资源时抛出 thenable。React 捕获后找到最近 Suspense 边界，提交 fallback，并在 thenable settled 时把重试工作安排回 Root。',
    chain: ['组件 read()', 'throw thenable', 'throwException', '捕获最近 Suspense 边界', '提交 fallback', 'attachPingListener', 'Promise settled → retry'],
    sources: [
      'source/packages/react-reconciler/src/ReactFiberThrow.js',
      'source/packages/react-reconciler/src/ReactFiberBeginWork.js:2342',
      'source/packages/react-reconciler/src/ReactFiberSuspenseComponent.js',
    ],
    snippet: `function Profile({resource}) {
  const data = resource.read(); // pending 时 throw promise
  return <h3>{data}</h3>;
}

<Suspense fallback={<Spinner />}>
  <Profile resource={resource} />
</Suspense>`,
    component: SuspenseExperiment,
  },
  {
    id: 'hydration',
    shortTitle: 'Hydration',
    title: 'SSR Hydration 与不一致恢复',
    question: 'hydrateRoot 与 createRoot 有什么本质差异？服务端 HTML 不一致会怎样？',
    principle: 'Hydration 尝试让 Fiber 认领已有 DOM，而不是重新创建。无法匹配时会报告 recoverable error，并在合适边界回退到客户端生成。',
    chain: ['服务端 HTML 已存在', 'hydrateRoot', '进入 hydration state', 'tryToClaimNextHydratableInstance', '匹配 → 绑定事件/复用 DOM', '不匹配 → recoverable error/客户端恢复'],
    sources: [
      'source/packages/react-dom/src/client/ReactDOMRoot.js:274',
      'source/packages/react-reconciler/src/ReactFiberHydrationContext.js',
      'source/packages/react-dom-bindings/src/client/ReactFiberConfigDOM.js',
    ],
    snippet: `const html = renderToString(<ServerApp label="一致" />);
container.innerHTML = html;

hydrateRoot(container, <ClientApp label="一致" />, {
  onRecoverableError(error) {
    console.warn(error);
  }
});`,
    component: HydrationExperiment,
  },
];

function ExpandablePanel({title, children, className = ''}: {title: string; children: React.ReactNode; className?: string}) {
  const [expanded, setExpanded] = useState(false);
  return (
    <section className={`panel ${className} ${expanded ? 'panel--expanded' : ''}`}>
      <div className="panel__header">
        <h3>{title}</h3>
        <button className="icon-button" onClick={() => setExpanded(value => !value)}>
          {expanded ? '退出全屏' : '全屏查看'}
        </button>
      </div>
      {children}
    </section>
  );
}

export function App() {
  const [activeId, setActiveId] = useState(experiments[0].id);
  const active = experiments.find(item => item.id === activeId) ?? experiments[0];
  const ActiveExperiment = active.component;

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand__atom">⚛</span>
          <div><strong>React 原理实验室</strong><small>从现象追到源码</small></div>
        </div>
        <nav>
          {experiments.map((item, index) => (
            <button key={item.id} className={item.id === active.id ? 'nav-item is-active' : 'nav-item'} onClick={() => setActiveId(item.id)}>
              <span>{String(index + 1).padStart(2, '0')}</span>{item.shortTitle}
            </button>
          ))}
        </nav>
        <div className="learning-loop">
          <strong>建议学习闭环</strong>
          <p>预测 → 操作 → 看日志 → 下断点 → 画调用链 → 脱稿解释</p>
        </div>
      </aside>

      <main className="workspace" key={active.id}>
        <header className="hero">
          <span className="eyebrow">EXPERIMENT · {experiments.indexOf(active) + 1}/8</span>
          <h1>{active.title}</h1>
          <p className="hero__question">{active.question}</p>
          <p>{active.principle}</p>
        </header>

        <section className="panel experiment-panel">
          <div className="panel__header"><h2>可交互实验</h2><span className="status-dot">LIVE</span></div>
          <ActiveExperiment />
        </section>

        <div className="knowledge-grid">
          <ExpandablePanel title="最小代码" className="code-panel"><pre><code>{active.snippet}</code></pre></ExpandablePanel>
          <ExpandablePanel title="核心调用链" className="flow-panel">
            <div className="flow">
              {active.chain.map((step, index) => <div className="flow__step" key={step}><span>{index + 1}</span><code>{step}</code></div>)}
            </div>
          </ExpandablePanel>
        </div>

        <section className="panel source-panel">
          <div className="panel__header"><h3>建议断点 · 官方 React 源码</h3><span className="source-root">项目根目录</span></div>
          <ul>{active.sources.map(source => <li key={source}><code>{source}</code></li>)}</ul>
        </section>
      </main>
    </div>
  );
}
