import { defineStore } from 'pinia';
import { store } from '@s/index';

interface AppState {
  test: string;
}

export const useAppStore = defineStore('app', {
  state: (): AppState => ({
    test: '12',
  }),
  getters: {
    getTest(state): string {
      return state.test;
    },
  },
  actions: {},
});

export function useAppStoreWithOut() {
  return useAppStore(store);
}
