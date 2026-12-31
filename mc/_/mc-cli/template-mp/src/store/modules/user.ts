import { defineStore } from 'pinia';
import { store } from '@s/index';
import AuthReq from '@a/user/auth';
import { SiteDataManager } from '../helpers';
import { storage } from '@/utils/storage';
import { siteIds } from '@/utils/constant';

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

export interface IUserInfo {
  Name: string;
  RealName: string;
  [key: string]: any;
}

interface UserState {
  /** 当前应用 ID */
  appId: string;
  /** 菜单列表 */
  menuList: unknown[];
  roles: any[];
  mallId: string;
  name: string;
  permissions: Partial<{ SiteId: number; ID: number; Name: string }>[];
  userInfo: Partial<IUserInfo>;
  menus: Record<number, IMenuItem[]>;
  menuConfig: Partial<IMenuConfig>;
  basicInfo: IBasicInfo | null;
}

const STORAGE_KEY_PERMISSIONS = 'user_permissions';

export const useUserStore = defineStore('user', {
  state: (): UserState => ({
    appId: '5',
    menuList: [],
    roles: [],
    mallId: '',
    name: '',
    userInfo: {},
    // 当前站点权限
    permissions: storage.get<UserState['permissions']>(STORAGE_KEY_PERMISSIONS) ?? [],
    menuConfig: {},
    menus: {},
    basicInfo: null,
  }),
  getters: {
    getAppId(state): string {
      return state.appId;
    },
    getMenuList(state): unknown[] {
      return state.menuList;
    },
    getRoles(state): any[] {
      return state.roles;
    },
    getMallId(state): string {
      return state.mallId;
    },
    getName(state): string {
      return state.name;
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
      return state.menuList;
    },
  },
  actions: {
    setMenu(menuList: unknown[]) {
      this.menuList = menuList;
    },
    setAppId(appId: string) {
      this.appId = appId;
    },
    setMallId(mallId: string) {
      this.mallId = mallId;
    },
    setName(name: string) {
      this.name = name;
    },
    getPermission(data: Record<string, any>) {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetPermission(data)
          .then((res: any) => {
            const siteManager = new SiteDataManager(res);
            const list = siteManager.filterBySiteId(siteIds);
            this.permissions = list;
            storage.set(STORAGE_KEY_PERMISSIONS, list);
            resolve(list);
          })
          .catch((err: any) => {
            reject(err);
          });
      });
    },
    getUserInfo() {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetUserInfo()
          .then((res: any) => {
            this.userInfo = res as IUserInfo;
            resolve(res);
          })
          .catch((err: any) => {
            reject(err);
          });
      });
    },
    getMenu(data: Record<string, any>) {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetMenu(data)
          .then((res: any) => {
            this.menus[Number(this.appId)] = res;
            this.menuConfig = res;
            resolve(res);
          })
          .catch((err: any) => {
            reject(err);
          });
      });
    },
    getBasic(data: Record<string, any>) {
      return new Promise((resolve, reject) => {
        AuthReq.requestGetBasic(data)
          .then((res: any) => {
            this.basicInfo = res;
            resolve(res);
          })
          .catch((err: any) => {
            reject(err);
          });
      });
    },
  },
});

export function useUserStoreWithOut() {
  return useUserStore(store);
}