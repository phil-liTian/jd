import { defineStore } from 'pinia'
import { getToken, removeToken } from '@/utils/auth'

interface UserState {
  token: string | null
  userInfo: UserInfo | null
  permissions: string[]
}

export const useUserStore = defineStore('user', {
  state: (): UserState => ({
    token: getToken(),
    userInfo: null,
    permissions: [],
  }),

  getters: {
    isLoggedIn: (state) => !!state.token,
  },

  actions: {
    async login(loginForm: LoginForm): Promise<void> {
      // Cookie (mp_session) is set by the server on successful login.
      void loginForm
      const mockUser: UserInfo = { id: 1, username: 'admin', nickname: '管理员', roles: ['admin'], permissions: [] }
      this.token = getToken()
      this.userInfo = mockUser
      this.permissions = []
    },

    async fetchUserInfo(): Promise<void> {
      // TODO: replace with real API when backend is ready
      const mockUser: UserInfo = { id: 1, username: 'admin', nickname: '管理员', roles: ['admin'], permissions: [] }
      this.userInfo = mockUser
      this.permissions = []
    },

    hasPermission(permission: string): boolean {
      if (this.userInfo?.roles?.includes('admin')) return true
      return this.permissions.includes(permission)
    },

    async logout(): Promise<void> {
      this.token = null
      this.userInfo = null
      this.permissions = []
      removeToken()
    },
  },
})
