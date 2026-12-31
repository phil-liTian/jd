import Cookies from 'js-cookie'

const TokenKey = 'mp_session'

export function getToken(): string | undefined {
  return Cookies.get(TokenKey)
}

export function setToken(token: string): string | undefined {
  return Cookies.set(TokenKey, token)
}

export function removeToken(): string | void {
  return Cookies.remove(TokenKey, {
    domain: import.meta.env.VITE_APP_COOKIE_DOMAIN,
  })
}
