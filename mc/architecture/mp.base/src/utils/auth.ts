/*
 * @Author: phil
 * @Date: 2025-08-25 18:10:14
 */
import Cookies from 'js-cookie';

const config = import.meta.env;
const TokenKey = 'mp_session';

export function getToken() {
	return Cookies.get(TokenKey);
}

export function setToken(token: string) {
	Cookies.set(TokenKey, token);
}

export function removeToken() {
	Cookies.remove(TokenKey, { path: '/', domain: config.cookie_domain });
}
