import Cookies from 'js-cookie'

const TokenKey = 'mp_session'

export function getToken() {
  return Cookies.get(TokenKey)
}

export function setToken(token: string) {
  return Cookies.set(TokenKey, token)
}

export function removeToken() {
  return Cookies.remove(TokenKey, { domain: import.meta.env.VITE_API_BASE_URL })
}
