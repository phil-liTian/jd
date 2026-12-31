import type { Component } from 'vue'

/**
 * 菜单项接口定义
 */
export interface MenuItem {
  /** 菜单唯一标识/路径 */
  index: string
  /** 菜单显示标题 */
  title: string
  /** 菜单图标组件 */
  icon?: Component | string
  /** 权限标识 */
  permission?: string
  /** 角色列表 */
  roles?: string[]
  /** 子菜单 */
  children?: MenuItem[]
  /** 是否隐藏菜单项 */
  hidden?: boolean
  /** 路由元信息 */
  meta?: {
    /** 活跃菜单标识 */
    activeMenu?: string
    /** 菜单标题 */
    title?: string
    /** 是否需要认证 */
    requireAuth?: boolean
    [key: string]: any
  }
}

/**
 * 权限适配器接口 - 用于外部注入权限逻辑
 */
export interface AuthAdapter {
  /** 检查用户是否已登录 */
  isLoggedIn(): boolean
  /** 检查用户是否有指定权限 */
  hasPermission(permission: string): boolean
  /** 检查用户是否有任一指定角色 */
  hasAnyRole(roles: string[]): boolean
  /** 获取当前用户信息 */
  getCurrentUser?(): any
}

/**
 * 权限检查器接口 - 用于组件内部权限检查
 */
export interface AuthChecker {
  /** 用户是否已登录 */
  isLoggedIn: boolean
  /** 检查用户是否有指定权限 */
  hasPermission: (permission: string) => boolean
  /** 检查用户是否有任一指定角色 */
  hasAnyRole: (roles: string[]) => boolean
  /** 获取当前用户信息 */
  getCurrentUser?: () => any
}

/**
 * 路由适配器接口 - 用于外部注入路由逻辑
 */
export interface RouterAdapter {
  /** 路由跳转 */
  push(path: string): void | Promise<void>
  /** 路由替换 */
  replace?(path: string): void | Promise<void>
  /** 获取当前路由路径 */
  getCurrentPath?(): string
}

/**
 * 主题配置接口
 */
export interface ThemeConfig {
  /** 主色调 */
  primaryColor?: string
  /** 背景色 */
  backgroundColor?: string
  /** 文字颜色 */
  textColor?: string
  /** 激活状态颜色 */
  activeColor?: string
  /** 悬停颜色 */
  hoverColor?: string
}

/**
 * 菜单配置接口 - 菜单组件的主要配置项
 */
export interface MenuConfig {
  /** 菜单数据 */
  menuItems: MenuItem[]
  /** 菜单类型标识 */
  type?: MenuType
  /** 主题配置 */
  theme?: ThemeConfig
  /** 权限适配器 */
  authAdapter?: AuthAdapter
  /** 路由适配器 */
  routerAdapter?: RouterAdapter
  /** 是否折叠菜单 */
  collapsed?: boolean
  /** 默认激活的菜单项 */
  defaultActive?: string
  /** 是否启用手风琴模式（同时只能展开一个子菜单） */
  accordion?: boolean
  /** 菜单宽度 */
  width?: string | number
  /** 折叠时的宽度 */
  collapsedWidth?: string | number
}

/**
 * 菜单类型 - 支持任意字符串作为菜单类型标识
 */
export type MenuType = string