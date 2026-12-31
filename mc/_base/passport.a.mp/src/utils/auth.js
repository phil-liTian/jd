import Cookies from "js-cookie";

const MpTokenKey = "mp_session";
const LoginTokenKey = "login_param";

export function getLoginToken() {
  return Cookies.get(LoginTokenKey);
}

export function setLoginToken(token) {
  return Cookies.set(LoginTokenKey, token);
}

export function removeLoginToken() {
  return Cookies.remove(LoginTokenKey);
}

export function getMpToken() {
  return Cookies.get(MpTokenKey);
}

export function setMpToken(token) {
  return Cookies.set(MpTokenKey, token);
}

export function removeMpToken() {
  return Cookies.remove(MpTokenKey);
}
