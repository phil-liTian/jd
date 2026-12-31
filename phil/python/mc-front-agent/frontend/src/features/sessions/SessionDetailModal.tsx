import { useState } from 'react'
import { useSessionDetail } from '../../api/sessions'
import type { ChatMessageOut } from '../../api/types'

interface SessionDetailModalProps {
  sessionId: string | null
  onClose: () => void
}

type Tab = 'requests' | 'diagnosis' | 'chat'

export default function SessionDetailModal({ sessionId, onClose }: SessionDetailModalProps) {
  const [tab, setTab] = useState<Tab>('diagnosis')
  const { data, isLoading } = useSessionDetail(sessionId)

  if (!sessionId) return null

  return (
    <div className="fixed inset-0 bg-black/40 z-50 flex items-center justify-center p-6">
      <div className="bg-white rounded-xl w-full max-w-2xl max-h-[80vh] flex flex-col shadow-2xl">
        {/* 标题 */}
        <div className="px-6 py-4 border-b border-[#eee] flex items-center justify-between flex-shrink-0">
          <div className="flex-1 min-w-0">
            <h2 className="font-semibold text-[#1a1a1a] text-sm">诊断详情</h2>
            {data && (
              <p className="text-[#999] text-[10px] truncate mt-0.5">{data.page_url}</p>
            )}
          </div>
          <button onClick={onClose} className="text-[#999] hover:text-[#555] text-lg ml-4">✕</button>
        </div>

        {/* Tabs */}
        <div className="flex border-b border-[#eee] px-6 flex-shrink-0">
          {([
            { key: 'diagnosis', label: '诊断结果' },
            { key: 'requests', label: '请求快照' },
            { key: 'chat', label: '对话记录' },
          ] as { key: Tab; label: string }[]).map(({ key, label }) => (
            <button
              key={key}
              onClick={() => setTab(key)}
              className={`px-4 py-2.5 text-xs border-b-2 transition-colors ${
                tab === key
                  ? 'border-[#ff8c42] text-[#ff8c42] font-semibold'
                  : 'border-transparent text-[#888] hover:text-[#555]'
              }`}
            >
              {label}
            </button>
          ))}
        </div>

        {/* 内容 */}
        <div className="flex-1 overflow-auto p-6">
          {isLoading && <p className="text-[#999] text-sm">加载中...</p>}

          {data && tab === 'diagnosis' && (
            <div className="space-y-4">
              {data.description && (
                <div>
                  <div className="text-[10px] font-semibold text-[#ff8c42] mb-1">用户描述</div>
                  <p className="text-sm text-[#333]">{data.description}</p>
                </div>
              )}
              <div>
                <div className="text-[10px] font-semibold text-[#ff8c42] mb-1">AI 诊断</div>
                <p className="text-sm text-[#333] whitespace-pre-wrap">
                  {typeof data.diagnosis.diagnosis === 'string' ? data.diagnosis.diagnosis : JSON.stringify(data.diagnosis, null, 2)}
                </p>
              </div>
              {Array.isArray(data.diagnosis.suggestions) && data.diagnosis.suggestions.length > 0 && (
                <div>
                  <div className="text-[10px] font-semibold text-[#ff8c42] mb-1">建议</div>
                  <ul className="space-y-1">
                    {(data.diagnosis.suggestions as string[]).map((s, i) => (
                      <li key={i} className="text-xs text-[#555] flex gap-2">
                        <span className="text-[#ff8c42]">•</span> {s}
                      </li>
                    ))}
                  </ul>
                </div>
              )}
            </div>
          )}

          {data && tab === 'requests' && (
            <div className="space-y-2">
              {data.requests_snapshot.length === 0 && (
                <p className="text-[#bbb] text-sm">无请求快照</p>
              )}
              {data.requests_snapshot.map((req, i) => (
                <div key={i} className="bg-[#f8f8f8] rounded-md p-3 text-xs">
                  <div className="flex gap-2 mb-1">
                    <span className="font-mono text-[#888]">{req.method}</span>
                    <span
                      className={`font-semibold ${req.status >= 400 ? 'text-red-500' : 'text-green-600'}`}
                    >
                      {req.status}
                    </span>
                    <span className="text-[#555] truncate">{req.url}</span>
                  </div>
                  {req.response_body != null && (
                    <pre className="text-[10px] text-[#777] overflow-auto max-h-32 mt-1">
                      {JSON.stringify(req.response_body, null, 2)}
                    </pre>
                  )}
                </div>
              ))}
            </div>
          )}

          {data && tab === 'chat' && (
            <div className="space-y-3">
              {data.messages.length === 0 && (
                <p className="text-[#bbb] text-sm">暂无对话记录</p>
              )}
              {data.messages.map((msg: ChatMessageOut) => (
                <div
                  key={msg.id}
                  className={`flex ${msg.role === 'user' ? 'justify-end' : 'justify-start'}`}
                >
                  <div
                    className={`max-w-[80%] rounded-xl px-3 py-2 text-xs ${
                      msg.role === 'user'
                        ? 'bg-[#ff8c42] text-white rounded-br-sm'
                        : 'bg-[#f0f0f0] text-[#333] rounded-bl-sm'
                    }`}
                  >
                    {msg.content}
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  )
}
