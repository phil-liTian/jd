# Chrome Extension Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a Chrome Extension MV3 popup that auto-captures network requests via content script monkey-patching, sends them to the FastAPI backend for AI diagnosis, and supports multi-turn SSE streaming chat.

**Architecture:** Content script monkey-patches XHR/fetch at `document_start` → sends each completed request to background service worker via `chrome.runtime.sendMessage` → background stores last 20 entries per tab in `chrome.storage.session` → Popup reads entries on open, calls `POST /api/analyze`, then supports `POST /api/chat` (SSE `data: <chunk>\n\n`, ends with `data: [DONE]\n\n`). Vite multi-entry build produces `popup.html`, `background.js`, `content.js` in `dist/`.

**Tech Stack:** React 18, TypeScript (strict), Vite, TailwindCSS 4 (`@tailwindcss/vite`), Vitest + React Testing Library, Chrome Extension MV3, no Options page (backend URL hardcoded `http://localhost:8000`)

---

## File Structure

```
extension/
├── popup.html                     # Popup HTML entry (built to dist/popup.html)
├── public/
│   ├── manifest.json              # Copied as-is to dist/
│   └── icons/
│       └── icon.svg               # Orange "D" icon placeholder
├── src/
│   ├── background/
│   │   └── background.ts          # Service worker: receive REQUEST_CAPTURED, write storage.session
│   ├── content/
│   │   └── content.ts             # Monkey-patch XHR/fetch, sendMessage per request
│   ├── popup/
│   │   ├── index.css              # @import "tailwindcss"
│   │   ├── main.tsx               # React.createRoot mount
│   │   └── Popup.tsx              # State machine: idle | loading | done | chat
│   ├── lib/
│   │   └── api.ts                 # analyzeRequests(), streamChat(), RequestEntry, AnalyzeResponse
│   └── test/
│       ├── setup.ts               # @testing-library/jest-dom + chrome mock
│       ├── content.test.ts        # extractBody() pure function tests
│       ├── background.test.ts     # storage append/trim tests
│       ├── api.test.ts            # fetch mock tests for analyzeRequests + streamChat
│       └── popup.test.tsx         # React component tests (idle, loading, done, chat states)
├── package.json
├── vite.config.ts                 # Multi-entry: popup.html + background.ts + content.ts
└── tsconfig.json
```

---

## Task 1: Scaffold — package.json, tsconfig, vite.config, manifest, icon

**Files:**
- Create: `extension/package.json`
- Create: `extension/tsconfig.json`
- Create: `extension/vite.config.ts`
- Create: `extension/public/manifest.json`
- Create: `extension/public/icons/icon.svg`
- Create: `extension/popup.html`

- [ ] **Step 1: Create extension/package.json**

```json
{
  "name": "mc-frontend-diagnosis-extension",
  "version": "1.0.0",
  "private": true,
  "scripts": {
    "dev": "vite build --watch",
    "build": "vite build",
    "typecheck": "tsc --noEmit",
    "test": "vitest run",
    "test:ui": "vitest --ui"
  },
  "dependencies": {
    "react": "^18.3.1",
    "react-dom": "^18.3.1"
  },
  "devDependencies": {
    "@tailwindcss/vite": "^4.0.0",
    "@testing-library/jest-dom": "^6.6.3",
    "@testing-library/react": "^16.3.0",
    "@testing-library/user-event": "^14.5.2",
    "@types/chrome": "^0.0.287",
    "@types/react": "^18.3.18",
    "@types/react-dom": "^18.3.5",
    "@vitejs/plugin-react": "^4.3.4",
    "jsdom": "^26.1.0",
    "tailwindcss": "^4.0.0",
    "typescript": "^5.7.3",
    "vite": "^6.0.7",
    "vitest": "^3.0.4"
  }
}
```

- [ ] **Step 2: Create extension/tsconfig.json**

```json
{
  "compilerOptions": {
    "target": "ES2020",
    "lib": ["ES2020", "DOM", "DOM.Iterable"],
    "module": "ESNext",
    "moduleResolution": "bundler",
    "jsx": "react-jsx",
    "strict": true,
    "noUnusedLocals": true,
    "noUnusedParameters": true,
    "noFallthroughCasesInSwitch": true,
    "skipLibCheck": true,
    "types": ["chrome"]
  },
  "include": ["src", "popup.html"]
}
```

- [ ] **Step 3: Create extension/vite.config.ts**

```typescript
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import { resolve } from 'path'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  build: {
    outDir: 'dist',
    emptyOutDir: true,
    rollupOptions: {
      input: {
        popup: resolve(__dirname, 'popup.html'),
        background: resolve(__dirname, 'src/background/background.ts'),
        content: resolve(__dirname, 'src/content/content.ts'),
      },
      output: {
        entryFileNames: (chunk) =>
          ['background', 'content'].includes(chunk.name) ? '[name].js' : 'assets/[name]-[hash].js',
        chunkFileNames: 'chunks/[name]-[hash].js',
        assetFileNames: 'assets/[name].[ext]',
      },
    },
  },
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: ['./src/test/setup.ts'],
  },
})
```

- [ ] **Step 4: Create extension/public/manifest.json**

```json
{
  "manifest_version": 3,
  "name": "前端诊断助手",
  "version": "1.0.0",
  "description": "遇到前端问题，点我一键 AI 诊断",
  "permissions": ["storage", "scripting", "activeTab"],
  "host_permissions": ["http://localhost:8000/*", "<all_urls>"],
  "action": {
    "default_popup": "popup.html",
    "default_icon": "icons/icon.svg"
  },
  "background": {
    "service_worker": "background.js",
    "type": "module"
  },
  "content_scripts": [
    {
      "matches": ["<all_urls>"],
      "js": ["content.js"],
      "run_at": "document_start"
    }
  ],
  "icons": {
    "128": "icons/icon.svg"
  }
}
```

- [ ] **Step 5: Create extension/public/icons/icon.svg**

```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 128 128">
  <rect width="128" height="128" rx="16" fill="#1a1a1a"/>
  <text x="64" y="88" font-family="Arial" font-size="72" font-weight="bold"
        fill="#ff8c42" text-anchor="middle">D</text>
</svg>
```

- [ ] **Step 6: Create extension/popup.html**

```html
<!doctype html>
<html lang="zh">
  <head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>前端诊断助手</title>
  </head>
  <body>
    <div id="root"></div>
    <script type="module" src="/src/popup/main.tsx"></script>
  </body>
</html>
```

- [ ] **Step 7: Install dependencies**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm install
```

Expected: `node_modules/` created, no errors.

- [ ] **Step 8: Verify typecheck passes on empty project**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npx tsc --noEmit --allowJs 2>&1 | head -5
```

Expected: errors about missing src files (that's fine at this stage — just verifying tsconfig parses).

---

## Task 2: Test setup + content script

**Context:** Content script runs at `document_start` and monkey-patches `XMLHttpRequest` and `window.fetch`. It calls `chrome.runtime.sendMessage` for each completed request. The pure function `extractBody(text: string): unknown` is testable in isolation.

**Files:**
- Create: `extension/src/test/setup.ts`
- Create: `extension/src/content/content.ts`
- Create: `extension/src/test/content.test.ts`

- [ ] **Step 1: Create src/test/setup.ts**

```typescript
import '@testing-library/jest-dom'
import { vi } from 'vitest'

const chromeMock = {
  runtime: {
    sendMessage: vi.fn(),
    onMessage: {
      addListener: vi.fn(),
    },
  },
  storage: {
    session: {
      get: vi.fn(),
      set: vi.fn(),
    },
  },
  tabs: {
    query: vi.fn(),
  },
}

Object.defineProperty(global, 'chrome', {
  value: chromeMock,
  writable: true,
})
```

- [ ] **Step 2: Write failing test**

Create `extension/src/test/content.test.ts`:

```typescript
import { describe, it, expect } from 'vitest'
import { extractBody } from '../content/content'

describe('extractBody', () => {
  it('parses valid JSON string', () => {
    const result = extractBody('{"code":0,"data":[]}')
    expect(result).toEqual({ code: 0, data: [] })
  })

  it('returns truncated string for non-JSON', () => {
    const result = extractBody('plain text response')
    expect(result).toBe('plain text response')
  })

  it('truncates long non-JSON strings to 200 chars', () => {
    const long = 'x'.repeat(300)
    const result = extractBody(long)
    expect(typeof result).toBe('string')
    expect((result as string).length).toBeLessThanOrEqual(200)
  })

  it('returns null for empty string', () => {
    const result = extractBody('')
    expect(result).toBeNull()
  })
})
```

- [ ] **Step 3: Run test to verify it fails**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: FAIL — `extractBody` not found.

- [ ] **Step 4: Create src/content/content.ts**

```typescript
export function extractBody(text: string): unknown {
  if (!text) return null
  try {
    return JSON.parse(text)
  } catch {
    return text.slice(0, 200)
  }
}

// XHR interception
const originalOpen = XMLHttpRequest.prototype.open
const originalSend = XMLHttpRequest.prototype.send

XMLHttpRequest.prototype.open = function (
  method: string,
  url: string | URL,
  ...rest: [boolean?, string?, string?]
) {
  ;(this as XMLHttpRequest & { _method: string; _url: string })._method = method
  ;(this as XMLHttpRequest & { _method: string; _url: string })._url =
    url instanceof URL ? url.href : url
  return originalOpen.call(this, method, url, ...rest)
}

XMLHttpRequest.prototype.send = function (...args) {
  this.addEventListener('load', () => {
    const self = this as XMLHttpRequest & { _method: string; _url: string }
    chrome.runtime.sendMessage({
      type: 'REQUEST_CAPTURED',
      entry: {
        url: self._url,
        method: self._method,
        status: self.status,
        response_body: extractBody(self.responseText),
      },
    })
  })
  return originalSend.apply(this, args as Parameters<typeof originalSend>)
}

// Fetch interception
const originalFetch = window.fetch
window.fetch = async function (input: RequestInfo | URL, init?: RequestInit) {
  const response = await originalFetch(input, init)
  const url =
    typeof input === 'string'
      ? input
      : input instanceof URL
        ? input.href
        : (input as Request).url
  const method = (init?.method ?? 'GET').toUpperCase()
  const clone = response.clone()

  clone
    .text()
    .then((text) => {
      chrome.runtime.sendMessage({
        type: 'REQUEST_CAPTURED',
        entry: {
          url,
          method,
          status: response.status,
          response_body: extractBody(text),
        },
      })
    })
    .catch(() => {
      chrome.runtime.sendMessage({
        type: 'REQUEST_CAPTURED',
        entry: { url, method, status: response.status, response_body: null },
      })
    })

  return response
}
```

- [ ] **Step 5: Run test — expect pass**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: `4 passed`.

- [ ] **Step 6: Commit**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent
rtk git add extension/
rtk git commit -m "feat(extension): scaffold + content script XHR/fetch interceptor"
```

---

## Task 3: Background service worker

**Context:** Background service worker listens for `REQUEST_CAPTURED` messages and appends entries to `chrome.storage.session` keyed by `tab_<tabId>`. Each tab keeps at most 20 entries (oldest are dropped).

**Files:**
- Create: `extension/src/background/background.ts`
- Create: `extension/src/test/background.test.ts`

- [ ] **Step 1: Write failing test**

Create `extension/src/test/background.test.ts`:

```typescript
import { describe, it, expect, vi, beforeEach } from 'vitest'

// Import after chrome mock is set up in setup.ts
// We test the handler logic directly by extracting it.
import { handleMessage } from '../background/background'

describe('handleMessage', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('appends a new entry to empty storage', async () => {
    vi.mocked(chrome.storage.session.get).mockResolvedValueOnce({ tab_1: [] })

    const entry = { url: 'http://a.com/api', method: 'GET', status: 200, response_body: null }
    await handleMessage(
      { type: 'REQUEST_CAPTURED', entry },
      { tab: { id: 1 } } as chrome.runtime.MessageSender,
    )

    expect(chrome.storage.session.set).toHaveBeenCalledWith({
      tab_1: [entry],
    })
  })

  it('trims to last 20 entries', async () => {
    const existing = Array.from({ length: 20 }, (_, i) => ({
      url: `http://a.com/${i}`,
      method: 'GET',
      status: 200,
      response_body: null,
    }))
    vi.mocked(chrome.storage.session.get).mockResolvedValueOnce({ tab_2: existing })

    const newEntry = { url: 'http://a.com/new', method: 'POST', status: 201, response_body: null }
    await handleMessage(
      { type: 'REQUEST_CAPTURED', entry: newEntry },
      { tab: { id: 2 } } as chrome.runtime.MessageSender,
    )

    const saved = vi.mocked(chrome.storage.session.set).mock.calls[0][0] as Record<string, unknown[]>
    expect(saved['tab_2']).toHaveLength(20)
    expect((saved['tab_2'] as typeof existing)[19]).toEqual(newEntry)
  })

  it('ignores messages without tab id', async () => {
    await handleMessage(
      { type: 'REQUEST_CAPTURED', entry: {} },
      {} as chrome.runtime.MessageSender,
    )
    expect(chrome.storage.session.set).not.toHaveBeenCalled()
  })

  it('ignores unknown message types', async () => {
    await handleMessage(
      { type: 'OTHER' },
      { tab: { id: 1 } } as chrome.runtime.MessageSender,
    )
    expect(chrome.storage.session.set).not.toHaveBeenCalled()
  })
})
```

- [ ] **Step 2: Run test to verify it fails**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: FAIL — `handleMessage` not found.

- [ ] **Step 3: Create src/background/background.ts**

```typescript
const MAX_ENTRIES = 20

export interface RequestEntry {
  url: string
  method: string
  status: number
  response_body: unknown
}

export async function handleMessage(
  message: Record<string, unknown>,
  sender: chrome.runtime.MessageSender,
): Promise<void> {
  if (message.type !== 'REQUEST_CAPTURED') return
  const tabId = sender.tab?.id
  if (!tabId) return

  const key = `tab_${tabId}`
  const result = await chrome.storage.session.get([key])
  const entries: RequestEntry[] = (result[key] as RequestEntry[]) ?? []
  entries.push(message.entry as RequestEntry)
  await chrome.storage.session.set({ [key]: entries.slice(-MAX_ENTRIES) })
}

chrome.runtime.onMessage.addListener((message, sender) => {
  handleMessage(message as Record<string, unknown>, sender)
})
```

- [ ] **Step 4: Run test — expect pass**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: `8 passed`.

- [ ] **Step 5: Commit**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent
rtk git add extension/src/background/ extension/src/test/background.test.ts
rtk git commit -m "feat(extension): background service worker with storage.session management"
```

---

## Task 4: API layer

**Context:** Two functions: `analyzeRequests` calls `POST /api/analyze`, `streamChat` opens a fetch stream and calls `onChunk(text)` for each `data: <text>` SSE line, then `onDone()` when it sees `data: [DONE]`. Returns a cancel function. BASE_URL is hardcoded to `http://localhost:8000`.

**Files:**
- Create: `extension/src/lib/api.ts`
- Create: `extension/src/test/api.test.ts`

- [ ] **Step 1: Write failing test**

Create `extension/src/test/api.test.ts`:

```typescript
import { describe, it, expect, vi, beforeEach } from 'vitest'
import { analyzeRequests, streamChat, type RequestEntry } from '../lib/api'

const mockRequests: RequestEntry[] = [
  { url: 'http://example.com/api/user', method: 'GET', status: 403, response_body: null },
]

describe('analyzeRequests', () => {
  beforeEach(() => vi.stubGlobal('fetch', vi.fn()))

  it('posts to /api/analyze with correct body', async () => {
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => ({
        session_id: 'sess-1',
        matched_entries: [],
        diagnosis: 'ok',
        suggestions: [],
      }),
    } as Response)

    const result = await analyzeRequests('http://example.com/page', mockRequests, '菜单不展示')

    expect(fetch).toHaveBeenCalledWith(
      'http://localhost:8000/api/analyze',
      expect.objectContaining({ method: 'POST' }),
    )
    const body = JSON.parse((vi.mocked(fetch).mock.calls[0][1] as RequestInit).body as string)
    expect(body.page_url).toBe('http://example.com/page')
    expect(body.description).toBe('菜单不展示')
    expect(body.requests).toEqual(mockRequests)
    expect(result.session_id).toBe('sess-1')
  })

  it('omits description field when not provided', async () => {
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => ({ session_id: 's', matched_entries: [], diagnosis: '', suggestions: [] }),
    } as Response)

    await analyzeRequests('http://example.com/page', mockRequests)

    const body = JSON.parse((vi.mocked(fetch).mock.calls[0][1] as RequestInit).body as string)
    expect(body.description).toBeUndefined()
  })

  it('throws on non-ok response', async () => {
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: false,
      status: 500,
      text: async () => 'Internal Server Error',
    } as Response)

    await expect(analyzeRequests('http://example.com', [])).rejects.toThrow('500')
  })
})

describe('streamChat', () => {
  beforeEach(() => vi.stubGlobal('fetch', vi.fn()))

  it('calls onChunk for each data line and onDone at end', async () => {
    const sseText = 'data: Hello\n\ndata: World\n\ndata: [DONE]\n\n'
    const encoder = new TextEncoder()
    const stream = new ReadableStream({
      start(controller) {
        controller.enqueue(encoder.encode(sseText))
        controller.close()
      },
    })

    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      body: stream,
    } as unknown as Response)

    const onChunk = vi.fn()
    const onDone = vi.fn()

    streamChat('sess-1', 'test message', onChunk, onDone)

    await new Promise((r) => setTimeout(r, 50))

    expect(onChunk).toHaveBeenCalledWith('Hello')
    expect(onChunk).toHaveBeenCalledWith('World')
    expect(onChunk).not.toHaveBeenCalledWith('[DONE]')
    expect(onDone).toHaveBeenCalled()
  })
})
```

- [ ] **Step 2: Run test to verify it fails**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: FAIL — `analyzeRequests` not found.

- [ ] **Step 3: Create src/lib/api.ts**

```typescript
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

export interface AnalyzeResponse {
  session_id: string
  matched_entries: MatchedEntry[]
  diagnosis: string
  suggestions: string[]
}

export async function analyzeRequests(
  pageUrl: string,
  requests: RequestEntry[],
  description?: string,
): Promise<AnalyzeResponse> {
  const body: Record<string, unknown> = { page_url: pageUrl, requests }
  if (description !== undefined) body.description = description

  const res = await fetch(`${BASE_URL}/api/analyze`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
  if (!res.ok) {
    const text = await res.text()
    throw new Error(`${res.status}: ${text}`)
  }
  return res.json() as Promise<AnalyzeResponse>
}

export function streamChat(
  sessionId: string,
  message: string,
  onChunk: (chunk: string) => void,
  onDone: () => void,
): () => void {
  const controller = new AbortController()

  fetch(`${BASE_URL}/api/chat`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ session_id: sessionId, message }),
    signal: controller.signal,
  })
    .then(async (res) => {
      if (!res.ok) throw new Error(`${res.status}`)
      const reader = res.body!.getReader()
      const decoder = new TextDecoder()

      while (true) {
        const { done, value } = await reader.read()
        if (done) break
        const text = decoder.decode(value)
        for (const line of text.split('\n')) {
          if (!line.startsWith('data: ')) continue
          const data = line.slice(6)
          if (data === '[DONE]') {
            onDone()
            return
          }
          onChunk(data)
        }
      }
      onDone()
    })
    .catch((err) => {
      if (err.name !== 'AbortError') console.error(err)
      onDone()
    })

  return () => controller.abort()
}
```

- [ ] **Step 4: Run test — expect pass**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: `12 passed`.

- [ ] **Step 5: Commit**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent
rtk git add extension/src/lib/ extension/src/test/api.test.ts
rtk git commit -m "feat(extension): API layer — analyzeRequests and streamChat"
```

---

## Task 5: Popup — idle state

**Context:** The popup mounts, queries the active tab, reads its request entries from `chrome.storage.session`, and renders a request list with a description textarea and "开始分析" button. Dark theme (#1a1a1a background), 400px wide.

**Files:**
- Create: `extension/src/popup/index.css`
- Create: `extension/src/popup/main.tsx`
- Create: `extension/src/popup/Popup.tsx` (idle state only)
- Create: `extension/src/test/popup.test.tsx`

- [ ] **Step 1: Write failing test**

Create `extension/src/test/popup.test.tsx`:

```typescript
import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import Popup from '../popup/Popup'

beforeEach(() => {
  vi.clearAllMocks()
  vi.stubGlobal('fetch', vi.fn())
})

function mockTab(tabId: number, url: string) {
  vi.mocked(chrome.tabs.query).mockResolvedValue([{ id: tabId, url } as chrome.tabs.Tab])
}

function mockStorage(tabId: number, entries: unknown[]) {
  vi.mocked(chrome.storage.session.get).mockResolvedValue({ [`tab_${tabId}`]: entries })
}

describe('Popup — idle state', () => {
  it('renders the header title', async () => {
    mockTab(1, 'http://example.com/page')
    mockStorage(1, [])
    render(<Popup />)
    await waitFor(() => expect(screen.getByText(/前端诊断助手/)).toBeInTheDocument())
  })

  it('shows the page URL', async () => {
    mockTab(1, 'http://example.com/page')
    mockStorage(1, [])
    render(<Popup />)
    await waitFor(() =>
      expect(screen.getByText(/example.com\/page/)).toBeInTheDocument(),
    )
  })

  it('renders captured requests', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [
      { url: 'http://example.com/api/user', method: 'GET', status: 403, response_body: null },
    ])
    render(<Popup />)
    await waitFor(() => expect(screen.getByText('403')).toBeInTheDocument())
    expect(screen.getByText('GET')).toBeInTheDocument()
  })

  it('shows empty state when no requests', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [])
    render(<Popup />)
    await waitFor(() => expect(screen.getByText(/暂无请求记录/)).toBeInTheDocument())
  })

  it('renders description textarea and analyze button', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [{ url: 'http://a.com', method: 'GET', status: 200, response_body: null }])
    render(<Popup />)
    await waitFor(() =>
      expect(screen.getByPlaceholderText(/描述问题/)).toBeInTheDocument(),
    )
    expect(screen.getByText('开始分析')).toBeInTheDocument()
  })

  it('disables analyze button when requests list is empty', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [])
    render(<Popup />)
    await waitFor(() => {
      const btn = screen.getByText('开始分析')
      expect(btn).toBeDisabled()
    })
  })
})
```

- [ ] **Step 2: Run test to verify it fails**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: FAIL — `Popup` not found.

- [ ] **Step 3: Create src/popup/index.css**

```css
@import "tailwindcss";
```

- [ ] **Step 4: Create src/popup/main.tsx**

```tsx
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import Popup from './Popup'
import './index.css'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <Popup />
  </StrictMode>,
)
```

- [ ] **Step 5: Create src/popup/Popup.tsx (idle state)**

```tsx
import { useState, useEffect } from 'react'
import type { RequestEntry, AnalyzeResponse } from '../lib/api'

type State = 'idle' | 'loading' | 'done' | 'chat'

interface ChatMessage {
  role: 'user' | 'assistant'
  content: string
}

export default function Popup() {
  const [state, setState] = useState<State>('idle')
  const [tabId, setTabId] = useState<number | null>(null)
  const [pageUrl, setPageUrl] = useState('')
  const [requests, setRequests] = useState<RequestEntry[]>([])
  const [description, setDescription] = useState('')
  const [result, setResult] = useState<AnalyzeResponse | null>(null)
  const [error, setError] = useState('')
  const [messages, setMessages] = useState<ChatMessage[]>([])
  const [chatInput, setChatInput] = useState('')
  const [streaming, setStreaming] = useState(false)

  // suppress unused var warnings until later tasks
  void [state, setState, tabId, result, error, messages, chatInput, setChatInput, streaming, setStreaming, setResult, setError, setMessages]

  useEffect(() => {
    chrome.tabs.query({ active: true, currentWindow: true }).then(([tab]) => {
      if (!tab?.id) return
      setTabId(tab.id)
      setPageUrl(tab.url ?? '')
      chrome.storage.session.get([`tab_${tab.id}`]).then((data) => {
        setRequests((data[`tab_${tab.id}`] as RequestEntry[]) ?? [])
      })
    })
  }, [])

  return (
    <div className="w-[400px] bg-[#1a1a1a] text-white flex flex-col" style={{ minHeight: 300 }}>
      {/* Header */}
      <div className="px-4 py-3 border-b border-[#2a2a2a]">
        <div className="text-[#ff8c42] font-bold text-sm">🔍 前端诊断助手</div>
        <div className="text-[#666] text-[10px] mt-0.5 truncate">{pageUrl || '获取页面中...'}</div>
      </div>

      {/* Request list */}
      <div className="overflow-auto px-3 py-2 max-h-[280px]">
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

      {/* Description */}
      <div className="px-3 py-2 border-t border-[#2a2a2a]">
        <textarea
          rows={2}
          placeholder="描述问题（可选）..."
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          className="w-full bg-[#242424] border border-[#333] rounded px-2 py-1.5 text-xs text-[#ccc] placeholder:text-[#555] outline-none focus:border-[#ff8c42] resize-none"
        />
      </div>

      {/* Analyze button */}
      <div className="px-3 pb-3">
        <button
          disabled={requests.length === 0}
          className="w-full bg-gradient-to-br from-[#ff8c42] to-[#ff6b1a] text-white rounded-md py-2 text-sm font-semibold disabled:opacity-40"
        >
          开始分析
        </button>
      </div>
    </div>
  )
}
```

- [ ] **Step 6: Run test — expect pass**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: `18 passed`.

- [ ] **Step 7: Commit**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent
rtk git add extension/src/popup/ extension/src/test/popup.test.tsx
rtk git commit -m "feat(extension): popup idle state — request list, description, analyze button"
```

---

## Task 6: Popup — loading + done states

**Context:** Wire up the "开始分析" button to call `analyzeRequests`, show a loading state, then display the diagnosis report (matched entries, AI diagnosis text, suggestions list) with a chat input at the bottom.

**Files:**
- Modify: `extension/src/popup/Popup.tsx`
- Modify: `extension/src/test/popup.test.tsx` (append tests)

- [ ] **Step 1: Write failing tests (append to popup.test.tsx)**

Open `extension/src/test/popup.test.tsx` and append:

```typescript
import userEvent from '@testing-library/user-event'

describe('Popup — loading state', () => {
  it('shows loading text when analyze is clicked', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [{ url: 'http://a.com/api', method: 'GET', status: 200, response_body: null }])
    vi.mocked(fetch).mockReturnValueOnce(new Promise(() => {})) // never resolves

    render(<Popup />)
    await waitFor(() => screen.getByText('开始分析'))
    await userEvent.setup().click(screen.getByText('开始分析'))

    expect(screen.getByText('分析中...')).toBeInTheDocument()
  })
})

describe('Popup — done state', () => {
  it('shows diagnosis report after successful analyze', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [{ url: 'http://a.com/api', method: 'GET', status: 403, response_body: null }])
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => ({
        session_id: 'sess-1',
        matched_entries: [
          { id: 'k1', symptom: '菜单不展示', cause: '403', solution: '检查权限', tags: ['权限'] },
        ],
        diagnosis: '权限接口返回 403，导致菜单数据为空',
        suggestions: ['检查用户角色', '清除缓存后重试'],
      }),
    } as Response)

    render(<Popup />)
    await waitFor(() => screen.getByText('开始分析'))
    await userEvent.setup().click(screen.getByText('开始分析'))

    await waitFor(() => expect(screen.getByText('📋 诊断报告')).toBeInTheDocument())
    expect(screen.getByText('菜单不展示')).toBeInTheDocument()
    expect(screen.getByText('权限接口返回 403，导致菜单数据为空')).toBeInTheDocument()
    expect(screen.getByText('检查用户角色')).toBeInTheDocument()
  })

  it('shows error message when analyze fails', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [{ url: 'http://a.com/api', method: 'GET', status: 500, response_body: null }])
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: false,
      status: 500,
      text: async () => 'Server Error',
    } as Response)

    render(<Popup />)
    await waitFor(() => screen.getByText('开始分析'))
    await userEvent.setup().click(screen.getByText('开始分析'))

    await waitFor(() => expect(screen.getByText(/500/)).toBeInTheDocument())
  })

  it('shows "重新分析" link in done state', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [{ url: 'http://a.com/api', method: 'GET', status: 200, response_body: null }])
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => ({
        session_id: 'sess-1',
        matched_entries: [],
        diagnosis: 'ok',
        suggestions: [],
      }),
    } as Response)

    render(<Popup />)
    await waitFor(() => screen.getByText('开始分析'))
    await userEvent.setup().click(screen.getByText('开始分析'))

    await waitFor(() => expect(screen.getByText(/重新分析/)).toBeInTheDocument())
  })
})
```

Also add import at the top of popup.test.tsx (after existing imports):

```typescript
import userEvent from '@testing-library/user-event'
```

- [ ] **Step 2: Run test to verify new tests fail**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -15
```

Expected: `18 passed, 4 failed` (new tests fail because button has no click handler).

- [ ] **Step 3: Update Popup.tsx with loading + done states**

Replace `extension/src/popup/Popup.tsx` with:

```tsx
import { useState, useEffect, useRef } from 'react'
import { analyzeRequests, streamChat, type RequestEntry, type AnalyzeResponse } from '../lib/api'

type State = 'idle' | 'loading' | 'done' | 'chat'

interface ChatMessage {
  role: 'user' | 'assistant'
  content: string
}

export default function Popup() {
  const [state, setState] = useState<State>('idle')
  const [pageUrl, setPageUrl] = useState('')
  const [requests, setRequests] = useState<RequestEntry[]>([])
  const [description, setDescription] = useState('')
  const [result, setResult] = useState<AnalyzeResponse | null>(null)
  const [error, setError] = useState('')
  const [messages, setMessages] = useState<ChatMessage[]>([])
  const [chatInput, setChatInput] = useState('')
  const [streaming, setStreaming] = useState(false)
  const stopStreamRef = useRef<(() => void) | null>(null)

  useEffect(() => {
    chrome.tabs.query({ active: true, currentWindow: true }).then(([tab]) => {
      if (!tab?.id) return
      setPageUrl(tab.url ?? '')
      chrome.storage.session.get([`tab_${tab.id}`]).then((data) => {
        setRequests((data[`tab_${tab.id}`] as RequestEntry[]) ?? [])
      })
    })
  }, [])

  async function handleAnalyze() {
    setState('loading')
    setError('')
    try {
      const res = await analyzeRequests(pageUrl, requests, description || undefined)
      setResult(res)
      setState('done')
    } catch (e) {
      setError(e instanceof Error ? e.message : '分析失败')
      setState('idle')
    }
  }

  function handleSend() {
    if (!chatInput.trim() || !result || streaming) return
    const userMsg = chatInput.trim()
    setChatInput('')
    setMessages((prev) => [...prev, { role: 'user', content: userMsg }])
    setMessages((prev) => [...prev, { role: 'assistant', content: '' }])
    setState('chat')
    setStreaming(true)
    stopStreamRef.current = streamChat(
      result.session_id,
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
    )
  }

  if (state === 'idle' || state === 'loading') {
    return (
      <div className="w-[400px] bg-[#1a1a1a] text-white flex flex-col" style={{ minHeight: 300 }}>
        <div className="px-4 py-3 border-b border-[#2a2a2a]">
          <div className="text-[#ff8c42] font-bold text-sm">🔍 前端诊断助手</div>
          <div className="text-[#666] text-[10px] mt-0.5 truncate">{pageUrl || '获取页面中...'}</div>
        </div>

        <div className="overflow-auto px-3 py-2 max-h-[280px]">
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

        <div className="px-3 pb-3">
          <button
            onClick={handleAnalyze}
            disabled={state === 'loading' || requests.length === 0}
            className="w-full bg-gradient-to-br from-[#ff8c42] to-[#ff6b1a] text-white rounded-md py-2 text-sm font-semibold disabled:opacity-40"
          >
            {state === 'loading' ? '分析中...' : '开始分析'}
          </button>
        </div>
      </div>
    )
  }

  if (state === 'done' && result) {
    return (
      <div className="w-[400px] bg-[#1a1a1a] text-white flex flex-col" style={{ minHeight: 300 }}>
        <div className="px-4 py-3 border-b border-[#2a2a2a] flex items-center justify-between">
          <div className="text-[#ff8c42] font-bold text-sm">📋 诊断报告</div>
          <button onClick={() => setState('idle')} className="text-[#555] text-xs hover:text-[#999]">
            ← 重新分析
          </button>
        </div>

        <div className="overflow-auto px-4 py-3 space-y-3 max-h-[360px]">
          {result.matched_entries.length > 0 && (
            <div>
              <div className="text-[#ff8c42] text-[10px] font-semibold mb-1">命中知识条目</div>
              <div className="flex flex-wrap gap-1">
                {result.matched_entries.map((e) => (
                  <span key={e.id} className="bg-[#2d1f0e] text-[#ff8c42] rounded px-2 py-0.5 text-[10px]">
                    {e.symptom}
                  </span>
                ))}
              </div>
            </div>
          )}

          <div>
            <div className="text-[#ff8c42] text-[10px] font-semibold mb-1">AI 诊断</div>
            <p className="text-[#ccc] text-xs whitespace-pre-wrap">{result.diagnosis}</p>
          </div>

          {result.suggestions.length > 0 && (
            <div>
              <div className="text-[#ff8c42] text-[10px] font-semibold mb-1">建议</div>
              <ul className="space-y-1">
                {result.suggestions.map((s, i) => (
                  <li key={i} className="flex gap-1.5 text-xs text-[#bbb]">
                    <span className="text-[#ff8c42]">•</span> {s}
                  </li>
                ))}
              </ul>
            </div>
          )}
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

  // chat state — placeholder rendered in Task 7
  return (
    <div className="w-[400px] bg-[#1a1a1a] text-white flex flex-col" style={{ minHeight: 300 }}>
      <div className="px-4 py-3 border-b border-[#2a2a2a]">
        <div className="text-[#ff8c42] font-bold text-sm">💬 对话追问</div>
      </div>
      <div className="flex-1 px-3 py-3 text-[#555] text-xs">加载中...</div>
    </div>
  )
}
```

- [ ] **Step 4: Run test — expect pass**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: `22 passed`.

- [ ] **Step 5: Commit**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent
rtk git add extension/src/popup/Popup.tsx extension/src/test/popup.test.tsx
rtk git commit -m "feat(extension): popup loading + done states with diagnosis report"
```

---

## Task 7: Popup — chat state (SSE streaming)

**Context:** When user sends a message from the done state, the popup transitions to `chat` state showing a message list. New messages appear as orange (user) or dark (assistant) bubbles. The assistant bubble streams chunks in real-time with a blinking cursor while `streaming` is true. "← 返回报告" navigates back to `done`.

**Files:**
- Modify: `extension/src/popup/Popup.tsx` (replace the `chat` state placeholder)
- Modify: `extension/src/test/popup.test.tsx` (append tests)

- [ ] **Step 1: Write failing tests (append to popup.test.tsx)**

Append to `extension/src/test/popup.test.tsx`:

```typescript
describe('Popup — chat state', () => {
  async function renderToDoneState() {
    mockTab(1, 'http://example.com')
    mockStorage(1, [{ url: 'http://a.com/api', method: 'GET', status: 200, response_body: null }])
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => ({
        session_id: 'sess-1',
        matched_entries: [],
        diagnosis: 'All good',
        suggestions: [],
      }),
    } as Response)

    render(<Popup />)
    await waitFor(() => screen.getByText('开始分析'))
    await userEvent.setup().click(screen.getByText('开始分析'))
    await waitFor(() => screen.getByText('📋 诊断报告'))
  }

  it('transitions to chat state when message is sent', async () => {
    await renderToDoneState()

    const encoder = new TextEncoder()
    const stream = new ReadableStream({
      start(c) {
        c.enqueue(encoder.encode('data: Hello\n\ndata: [DONE]\n\n'))
        c.close()
      },
    })
    vi.mocked(fetch).mockResolvedValueOnce({ ok: true, body: stream } as unknown as Response)

    const input = screen.getByPlaceholderText(/继续追问/)
    await userEvent.setup().type(input, '为什么 403{Enter}')

    await waitFor(() => expect(screen.getByText('💬 对话追问')).toBeInTheDocument())
  })

  it('renders user and assistant messages', async () => {
    await renderToDoneState()

    const encoder = new TextEncoder()
    const stream = new ReadableStream({
      start(c) {
        c.enqueue(encoder.encode('data: 是权限问题\n\ndata: [DONE]\n\n'))
        c.close()
      },
    })
    vi.mocked(fetch).mockResolvedValueOnce({ ok: true, body: stream } as unknown as Response)

    const input = screen.getByPlaceholderText(/继续追问/)
    await userEvent.setup().type(input, '为什么 403{Enter}')

    await waitFor(() => screen.getByText('为什么 403'))
    await waitFor(() => expect(screen.getByText('是权限问题')).toBeInTheDocument())
  })

  it('shows "返回报告" button that goes back to done state', async () => {
    await renderToDoneState()

    const encoder = new TextEncoder()
    const stream = new ReadableStream({
      start(c) {
        c.enqueue(encoder.encode('data: ok\n\ndata: [DONE]\n\n'))
        c.close()
      },
    })
    vi.mocked(fetch).mockResolvedValueOnce({ ok: true, body: stream } as unknown as Response)

    const input = screen.getByPlaceholderText(/继续追问/)
    await userEvent.setup().type(input, '测试{Enter}')

    await waitFor(() => screen.getByText('← 返回报告'))
    await userEvent.setup().click(screen.getByText('← 返回报告'))

    await waitFor(() => expect(screen.getByText('📋 诊断报告')).toBeInTheDocument())
  })
})
```

- [ ] **Step 2: Run test to verify new tests fail**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -15
```

Expected: `22 passed, 3 failed`.

- [ ] **Step 3: Replace the chat state branch in Popup.tsx**

In `extension/src/popup/Popup.tsx`, replace the last `return` block (the chat state placeholder) with:

```tsx
  // chat state
  return (
    <div className="w-[400px] bg-[#1a1a1a] text-white flex flex-col" style={{ minHeight: 300 }}>
      <div className="px-4 py-3 border-b border-[#2a2a2a] flex items-center justify-between">
        <div className="text-[#ff8c42] font-bold text-sm">💬 对话追问</div>
        <button onClick={() => setState('done')} className="text-[#555] text-xs hover:text-[#999]">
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
```

- [ ] **Step 4: Run test — expect pass**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1 | tail -10
```

Expected: `25 passed`.

- [ ] **Step 5: Commit**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent
rtk git add extension/src/popup/Popup.tsx extension/src/test/popup.test.tsx
rtk git commit -m "feat(extension): popup chat state with SSE streaming messages"
```

---

## Task 8: Build verification

**Context:** Confirm the extension builds cleanly. The `dist/` directory should contain `popup.html`, `background.js`, `content.js`, `manifest.json`, and `icons/icon.svg`. No TypeScript errors.

**Files:** No new files — fix only if checks fail.

- [ ] **Step 1: Run full test suite**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm test -- --reporter=verbose 2>&1
```

Expected: `25 passed, 0 failed`.

- [ ] **Step 2: Run typecheck**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm run typecheck 2>&1
```

Expected: exit 0, no TypeScript errors. If errors appear, fix them before proceeding.

- [ ] **Step 3: Run production build**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent/extension
npm run build 2>&1
```

Expected: no errors. `dist/` directory created.

- [ ] **Step 4: Verify dist structure**

```bash
find /Users/litian.phil/phil/python/mc-front-agent/extension/dist -type f | sort
```

Expected output must include:
```
dist/background.js
dist/content.js
dist/icons/icon.svg
dist/manifest.json
dist/popup.html
```

- [ ] **Step 5: Final commit**

```bash
cd /Users/litian.phil/phil/python/mc-front-agent
rtk git add extension/
rtk git commit -m "feat(extension): Chrome extension complete — content script, background, popup with SSE chat"
```

---

## Self-Review

### Spec coverage check

| Spec requirement | Task |
|---|---|
| Manifest V3 popup | Task 1 (manifest.json) |
| Content script monkey-patch XHR/fetch | Task 2 (content.ts) |
| chrome.storage.session per tab, max 20 | Task 3 (background.ts) |
| POST /api/analyze with page_url + requests + description | Task 4 (api.ts) |
| POST /api/chat SSE `data: <chunk>\n\n` / `data: [DONE]\n\n` | Task 4 (api.ts streamChat) |
| Idle state: request list + description + analyze button | Task 5 |
| Loading state: button shows 分析中, disabled | Task 6 |
| Done state: matched entries + diagnosis + suggestions | Task 6 |
| Chat state: user/assistant bubbles, streaming cursor | Task 7 |
| ← 返回报告 back navigation | Task 7 |
| Orange theme #ff8c42 / #ff6b1a, dark background #1a1a1a | Tasks 5–7 (inline Tailwind) |
| Backend URL hardcoded http://localhost:8000 | Task 4 (BASE_URL) |
| No Options page | Confirmed — not implemented |

### Placeholder scan

None found. All steps contain complete code.

### Type consistency

- `RequestEntry` defined in `src/lib/api.ts` and imported in `Popup.tsx`, `background.ts` uses its own inline interface — consistent fields: `url, method, status, response_body`
- `AnalyzeResponse` defined in `src/lib/api.ts`, used in Popup state
- `chrome.storage.session.get` returns `Promise<Record<string, unknown>>` — cast in background.ts and Popup.tsx
- `handleMessage` exported from `background.ts` for testing, also registered via `addListener`
