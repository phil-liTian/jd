import { describe, it, expect, vi, beforeEach } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import LoginPage from '../features/auth/LoginPage'

// jsdom 默认 opaque origin 可能导致 localStorage 不可用，复用 auth.test.ts 的 polyfill 守卫
if (!globalThis.localStorage || typeof globalThis.localStorage.clear !== 'function') {
  const store = new Map<string, string>()
  const memoryLocalStorage: Storage = {
    getItem: (k: string) => store.get(k) ?? null,
    setItem: (k: string, v: string) => { store.set(k, String(v)) },
    removeItem: (k: string) => store.delete(k),
    clear: () => store.clear(),
    key: (i: number) => Array.from(store.keys())[i] ?? null,
    get length() { return store.size },
  }
  vi.stubGlobal('localStorage', memoryLocalStorage)
}

vi.mock('../api/auth', () => ({
  loginRequest: vi.fn(),
}))

const mockNavigate = vi.fn()
vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual('react-router-dom')
  return { ...actual, useNavigate: () => mockNavigate }
})

describe('LoginPage', () => {
  beforeEach(() => {
    localStorage.clear()
    mockNavigate.mockReset()
  })

  const renderPage = () =>
    render(
      <QueryClientProvider client={new QueryClient()}>
        <MemoryRouter>
          <LoginPage />
        </MemoryRouter>
      </QueryClientProvider>
    )

  it('提交正确凭据后存 token 并跳转', async () => {
    const { loginRequest } = await import('../api/auth')
    vi.mocked(loginRequest).mockResolvedValueOnce({
      access_token: 'tok',
      token_type: 'bearer',
      username: 'admin',
      role: 'admin',
    })
    renderPage()
    await userEvent.type(screen.getByPlaceholderText('用户名'), 'admin')
    await userEvent.type(screen.getByPlaceholderText('密码'), 'Admin@123')
    await userEvent.click(screen.getByRole('button', { name: /登录/ }))
    await waitFor(() => {
      expect(localStorage.getItem('mc_auth_token')).toBe('tok')
      expect(mockNavigate).toHaveBeenCalledWith('/')
    })
  })

  it('凭据错误时展示红字错误', async () => {
    const { loginRequest } = await import('../api/auth')
    vi.mocked(loginRequest).mockRejectedValueOnce(new Error('401: '))
    renderPage()
    await userEvent.type(screen.getByPlaceholderText('用户名'), 'admin')
    await userEvent.type(screen.getByPlaceholderText('密码'), 'wrong')
    await userEvent.click(screen.getByRole('button', { name: /登录/ }))
    await waitFor(() => {
      expect(screen.getByText('用户名或密码错误')).toBeTruthy()
    })
  })
})
