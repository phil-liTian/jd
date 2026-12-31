import { defineStore } from 'pinia';
import { store } from '@s/index';
import AuthReq from '@a/user/auth';
import Cookies from 'js-cookie';
import { SiteDataManager } from '../helpers';

export interface IMenuItem {
  id: number;
  icon: null | string;
  menuType: number;
  name: string;
  parentId: number;
  rank: number;
  siteId: null | string | number;
  target: number | string | null;
  url: string;
  childUrlList: string | null;
  childMenuList: IMenuItem[];
}

export interface IBasicInfo {
  MallInfo: {
    name: string;
    logo: string;
  };
  MallToDoList: { Name: string; url: string; Count: number }[];
  UserInfo: Record<string, any>;
}

export interface IMenuConfig {
  appId: string;
  nameIcon: string;
  sysIcon: string;
  sysMenuType: number;
  sysName: string;
  sysUrl: string;
  menuList: IMenuItem[];
}

interface UserState {
  roles: any[];
  mallId: string;
  appId: number;
  name: string;
  permissions: Partial<{ SiteId: number; ID: number; Name: string }>[];
  userInfo: Partial<IUserInfo>;
  menus: Record<number, IMenuItem[]>;
  menuConfig: Partial<IMenuConfig>;
  basicInfo: IBasicInfo | null;
  opUserName: string;
}

export interface IUserInfo {
  Name: string;
  RealName: string;
  [key: string]: any; // 允许任意字符串键和任意值
}

export const useUserStore = defineStore('user', {
  state: (): UserState => ({
    roles: [],
    mallId: '',
    name: '',
    userInfo: {},
    // 当前站点权限
    permissions: [],
    menuConfig: {},
    appId: 5,
    menus: {},
    basicInfo: null,
    opUserName: 'mc_lijun', // 默认运营层策略编排操作账号
  }),
  getters: {
    getRoles(state): any[] {
      return state.roles;
    },

    getMallId(state): string {
      return state.mallId;
    },

    getName(state): string {
      return state.name;
    },

    getAppId(state): number {
      return state.appId;
    },

    iUserInfo(state): Partial<IUserInfo> {
      return state.userInfo;
    },

    iPermissions(state) {
      return state.permissions;
    },

    iMenuConfig(state) {
      return state.menuConfig || [];
    },

    iMenus(state) {
      return state.menus;
    },
  },
  actions: {
    validateOpUserName(): boolean {
      // 非生产环境，或者调试不进行拦截
      if (
        import.meta.env.VITE_APP_PACKAGE_ENV !== 'production' ||
        Cookies.get('debug_op_user') === this.opUserName
      ) {
        return true;
      }
      return this.opUserName === this.userInfo?.Name;
    },

    setMallId(mallId) {
      this.mallId = mallId;
    },

    setName(name) {
      this.name = name;
    },

    setAppId(appId) {
      this.appId = appId;
    },

    getPermission(data) {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetPermission(data)
          .then(res => {
            const siteManager = new SiteDataManager(res);
            const list = siteManager.filterBySiteId([135, 62, 118]); // 风控中心，风控，AI小票
            this.permissions = list;
            resolve(list);
          })
          .catch(err => {
            reject(err);
          });
      });
    },

    getUserInfo() {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetUserInfo()
          .then(res => {
            this.userInfo = res as IUserInfo;
            resolve(res);
          })
          .catch(err => {
            reject(err);
          });
      });
    },

    getMenu(data) {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetMenu(data)
          .then(res => {
            this.menus[this.appId] = res;
            this.menuConfig = res;
            resolve(res);
          })
          .catch(err => {
            reject(err);
          });
      });
    },

    getBasic(data) {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetBasic(data)
          .then(res => {
            this.basicInfo = res;
            resolve(res);
          })
          .catch(err => {
            reject(err);
          });
      });
    },
  },
});

export function useUserStoreWithOut() {
  return useUserStore(store);
}
