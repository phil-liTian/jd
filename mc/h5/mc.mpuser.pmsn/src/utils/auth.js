import Cookies from "js-cookie";

const TokenKey = "mp_session";

export function getToken() {
  return Cookies.get(TokenKey);
}

export function setToken(token) {
  return Cookies.set(TokenKey, token);
}

export function removeToken() {
  return Cookies.remove(TokenKey, { domain: window.MallcooApi.domain || process.env.VUE_APP_COOKIE_DOMAIN });
}
