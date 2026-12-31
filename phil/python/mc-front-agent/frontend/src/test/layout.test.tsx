import { describe, it, expect } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import userEvent from '@testing-library/user-event'
import Sidebar from '../components/Sidebar'
import TagBadge from '../components/TagBadge'
import Pagination from '../components/Pagination'

function wrapper({ children }: { children: React.ReactNode }) {
  const qc = new QueryClient()
  return (
    <QueryClientProvider client={qc}>
      <MemoryRouter>{children}</MemoryRouter>
    </QueryClientProvider>
  )
}

describe('Sidebar', () => {
  it('renders all three nav items', () => {
    render(<Sidebar />, { wrapper })
    expect(screen.getByText('知识库')).toBeInTheDocument()
    expect(screen.getByText('诊断历史')).toBeInTheDocument()
    expect(screen.getByText('数据统计')).toBeInTheDocument()
  })

  it('highlights active link based on current route', () => {
    render(
      <MemoryRouter initialEntries={['/knowledge']}>
        <QueryClientProvider client={new QueryClient()}>
          <Sidebar />
        </QueryClientProvider>
      </MemoryRouter>
    )
    const link = screen.getByText('知识库').closest('a')
    expect(link?.className).toMatch(/text-primary|text-\[#ff8c42\]|active/)
  })
})

describe('TagBadge', () => {
  it('renders tag text', () => {
    render(<TagBadge tag="权限" active={false} />)
    expect(screen.getByText('权限')).toBeInTheDocument()
  })

  it('applies orange style when active', () => {
    render(<TagBadge tag="菜单" active={true} />)
    const el = screen.getByText('菜单')
    expect(el.className).toMatch(/\[#ff8c42\]|primary|orange/)
  })
})

describe('Pagination', () => {
  it('calls onPageChange when next clicked', async () => {
    const onPageChange = vi.fn()
    render(
      <Pagination page={1} totalPages={3} total={30} onPageChange={onPageChange} />,
      { wrapper: ({ children }) => <MemoryRouter>{children}</MemoryRouter> }
    )
    const next = screen.getByLabelText('next page')
    await userEvent.setup().click(next)
    expect(onPageChange).toHaveBeenCalledWith(2)
  })

  it('disables prev on first page', () => {
    render(
      <Pagination page={1} totalPages={3} total={30} onPageChange={vi.fn()} />,
      { wrapper: ({ children }) => <MemoryRouter>{children}</MemoryRouter> }
    )
    expect(screen.getByLabelText('previous page')).toBeDisabled()
  })
})
