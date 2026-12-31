import { describe, it, expect, vi, beforeEach } from 'vitest'

// Import after chrome mock is set up in setup.ts
// We test the handler logic directly by extracting it.
import { handleMessage } from '../background/background'

describe('handleMessage', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('appends a new entry to empty storage', async () => {
    vi.mocked(chrome.storage.session.get).mockResolvedValueOnce({ tab_1: [] } as any)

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
    vi.mocked(chrome.storage.session.get).mockResolvedValueOnce({ tab_2: existing } as any)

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
