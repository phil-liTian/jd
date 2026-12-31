import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import type { ReactNode } from 'react'
import EntryDrawer from '../features/knowledge/EntryDrawer'

function wrapper({ children }: { children: ReactNode }) {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return (
    <QueryClientProvider client={qc}>
      <MemoryRouter>{children}</MemoryRouter>
    </QueryClientProvider>
  )
}

describe('EntryDrawer', () => {
  beforeEach(() => {
    vi.stubGlobal('fetch', vi.fn())
  })

  it('shows create form fields when entry is null', () => {
    render(<EntryDrawer open={true} onClose={vi.fn()} entry={null} />, { wrapper })
    expect(screen.getByPlaceholderText(/症状/)).toBeInTheDocument()
    expect(screen.getByPlaceholderText(/原因/)).toBeInTheDocument()
    expect(screen.getByPlaceholderText(/解决方案/)).toBeInTheDocument()
  })

  it('pre-fills fields when editing an entry', () => {
    const entry = {
      id: 'uuid-1',
      symptom: '菜单不展示',
      cause: '权限 403',
      solution: '清除缓存',
      tags: ['菜单'],
      created_by: '张三',
      created_at: '2026-06-28T00:00:00Z',
      updated_at: '2026-06-28T00:00:00Z',
    }
    render(<EntryDrawer open={true} onClose={vi.fn()} entry={entry} />, { wrapper })
    expect(screen.getByDisplayValue('菜单不展示')).toBeInTheDocument()
    expect(screen.getByDisplayValue('权限 403')).toBeInTheDocument()
  })

  it('does not render when open=false', () => {
    render(<EntryDrawer open={false} onClose={vi.fn()} entry={null} />, { wrapper })
    expect(screen.queryByPlaceholderText(/症状/)).not.toBeInTheDocument()
  })

  it('calls onClose when cancel clicked', async () => {
    const onClose = vi.fn()
    render(<EntryDrawer open={true} onClose={onClose} entry={null} />, { wrapper })
    await userEvent.setup().click(screen.getByText(/取消|关闭/))
    expect(onClose).toHaveBeenCalled()
  })
})
