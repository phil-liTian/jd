import { useEffect, useState, useCallback } from 'react'
import { useQueryClient } from '@tanstack/react-query'
import { useSessionDetail, useCreateSession, useSessionList } from '../../api/sessions'
import type { ChatMessageOut, Citation, ToolCall, ToolResult } from '../../api/types'
import ChatSidebar from './ChatSidebar'
import ChatMessageList, { type ChatMessageView, type ToolCallView } from './ChatMessageList'
import ChatInput from './ChatInput'
import { useStreamChat } from './useStreamChat'

export default function ChatPage() {
  const [currentId, setCurrentId] = useState<string | null>(null)
  const queryClient = useQueryClient()
  const createSession = useCreateSession()
  const { data: listData } = useSessionList({ page: 1, page_size: 50 })

  const { data: session } = useSessionDetail(currentId)
  const [messages, setMessages] = useState<ChatMessageView[]>([])

  const { status, send } = useStreamChat(currentId ?? undefined)

  // 进入或刷新页面时：currentId 为空且列表非空 → 自动选中最近一个会话
  useEffect(() => {
    if (!currentId && listData && listData.items.length > 0) {
      setCurrentId(listData.items[0].id)
    }
  }, [currentId, listData])

  useEffect(() => {
    if (session?.messages) {
      setMessages(session.messages.map((m: ChatMessageOut) => ({ ...m })))
    } else {
      setMessages([])
    }
  }, [session?.messages])

  const onSend = useCallback(
    (text: string) => {
      if (!currentId) return
      const userMsg: ChatMessageView = {
        id: `local-user-${Date.now()}`,
        role: 'user',
        content: text,
        created_at: new Date().toISOString(),
      }
      const assistantMsg: ChatMessageView = {
        id: `local-assistant-${Date.now()}`,
        role: 'assistant',
        content: '',
        created_at: new Date().toISOString(),
        streaming: true,
      }
      setMessages((prev) => [...prev, userMsg, assistantMsg])

      send(text, {
        onDelta: (delta) => {
          setMessages((prev) =>
            prev.map((m) =>
              m.id === assistantMsg.id ? { ...m, content: m.content + delta } : m,
            ),
          )
        },
        onSources: (sources: Citation[]) => {
          setMessages((prev) =>
            prev.map((m) =>
              m.id === assistantMsg.id ? { ...m, sources } : m,
            ),
          )
        },
        onToolCall: (tc: ToolCall) => {
          setMessages((prev) =>
            prev.map((m) =>
              m.id === assistantMsg.id
                ? {
                    ...m,
                    toolCalls: [
                      ...(m.toolCalls ?? []),
                      {
                        call_id: tc.call_id,
                        tool_name: tc.tool_name,
                        args: tc.args,
                        status: 'running' as const,
                      } satisfies ToolCallView,
                    ],
                  }
                : m,
            ),
          )
        },
        onToolResult: (tr: ToolResult) => {
          setMessages((prev) =>
            prev.map((m) =>
              m.id === assistantMsg.id
                ? {
                    ...m,
                    toolCalls: (m.toolCalls ?? []).map((tc) =>
                      tc.call_id === tr.call_id
                        ? {
                            ...tc,
                            status: tr.status,
                            duration_ms: tr.duration_ms,
                            error: tr.error,
                            result: tr.result,
                          }
                        : tc,
                    ),
                  }
                : m,
            ),
          )
        },
        onDone: () => {
          setMessages((prev) =>
            prev.map((m) =>
              m.id === assistantMsg.id
                ? { ...m, streaming: false, content: m.content.trim() || '无相关知识' }
                : m,
            ),
          )
          queryClient.invalidateQueries({ queryKey: ['sessions', 'detail', currentId] })
          queryClient.invalidateQueries({ queryKey: ['sessions', 'list'] })
        },
        onError: () => {
          setMessages((prev) =>
            prev.map((m) =>
              m.id === assistantMsg.id
                ? { ...m, streaming: false, content: m.content || '⚠️ 请求失败' }
                : m,
            ),
          )
        },
      })
    },
    [currentId, send, queryClient],
  )

  // 只有用户主动点"新会话"按钮才创建，避免刷新页面时堆积空会话
  const onNew = () => {
    if (createSession.isPending) return
    createSession.mutate(undefined, {
      onSuccess: (res) => setCurrentId(res.id),
    })
  }
  const onSelect = (id: string) => setCurrentId(id)
  const onDeletedCurrent = () => {
    // 删除当前会话后，由 listData 更新驱动 useEffect 自动选中下一个
    setCurrentId(null)
  }

  return (
    <div className="flex h-screen bg-[#f5f5f5]">
      <ChatSidebar
        currentId={currentId}
        onSelect={onSelect}
        onNew={onNew}
        onDeletedCurrent={onDeletedCurrent}
      />
      <main className="flex-1 flex flex-col overflow-hidden">
        <header className="bg-white px-6 py-3 border-b border-[#eee] flex-shrink-0 flex items-center justify-between">
          <div>
            <h1 className="text-sm font-bold text-[#1a1a1a]">对话</h1>
            <p className="text-[#999] text-[11px] mt-0.5">
              {session?.description ?? '新对话'}
            </p>
          </div>
        </header>
        <ChatMessageList messages={messages} />
        <ChatInput disabled={status === 'streaming' || !currentId} onSend={onSend} />
      </main>
    </div>
  )
}
