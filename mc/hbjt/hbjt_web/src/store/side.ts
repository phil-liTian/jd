import { defineStore } from 'pinia';

interface SideBar {
  isCollapse: boolean
  defaultOpeneds: string[]
  defaultActive: string
}

const initValue: SideBar = {
  // 是否折叠
  isCollapse: false,
  // 当前展开的一级菜单
  defaultOpeneds: [''],
  // 当前选中
  defaultActive: '',
};

export const useSideStore = defineStore({
  // 唯一标识
  id: 'side',
  // 配置对象
  state: () => initValue,
  // 修改状态 同步异步都可修改
  actions: {
    toggleCollapse() {
      this.isCollapse = !this.isCollapse;
    },
  },
});
