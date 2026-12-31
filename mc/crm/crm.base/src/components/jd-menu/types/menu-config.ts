/**
 * 菜单配置接口规范
 * 
 * 本文件定义了NavigationMenu组件所需的所有类型接口，
 * 确保菜单配置数据的类型安全和一致性。
 */

import type { Component } from 'vue'

/**
 * 菜单项接口
 * 定义单个菜单项的结构
 */
export interface MenuItem {
  /** 菜单唯一标识，用于路由跳转和菜单选择 */
  index: string
  
  /** 菜单显示标题 */
  title: string
  
  /** 菜单图标，支持Element Plus图标组件 */
  icon?: Component | string
  
  /** 权限标识，用于权限控制 */
  permission?: string
  
  /** 角色列表，用于基于角色的访问控制 */
  roles?: string[]
  
  /** 子菜单列表 */
  children?: MenuItem[]
  
  /** 菜单项是否禁用 */
  disabled?: boolean
  
  /** 自定义数据，用于扩展菜单项功能 */
  meta?: Record<string, any>
}

/**
 * 菜单配置接口 - 支持动态菜单类型
 * 使用Record类型支持任意字符串作为菜单类型键
 */
export interface MenuConfig extends Record<string, MenuItem[] | undefined> {
  // 可以添加一些常用的预定义菜单类型作为示例，但不限制于这些类型
  // 这些是可选的，用户可以使用任何字符串作为菜单类型
}

/**
 * 菜单类型 - 支持任意字符串类型
 * 提供灵活的菜单类型定义，不限制于特定的预设值
 *
 * 常见用法示例：
 * - 'user-management' (用户管理)
 * - 'system-settings' (系统设置)
 * - 'data-analysis' (数据分析)
 * - 'workflow' (工作流)
 * - 或任何其他业务相关的菜单分类
 */
export type MenuType = string

/**
 * 权限适配器接口
 * 用于在不同项目中适配权限系统
 */
export interface AuthAdapter {
  /** 检查用户是否已登录 */
  isLoggedIn(): boolean
  
  /** 检查用户是否拥有指定权限 */
  hasPermission: (permission: string) => boolean
  
  /** 检查用户是否拥有任一指定角色 */
  hasAnyRole: (roles: string[]) => boolean
  
  /** 获取当前用户信息（可选） */
  getCurrentUser?: () => any
}

/**
 * 路由适配器接口
 * 用于在不同环境中适配路由系统
 */
export interface RouterAdapter {
  /** 路由跳转方法 */
  push: (path: string) => void
  
  /** 获取当前路径 */
  getCurrentPath: () => string
  
  /** 路由替换方法（可选） */
  replace?: (path: string) => void
  
  /** 路由回退方法（可选） */
  go?: (delta: number) => void
}

/**
 * 主题配置接口
 * 定义菜单组件的主题样式配置
 */
export interface ThemeConfig {
  /** 主色调 */
  primaryColor?: string
  
  /** 背景色 */
  backgroundColor?: string
  
  /** 文本颜色 */
  textColor?: string
  
  /** 激活状态颜色 */
  activeColor?: string
  
  /** 悬停状态颜色 */
  hoverColor?: string
  
  /** 边框颜色 */
  borderColor?: string
  
  /** 字体大小 */
  fontSize?: string
  
  /** 自定义CSS变量 */
  customVars?: Record<string, string>
}

/**
 * 菜单组件Props接口
 * 定义NavigationMenu组件的所有属性
 */
export interface NavigationMenuProps {
  /** 侧边栏是否折叠 */
  collapsed?: boolean
  
  /** 菜单类型 */
  menuType?: MenuType
  
  /** 应用名称 */
  appName?: string
  
  /** 菜单配置数据 */
  menuConfig?: MenuConfig
  
  /** 权限适配器 */
  authAdapter?: AuthAdapter
  
  /** 路由适配器 */
  routerAdapter?: RouterAdapter
  
  /** 是否启用权限过滤 */
  enablePermissionFilter?: boolean
  
  /** 是否启用路由监听 */
  enableRouteWatch?: boolean
  
  /** 默认展开的菜单项 */
  defaultOpeneds?: string[]
  
  /** 默认激活的菜单项 */
  defaultActive?: string
  
  /** 菜单模式 */
  mode?: 'vertical' | 'horizontal'
  
  /** 是否开启手风琴模式 */
  uniqueOpened?: boolean
}

/**
 * 菜单组件事件接口
 * 定义NavigationMenu组件触发的事件
 */
export interface NavigationMenuEvents {
  /** 侧边栏切换事件 */
  'toggle-sidebar': () => void
  
  /** 菜单选择事件 */
  'menu-select': (index: string, indexPath: string[], item: MenuItem) => void
  
  /** 菜单配置变更事件 */
  'menu-config-change': (config: MenuConfig) => void
  
  /** 权限验证失败事件 */
  'permission-denied': (menuIndex: string, permission: string) => void
  
  /** 菜单展开事件 */
  'menu-open': (index: string, indexPath: string[]) => void
  
  /** 菜单关闭事件 */
  'menu-close': (index: string, indexPath: string[]) => void
}

/**
 * 菜单导航配置接口
 * 用于配置useMenuNavigation中的硬编码逻辑
 */
export interface MenuNavigationConfig {
  /** 默认菜单项配置 */
  defaultMenuItems?: {
    /** 默认菜单项列表 */
    items: MenuItem[]
    
    /** 是否启用默认菜单项 */
    enabled?: boolean
    
    /** 默认菜单项的优先级（数字越小优先级越高） */
    priority?: number
  }
  
  /** 路由匹配规则配置 */
  routeMatching?: {
    /** 路由匹配模式 */
    mode?: 'exact' | 'prefix' | 'includes'
    
    /** 是否忽略路由参数 */
    ignoreParams?: boolean
    
    /** 是否忽略查询字符串 */
    ignoreQuery?: boolean
    
    /** 自定义路由匹配函数 */
    customMatcher?: (currentRoute: string, menuRoute: string) => boolean
  }
  
  /** 菜单激活状态配置 */
  activeState?: {
    /** 激活状态的CSS类名 */
    activeClass?: string
    
    /** 父级菜单激活时的CSS类名 */
    parentActiveClass?: string
    
    /** 是否启用父级菜单激活状态 */
    enableParentActive?: boolean
  }
  
  /** 菜单展开折叠配置 */
  expandCollapse?: {
    /** 默认展开的菜单层级 */
    defaultExpandLevel?: number
    
    /** 是否记住展开状态 */
    rememberState?: boolean
    
    /** 展开状态存储的键名 */
    storageKey?: string
    
    /** 动画持续时间（毫秒） */
    animationDuration?: number
  }
  
  /** 权限控制配置 */
  permissionControl?: {
    /** 权限验证函数 */
    validator?: (menuItem: MenuItem, userPermissions: string[]) => boolean
    
    /** 无权限时的处理方式 */
    onPermissionDenied?: 'hide' | 'disable' | 'show'
    
    /** 权限不足时的提示信息 */
    permissionDeniedMessage?: string
  }
  
  /** 菜单搜索配置 */
  searchConfig?: {
    /** 是否启用菜单搜索 */
    enabled?: boolean
    
    /** 搜索字段 */
    searchFields?: ('title' | 'path' | 'keywords')[]
    
    /** 搜索匹配模式 */
    matchMode?: 'fuzzy' | 'exact' | 'startsWith'
    
    /** 搜索结果高亮CSS类名 */
    highlightClass?: string
  }
  
  /** 面包屑导航配置 */
  breadcrumbConfig?: {
    /** 是否启用面包屑导航 */
    enabled?: boolean
    
    /** 面包屑分隔符 */
    separator?: string
    
    /** 最大显示层级 */
    maxLevel?: number
    
    /** 是否显示首页链接 */
    showHome?: boolean
    
    /** 首页标题 */
    homeTitle?: string
  }
  
  /** 菜单缓存配置 */
  cacheConfig?: {
    /** 是否启用菜单缓存 */
    enabled?: boolean
    
    /** 缓存键名 */
    cacheKey?: string
    
    /** 缓存过期时间（毫秒） */
    expireTime?: number
    
    /** 缓存版本号 */
    version?: string
  }
}

/**
 * 权限检查器接口
 * 用于权限验证的接口定义，与 AuthAdapter 保持一致
 */
export interface AuthChecker {
  /** 检查用户是否已登录 */
  isLoggedIn?: boolean
  
  /** 检查用户是否拥有指定权限的方法 */
  hasPermission?: (permission: string) => boolean
  
  /** 检查用户是否拥有任一指定角色的方法 */
  hasAnyRole?: (roles: string[]) => boolean
  
  /** 获取当前用户信息（可选） */
  getCurrentUser?: () => any
}

/**
 * 菜单配置工厂函数类型
 * 用于创建菜单配置的工厂函数类型定义
 */
export type MenuConfigFactory = () => MenuConfig

/**
 * 菜单配置验证选项
 */
export interface MenuValidationOptions {
  /** 是否检查菜单项index的唯一性 */
  checkUniqueIndex?: boolean
  
  /** 是否检查必需字段 */
  checkRequiredFields?: boolean
  
  /** 是否检查权限字段格式 */
  checkPermissionFormat?: boolean
  
  /** 最大嵌套层级 */
  maxNestingLevel?: number
}