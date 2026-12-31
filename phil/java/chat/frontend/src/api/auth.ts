// 登录态：token 存 localStorage，request.ts 已从同一 key 读取
const KEY = 'token'

export const getToken = () => localStorage.getItem(KEY)
export const isLoggedIn = () => !!getToken()
export const setToken = (token: string) => localStorage.setItem(KEY, token)
export const clearToken = () => localStorage.removeItem(KEY)
