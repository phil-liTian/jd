import type { MenuConfig, AuthAdapter, RouterAdapter } from '../../components/jd-menu/types/menu'
import { createDefaultMenuConfig } from '../../data/menu-configs/default-menu-config'

// 权限适配器 - 模拟权限检查
export const authAdapter: AuthAdapter = {
  isLoggedIn: () => true, // 修复：改为函数形式
  hasPermission: () => {
    // 演示模式：允许所有权限，确保菜单能够正常显示
    return true
  },
  hasAnyRole: (roles: string[]) => {
    // 模拟用户角色检查
    const userRoles = ['admin', 'user']
    return roles.some(role => userRoles.includes(role))
  }
}

// 路由适配器 - 处理路由跳转
export const routerAdapter: RouterAdapter = {
  push: () => {
    // 不执行实际跳转，只记录日志
    // 实际项目中，这里可以触发自定义事件供外部监听
  },
  replace: () => {
    // 不执行实际替换，只记录日志
  },
  getCurrentPath: () => {
    return window.location.hash.slice(1) || window.location.pathname
  }
}

// 菜单配置数据 - 创建完整的 MenuConfig 对象
export const menuConfig: MenuConfig = {
  // 从默认配置中获取菜单项数据
  menuItems: createDefaultMenuConfig().menuItems,
  // 菜单类型
  type: 'sidebar',
  // 权限适配器
  authAdapter,
  // 路由适配器
  routerAdapter,
  // 默认激活项 - 修复路径匹配问题
  defaultActive: '/home/tenantManagement',
  // 启用手风琴模式
  accordion: true,
  // 菜单宽度
  width: 256,
  // 折叠时宽度
  collapsedWidth: 64,
  // 默认不折叠
  collapsed: false
}