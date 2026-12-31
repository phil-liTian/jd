import { defineStore } from 'pinia';

const pem:string[] = [];
export const usePemStore = defineStore({
  // 唯一标识
  id: 'pem',
  // 配置对象
  state: () => ({
    pem,
  }),
  // 修改状态 同步异步都可修改
  actions: {
  },
  // sessionStorage 中缓存
  persist: {
    enabled: true,
    strategies: [
      { storage: localStorage },
    ],
  },
});

// 导出
export default usePemStore;
