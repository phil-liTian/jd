import Cookies from 'js-cookie'
import config from '@/utils/config'

const TokenKey = 'mp_session'

export function getToken() {
  return Cookies.get(TokenKey)
}

export function setToken(token: String) {
  Cookies.set(TokenKey, token, { domain: config.cookie })
}

export function removeToken() {
  Cookies.remove(TokenKey, { path: '/', domain: config.cookie })
}
