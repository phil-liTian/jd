import { defineStore } from 'pinia';
import { store } from '@s/index';
import type { PermissionPoint, UserInfo } from '@/types/permission';
import { getPermission, getUserInfo } from '@/apis/auth';
import { getCookie, removeCookie, setCookie } from '@/utils/storage';

/** 券中台保留的权限站点白名单（可配多个），140 = 中台券（与 v.mp.mallcoo.cn 站点枚举一致） */
const PERMISSION_SITE_IDS = [140];
/** 基座 SSO 写入的登录态 cookie 名（与 v.mp.mallcoo.cn 同源 cookie 一致） */
const TOKEN_COOKIE_KEY = 'mp_session';

interface UserState {
  /** 当前应用 ID */
  appId: string;
  /** 菜单列表（由 mp-layout menu-loaded 事件写入） */
  menuList: unknown[];
  /** 登录态 token，初值取自 cookie 的 mp_session（基座 SSO 写入） */
  token: string | null;
  /** 当前用户信息 */
  userInfo: UserInfo | null;
  /** 已按站点过滤后的权限点列表 */
  roles: PermissionPoint[];
  /** 权限点是否已加载（首次导航后置 true，避免重复拉取） */
  permissionLoaded: boolean;
}

export const useUserStore = defineStore('user', {
  state: (): UserState => ({
    appId: '5',
    menuList: [],
    token: getCookie(TOKEN_COOKIE_KEY),
    userInfo: null,
    roles: [],
    permissionLoaded: false,
  }),
  getters: {
    getAppId(state): string {
      return state.appId;
    },
    getMenuList(state): unknown[] {
      return state.menuList;
    },
    getToken(state): string | null {
      return state.token;
    },
    getRoles(state): PermissionPoint[] {
      return state.roles;
    },
  },
  actions: {
    setMenu(menuList: unknown[]) {
      this.menuList = menuList;
    },
    setAppId(appId: string) {
      this.appId = appId;
    },
    setToken(token: string | null) {
      this.token = token;
      if (token) setCookie(TOKEN_COOKIE_KEY, token, 30);
      else removeCookie(TOKEN_COOKIE_KEY);
    },
    /** 拉取当前用户信息并写入 state */
    async getUserInfo() {
      const data = await getUserInfo();
      this.userInfo = data;
      return data;
    },
    /** 拉取权限点并按券站点白名单过滤后写入 roles；失败不抛错，置空并标记已加载 */
    async getPermission() {
      try {
        const list = await getPermission();
        this.roles = (list || []).filter(i => PERMISSION_SITE_IDS.includes(i.SiteID));
      } catch {
        this.roles = [];
      } finally {
        this.permissionLoaded = true;
      }
    },
    /** 退出登录：清空 state 并移除登录态 cookie */
    logout() {
      this.token = null;
      this.userInfo = null;
      this.roles = [];
      this.permissionLoaded = false;
      removeCookie(TOKEN_COOKIE_KEY);
    },
  },
});

export function useUserStoreWithOut() {
  return useUserStore(store);
}
