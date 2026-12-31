import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import type { ReactNode } from 'react'
import KnowledgePage from '../features/knowledge/KnowledgePage'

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
      id: 'uuid-1',
      symptom: '菜单不展示',
      cause: '权限接口返回 403',
      solution: '检查用户角色',
      tags: ['菜单', '权限'],
      created_by: '张三',
      created_at: '2026-06-28T00:00:00Z',
      updated_at: '2026-06-28T00:00:00Z',
    },
  ],
  total: 1,
  page: 1,
  page_size: 20,
}

const mockTags = { tags: ['菜单', '权限', '接口'] }

describe('KnowledgePage', () => {
  beforeEach(() => {
    vi.stubGlobal('fetch', vi.fn())
    vi.mocked(fetch)
      .mockResolvedValueOnce({ ok: true, json: async () => mockTags } as Response)
      .mockResolvedValueOnce({ ok: true, json: async () => mockList } as Response)
  })

  it('renders entry cards from API', async () => {
    render(<KnowledgePage />, { wrapper })
    await waitFor(() => expect(screen.getByText('菜单不展示')).toBeInTheDocument())
    expect(screen.getByText('权限接口返回 403')).toBeInTheDocument()
  })

  it('renders tag filter chips', async () => {
    render(<KnowledgePage />, { wrapper })
    await waitFor(() => expect(screen.getAllByText(/菜单/).length).toBeGreaterThan(0))
  })

  it('search input is present', async () => {
    render(<KnowledgePage />, { wrapper })
    await waitFor(() => expect(screen.getByPlaceholderText(/搜索/)).toBeInTheDocument())
  })
})
