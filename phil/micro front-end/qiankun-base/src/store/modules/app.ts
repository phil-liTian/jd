import { defineStore } from "pinia";
import { store } from "../index";

interface AppState {
  count: number;
}

export const useAppStore = defineStore("app", {
  state: (): AppState => ({
    count: 0,
  }),
  getters: {
    double: (state: any) => state.count * 2,
  },
  actions: {
    increment() {
      this.count++;
    },
  },
});

export const useAppStoreWithOut = () => {
  return useAppStore(store);
};
