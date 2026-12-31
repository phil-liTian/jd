import { defineStore } from 'pinia';
import { store } from '@s/index';

interface UserState {
  /** 当前应用 ID */
  appId: string;
  /** 菜单列表 */
  menuList: unknown[];
}

export const useUserStore = defineStore('user', {
  state: (): UserState => ({
    appId: '5',
    menuList: [],
  }),
  getters: {
    getAppId(state): string {
      return state.appId;
    },
    getMenuList(state): unknown[] {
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
  },
});

export function useUserStoreWithOut() {
  return useUserStore(store);
}
