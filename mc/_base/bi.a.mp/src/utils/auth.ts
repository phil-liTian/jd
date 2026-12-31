import Cookies from 'js-cookie'

const TokenKey = 'mp_session'

export function getToken(key?: string) {
  let getkey = key || TokenKey
  return Cookies.get(getkey)
}

export function setToken(token: String, key?: string) {
  let setkey = key || TokenKey
  return Cookies.set(setkey, token)
}

export function removeToken(key?: string) {
  let sremovekey = key || TokenKey
  return Cookies.remove(sremovekey)
}

export function hashCode(str: any) {
  var hash = 0,
    i,
    chr
  if (str.length === 0) return hash
  for (i = 0; i < str.length; i++) {
    chr = str.charCodeAt(i)
    hash = (hash << 5) - hash + chr
    hash |= 0 // Convert to 32bit integer
  }
  return hash
}
