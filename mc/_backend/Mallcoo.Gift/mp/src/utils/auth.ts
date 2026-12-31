import Cookies from 'js-cookie'
import config from '@/utils/config'

const TokenKey = 'mp_session'

export function getToken(): string | undefined {
  return Cookies.get(TokenKey)
}

export function setToken(token: string): string | undefined {
  return Cookies.set(TokenKey, token, { sameSite: 'None', secure: true })
}

export function removeToken(): string | void {
  return Cookies.remove(TokenKey, {
    domain: config.cookie_domain,
  })
}
