export const BASE_URL = 'http://localhost:8000'

export interface RequestEntry {
  url: string
  method: string
  status: number
  response_body: unknown
}

export interface MatchedEntry {
  id: string
  symptom: string
  cause: string
  solution: string
  tags: string[]
}

export interface ToolCall {
  call_id: string
  tool_name: string
  args: Record<string, unknown>
  retry?: boolean
}

export interface ToolResult {
  call_id: string
  tool_name: string
  status: 'ok' | 'error'
  result?: unknown
  error?: string
  duration_ms: number
}

export interface StreamError {
  code: string
  message: string
}

export interface AnalyzeResponse {
  session_id: string
  matched_entries: MatchedEntry[]
  diagnosis: string
  suggestions: string[]
}

export interface StreamHandlers {
  onChunk: (delta: string) => void
  onDone: () => void
  onError?: (err: Error) => void
  onToolCall?: (tc: ToolCall) => void
  onToolResult?: (tr: ToolResult) => void
  onStreamError?: (err: StreamError) => void
  onSession?: (sessionId: string) => void
}

const TOOL_CALL_PREFIX = '__TOOL_CALL__'
const TOOL_RESULT_PREFIX = '__TOOL_RESULT__'
const ERROR_PREFIX = '__ERROR__'
const SESSION_PREFIX = '__SESSION__'

export async function analyzeRequests(
  _pageUrl: string,
  _requests: RequestEntry[],
  _description?: string,
): Promise<AnalyzeResponse> {
  throw new Error('analyzeRequests is deprecated, use streamAnalyze instead')
}

export function streamAnalyze(
  pageUrl: string,
  requests: RequestEntry[],
  description: string | undefined,
  handlers: StreamHandlers,
): () => void {
  const controller = new AbortController()
  const body: Record<string, unknown> = { page_url: pageUrl, requests }
  if (description !== undefined) body.description = description

  fetch(`${BASE_URL}/api/analyze`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
    signal: controller.signal,
  })
    .then(async (res) => {
      if (!res.ok) {
        const text = await res.text().catch(() => '')
        handlers.onError?.(new Error(`${res.status}: ${text}`))
        handlers.onDone()
        return
      }
      await consumeSSE(res.body!, controller.signal, handlers)
    })
    .catch((err) => {
      if (err.name !== 'AbortError') {
        handlers.onError?.(err)
      }
      handlers.onDone()
    })

  return () => controller.abort()
}

export function streamChat(
  sessionId: string,
  message: string,
  onChunk: (chunk: string) => void,
  onDone: () => void,
  handlers?: {
    onToolCall?: (tc: ToolCall) => void
    onToolResult?: (tr: ToolResult) => void
    onStreamError?: (err: StreamError) => void
  },
): () => void {
  const controller = new AbortController()

  fetch(`${BASE_URL}/api/chat`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ session_id: sessionId, message }),
    signal: controller.signal,
  })
    .then(async (res) => {
      if (!res.ok) {
        const text = await res.text().catch(() => '')
        handlers?.onStreamError?.({ code: `${res.status}`, message: text })
        onDone()
        return
      }
      await consumeSSE(res.body!, controller.signal, {
        onChunk,
        onDone,
        onToolCall: handlers?.onToolCall,
        onToolResult: handlers?.onToolResult,
        onStreamError: handlers?.onStreamError,
      })
    })
    .catch((err) => {
      if (err.name !== 'AbortError') {
        handlers?.onStreamError?.({ code: 'network', message: err.message })
      }
      onDone()
    })

  return () => controller.abort()
}

async function consumeSSE(
  body: ReadableStream<Uint8Array>,
  signal: AbortSignal,
  handlers: StreamHandlers,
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
            // ignore
          }
          continue
        }
        if (payload.startsWith(TOOL_RESULT_PREFIX)) {
          try {
            handlers.onToolResult?.(JSON.parse(payload.slice(TOOL_RESULT_PREFIX.length)))
          } catch {
            // ignore
          }
          continue
        }
        if (payload.startsWith(SESSION_PREFIX)) {
          try {
            const parsed = JSON.parse(payload.slice(SESSION_PREFIX.length))
            if (parsed?.session_id) {
              handlers.onSession?.(parsed.session_id as string)
            }
          } catch {
            // ignore
          }
          continue
        }
        if (payload.startsWith(ERROR_PREFIX)) {
          try {
            handlers.onStreamError?.(JSON.parse(payload.slice(ERROR_PREFIX.length)))
          } catch {
            // ignore
          }
          continue
        }
        handlers.onChunk(payload)
      }
    }
    handlers.onDone()
  } catch (err) {
    if ((err as Error).name === 'AbortError') return
    if (signal.aborted) return
    handlers.onError?.(err as Error)
    handlers.onDone()
  }
}

export async function submitToolResult(
  sessionId: string,
  callId: string,
  result: unknown,
): Promise<void> {
  try {
    await fetch(`${BASE_URL}/api/tool_result`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ session_id: sessionId, call_id: callId, result }),
    })
  } catch (err) {
    console.error('submitToolResult failed', err)
  }
}
