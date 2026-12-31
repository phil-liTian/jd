import { UploadOutlined, ThunderboltOutlined, SafetyOutlined, SyncOutlined, DashboardOutlined, ApiOutlined, DesktopOutlined } from '@ant-design/icons'

import ResumableUpload from './upload/ResumableUpload'
import ConcurrentTest from './concurrent/ConcurrentTest'
import IdempotentTest from './idempotent/IdempotentTest'
import LargeDataRender from './performance/LargeDataRender'
import AdaptiveScreen from './responsive/AdaptiveScreen'
import WebSocketDemo from './streaming/WebSocketDemo'

export const categories = [
  {
    key: 'upload',
    title: '文件上传',
    icon: UploadOutlined,
  },
  {
    key: 'concurrent',
    title: '并发控制',
    icon: ThunderboltOutlined,
  },
  {
    key: 'idempotent',
    title: '接口幂等',
    icon: SafetyOutlined,
  },
  {
    key: 'streaming',
    title: '长任务与流式',
    icon: SyncOutlined,
  },
  {
    key: 'performance',
    title: '性能优化',
    icon: DashboardOutlined,
  },
  {
    key: 'error',
    title: '异常与体验',
    icon: ApiOutlined,
  },
  {
    key: 'responsive',
    title: '响应式与大屏',
    icon: DesktopOutlined,
  },
]

export const scenarios = [
  // ============ 文件上传 ============
  {
    key: 'resumable-upload',
    category: 'upload',
    title: '断点续传',
    status: 'demo',
    component: ResumableUpload,
    summary: '大文件分片上传，支持暂停/续传/取消，刷新页面后从断点继续。',
  },
  {
    key: 'multipart-upload',
    category: 'upload',
    title: '大文件分片上传',
    status: 'idea',
    summary: '将大文件切片并行上传，提升吞吐量。',
    idea: {
      关键API: ['File.slice()', 'FormData', 'Promise.all 并行 / 并发池'],
      思路: [
        '按固定大小（如 5MB）切片，最后一片可能更小',
        '并行上传多片（控制并发数避免拥塞），每片单独进度回调',
        '全部完成后调用后端合并接口，按 partNumber + etag 列表合并',
        '对比断点续传：分片上传只关注一次性的并行，不持久化已传状态',
      ],
      注意: 'OSS/S3 的 multipart upload 协议要求 partNumber 从 1 开始连续，etAg 必须回传用于合并校验。',
    },
  },
  {
    key: 'instant-upload',
    category: 'upload',
    title: '秒传 / 文件指纹',
    status: 'idea',
    summary: '上传前计算文件 hash，若服务端已存在则直接返回 URL，跳过上传。',
    idea: {
      关键API: ['crypto.subtle.digest (SHA-256)', 'SparkMD5 (分片 MD5)', 'Web Worker'],
      思路: [
        '主线程计算大文件 hash 会阻塞 UI，必须放到 Web Worker',
        '超大文件可只取首片 + 中间片 + 尾片 + 文件大小做"弱指纹"快速判断',
        '指纹传给后端，命中则秒传返回；未命中再走分片上传',
      ],
      注意: 'crypto.subtle.digest 在非 HTTPS（除 localhost）下不可用；MD5 有碰撞风险，秒传判断建议用 SHA-256。',
    },
  },
  {
    key: 'drag-paste-upload',
    category: 'upload',
    title: '拖拽 + 粘贴上传',
    status: 'idea',
    summary: '支持拖拽文件到区域、Ctrl+V 粘贴截图上传。',
    idea: {
      关键API: ['onDragOver / onDrop', 'paste 事件', 'DataTransfer.files', 'ClipboardEvent.clipboardData'],
      思路: [
        '拖拽：阻止 dragOver 默认行为，在 drop 事件中读 e.dataTransfer.files',
        '粘贴：监听容器的 paste 事件，遍历 e.clipboardData.items，取 kind=file 的',
        '粘贴的图片通常没有文件名，需手动生成 timestamp.png',
      ],
      注意: '拖拽高亮要在 dragEnter/dragLeave 计数器管理，否则子元素进出会反复触发。',
    },
  },

  // ============ 并发控制 ============
  {
    key: 'concurrent-pool',
    category: 'concurrent',
    title: '并发请求池',
    status: 'demo',
    component: ConcurrentTest,
    summary: '控制最大并发数，避免一次性发出过多请求打挂后端或浏览器。',
  },
  {
    key: 'race-condition',
    category: 'concurrent',
    title: '请求竞态 (Race Condition)',
    status: 'idea',
    summary: '快速切换筛选条件时，旧请求晚返回会覆盖新数据。',
    idea: {
      关键API: ['AbortController', 'useEffect cleanup', '自增 requestId'],
      思路: [
        '方案一：每次发请求前 abort 上一次的 AbortController',
        '方案二：维护自增 requestId，回调里对比是否是最新一次，过期的丢弃',
        '方案三：useEffect 返回 cleanup 中 abort，组件卸载也自动取消',
      ],
      注意: 'abort 后 Promise 仍会 reject（AbortError），需在 catch 中识别并忽略；不能依赖 race 自然竞速，因为旧请求的错误仍会冒泡。',
    },
  },
  {
    key: 'abort-request',
    category: 'concurrent',
    title: '取消请求 (AbortController)',
    status: 'idea',
    summary: '用户主动取消长耗时请求，释放网络与连接。',
    idea: {
      关键API: ['AbortController', 'axios signal', 'fetch signal'],
      思路: [
        '每个可取消操作创建独立 controller，signal 透传给 axios/fetch',
        '取消时调用 controller.abort()，下游 Promise reject AbortError',
        'React 中 controller 存 useRef，组件卸载时统一 abort',
      ],
      注意: 'axios v0.22+ 支持 signal；旧版要用 CancelToken。abort 后连接会真正断开，服务端需感知并停止工作。',
    },
  },
  {
    key: 'retry-backoff',
    category: 'concurrent',
    title: '失败重试与指数退避',
    status: 'idea',
    summary: '网络抖动时自动重试，但指数退避避免重试风暴。',
    idea: {
      关键API: ['axios-retry', '自定义 retry 包装函数', 'setTimeout / Promise'],
      思路: [
        '只对 5xx / 网络错误重试，4xx 不重试（业务错误）',
        '退避公式：base * 2^attempt + jitter（抖动避免同步重试）',
        '设置最大重试次数（如 3）和总超时上限',
        '配合幂等 token：重试时复用同一 token，避免重复创建',
      ],
      注意: 'POST 类请求重试必须配合幂等机制，否则重试会创建多份数据。下载/流式请求一般不重试。',
    },
  },

  // ============ 接口幂等 ============
  {
    key: 'token-idempotent',
    category: 'idempotent',
    title: 'Token 幂等',
    status: 'demo',
    component: IdempotentTest,
    summary: '前端申请一次性 token，提交时携带，服务端基于 token 去重。',
  },
  {
    key: 'business-key-idempotent',
    category: 'idempotent',
    title: '业务键幂等',
    status: 'demo',
    component: IdempotentTest,
    summary: '用业务唯一键（订单号、流水号）兜底，防外部系统重复回调。',
  },
  {
    key: 'prevent-double-submit',
    category: 'idempotent',
    title: '防重复提交',
    status: 'idea',
    summary: '按钮防抖 + 提交锁，防止用户连点造成重复请求。',
    idea: {
      关键API: ['useState loading 锁', 'button disabled', 'axios 请求合并'],
      思路: [
        '前端层：点击后立即 setLoading(true) 并 disabled 按钮，回调结束才解锁',
        '请求层：相同 URL + 相同参数的并发请求自动合并（axios-reduce / swr 内置）',
        '后端层：依然是终极保障，前端防抖只是体验优化',
      ],
      注意: '禁用按钮不能依赖请求完成，必须 setLoading 后立刻禁用；按钮 disabled 状态在网络极慢时仍可能被绕过，所以后端幂等是必需的。',
    },
  },

  // ============ 长任务与流式 ============
  {
    key: 'sse',
    category: 'streaming',
    title: 'SSE 流式响应',
    status: 'idea',
    summary: '服务端推送消息（如 AI 生成、进度通知），单向长连接。',
    idea: {
      关键API: ['EventSource', 'fetch + ReadableStream (POST 场景)'],
      思路: [
        'GET 请求用原生 EventSource，自动重连、自动解析 data: 行',
        'POST / 带 Header 的场景需用 fetch + ReadableStream 手动解析 chunk',
        '解析时注意 chunk 边界：一行可能跨多个 chunk，需自己拼接 buffer',
        '心跳包（如每 15s 发个注释行）防止代理超时断连',
      ],
      注意: 'EventSource 不支持自定义 Header 和 POST，需鉴权的场景要用 fetch 流式方案。Nginx 默认缓冲响应，需配置 X-Accel-Buffering: no。',
    },
  },
  {
    key: 'websocket',
    category: 'streaming',
    title: 'WebSocket 长连接',
    status: 'demo',
    component: WebSocketDemo,
    summary: 'Spring Boot + JSR-356 端点，含心跳、指数退避重连、群发/私信、多端登录踢下线。',
  },
  {
    key: 'polling',
    category: 'streaming',
    title: '轮询与指数退避',
    status: 'idea',
    summary: '没有 SSE/WebSocket 时，用轮询模拟实时，但要避免空转。',
    idea: {
      关键API: ['setTimeout / setInterval', 'useEffect cleanup', 'visibilitychange'],
      思路: [
        '页面隐藏时停止轮询（document.hidden），可见时恢复',
        '用 setTimeout 递归而非 setInterval，避免请求堆积',
        '指数退避：连续空结果时拉长间隔（如 1s → 2s → 4s → 8s 上限），有结果时重置',
        '配合 ETag / If-None-Match 减少无用响应体',
      ],
      注意: 'setInterval 不等上一次请求完成就发起下一次，慢请求会堆积。组件卸载必须清理定时器，否则 setState onUnmounted。',
    },
  },

  // ============ 性能优化 ============
  {
    key: 'virtual-list',
    category: 'performance',
    title: '虚拟列表',
    status: 'idea',
    summary: '渲染万条数据只挂载可见区域几十个 DOM。',
    idea: {
      关键API: ['react-window', 'react-virtualized', 'IntersectionObserver (自实现)'],
      思路: [
        '容器固定高度，监听 scrollTop 计算可见区间 [start, end]',
        '只渲染可见项 + 上下缓冲区（如各 5 个）',
        '用 transform/padding 撑起总高度，让滚动条真实',
        '动态高度项需先测量再缓存高度',
      ],
      注意: '搜索/筛选时 key 必须稳定，否则滚动后状态错乱。表格虚拟化要处理列宽/固定列，建议直接用 ag-grid 或 antd Table virtual。',
    },
  },
  {
    key: 'debounce-throttle',
    category: 'performance',
    title: '防抖与节流',
    status: 'idea',
    summary: '搜索框防抖、滚动节流，避免高频触发。',
    idea: {
      关键API: ['lodash.debounce', 'lodash.throttle', 'useDeferredValue (React 19)', 'requestAnimationFrame'],
      思路: [
        '防抖（debounce）：连续触发只执行最后一次，适合搜索输入',
        '节流（throttle）：固定间隔最多一次，适合滚动/resize',
        'React 19 用 useDeferredValue 让渲染不阻塞输入，比手动 debounce 更声明式',
        'rAF 节流适合视觉相关的高频更新（如拖拽位置）',
      ],
      注意: 'useEffect 里创建的 debounce 要在 cleanup 中 cancel，否则会泄漏。leading/trailing 选项不同场景需求不同。',
    },
  },
  {
    key: 'large-data-render',
    category: 'performance',
    title: '超大数据量渲染',
    status: 'demo',
    component: LargeDataRender,
    summary: 'Canvas 渲染十万级点位、海量折线、地图轨迹，含视口剔除/降采样/缩放平移。',
  },

  // ============ 异常与体验 ============
  {
    key: 'error-boundary',
    category: 'error',
    title: '全局错误边界',
    status: 'idea',
    summary: '组件渲染崩溃不要白屏整个应用。',
    idea: {
      关键API: ['componentDidCatch', 'getDerivedStateFromError', 'ErrorBoundary'],
      思路: [
        'React 类组件实现 ErrorBoundary，捕获子树渲染错误',
        '局部错误边界包在路由级，全局错误边界包在最外层',
        '捕获后上报 sentry，展示友好降级 UI + 重试按钮',
        '事件回调、setTimeout、Promise 中的错误 ErrorBoundary 抓不到，需 try/catch + window.onerror',
      ],
      注意: 'ErrorBoundary 只捕获渲染期错误。异步错误要在 Promise.catch 里手动 setState，或用 react-error-boundary 库的 retry 机制。',
    },
  },
  {
    key: 'skeleton-loading',
    category: 'error',
    title: '骨架屏与 Loading',
    status: 'idea',
    summary: '加载态不要用一个转圈卡死整页，用骨架维持布局稳定。',
    idea: {
      关键API: ['antd Skeleton', 'Suspense + lazy', 'useTransition'],
      思路: [
        '骨架屏保持目标布局，避免 CLS（布局偏移）',
        '首屏可用 SSR + 骨架，避免白屏',
        '路由级 Suspense fallback 用骨架，组件级用 Spin',
        'useTransition 把非紧急更新标为过渡态，搭配 isPending 显示骨架',
      ],
      注意: 'Skeleton 尺寸要尽量接近真实内容，否则骨架到内容切换会跳动。Loading 超过 200ms 再显示，避免闪烁。',
    },
  },
  {
    key: 'offline-reconnect',
    category: 'error',
    title: '离线提示与重连',
    status: 'idea',
    summary: '网络断了要让用户知道，恢复后自动重连。',
    idea: {
      关键API: ['navigator.onLine', 'online/offline 事件', 'Service Worker (PWA)'],
      思路: [
        '监听 online/offline 事件，离线时顶部 Banner 提示',
        '离线期间请求队列化，恢复后顺序重发（配合幂等）',
        'WebSocket/SSE 在 online 事件触发时主动重连',
        'Service Worker 缓存 GET 请求，离线时返回缓存数据',
      ],
      注意: 'navigator.onLine 只能判断网卡是否启用，不能保证能访问后端。最可靠的方式是心跳探测。重发队列要限制大小避免内存爆炸。',
    },
  },

  // ============ 响应式与大屏 ============
  {
    key: 'adaptive-screen',
    category: 'responsive',
    title: '自适应大屏',
    status: 'demo',
    component: AdaptiveScreen,
    summary: '等比例缩放、字体适配、防滚动条、Canvas 不模糊，含三种缩放策略与 DPR/1px 边框方案对比。',
  },
]

export function getScenariosByCategory() {
  const map = new Map()
  for (const c of categories) {
    map.set(c.key, [])
  }
  for (const s of scenarios) {
    map.get(s.category)?.push(s)
  }
  return map
}
