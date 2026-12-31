import { defineStore } from 'pinia';
import { store } from '@s/index';

interface AppState {
  test: string;
  /** 左侧菜单是否折叠 */
  isCollapse: boolean;
}

export const useAppStore = defineStore('app', {
  state: (): AppState => ({
    test: '12',
    isCollapse: false,
  }),
  getters: {
    getTest(state): string {
      return state.test;
    },
    getCollapse(state): boolean {
      return state.isCollapse;
    },
  },
  actions: {
    toggleCollapse() {
      this.isCollapse = !this.isCollapse;
    },
  },
});

export function useAppStoreWithOut() {
  return useAppStore(store);
}
