import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import Popup from '../popup/Popup'

beforeEach(() => {
  vi.resetAllMocks()
  vi.stubGlobal('fetch', vi.fn())
  vi.mocked(chrome.tabs.query).mockResolvedValue([])
  vi.mocked(chrome.storage.session.get).mockResolvedValue({} as any)
})

function mockTab(tabId: number, url: string) {
  vi.mocked(chrome.tabs.query).mockResolvedValue([{ id: tabId, url } as chrome.tabs.Tab])
}

function mockStorage(tabId: number, entries: unknown[]) {
  vi.mocked(chrome.storage.session.get).mockResolvedValue({ [`tab_${tabId}`]: entries } as any)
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

  it('analyze button triggers loading even with no requests', async () => {
    mockTab(1, 'http://example.com')
    mockStorage(1, [])
    vi.mocked(fetch).mockReturnValue(new Promise(() => {}))
    render(<Popup />)
    const user = userEvent.setup()
    await waitFor(() => expect(screen.getByText('开始分析')).not.toBeDisabled())
    await user.click(screen.getByText('开始分析'))
    expect(screen.getByText('分析中...')).toBeInTheDocument()
  })
})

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
