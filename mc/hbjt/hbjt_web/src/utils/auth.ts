import CacheUtils from '@/utils/cache';
import router from "@/router";
import Cookies from 'js-cookie';

let ERR_MSG_TIMES = 0;


export default {
  /**
   * 清理登录相关的缓存配置
   */
  cleanAuth() {
    CacheUtils.removeItem(['token', 'user', 'menus', '__routeTabData__', 'pem','type','shopId']);
  },
  /**
   * 登录
   */
  async toLogin(obj?: number) {
    if (!obj) {
      !ERR_MSG_TIMES && ElMessage.error('登录超时，请重新登录');
      ERR_MSG_TIMES++
    }
    router.push('/login')
  },
  /**
   * 检查是否登录
   *
   */
  isLogin(): boolean {
    return [
      'token',
    ].every((k) => CacheUtils.hasItem(k));
  },
};
const TokenKey = 'X-Litemall-Admin-Token'

export function getToken() {
  return localStorage.getItem('token')
}

export function setToken(token: string) {
  return Cookies.set(TokenKey, token)
}

export function removeToken() {
  return Cookies.remove(TokenKey)
}
