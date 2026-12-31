import { defineStore } from 'pinia';
import AuthUtils from '@/utils/auth';

const initValue: any = {
  id: '',
  name: '',
  deptId: '',
  deptName: '',
};

export const useUserStore = defineStore({
  // 唯一标识
  id: 'user',
  // 配置对象
  state: () => ({
    user: initValue,
  }),
  // 修改状态 同步异步都可修改
  actions: {
    async logout() {
      this.user = {};
      AuthUtils.cleanAuth();
    },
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
export default useUserStore;
