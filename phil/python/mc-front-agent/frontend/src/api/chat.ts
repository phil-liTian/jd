import { BASE_URL } from '../lib/api'
import type { Citation, ToolCall, ToolResult, StreamError } from './types'

export interface StreamChatHandlers {
  onDelta: (delta: string) => void
  onDone: () => void
  onError: (err: Error) => void
  onSources?: (sources: Citation[]) => void
  onToolCall?: (tc: ToolCall) => void
  onToolResult?: (tr: ToolResult) => void
  onStreamError?: (err: StreamError) => void
}

const SOURCES_PREFIX = '__SOURCES__'
const TOOL_CALL_PREFIX = '__TOOL_CALL__'
const TOOL_RESULT_PREFIX = '__TOOL_RESULT__'
const ERROR_PREFIX = '__ERROR__'

export async function streamChat(
  sessionId: string,
  message: string,
  signal: AbortSignal,
  handlers: StreamChatHandlers,
): Promise<void> {
 let res: Response
  try {
    res = await fetch(`${BASE_URL}/api/chat`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', 'X-Mallcoo-Cookie': document.cookie },
      body: JSON.stringify({ session_id: sessionId, message }),
      signal,
    })
  } catch (err) {
    if ((err as Error).name === 'AbortError') return
    handlers.onError(err as Error)
    return
  }

  if (!res.ok || !res.body) {
    handlers.onError(new Error(`${res.status}: ${await res.text().catch(() => '')}`))
    return
  }

  await consumeSSE(res.body, signal, handlers)
}

export async function streamAnalyze(
  body: { page_url: string; requests: unknown[]; description?: string },
  signal: AbortSignal,
  handlers: StreamChatHandlers,
): Promise<void> {
  let res: Response
  try {
    res = await fetch(`${BASE_URL}/api/analyze`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', 'X-Mallcoo-Cookie': document.cookie },
      body: JSON.stringify(body),
      signal,
    })
  } catch (err) {
    if ((err as Error).name === 'AbortError') return
    handlers.onError(err as Error)
    return
  }

  if (!res.ok || !res.body) {
    handlers.onError(new Error(`${res.status}: ${await res.text().catch(() => '')}`))
    return
  }

  await consumeSSE(res.body, signal, handlers)
}

async function consumeSSE(
  body: ReadableStream<Uint8Array>,
  signal: AbortSignal,
  handlers: StreamChatHandlers,
): Promise<void> {
  const reader = body.getReader()
  const decoder = new TextDecoder()
  let buffer = ''

  try {
    for (;;) {
      const { done, value } = await reader.read()
      if (done) break
      buffer += decoder.decode(value, { stream: true })
      const lines = buffer.split('\n')
      buffer = lines.pop() ?? ''
      for (const line of lines) {
        if (!line.startsWith('data: ')) continue
        const payload = line.slice(6)
        if (payload === '[DONE]') {
          handlers.onDone()
          return
        }
        if (payload.startsWith(TOOL_CALL_PREFIX)) {
          try {
            handlers.onToolCall?.(JSON.parse(payload.slice(TOOL_CALL_PREFIX.length)))
          } catch {
            // ignore malformed
          }
          continue
        }
        if (payload.startsWith(TOOL_RESULT_PREFIX)) {
          try {
            handlers.onToolResult?.(JSON.parse(payload.slice(TOOL_RESULT_PREFIX.length)))
          } catch {
            // ignore malformed
          }
          continue
        }
        if (payload.startsWith(SOURCES_PREFIX)) {
          try {
            handlers.onSources?.(JSON.parse(payload.slice(SOURCES_PREFIX.length)))
          } catch {
            // ignore malformed
          }
          continue
        }
        if (payload.startsWith(ERROR_PREFIX)) {
          try {
            handlers.onStreamError?.(JSON.parse(payload.slice(ERROR_PREFIX.length)))
          } catch {
            // ignore malformed
          }
          continue
        }
        handlers.onDelta(payload)
      }
    }
    handlers.onDone()
  } catch (err) {
    if ((err as Error).name === 'AbortError') return
    if (signal.aborted) return
    handlers.onError(err as Error)
  }
}
