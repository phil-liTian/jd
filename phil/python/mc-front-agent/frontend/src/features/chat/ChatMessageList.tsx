import { useEffect, useRef, useState } from 'react'
import type { ChatMessageOut, Citation } from '../../api/types'

export interface ToolCallView {
  call_id: string
  tool_name: string
  args: Record<string, unknown>
  status: 'running' | 'ok' | 'error'
  duration_ms?: number
  error?: string
  result?: unknown
}

export interface ChatMessageView extends ChatMessageOut {
  streaming?: boolean
  sources?: Citation[]
  toolCalls?: ToolCallView[]
}

interface ChatMessageListProps {
  messages: ChatMessageView[]
}

export default function ChatMessageList({ messages }: ChatMessageListProps) {
  const endRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    endRef.current?.scrollIntoView({ behavior: 'smooth' })
  }, [messages])

  return (
    <div className="flex-1 overflow-auto px-6 py-4 flex flex-col gap-3">
      {messages.length === 0 && (
        <div className="flex-1 flex items-center justify-center">
          <div className="text-center">
            <div className="text-4xl mb-3">💬</div>
            <p className="text-[#999] text-sm">开始一个新对话</p>
            <p className="text-[#bbb] text-xs mt-1">问任何前端开发问题</p>
          </div>
        </div>
      )}
      {messages.map((m) => (
        <MessageBubble key={m.id} message={m} />
      ))}
      <div ref={endRef} />
    </div>
  )
}

function MessageBubble({ message }: { message: ChatMessageView }) {
  const isUser = message.role === 'user'
  return (
    <div className={`flex ${isUser ? 'justify-end' : 'justify-start'}`}>
      <div
        className={`max-w-[80%] rounded-lg px-4 py-2 text-sm whitespace-pre-wrap break-words ${
          isUser
            ? 'bg-[#ff8c42] text-white'
            : 'bg-white text-[#1a1a1a] border border-[#eee]'
        }`}
      >
        {message.content
          ? message.content
          : (!isUser && message.streaming ? (
              <span className="thinking-dots">
                思考中
                <span className="thinking-dots__dot" />
                <span className="thinking-dots__dot" />
                <span className="thinking-dots__dot" />
              </span>
            ) : null)}
        {!isUser && message.toolCalls && message.toolCalls.length > 0 && (
          <ToolCallsCard toolCalls={message.toolCalls} />
        )}
        {!isUser && !message.streaming && message.sources && message.sources.length > 0 && (
          <SourcesCard sources={message.sources} />
        )}
      </div>
    </div>
  )
}

const TOOL_LABELS: Record<string, string> = {
  capture_console: '抓取 console',
  capture_network: '补抓网络请求',
  read_dom: '读取 DOM',
  replay_request: '重放请求',
}

function ToolCallsCard({ toolCalls }: { toolCalls: ToolCallView[] }) {
  return (
    <div className="mt-2 pt-2 border-t border-[#eee] flex flex-col gap-1.5">
      {toolCalls.map((tc) => (
        <ToolCallRow key={tc.call_id} tc={tc} />
      ))}
    </div>
  )
}

function ToolCallRow({ tc }: { tc: ToolCallView }) {
  const [expanded, setExpanded] = useState(false)
  const label = TOOL_LABELS[tc.tool_name] || tc.tool_name
  const statusIcon = tc.status === 'running' ? '⏳' : tc.status === 'ok' ? '✓' : '✗'
  const statusColor = tc.status === 'running'
    ? 'text-yellow-500'
    : tc.status === 'ok'
      ? 'text-green-500'
      : 'text-red-500'

  return (
    <div className="text-[11px] bg-[#fafafa] border border-[#eee] rounded p-2">
      <button
        type="button"
        onClick={() => setExpanded((v) => !v)}
        className="w-full flex items-center gap-1.5 text-left"
      >
        <span className={statusColor}>{statusIcon}</span>
        <span className="font-medium text-[#1a1a1a]">{label}</span>
        {tc.duration_ms !== undefined && (
          <span className="text-[#999] ml-auto">{tc.duration_ms}ms</span>
        )}
      </button>
      {expanded && (
        <div className="mt-1.5 flex flex-col gap-1">
          <div className="text-[#666]">
            <span className="text-[#999]">参数:</span>{' '}
            <code className="text-[10px] bg-white border border-[#eee] rounded px-1">
              {JSON.stringify(tc.args)}
            </code>
          </div>
          {tc.error && <div className="text-red-500">错误: {tc.error}</div>}
          {tc.result !== undefined && (
            <div className="text-[#666]">
              <span className="text-[#999]">结果:</span>
              <pre className="text-[10px] bg-white border border-[#eee] rounded p-1 mt-0.5 overflow-auto max-h-32">
                {JSON.stringify(tc.result, null, 2)}
              </pre>
            </div>
          )}
        </div>
      )}
    </div>
  )
}

function SourcesCard({ sources }: { sources: Citation[] }) {
  const [expanded, setExpanded] = useState(false)
  return (
    <div className="mt-2 pt-2 border-t border-[#eee]">
      <button
        type="button"
        onClick={() => setExpanded((v) => !v)}
        className="text-[11px] text-[#999] hover:text-[#666] flex items-center gap-1"
      >
        <span>📎 引用来源 ({sources.length})</span>
        <span>{expanded ? '收起' : '展开'}</span>
      </button>
      {expanded && (
        <div className="mt-2 flex flex-col gap-2">
          {sources.map((s, i) => (
            <div key={i} className="text-[11px] bg-[#fafafa] border border-[#eee] rounded p-2">
              <div className="flex items-center justify-between mb-1">
                <span className="font-medium text-[#1a1a1a]">
                  {s.type === 'document' ? '📄' : '💡'} {s.source}
                </span>
                <span className="text-[#999]">
                  相似度 {s.score.toFixed(3)} · 重排 {s.rerank_score.toFixed(3)}
                </span>
              </div>
              <div className="text-[#666] line-clamp-3 whitespace-pre-wrap">{s.content}</div>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}

