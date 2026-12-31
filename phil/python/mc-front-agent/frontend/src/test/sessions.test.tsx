import { describe, it, expect, vi, beforeEach } from 'vitest'
import { renderHook, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import type { ReactNode } from 'react'
import { useSessionList, useSessionDetail } from '../api/sessions'

function wrapper({ children }: { children: ReactNode }) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return <QueryClientProvider client={qc}>{children}</QueryClientProvider>
}

describe('sessions api hooks', () => {
  beforeEach(() => {
    vi.stubGlobal('fetch', vi.fn())
  })

  it('useSessionList fetches with pagination params', async () => {
    const mockData = { items: [], total: 0, page: 1, page_size: 10 }
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => mockData,
    } as Response)

    const { result } = renderHook(() => useSessionList({ page: 1, page_size: 10 }), { wrapper })
    await waitFor(() => expect(result.current.isSuccess).toBe(true))

    expect(fetch).toHaveBeenCalledWith(
      expect.stringContaining('/api/sessions?'),
      expect.anything(),
    )
    expect(result.current.data).toEqual(mockData)
  })

  it('useSessionDetail fetches by id', async () => {
    const mockDetail = {
      id: 'test-id',
      page_url: 'http://example.com',
      description: null,
      requests_snapshot: [],
      matched_entries: [],
      diagnosis: {},
      created_at: '2026-06-29T00:00:00Z',
      messages: [],
    }
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => mockDetail,
    } as Response)

    const { result } = renderHook(() => useSessionDetail('test-id'), { wrapper })
    await waitFor(() => expect(result.current.isSuccess).toBe(true))

    expect(fetch).toHaveBeenCalledWith(
      expect.stringContaining('/api/sessions?id=test-id'),
      expect.anything(),
    )
    expect(result.current.data?.id).toBe('test-id')
  })
})
