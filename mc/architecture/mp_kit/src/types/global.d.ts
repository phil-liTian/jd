export {}

declare global {
  interface UserInfo {
    id: number
    username: string
    nickname: string
    avatar?: string
    roles: string[]
    permissions: string[]
  }

  interface MenuItem {
    path: string
    name: string
    meta: {
      title: string
      icon?: string
      permission?: string
      hidden?: boolean
    }
    children?: MenuItem[]
  }

  interface LoginForm {
    username: string
    password: string
  }

  interface LoginResult {
    token: string
    userInfo: UserInfo
  }
}
