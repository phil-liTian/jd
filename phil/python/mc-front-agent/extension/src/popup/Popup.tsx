import { useState, useEffect, useRef } from 'react'
import {
  streamAnalyze,
  streamChat,
  type RequestEntry,
  type ToolCall,
  type ToolResult,
} from '../lib/api'

type State = 'idle' | 'loading' | 'done' | 'chat'

interface ChatMessage {
  role: 'user' | 'assistant'
  content: string
}

interface ToolCallTimelineEntry {
  call_id: string
  tool_name: string
  args: Record<string, unknown>
  status: 'running' | 'ok' | 'error'
  duration_ms?: number
  error?: string
  result?: unknown
}

const TOOL_LABELS: Record<string, string> = {
  capture_console: '抓取 console',
  capture_network: '补抓网络请求',
  read_dom: '读取 DOM',
  replay_request: '重放请求',
}

export default function Popup() {
  const [state, setState] = useState<State>('idle')
  const [pageUrl, setPageUrl] = useState('')
  const [requests, setRequests] = useState<RequestEntry[]>([])
  const [description, setDescription] = useState('')
  const [diagnosis, setDiagnosis] = useState('')
  const [error, setError] = useState('')
  const [toolTimeline, setToolTimeline] = useState<ToolCallTimelineEntry[]>([])
  const [messages, setMessages] = useState<ChatMessage[]>([])
  const [chatInput, setChatInput] = useState('')
  const [streaming, setStreaming] = useState(false)
  const stopStreamRef = useRef<(() => void) | null>(null)
  const lockedTabIdRef = useRef<number | null>(null)
  const sessionIdRef = useRef<string | null>(null)

  useEffect(() => {
    chrome.tabs.query({ active: true, currentWindow: true }).then(([tab]) => {
      if (!tab?.id) return
      lockedTabIdRef.current = tab.id
      setPageUrl(tab.url ?? '')
      chrome.storage.local.get([`tab_${tab.id}`]).then((data) => {
        setRequests((data[`tab_${tab.id}`] as RequestEntry[]) ?? [])
      })
    })
  }, [])

  function handleToolCall(tc: ToolCall) {
    if (!sessionIdRef.current) {
      console.warn('TOOL_CALL received before session_id, dropping', tc.call_id)
      return
    }
    setToolTimeline((prev) => [
      ...prev,
      {
        call_id: tc.call_id,
        tool_name: tc.tool_name,
        args: tc.args,
        status: 'running',
      },
    ])
    // 转发给 background 执行
    chrome.runtime.sendMessage({
      type: 'TOOL_CALL',
      tool_call: tc,
      session_id: sessionIdRef.current,
      tab_id: lockedTabIdRef.current,
    }).catch(() => {})
  }

  function handleToolResult(tr: ToolResult) {
    setToolTimeline((prev) =>
      prev.map((e) =>
        e.call_id === tr.call_id
          ? {
              ...e,
              status: tr.status,
              duration_ms: tr.duration_ms,
              error: tr.error,
              result: tr.result,
            }
          : e,
      ),
    )
  }

  async function handleAnalyze() {
    setState('loading')
    setError('')
    setDiagnosis('')
    setToolTimeline([])
    sessionIdRef.current = null
    const stop = streamAnalyze(
      pageUrl,
      requests,
      description || undefined,
      {
        onChunk: (delta) => setDiagnosis((prev) => prev + delta),
        onDone: () => setState('done'),
        onError: (err) => {
          setError(err.message)
          setState('idle')
        },
        onSession: (sid) => {
          sessionIdRef.current = sid
        },
        onToolCall: handleToolCall,
        onToolResult: handleToolResult,
        onStreamError: (err) => setError(`${err.code}: ${err.message}`),
      },
    )
    stopStreamRef.current = stop
  }

  function handleSend() {
    if (!chatInput.trim() || !sessionIdRef.current || streaming) return
    const userMsg = chatInput.trim()
    setChatInput('')
    setMessages((prev) => [...prev, { role: 'user', content: userMsg }])
    setMessages((prev) => [...prev, { role: 'assistant', content: '' }])
    setState('chat')
    setStreaming(true)
    setToolTimeline([])
    stopStreamRef.current = streamChat(
      sessionIdRef.current,
      userMsg,
      (chunk) => {
        setMessages((prev) => {
          const next = [...prev]
          next[next.length - 1] = {
            role: 'assistant',
            content: next[next.length - 1].content + chunk,
          }
          return next
        })
      },
      () => setStreaming(false),
      {
        onToolCall: handleToolCall,
        onToolResult: handleToolResult,
      },
    )
  }

  if (state === 'idle' || state === 'loading') {
    return (
      <div className="w-[400px] bg-[#1a1a1a] text-white flex flex-col rounded-lg overflow-hidden shadow-2xl">
        <div className="px-4 py-3 border-b border-[#2a2a2a]">
          <div className="text-[#ff8c42] font-bold text-sm">🔍 前端诊断助手</div>
          <div className="text-[#666] text-[10px] mt-0.5 truncate">{pageUrl || '获取页面中...'}</div>
        </div>

        <div className="overflow-auto px-3 py-2 max-h-[200px]">
          {requests.length === 0 ? (
            <p className="text-[#555] text-xs text-center mt-4">暂无请求记录</p>
          ) : (
            <div className="space-y-1">
              {requests.map((req, i) => (
                <div key={i} className="flex items-center gap-2 text-[11px] bg-[#242424] rounded px-2 py-1.5">
                  <span className="text-[#888] w-10 flex-shrink-0 font-mono">{req.method}</span>
                  <span className={`w-10 flex-shrink-0 font-semibold ${req.status >= 400 ? 'text-red-400' : 'text-green-400'}`}>
                    {req.status}
                  </span>
                  <span className="text-[#aaa] truncate flex-1">{req.url.replace(/^https?:\/\/[^/]+/, '')}</span>
                </div>
              ))}
            </div>
          )}
        </div>

        {state === 'loading' && toolTimeline.length > 0 && (
          <div className="px-3 py-2 border-t border-[#2a2a2a] max-h-[120px] overflow-auto">
            <div className="text-[#ff8c42] text-[10px] font-semibold mb-1">工具调用</div>
            <div className="space-y-1">
              {toolTimeline.map((e) => (
                <div key={e.call_id} className="text-[10px] bg-[#242424] rounded px-2 py-1">
                  <div className="flex items-center gap-1.5">
                    <span className={`
                      ${e.status === 'running' ? 'text-yellow-400 animate-pulse' : ''}
                      ${e.status === 'ok' ? 'text-green-400' : ''}
                      ${e.status === 'error' ? 'text-red-400' : ''}
                    `}>
                      {e.status === 'running' ? '⏳' : e.status === 'ok' ? '✓' : '✗'}
                    </span>
                    <span className="text-[#ccc]">{TOOL_LABELS[e.tool_name] || e.tool_name}</span>
                    {e.duration_ms !== undefined && (
                      <span className="text-[#666] ml-auto">{e.duration_ms}ms</span>
                    )}
                  </div>
                  {e.status === 'error' && e.error && (
                    <div className="text-[#888] mt-0.5 truncate">{e.error}</div>
                  )}
                </div>
              ))}
            </div>
          </div>
        )}

        <div className="px-3 py-2 border-t border-[#2a2a2a]">
          <textarea
            rows={2}
            placeholder="描述问题（可选）..."
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            className="w-full bg-[#242424] border border-[#333] rounded px-2 py-1.5 text-xs text-[#ccc] placeholder:text-[#555] outline-none focus:border-[#ff8c42] resize-none"
          />
        </div>

        {error && <div className="px-3 pb-1 text-red-400 text-xs">{error}</div>}

        <div className="px-3 pb-3 flex gap-2">
          <button
            data-testid="analyze-btn"
            onClick={handleAnalyze}
            disabled={state === 'loading'}
            className="flex-1 bg-gradient-to-br from-[#ff8c42] to-[#ff6b1a] text-white rounded-md py-2 text-sm font-semibold disabled:opacity-40"
          >
            {state === 'loading' ? '分析中...' : '开始分析'}
          </button>
          {state === 'loading' && (
            <button
              onClick={() => stopStreamRef.current?.()}
              className="bg-[#333] text-[#aaa] rounded-md px-3 text-sm"
            >
              放弃
            </button>
          )}
        </div>
      </div>
    )
  }

  if (state === 'done') {
    return (
      <div className="w-[400px] bg-[#1a1a1a] text-white flex flex-col rounded-lg overflow-hidden shadow-2xl">
        <div className="px-4 py-3 border-b border-[#2a2a2a] flex items-center justify-between">
          <div className="text-[#ff8c42] font-bold text-sm">📋 诊断报告</div>
          <button onClick={() => { setState('idle'); setMessages([]); setDiagnosis('') }} className="text-[#555] text-xs hover:text-[#999]">
            ← 重新分析
          </button>
        </div>

        <div className="overflow-auto px-4 py-3 space-y-3 max-h-[360px]">
          {toolTimeline.length > 0 && (
            <div>
              <div className="text-[#ff8c42] text-[10px] font-semibold mb-1">工具调用过程</div>
              <div className="space-y-1">
                {toolTimeline.map((e) => (
                  <div key={e.call_id} className="text-[10px] bg-[#242424] rounded px-2 py-1">
                    <div className="flex items-center gap-1.5">
                      <span className={`
                        ${e.status === 'running' ? 'text-yellow-400' : ''}
                        ${e.status === 'ok' ? 'text-green-400' : ''}
                        ${e.status === 'error' ? 'text-red-400' : ''}
                      `}>
                        {e.status === 'running' ? '⏳' : e.status === 'ok' ? '✓' : '✗'}
                      </span>
                      <span className="text-[#ccc]">{TOOL_LABELS[e.tool_name] || e.tool_name}</span>
                      {e.duration_ms !== undefined && (
                        <span className="text-[#666] ml-auto">{e.duration_ms}ms</span>
                      )}
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          <div>
            <div className="text-[#ff8c42] text-[10px] font-semibold mb-1">AI 诊断</div>
            <p className="text-[#ccc] text-xs whitespace-pre-wrap">{diagnosis}</p>
          </div>
        </div>

        <div className="px-3 py-2 border-t border-[#2a2a2a] flex gap-2">
          <input
            type="text"
            placeholder="继续追问..."
            value={chatInput}
            onChange={(e) => setChatInput(e.target.value)}
            onKeyDown={(e) => e.key === 'Enter' && handleSend()}
            className="flex-1 bg-[#242424] border border-[#333] rounded px-2 py-1.5 text-xs text-[#ccc] placeholder:text-[#555] outline-none focus:border-[#ff8c42]"
          />
          <button
            onClick={handleSend}
            disabled={!chatInput.trim()}
            className="bg-[#ff8c42] text-white rounded px-3 py-1.5 text-xs disabled:opacity-40"
          >
            发送
          </button>
        </div>
      </div>
    )
  }

  // chat state
  return (
    <div className="w-[400px] bg-[#1a1a1a] text-white flex flex-col rounded-lg overflow-hidden shadow-2xl">
      <div className="px-4 py-3 border-b border-[#2a2a2a] flex items-center justify-between">
        <div className="text-[#ff8c42] font-bold text-sm">💬 对话追问</div>
        <button onClick={() => { stopStreamRef.current?.(); setStreaming(false); setState('done') }} className="text-[#555] text-xs hover:text-[#999]">
          ← 返回报告
        </button>
      </div>

      <div className="overflow-auto px-3 py-3 space-y-2 flex-1 max-h-[360px]">
        {messages.map((msg, i) => (
          <div key={i} className={`flex ${msg.role === 'user' ? 'justify-end' : 'justify-start'}`}>
            <div
              className={`max-w-[80%] rounded-xl px-3 py-2 text-xs ${
                msg.role === 'user'
                  ? 'bg-[#ff8c42] text-white rounded-br-sm'
                  : 'bg-[#2a2a2a] text-[#ccc] rounded-bl-sm'
              }`}
            >
              {msg.content}
              {streaming && i === messages.length - 1 && msg.role === 'assistant' && (
                <span className="animate-pulse ml-0.5">▋</span>
              )}
            </div>
          </div>
        ))}
      </div>

      <div className="px-3 py-2 border-t border-[#2a2a2a] flex gap-2">
        <input
          type="text"
          placeholder="继续追问..."
          value={chatInput}
          onChange={(e) => setChatInput(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && handleSend()}
          disabled={streaming}
          className="flex-1 bg-[#242424] border border-[#333] rounded px-2 py-1.5 text-xs text-[#ccc] placeholder:text-[#555] outline-none focus:border-[#ff8c42] disabled:opacity-40"
        />
        <button
          onClick={handleSend}
          disabled={!chatInput.trim() || streaming}
          className="bg-[#ff8c42] text-white rounded px-3 py-1.5 text-xs disabled:opacity-40"
        >
          发送
        </button>
      </div>
    </div>
  )
}
