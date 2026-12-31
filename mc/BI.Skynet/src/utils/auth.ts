import Cookies from 'js-cookie'
import BI_config from '@/utils/config'

const TokenKey = 'mp_session'

export function getToken() {
  return Cookies.get(TokenKey)
}

export function setToken(token: String) {
  return Cookies.set(TokenKey, token)
}

export function removeToken() {
  return Cookies.remove(TokenKey, { domain: BI_config.cookie_domain })
}
