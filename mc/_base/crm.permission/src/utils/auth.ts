/*
 * @Author: phil
 * @Date: 2025-12-09 13:47:27
 */
import config from '@u/config';
import Cookies from 'js-cookie';

const TokenKey = 'experimentation_subject_id';

export function getToken() {
  return Cookies.get(TokenKey);
}

export function setToken(token: string) {
  Cookies.set(TokenKey, token);
}

export function removeToken() {
  Cookies.remove(TokenKey, { path: '/', domain: config.COOKIE_DOMAIN });
}
