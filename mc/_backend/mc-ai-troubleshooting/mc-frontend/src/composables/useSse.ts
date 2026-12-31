import { ref, onUnmounted } from 'vue'

export type SseEventType =
  | 'MEMORY_LOAD' | 'LOOP_ROUND' | 'THOUGHT' | 'TEXT_DELTA' | 'SUB_AGENT_START'
  | 'OBSERVATION' | 'CONFLICTS' | 'ASK_USER' | 'CONCLUSION' | 'IDLE' | 'STALLED' | 'ERROR'
  | 'PLAN' | 'SUB_AGENT_RUNNING' | 'SUB_AGENT_COMPLETE'

export interface SseEvent {
  eventType: SseEventType
  message: string
  payload: Record<string, unknown>
}

export function useSse(onEvent: (event: SseEvent) => void) {
  const connected = ref(false)
  const connecting = ref(false)
  let es: EventSource | null = null

  const EVENT_TYPES: SseEventType[] = [
    'MEMORY_LOAD', 'LOOP_ROUND', 'THOUGHT', 'TEXT_DELTA', 'SUB_AGENT_START',
    'OBSERVATION', 'CONFLICTS', 'ASK_USER', 'CONCLUSION', 'IDLE', 'STALLED', 'ERROR',
    'PLAN', 'SUB_AGENT_RUNNING', 'SUB_AGENT_COMPLETE',
  ]

  function connect(url: string): Promise<void> {
    disconnect()
    connecting.value = true
    return new Promise<void>((resolve, reject) => {
      es = new EventSource(url, { withCredentials: true })

      es.onopen = () => {
        connected.value = true
        connecting.value = false
        resolve()
      }

      es.onerror = () => {
        const wasConnecting = !connected.value
        connected.value = false
        connecting.value = false
        // 不主动 close：网络抖动时让浏览器 EventSource 自动重连（readyState=CONNECTING），
        // 避免偶发断连后流式事件全丢。后端 GET /events 的 shouldStartLoop 判断
        // conversationHistory 非空 → 不会重复启动 ReAct loop，重连安全。
        // 服务端彻底关闭（会话不存在返回 ERROR 并 complete）时 readyState=CLOSED，自动停止重连
        if (es && es.readyState === EventSource.CLOSED) {
          es = null
        }
        // 首次连接就失败（onopen 未触发）→ reject 让调用方感知，避免乐观推送的 AI 气泡卡死
        if (wasConnecting) reject(new Error('SSE 连接失败'))
      }

      for (const type of EVENT_TYPES) {
        es.addEventListener(type, (e: MessageEvent) => {
          try {
            const data = JSON.parse(e.data) as SseEvent
            onEvent({ ...data, eventType: type })
          } catch {
            onEvent({ eventType: type, message: e.data, payload: {} })
          }
        })
      }
    })
  }

  function disconnect() {
    if (es) {
      es.close()
      es = null
      connected.value = false
    }
  }

  onUnmounted(disconnect)

  return { connected, connecting, connect, disconnect }
}
