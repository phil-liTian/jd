;(() => {
  function sendToBackground(entry: {
    level: 'error' | 'warn' | 'log'
    text: string
    url?: string
    line?: number
    ts: number
  }) {
    chrome.runtime.sendMessage({ type: 'CONSOLE_ENTRY', entry }).catch(() => {})
  }

  const originalError = console.error
  const originalWarn = console.warn

  console.error = function (...args: unknown[]) {
    try {
      sendToBackground({
        level: 'error',
        text: args.map((a) => (typeof a === 'string' ? a : safeStringify(a))).join(' '),
        ts: Date.now(),
      })
    } catch {
      // ignore
    }
    return originalError.apply(console, args as Parameters<typeof originalError>)
  }

  console.warn = function (...args: unknown[]) {
    try {
      sendToBackground({
        level: 'warn',
        text: args.map((a) => (typeof a === 'string' ? a : safeStringify(a))).join(' '),
        ts: Date.now(),
      })
    } catch {
      // ignore
    }
    return originalWarn.apply(console, args as Parameters<typeof originalWarn>)
  }

  function safeStringify(v: unknown): string {
    try {
      return JSON.stringify(v)
    } catch {
      return String(v)
    }
  }
})()
