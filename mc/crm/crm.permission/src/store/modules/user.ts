import { defineStore } from 'pinia';
import { store } from '@s/index';
import AuthReq from '@a/user/auth';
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
            const list = siteManager.filterBySiteId([1, 2]);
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

    /** 同步 mp-layout 派发的 menu-loaded 数据 */
    setMenu(data: { menuList?: IMenuItem[]; MenuList?: IMenuItem[] } | IMenuItem[]) {
      const list = Array.isArray(data)
        ? data
        : data.menuList || data.MenuList || [];
      this.menus[this.appId] = list as any;
      this.menuConfig = {
        ...this.menuConfig,
        menuList: list as IMenuItem[],
      };
    },

    getBasic(data) {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetBasic(data)
          .then(res => {
            console.log('res', res);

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
