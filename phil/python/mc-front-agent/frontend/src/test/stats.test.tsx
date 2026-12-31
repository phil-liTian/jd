import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import type { ReactNode } from 'react'
import StatsPage from '../features/stats/StatsPage'

function wrapper({ children }: { children: ReactNode }) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return (
    <QueryClientProvider client={qc}>
      <MemoryRouter>{children}</MemoryRouter>
    </QueryClientProvider>
  )
}

describe('StatsPage', () => {
  beforeEach(() => {
    vi.stubGlobal('fetch', vi.fn())
    vi.mocked(fetch)
      .mockResolvedValueOnce({
        ok: true,
        json: async () => ({
          items: [
            { id: 's1', page_url: 'http://a.com', description: null, diagnosis: {}, created_at: '2026-06-28T00:00:00Z', matched_entries: ['uuid-1'] },
            { id: 's2', page_url: 'http://b.com', description: null, diagnosis: {}, created_at: '2026-06-28T00:00:00Z', matched_entries: [] },
          ],
          total: 2,
          page: 1,
          page_size: 100,
        }),
      } as Response)
      .mockResolvedValueOnce({
        ok: true,
        json: async () => ({
          items: [
            { id: 'k1', symptom: '菜单', cause: '', solution: '', tags: ['菜单', '权限'], created_by: '', created_at: '', updated_at: '' },
          ],
          total: 1,
          page: 1,
          page_size: 100,
        }),
      } as Response)
  })

  it('renders stat cards', async () => {
    render(<StatsPage />, { wrapper })
    await waitFor(() => expect(screen.getByText('总诊断次数')).toBeInTheDocument())
    expect(screen.getByText('知识库条目数')).toBeInTheDocument()
    expect(screen.getByText('知识库命中率')).toBeInTheDocument()
  })

  it('calculates hit rate from sessions data', async () => {
    render(<StatsPage />, { wrapper })
    await waitFor(() => expect(screen.getByText('50%')).toBeInTheDocument())
  })
})
