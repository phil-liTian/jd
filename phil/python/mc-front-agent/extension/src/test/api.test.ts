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
