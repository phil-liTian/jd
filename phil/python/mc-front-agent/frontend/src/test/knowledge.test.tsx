import { describe, it, expect, vi, beforeEach } from 'vitest'
import { renderHook, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import type { ReactNode } from 'react'
import { useKnowledgeList, useTags } from '../api/knowledge'

function wrapper({ children }: { children: ReactNode }) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return <QueryClientProvider client={qc}>{children}</QueryClientProvider>
}

describe('knowledge api hooks', () => {
  beforeEach(() => {
    vi.stubGlobal('fetch', vi.fn())
  })

  it('useKnowledgeList fetches correct URL', async () => {
    const mockData = { items: [], total: 0, page: 1, page_size: 20 }
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => mockData,
    } as Response)

    const { result } = renderHook(() => useKnowledgeList({}), { wrapper })
    await waitFor(() => expect(result.current.isSuccess).toBe(true))

    expect(fetch).toHaveBeenCalledWith(
      expect.stringContaining('/api/knowledge?'),
      expect.anything(),
    )
    expect(result.current.data).toEqual(mockData)
  })

  it('useTags fetches /api/knowledge/tags', async () => {
    const mockData = { tags: ['菜单', '权限'] }
    vi.mocked(fetch).mockResolvedValueOnce({
      ok: true,
      json: async () => mockData,
    } as Response)

    const { result } = renderHook(() => useTags(), { wrapper })
    await waitFor(() => expect(result.current.isSuccess).toBe(true))

    expect(fetch).toHaveBeenCalledWith(
      expect.stringContaining('/api/knowledge/tags'),
      expect.anything(),
    )
    expect(result.current.data?.tags).toEqual(['菜单', '权限'])
  })
})
