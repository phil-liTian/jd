import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import type { ReactNode } from 'react'
import SessionsPage from '../features/sessions/SessionsPage'

function wrapper({ children }: { children: ReactNode }) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return (
    <QueryClientProvider client={qc}>
      <MemoryRouter>{children}</MemoryRouter>
    </QueryClientProvider>
  )
}

const mockList = {
  items: [
    {
      id: 'session-1',
      page_url: 'http://example.com/dashboard',
      description: '菜单不展示了',
      diagnosis: { diagnosis: '权限接口异常', suggestions: ['检查角色'] },
      created_at: '2026-06-28T10:00:00Z',
    },
  ],
  total: 1,
  page: 1,
  page_size: 20,
}

describe('SessionsPage', () => {
  beforeEach(() => {
    vi.stubGlobal('fetch', vi.fn())
    vi.mocked(fetch).mockResolvedValue({
      ok: true,
      json: async () => mockList,
    } as Response)
  })

  it('renders session list from API', async () => {
    render(<SessionsPage />, { wrapper })
    await waitFor(() =>
      expect(screen.getByText('http://example.com/dashboard')).toBeInTheDocument(),
    )
  })

  it('shows description when present', async () => {
    render(<SessionsPage />, { wrapper })
    await waitFor(() => expect(screen.getByText(/菜单不展示/)).toBeInTheDocument())
  })
})
