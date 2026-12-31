import { submitToolResult, type RequestEntry } from '../lib/api'

interface ToolCall {
  call_id: string
  tool_name: string
  args: Record<string, unknown>
  retry?: boolean
}

const CONSOLE_BUFFER_SIZE = 200
const consoleBuffers = new Map<number, ConsoleEntry[]>()

interface ConsoleEntry {
  level: 'error' | 'warn' | 'log'
  text: string
  url?: string
  line?: number
  ts: number
}

export function pushConsoleEntry(tabId: number, entry: ConsoleEntry): void {
  let buf = consoleBuffers.get(tabId)
  if (!buf) {
    buf = []
    consoleBuffers.set(tabId, buf)
  }
  buf.push(entry)
  if (buf.length > CONSOLE_BUFFER_SIZE) {
    buf.splice(0, buf.length - CONSOLE_BUFFER_SIZE)
  }
}

export function clearConsoleBuffer(tabId: number): void {
  consoleBuffers.delete(tabId)
}

export async function handleToolCall(
  tc: ToolCall,
  sessionId: string,
  tabId: number,
): Promise<void> {
  let result: { status: 'ok' | 'error'; result?: unknown; error?: string }
  try {
    result = await execute(tc.tool_name, tc.args, tabId)
  } catch (err) {
    result = {
      status: 'error',
      error: err instanceof Error ? `${err.name}: ${err.message}` : String(err),
    }
  }
  await submitToolResult(sessionId, tc.call_id, result)
}

async function execute(
  name: string,
  args: Record<string, unknown>,
  tabId: number,
): Promise<{ status: 'ok' | 'error'; result?: unknown; error?: string }> {
  switch (name) {
    case 'capture_console':
      return captureConsole(tabId, args)
    case 'capture_network':
      return captureNetwork(tabId, args)
    case 'read_dom':
      return readDom(tabId, args)
    default:
      return { status: 'error', error: `unknown tool: ${name}` }
  }
}

async function captureConsole(
  tabId: number,
  args: Record<string, unknown>,
): Promise<{ status: 'ok'; result: { entries: ConsoleEntry[] } }> {
  const level = (args.level as string) || 'error'
  const limit = (args.limit as number) || 50
  const buf = consoleBuffers.get(tabId) ?? []
  const filtered = level === 'all' ? buf : buf.filter((e) => e.level === level)
  const entries = filtered.slice(-limit)
  return { status: 'ok', result: { entries } }
}

async function captureNetwork(
  tabId: number,
  args: Record<string, unknown>,
): Promise<{ status: 'ok'; result: { entries: RequestEntry[] } }> {
  const urlFilter = (args.url_filter as string) || ''
  const limit = (args.limit as number) || 10
  const key = `tab_${tabId}`
  const data = await chrome.storage.local.get([key])
  const all = (data[key] as RequestEntry[]) ?? []
  const filtered = urlFilter
    ? all.filter((r) => r.url.toLowerCase().includes(urlFilter.toLowerCase()))
    : all
  return { status: 'ok', result: { entries: filtered.slice(-limit) } }
}

async function readDom(
  tabId: number,
  args: Record<string, unknown>,
): Promise<{ status: 'ok' | 'error'; result?: unknown; error?: string }> {
  const selector = (args.selector as string) || 'body'
  const limit = (args.limit as number) || 5000
  try {
    const results = await chrome.scripting.executeScript({
      target: { tabId },
      func: (sel: string, lim: number) => {
        const el = document.querySelector(sel)
        const html = el?.outerHTML ?? ''
        return { html: html.slice(0, lim), count: html.length }
      },
      args: [selector, limit],
    })
    if (!results[0]) {
      return { status: 'error', error: 'no result from executeScript' }
    }
    return { status: 'ok', result: results[0].result }
  } catch (err) {
    return {
      status: 'error',
      error: err instanceof Error ? `${err.name}: ${err.message}` : String(err),
    }
  }
}
