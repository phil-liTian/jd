# React 19 新特性使用情况

> 本文档梳理了 south-admin-react 项目中使用到的 React 19 新特性及相关实践。
>
> 当前 React 版本：`^19.2.3`

---

## 1. `ref` 作为普通 prop（告别 `forwardRef`）

React 19 最重要的变化之一：函数组件可以直接在 props 中接收 `ref`，不再需要 `forwardRef` 包装。

**项目中的使用：**

```tsx
// src/components/Form/BaseForm.tsx
interface Props extends FormProps {
  list: BaseFormList[];
  ref?: Ref<FormInstance>;  // ref 直接作为 prop 声明
  // ...
}

const BaseForm = (props: Props) => {
  const { ref, list, data, form } = props;  // 直接从 props 解构 ref
  return (
    <Form ref={ref} form={form}>
      {/* ... */}
    </Form>
  );
};
```

```tsx
// src/components/Search/BaseSearch.tsx
interface Props extends FormProps {
  ref?: Ref<FormInstance>;  // 同样直接在 props 中声明 ref
  // ...
}

const BaseSearch = (props: Props) => {
  const { ref, list, data } = props;
  return (
    <Form ref={ref} form={form}>
      {/* ... */}
    </Form>
  );
};
```

项目中完全没有使用 `forwardRef`，所有需要传递 ref 的组件都采用了 React 19 的新写法。

---

## 2. `useRef` 不再强制要求初始值参数

React 19 中 `useRef<T>(null)` 的类型推断得到改进，`useRef<T>()` 返回 `RefObject<T | null>`，与 DOM ref 的使用方式更一致。

**项目中的使用（大量）：**

```tsx
// src/pages/system/menu/index.tsx
const createFormRef = useRef<FormInstance>(null);

// src/components/GlobalSearch/components/SearchModal.tsx
const inputRef = useRef<InputRef>(null);

// src/hooks/useEcharts.ts
const echartsRef = useRef<echarts.EChartsType | null>(null);
const htmlDivRef = useRef<HTMLDivElement>(null);

// src/layouts/components/Tabs.tsx
const tabsContainerRef = useRef<HTMLDivElement>(null);
```

在 React 19 的类型系统中，`useRef<HTMLDivElement>(null)` 直接返回 `RefObject<HTMLDivElement | null>`，不再像 React 18 那样返回 `MutableRefObject` 和 `RefObject` 两种不同类型。

---

## 3. `useDeferredValue` 延迟渲染优化

`useDeferredValue` 在 React 18 中引入，React 19 对其进行了增强（支持初始值参数）。项目中用于延迟非关键的路由更新。

**项目中的使用：**

```tsx
// src/layouts/index.tsx
import { useDeferredValue } from 'react';

function Layout() {
  const { pathname } = useLocation();

  // 使用 useDeferredValue 延迟非关键的路由更新，提升响应性
  const deferredPathname = useDeferredValue(pathname);

  const currentCacheKey = useMemo(() => {
    return deferredPathname;
  }, [deferredPathname]);

  return (
    <KeepAlive activeCacheKey={currentCacheKey}>
      <motion.div key={deferredPathname}>
        {/* 页面内容 */}
      </motion.div>
    </KeepAlive>
  );
}
```

通过 `useDeferredValue` 延迟路由变更的非关键更新（如动画、缓存 key），使主要交互保持流畅。

---

## 4. `Suspense` + `lazy` 深度配合

React 19 增强了 `Suspense` 的行为，不再回退已显示的内容。项目中大量使用了 `Suspense` + `lazy` 的组合。

### 4.1 路由级懒加载

```tsx
// src/router/components/Guards.tsx
const Layout = lazy(() => import('@/layouts'));

// 使用 Suspense 包裹懒加载的 Layout
<Suspense
  fallback={
    <div className="absolute left-50% top-50%">
      <Spin spinning={true} />
    </div>
  }
>
  <Layout />
</Suspense>
```

### 4.2 页面级懒加载（自动路由）

```tsx
// src/router/utils/helper.tsx
const LazyComponent = lazy(async () => {
  const module = await routes[key]();
  const Component = module?.default || module;
  return { default: Component };
});

layouts.push({
  path,
  element: <LazyComponent />,
});
```

### 4.3 表单组件级懒加载

```tsx
// src/components/Form/utils/componentMap.tsx
// 20+ 表单组件全部使用 lazy 懒加载
lazyComponents.set('TextArea',
  lazy(() => import('antd').then((module) => ({ default: module.Input.TextArea }))),
);
lazyComponents.set('InputNumber',
  lazy(() => import('antd').then((module) => ({ default: module.InputNumber }))),
);
lazyComponents.set('DatePicker',
  lazy(() => import('@/components/Dates').then((module) => ({ default: module.BaseDatePicker }))),
);
// ... 更多组件

// 渲染时包裹 Suspense
<Suspense fallback={<LoadingComponent />}>
  <LazyComponent {...mergedProps} />
</Suspense>
```

整个项目从路由级 → 页面级 → 组件级，三级懒加载策略，配合 `Suspense` 实现渐进式加载。

---

## 5. `createRoot` API（React 18+ 标准）

项目使用 `react-dom/client` 的 `createRoot` 替代旧版 `ReactDOM.render`。

```tsx
// src/main.tsx
import ReactDOM from 'react-dom/client';

ReactDOM.createRoot(document.getElementById('root') as HTMLElement).render(
  <StyleProvider hashPriority="high" transformers={[legacyLogicalPropertiesTransformer]}>
    <Router />
  </StyleProvider>,
);
```

注意项目没有使用 `<StrictMode>`，这是有意为之——避免开发环境下的双重渲染对 KeepAlive 缓存和副作用造成干扰。

---

## 6. `useImperativeHandle` 搭配 `ref` prop

React 19 中 `useImperativeHandle` 不再需要 `forwardRef`，可以直接搭配 `ref` prop 使用。

```tsx
// src/components/GlobalSearch/components/SearchModal.tsx
interface Props {
  modalRef: Ref<SearchModalProps>;  // ref 作为普通 prop 传入
}

function SearchModal(props: Props) {
  const { modalRef } = props;

  useImperativeHandle(modalRef, () => ({
    toggle: () => setOpen(!isOpen),
  }));
}
```

```tsx
// src/layouts/components/UpdatePassword.tsx
interface Props {
  passwordRef: Ref<PasswordModal>;
}

function UpdatePassword(props: Props) {
  useImperativeHandle(passwordRef, () => ({
    open: () => setOpen(true),
  }));
}
```

---

## 7. 全局错误处理增强

React 19 改进了错误处理机制。项目结合 `ErrorBoundary` 类组件 + 全局错误监听实现了完整的错误兜底。

### 7.1 ErrorBoundary 组件

```tsx
// src/layouts/components/ErrorBoundary.tsx
class ErrorBoundary extends Component<Props, State> {
  public static getDerivedStateFromError(): State {
    return { hasError: true, error: null };
  }

  public componentDidCatch(error: Error, errorInfo: ErrorInfo) {
    console.error('错误信息:', error, errorInfo);
    this.setState({ error });
    this.sendErrorLog(error, errorInfo);  // 上报错误日志至服务器
  }
}
```

### 7.2 全局 Promise rejection 处理

```tsx
// src/main.tsx
// React 19 中未捕获的错误不再导致应用崩溃和自动刷新
window.addEventListener('unhandledrejection', (event) => {
  event.preventDefault();
  console.error('Unhandled promise rejection:', event.reason);
});

window.addEventListener('error', (event) => {
  console.error('Global error:', event.message);
});
```

---

## 8. 自动批处理（Automatic Batching）

React 19 继承并增强了 React 18 的自动批处理能力，所有状态更新（包括 Promise、setTimeout、原生事件处理器中的）都会自动批处理。

项目中大量使用了异步场景下的多次 setState，这些在 React 19 中都会被自动批处理：

```tsx
// src/layouts/index.tsx — getUserInfo 方法
const getUserInfo = useCallback(async () => {
  try {
    setLoading(true);
    const { code, data } = await getUserRefreshPermissions({ refresh_cache: false });
    if (Number(code) !== 200) return;
    const { user, permissions } = data;
    setUserInfo(user);       // 这两次更新会被自动批处理
    setPermissions(permissions); // 只触发一次重新渲染
  } finally {
    setLoading(false);
  }
}, []);
```

---

## 9. React 19 新 API 全局可用（Auto Import）

通过 `unplugin-auto-import` 配置，项目将 React 19 的所有新 API 自动注入为全局可用：

```ts
// types/autoImports.d.ts（自动生成）
declare global {
  // React 19 新增 API
  const use: typeof import('react').use
  const useActionState: typeof import('react').useActionState
  const useOptimistic: typeof import('react').useOptimistic
  const useEffectEvent: typeof import('react').useEffectEvent
  const Activity: typeof import('react').Activity
  const cache: typeof import('react').cache
  const cacheSignal: typeof import('react').cacheSignal

  // React 18 引入，19 增强的 API
  const useDeferredValue: typeof import('react').useDeferredValue
  const useTransition: typeof import('react').useTransition
  const useId: typeof import('react').useId
  const useSyncExternalStore: typeof import('react').useSyncExternalStore
  const startTransition: typeof import('react').startTransition
}
```

### 各 API 说明

| API | 版本 | 说明 | 项目状态 |
|---|---|---|---|
| `use()` | 19 新增 | 在组件中读取 Promise 或 Context | 已注册，待业务使用 |
| `useActionState()` | 19 新增 | 管理表单 Action 的状态 | 已注册，待业务使用 |
| `useOptimistic()` | 19 新增 | 乐观更新 UI | 已注册，待业务使用 |
| `useEffectEvent()` | 19 新增 | 声明 Effect 事件（实验性） | 已注册，待业务使用 |
| `cache()` | 19 新增 | 请求级缓存记忆化 | 已注册，待业务使用 |
| `Activity` | 19 新增 | 控制组件树的显隐（替代 Offscreen） | 已注册，待业务使用 |
| `useDeferredValue()` | 18→19 增强 | 延迟非关键更新 | **已使用**（layouts） |
| `useTransition()` | 18→19 增强 | 标记非紧急更新 | 已注册，待业务使用 |
| `startTransition()` | 18→19 增强 | 非 Hook 版本的 transition | 已注册，待业务使用 |

---

## 10. 新版 JSX Transform

项目使用 React 19 的新版 JSX Transform（`react-jsx`），无需在每个文件中 `import React`。

```json
// tsconfig.json
{
  "compilerOptions": {
    "jsx": "react-jsx"
  }
}
```

```ts
// build/plugins/index.ts
import react from '@vitejs/plugin-react-swc';

react({
  tsDecorators: false,  // 使用 SWC 编译，支持 React 19
})
```

配合 `@vitejs/plugin-react-swc`（v4.2.2），使用 SWC 编译器提供快速的 JSX 转换。

---

## 11. Zustand v5 + `useShallow` 配合 React 19

项目使用 Zustand v5（`^5.0.9`），其内部基于 `useSyncExternalStore` 实现，完美兼容 React 19 的并发特性。

配合 `useShallow` 防止不必要的重渲染：

```tsx
// src/hooks/useCommonStore.ts
import { useShallow } from 'zustand/react/shallow';

export const useCommonStore = () => {
  const userStore = useUserStore(
    useShallow((state) => ({
      permissions: state.permissions,
      userId: state.userInfo.id,
    })),
  );

  const publicStore = usePublicStore(
    useShallow((state) => ({
      isRefresh: state.isRefresh,
      theme: state.theme,
    })),
  );

  return { ...userStore, ...publicStore } as const;
};
```

---

## 12. `memo` 性能优化

项目使用 `memo` 包装关键组件，配合自定义比较函数避免不必要的重渲染：

```tsx
// src/layouts/index.tsx
export default memo(Layout);

// src/components/Table/BaseTable.tsx — 自定义比较函数
export default memo(BaseTable, (prevProps, nextProps) => {
  // 自定义比较逻辑
});

// src/components/Selects/ApiSelect.tsx
export default memo(ApiSelect, (prevProps, nextProps) => {
  // 自定义比较逻辑
});
```

---

## 13. 预加载策略

项目在浏览器空闲时间预加载路由和组件，这与 React 19 的 `Suspense` 配合使用，可减少懒加载时的 loading 闪烁：

```tsx
// src/router/components/Router.tsx
useEffect(() => {
  if ('requestIdleCallback' in window) {
    const idleCallbackId = requestIdleCallback(() => {
      // 预加载所有页面路由
      Object.entries(pages).forEach(([path]) => {
        pages[path]().catch(() => {});
      });
      // 预加载所有组件
      Object.entries(components).forEach(([path]) => {
        components[path]().catch(() => {});
      });
    });

    return () => cancelIdleCallback(idleCallbackId);
  }
}, []);
```

---

## 总结

| 特性 | 使用状态 | 说明 |
|---|---|---|
| `ref` 作为 prop | ✅ 已使用 | 完全抛弃 `forwardRef` |
| `useRef` 类型改进 | ✅ 已使用 | 大量使用新类型签名 |
| `useDeferredValue` | ✅ 已使用 | 路由切换延迟优化 |
| `Suspense` + `lazy` | ✅ 深度使用 | 三级懒加载策略 |
| `createRoot` | ✅ 已使用 | 标准入口 |
| `useImperativeHandle` 新用法 | ✅ 已使用 | 无需 forwardRef |
| 自动批处理 | ✅ 自动生效 | 所有异步 setState |
| 新版 JSX Transform | ✅ 已使用 | react-jsx + SWC |
| Zustand v5 兼容 | ✅ 已使用 | useSyncExternalStore |
| `use()` | 🔲 已注册 | 待业务场景使用 |
| `useActionState()` | 🔲 已注册 | 待业务场景使用 |
| `useOptimistic()` | 🔲 已注册 | 待业务场景使用 |
| `cache()` / `Activity` | 🔲 已注册 | 待业务场景使用 |
