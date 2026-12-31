import { handleToolCall, pushConsoleEntry, clearConsoleBuffer } from '../background/tool_executor'

const MAX_ENTRIES = 20

export interface RequestEntry {
  url: string
  method: string
  status: number
  response_body: unknown
}

export interface ToolCallMessage {
  type: 'TOOL_CALL'
  tool_call: {
    call_id: string
    tool_name: string
    args: Record<string, unknown>
    retry?: boolean
  }
  session_id: string
  tab_id: number
}

async function handleMessage(
  message: Record<string, unknown>,
  sender: chrome.runtime.MessageSender,
): Promise<void> {
  if (message.type === 'REQUEST_CAPTURED') {
    const tabId = sender.tab?.id
    if (!tabId) return
    const key = `tab_${tabId}`
    const result = await chrome.storage.local.get([key])
    const entries: RequestEntry[] = (result[key] as RequestEntry[]) ?? []
    entries.push(message.entry as RequestEntry)
    await chrome.storage.local.set({ [key]: entries.slice(-MAX_ENTRIES) })
    return
  }

  if (message.type === 'CONSOLE_ENTRY') {
    const tabId = sender.tab?.id
    if (!tabId) return
    pushConsoleEntry(tabId, message.entry as Parameters<typeof pushConsoleEntry>[1])
    return
  }

  if (message.type === 'TOOL_CALL') {
    const msg = message as unknown as ToolCallMessage
    await handleToolCall(msg.tool_call, msg.session_id, msg.tab_id)
    return
  }
}

chrome.runtime.onMessage.addListener((message, sender) => {
  handleMessage(message as Record<string, unknown>, sender)
})

chrome.tabs.onRemoved.addListener((tabId) => {
  clearConsoleBuffer(tabId)
})
