import { useCallback, useRef, useState } from 'react'
import { streamChat } from '../../api/chat'
import type { Citation, ToolCall, ToolResult, StreamError } from '../../api/types'

export type ChatStatus = 'idle' | 'streaming' | 'error'

export interface SendHandlers {
  onDelta: (delta: string) => void
  onDone: () => void
  onError: (err: Error) => void
  onSources?: (sources: Citation[]) => void
  onToolCall?: (tc: ToolCall) => void
  onToolResult?: (tr: ToolResult) => void
  onStreamError?: (err: StreamError) => void
}

export function useStreamChat(sessionId: string | undefined) {
  const [status, setStatus] = useState<ChatStatus>('idle')
  const abortRef = useRef<AbortController | null>(null)

  const send = useCallback(
    (text: string, handlers: SendHandlers) => {
      if (!sessionId || !text.trim() || status === 'streaming') return
      const controller = new AbortController()
      abortRef.current = controller
      setStatus('streaming')
      streamChat(sessionId, text, controller.signal, handlers).then(() => {
        setStatus('idle')
      })
    },
    [sessionId, status],
  )

  const stop = useCallback(() => {
    abortRef.current?.abort()
    setStatus('idle')
  }, [])

  return { status, send, stop }
}
