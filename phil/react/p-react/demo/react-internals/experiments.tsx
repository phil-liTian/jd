import {
  Component,
  createContext,
  memo,
  Suspense,
  useCallback,
  useContext,
  useEffect,
  useLayoutEffect,
  useMemo,
  useRef,
  useState,
  useTransition,
  type ErrorInfo,
  type ReactNode,
} from 'react';
import {hydrateRoot, type Root} from 'react-dom/client';
import {renderToString} from 'react-dom/server';

type LogEntry = {id: number; message: string};

function useEventLog() {
  const nextId = useRef(1);
  const [entries, setEntries] = useState<LogEntry[]>([]);
  const add = useCallback((message: string) => {
    setEntries(current => [...current.slice(-39), {id: nextId.current++, message}]);
  }, []);
  const clear = useCallback(() => setEntries([]), []);
  return {entries, add, clear};
}

function EventLog({entries, onClear, empty = '执行操作后，这里会显示观察记录。'}: {entries: LogEntry[]; onClear: () => void; empty?: string}) {
  return (
    <div className="event-log">
      <div className="event-log__head"><strong>观察日志</strong><button onClick={onClear}>清空</button></div>
      <ol>
        {entries.length === 0 ? <li className="event-log__empty">{empty}</li> : entries.map(entry => <li key={entry.id}>{entry.message}</li>)}
      </ol>
    </div>
  );
}

function Actions({children}: {children: ReactNode}) {
  return <div className="actions">{children}</div>;
}

export function StateUpdateExperiment() {
  const [count, setCount] = useState(0);
  const renders = useRef(0);
  const log = useEventLog();
  renders.current += 1;

  useEffect(() => {
    log.add(`commit：count = ${count}，累计 render ${renders.current} 次`);
  }, [count, log.add]);

  const valueUpdates = () => {
    log.add(`事件闭包中的快照 count = ${count}；入队 3 个值 ${count + 1}`);
    setCount(count + 1);
    setCount(count + 1);
    setCount(count + 1);
  };

  const functionalUpdates = () => {
    log.add(`事件闭包中的快照 count = ${count}；入队 3 个 updater`);
    setCount(value => value + 1);
    setCount(value => value + 1);
    setCount(value => value + 1);
  };

  return (
    <div className="experiment-grid">
      <div className="stage">
        <div className="counter">{count}</div>
        <p>当前提交到 DOM 的 count</p>
        <Actions>
          <button className="primary" onClick={valueUpdates}>值更新 × 3</button>
          <button onClick={functionalUpdates}>函数式更新 × 3</button>
          <button onClick={() => setCount(0)}>重置为 0</button>
        </Actions>
        <div className="prediction"><strong>先预测：</strong>左边通常 +1，右边 +3；两组更新都只产生一次最终提交。</div>
      </div>
      <EventLog entries={log.entries} onClear={log.clear} />
    </div>
  );
}

type BoundaryProps = {children: ReactNode; onError?: (message: string) => void};
type BoundaryState = {error: Error | null};

class ExperimentErrorBoundary extends Component<BoundaryProps, BoundaryState> {
  state: BoundaryState = {error: null};
  static getDerivedStateFromError(error: Error) { return {error}; }
  componentDidCatch(error: Error, info: ErrorInfo) { this.props.onError?.(`${error.message}\n${info.componentStack ?? ''}`); }
  render() {
    if (this.state.error) return <div className="error-card"><strong>React 捕获到错误</strong><p>{this.state.error.message}</p></div>;
    return this.props.children;
  }
}

function CorrectHooks() {
  const [name, setName] = useState('React');
  const [count, setCount] = useState(0);
  return <div className="mini-card"><strong>{name} · {count}</strong><Actions><button onClick={() => setName(value => value === 'React' ? 'Fiber' : 'React')}>切换名称</button><button onClick={() => setCount(value => value + 1)}>count + 1</button></Actions></div>;
}

function BrokenHooks({showExtra}: {showExtra: boolean}) {
  const [name] = useState('React');
  if (showExtra) {
    // eslint-disable-next-line react-hooks/rules-of-hooks
    useState('条件 Hook');
  }
  const [count, setCount] = useState(0);
  return <div className="mini-card danger"><strong>{name} · {count}</strong><p>showExtra = {String(showExtra)}</p><button onClick={() => setCount(value => value + 1)}>count + 1</button></div>;
}

export function HooksOrderExperiment() {
  const [dangerMode, setDangerMode] = useState(false);
  const [showExtra, setShowExtra] = useState(false);
  const [boundaryKey, setBoundaryKey] = useState(0);
  const log = useEventLog();

  const resetDanger = () => {
    setShowExtra(false);
    setBoundaryKey(value => value + 1);
    log.add('重建错误边界，并恢复固定 Hook 顺序');
  };

  return (
    <div className="experiment-grid">
      <div className="stage">
        <div className="mode-switch"><button className={!dangerMode ? 'is-selected' : ''} onClick={() => setDangerMode(false)}>正确示例</button><button className={dangerMode ? 'is-selected danger-button' : ''} onClick={() => setDangerMode(true)}>错误示例</button></div>
        {!dangerMode ? <CorrectHooks /> : (
          <ExperimentErrorBoundary key={boundaryKey} onError={message => log.add(`Hook 顺序错误：${message.split('\n')[0]}`)}>
            <BrokenHooks showExtra={showExtra} />
          </ExperimentErrorBoundary>
        )}
        {dangerMode && <Actions><button className="danger-button" onClick={() => {setShowExtra(value => !value); log.add('改变条件，使本次 Hook 数量与上次 render 不同');}}>切换条件 Hook</button><button onClick={resetDanger}>恢复实验</button></Actions>}
        <div className="prediction"><strong>关键点：</strong>React 对齐的是第 1、2、3 个 Hook 节点，不是变量名。</div>
      </div>
      <EventLog entries={log.entries} onClear={log.clear} />
    </div>
  );
}

type ListItem = {id: number; label: string};
const initialItems: ListItem[] = [{id: 1, label: 'A'}, {id: 2, label: 'B'}, {id: 3, label: 'C'}];

function EditableRow({item}: {item: ListItem}) {
  const [draft, setDraft] = useState(item.label);
  const instance = useRef(Math.random().toString(16).slice(2, 6));
  return (
    <div className="editable-row">
      <span>数据 {item.label} / Fiber 实例 {instance.current}</span>
      <input value={draft} onChange={event => setDraft(event.target.value)} aria-label={`编辑 ${item.label}`} />
    </div>
  );
}

export function ReconciliationKeyExperiment() {
  const [items, setItems] = useState(initialItems);
  const [mode, setMode] = useState<'stable' | 'index'>('stable');
  const [listKey, setListKey] = useState(0);
  const log = useEventLog();

  const reset = () => { setItems(initialItems); setListKey(value => value + 1); log.add('重新创建列表 Fiber，清空行内本地 state'); };
  const mutate = (kind: 'prepend' | 'reverse' | 'remove') => {
    setItems(current => {
      if (kind === 'prepend') return [{id: Date.now(), label: 'X'}, ...current];
      if (kind === 'reverse') return [...current].reverse();
      return current.slice(1);
    });
    log.add(`${kind}：React 将使用 ${mode === 'stable' ? '业务 id' : '数组位置'} 匹配旧 Fiber`);
  };

  return (
    <div className="experiment-grid">
      <div className="stage">
        <div className="mode-switch"><button className={mode === 'stable' ? 'is-selected' : ''} onClick={() => {setMode('stable'); setListKey(value => value + 1);}}>稳定 id key</button><button className={mode === 'index' ? 'is-selected danger-button' : ''} onClick={() => {setMode('index'); setListKey(value => value + 1);}}>index key</button></div>
        <p className="instruction">先修改某一行输入框，再执行头部插入或反转，观察“本地 state”跟着谁走。</p>
        <div key={listKey} className="editable-list">
          {items.map((item, index) => <EditableRow key={mode === 'stable' ? item.id : index} item={item} />)}
        </div>
        <Actions><button className="primary" onClick={() => mutate('prepend')}>头部插入 X</button><button onClick={() => mutate('reverse')}>反转</button><button onClick={() => mutate('remove')}>删除首项</button><button onClick={reset}>重置</button></Actions>
      </div>
      <EventLog entries={log.entries} onClear={log.clear} />
    </div>
  );
}

function EffectProbe({value, add}: {value: number; add: (message: string) => void}) {
  const renders = useRef(0);
  renders.current += 1;

  useLayoutEffect(() => {
    add(`layout setup（value=${value}）— DOM 已改，绘制前`);
    return () => add(`layout cleanup（旧 value=${value}）`);
  }, [value, add]);

  useEffect(() => {
    add(`passive setup（value=${value}）— 通常绘制后`);
    requestAnimationFrame(() => add(`requestAnimationFrame（value=${value}）`));
    return () => add(`passive cleanup（旧 value=${value}）`);
  }, [value, add]);

  return <div className="effect-box" style={{transform: `translateX(${value * 8}px)`}}>render #{renders.current} · value {value}</div>;
}

export function EffectTimingExperiment() {
  const [value, setValue] = useState(0);
  const [mounted, setMounted] = useState(true);
  const log = useEventLog();
  return (
    <div className="experiment-grid">
      <div className="stage">
        {mounted ? <EffectProbe value={value} add={log.add} /> : <div className="placeholder">组件已卸载</div>}
        <Actions><button className="primary" onClick={() => {log.add('事件：安排 state update'); setValue(v => v + 1);}}>更新 value</button><button onClick={() => setMounted(value => !value)}>{mounted ? '卸载组件' : '挂载组件'}</button><button onClick={() => setValue(0)}>重置数值</button></Actions>
        <div className="prediction"><strong>注意：</strong>实验室未启用 StrictMode，日志不会因开发期严格检查而额外 setup/cleanup。</div>
      </div>
      <EventLog entries={log.entries} onClear={log.clear} />
    </div>
  );
}

const ThemeContext = createContext('dark');

const PlainMemoChild = memo(function PlainMemoChild({label, onRender}: {label: string; onRender: (name: string) => void}) {
  const renders = useRef(0); renders.current += 1;
  useEffect(() => onRender(`PlainMemo commit #${renders.current}`));
  return <div className="mini-card"><strong>memo + props</strong><span>{label}</span><small>render #{renders.current}</small></div>;
});

const ContextMemoChild = memo(function ContextMemoChild({onRender}: {onRender: (name: string) => void}) {
  const theme = useContext(ThemeContext);
  const renders = useRef(0); renders.current += 1;
  useEffect(() => onRender(`ContextMemo commit #${renders.current}，theme=${theme}`));
  return <div className="mini-card"><strong>memo + useContext</strong><span>{theme}</span><small>render #{renders.current}</small></div>;
});

export function ContextMemoExperiment() {
  const [tick, setTick] = useState(0);
  const [theme, setTheme] = useState('dark');
  const log = useEventLog();
  return (
    <ThemeContext.Provider value={theme}>
      <div className="experiment-grid">
        <div className="stage">
          <p>父组件无关状态 tick：{tick}</p>
          <div className="card-row"><PlainMemoChild label="固定 props" onRender={log.add} /><ContextMemoChild onRender={log.add} /></div>
          <Actions><button onClick={() => {log.add('更新父组件 tick，两个 memo 子组件 props 均不变'); setTick(v => v + 1);}}>更新父组件</button><button className="primary" onClick={() => {log.add('更新 Provider value，Context Consumer 被调度'); setTheme(value => value === 'dark' ? 'light' : 'dark');}}>切换 Context</button></Actions>
        </div>
        <EventLog entries={log.entries} onClear={log.clear} />
      </div>
    </ThemeContext.Provider>
  );
}

const searchData = Array.from({length: 12000}, (_, index) => `React Fiber item ${String(index).padStart(5, '0')}`);

export function TransitionExperiment() {
  const [input, setInput] = useState('');
  const [query, setQuery] = useState('');
  const [useTransitionMode, setUseTransitionMode] = useState(true);
  const [isPending, startTransition] = useTransition();
  const log = useEventLog();
  const results = useMemo(() => {
    const normalized = query.toLowerCase();
    // 故意保留一些 CPU 工作，使优先级差异更容易在性能较低设备上观察。
    let checksum = 0;
    for (let repeat = 0; repeat < 20; repeat += 1) checksum += searchData.filter(item => item.toLowerCase().includes(normalized)).length;
    return {items: searchData.filter(item => item.toLowerCase().includes(normalized)).slice(0, 80), checksum};
  }, [query]);

  const change = (next: string) => {
    setInput(next);
    if (useTransitionMode) {
      startTransition(() => setQuery(next));
      log.add(`input="${next}" 立即更新；过滤 query 进入 TransitionLane`);
    } else {
      setQuery(next);
      log.add(`input 与重过滤同步进入普通更新`);
    }
  };

  return (
    <div className="experiment-grid">
      <div className="stage">
        <div className="mode-switch"><button className={useTransitionMode ? 'is-selected' : ''} onClick={() => setUseTransitionMode(true)}>startTransition</button><button className={!useTransitionMode ? 'is-selected' : ''} onClick={() => setUseTransitionMode(false)}>普通更新</button></div>
        <input className="search-input" value={input} onChange={event => change(event.target.value)} placeholder="快速输入数字，例如 123" />
        <p className={isPending ? 'pending is-pending' : 'pending'}>{isPending ? '低优先级列表正在 render…' : `已提交 query="${query}" · ${results.items.length} 条可见结果`}</p>
        <div className="result-list">{results.items.map(item => <span key={item}>{item}</span>)}</div>
      </div>
      <EventLog entries={log.entries} onClear={log.clear} />
    </div>
  );
}

type ResourceStatus = 'pending' | 'success' | 'error';
type DemoResource = {read: () => string; resolve: () => void; reject: () => void};

function createDemoResource(): DemoResource {
  let status: ResourceStatus = 'pending';
  let value = '';
  let resolvePromise!: () => void;
  let rejectPromise!: (error: Error) => void;
  const promise = new Promise<void>((resolve, reject) => { resolvePromise = resolve; rejectPromise = reject; });
  promise.then(() => {status = 'success'; value = 'Fiber 数据加载完成';}, error => {status = 'error'; value = error.message;});
  return {
    read() {
      if (status === 'pending') throw promise;
      if (status === 'error') throw new Error(value);
      return value;
    },
    resolve: () => resolvePromise(),
    reject: () => rejectPromise(new Error('模拟资源加载失败')),
  };
}

function AsyncContent({resource}: {resource: DemoResource}) {
  const data = resource.read();
  return <div className="success-card"><strong>{data}</strong><p>Promise settled 后，React ping 边界并完成重试。</p></div>;
}

export function SuspenseExperiment() {
  const [resource, setResource] = useState<DemoResource | null>(null);
  const [boundaryKey, setBoundaryKey] = useState(0);
  const log = useEventLog();
  const create = () => {setResource(createDemoResource()); setBoundaryKey(v => v + 1); log.add('创建 pending resource；首次 read() 将 throw thenable');};
  return (
    <div className="experiment-grid">
      <div className="stage">
        <ExperimentErrorBoundary key={boundaryKey} onError={message => log.add(`ErrorBoundary：${message.split('\n')[0]}`)}>
          {resource ? <Suspense fallback={<div className="suspense-fallback"><span className="spinner" />Suspense fallback 正在显示</div>}><AsyncContent resource={resource} /></Suspense> : <div className="placeholder">点击“创建 pending 资源”开始</div>}
        </ExperimentErrorBoundary>
        <Actions><button className="primary" onClick={create}>创建 pending 资源</button><button disabled={!resource} onClick={() => {log.add('resolve Promise；ping listener 将安排重试'); resource?.resolve();}}>Resolve</button><button className="danger-button" disabled={!resource} onClick={() => {log.add('reject Promise；重试时抛出 Error'); resource?.reject();}}>Reject</button></Actions>
      </div>
      <EventLog entries={log.entries} onClear={log.clear} />
    </div>
  );
}

function HydratedButton({label, onClick}: {label: string; onClick?: () => void}) {
  return <div className="hydrated-card"><h4>{label}</h4><button onClick={onClick}>测试事件是否已绑定</button></div>;
}

export function HydrationExperiment() {
  const hostRef = useRef<HTMLDivElement>(null);
  const hydratedRoot = useRef<Root | null>(null);
  const [mode, setMode] = useState<'match' | 'mismatch'>('match');
  const log = useEventLog();

  useEffect(() => () => hydratedRoot.current?.unmount(), []);

  const run = () => {
    const host = hostRef.current;
    if (!host) return;
    hydratedRoot.current?.unmount();
    hydratedRoot.current = null;
    const serverLabel = '服务端与客户端一致';
    const clientLabel = mode === 'match' ? serverLabel : '客户端故意使用不同文本';
    host.innerHTML = renderToString(<HydratedButton label={serverLabel} />);
    log.add(`1. 注入服务端 HTML："${serverLabel}"`);
    log.add(`2. hydrateRoot 使用客户端文本："${clientLabel}"`);
    hydratedRoot.current = hydrateRoot(host, <HydratedButton label={clientLabel} onClick={() => log.add('3. 点击事件触发：已有 DOM 已完成事件绑定')} />, {
      onRecoverableError(error) {
        const message = error instanceof Error ? error.message : String(error);
        log.add(`recoverable error：${message.split('\n')[0]}`);
      },
    });
  };

  const clearHost = () => {
    hydratedRoot.current?.unmount();
    hydratedRoot.current = null;
    if (hostRef.current) hostRef.current.innerHTML = '';
    log.add('卸载 Hydration Root 并清空隔离容器');
  };

  return (
    <div className="experiment-grid">
      <div className="stage">
        <div className="mode-switch"><button className={mode === 'match' ? 'is-selected' : ''} onClick={() => setMode('match')}>一致模式</button><button className={mode === 'mismatch' ? 'is-selected danger-button' : ''} onClick={() => setMode('mismatch')}>Mismatch 模式</button></div>
        <div className="hydration-host" ref={hostRef}><span>隔离的 SSR/Hydration 子容器</span></div>
        <Actions><button className="primary" onClick={run}>生成 SSR HTML 并 Hydrate</button><button onClick={clearHost}>清空容器</button></Actions>
        <div className="prediction"><strong>验证：</strong>一致模式复用 DOM 并绑定事件；Mismatch 模式会触发 onRecoverableError。</div>
      </div>
      <EventLog entries={log.entries} onClear={log.clear} />
    </div>
  );
}
