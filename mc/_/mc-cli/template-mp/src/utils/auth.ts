import config from '@/utils/envconfig';
import Cookies from 'js-cookie';

const TokenKey = 'mp_session';

export function getToken() {
  return Cookies.get(TokenKey);
}

export function setToken(token: string) {
  Cookies.set(TokenKey, token);
}

export function removeToken() {
  Cookies.remove(TokenKey, { path: '/', domain: config.mdomain });
}