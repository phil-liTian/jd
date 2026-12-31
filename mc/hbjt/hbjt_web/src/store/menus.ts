import { defineStore } from 'pinia';
import { routes } from '@/router';

const menus:any = [];
const platforms: any = [];
export const useMenuStore = defineStore({
  // 唯一标识
  id: 'menus',
  // 配置对象
  state: () => ({
    menus,
    platforms,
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
export default useMenuStore;
