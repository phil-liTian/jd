import { ref, computed, watch, onMounted, nextTick, type Ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { MenuItem, MenuConfig, MenuNavigationConfig, MenuType } from '../types/menu-config'
import type { AuthChecker } from '../types/menu-config'

/**
 * 菜单导航管理 Hook
 * 
 * @param menuConfig 菜单配置
 * @param menuType 菜单类型
 * @param authChecker 权限检查器
 * @param navigationConfig 导航配置（可选）
 * @returns 菜单导航相关的响应式状态和方法
 */
export function useMenuNavigation(
  menuConfig: Ref<MenuConfig>,
  menuType: Ref<MenuType>,
  authChecker: Ref<AuthChecker>,
  navigationConfig: Ref<MenuNavigationConfig> = ref({})
) {
  const router = useRouter()
  const route = useRoute()

  // 从配置中获取默认值，提供合理的默认配置
  const getDefaultActiveMenu = (): string => {
    return navigationConfig.value.defaultMenuItems?.items?.[0]?.index || '/home/tenantManagement'
  }

  // 菜单状态
  const activeMenu = ref(getDefaultActiveMenu())
  const defaultOpeneds = ref<string[]>([])

  /**
   * 根据当前路由确定菜单类型
   * 完全基于配置驱动，不依赖具体路径判断
   * @returns 菜单类型
   */
  const getCurrentMenuType = (): MenuType => {
    // 优先使用路由元信息中的菜单类型
    const routeMenuType = route.meta?.menuType as MenuType
    if (routeMenuType) {
      return routeMenuType
    }

    // 如果有自定义匹配函数，使用自定义逻辑
    const routeMatching = navigationConfig.value.routeMatching
    if (routeMatching?.customMatcher) {
      const menuRoute = (route.meta?.activeMenu as string) || route.path
      const matchResult = routeMatching.customMatcher(route.path, menuRoute)
      if (typeof matchResult === 'string') {
        return matchResult as MenuType
      }
    }

    // 返回默认菜单类型
    return menuType.value || 'default'
  }

  /**
   * 权限过滤函数
   * @param menuItems 菜单项列表
   * @returns 过滤后的菜单项列表
   */
  const filterMenuByPermission = (menuItems: MenuItem[]): MenuItem[] => {
    return menuItems.map(item => {
      // 创建菜单项的深拷贝，避免修改原始数据
      const clonedItem = { ...item }
      
      // 如果没有设置权限要求，默认显示
      if (!clonedItem.permission && !clonedItem.roles) {
        // 如果有子菜单，递归处理子菜单
        if (clonedItem.children) {
          clonedItem.children = filterMenuByPermission(clonedItem.children)
        }
        return clonedItem
      }

      let hasPermission = true
      let hasRole = true

      // 使用自定义权限验证函数或默认验证逻辑
      if (navigationConfig.value.permissionControl?.validator) {
        hasPermission = navigationConfig.value.permissionControl.validator(clonedItem, authChecker.value?.getCurrentUser?.() || [])
      } else {
        // 检查权限
        if (clonedItem.permission) {
          hasPermission = authChecker.value?.hasPermission?.(clonedItem.permission) ?? false
        }

        // 检查角色
        if (clonedItem.roles && clonedItem.roles.length > 0) {
          hasRole = authChecker.value?.hasAnyRole?.(clonedItem.roles) ?? false
        }
      }

      // 如果当前菜单项有权限，检查子菜单
      if (hasPermission && hasRole && clonedItem.children) {
        const filteredChildren = filterMenuByPermission(clonedItem.children)
        
        // 根据配置决定如何处理没有子菜单的父菜单
        if (filteredChildren.length === 0) {
          const onPermissionDenied = navigationConfig.value.permissionControl?.onPermissionDenied || 'hide'
          if (onPermissionDenied === 'hide') {
            return null // 返回null表示该项应被过滤掉
          }
        }
        
        // 更新克隆项的子菜单（不影响原始数据）
        clonedItem.children = filteredChildren
      }

      return hasPermission && hasRole ? clonedItem : null
    }).filter(item => item !== null) as MenuItem[] // 过滤掉null项并断言类型
  }

  /**
   * 根据当前路由和权限计算显示的菜单
   */
  const currentMenuItems = computed(() => {
    let currentMenuType = getCurrentMenuType()

    const baseMenus = menuConfig.value[currentMenuType] || []

    // 如果用户未登录，返回空菜单
    if (!authChecker.value?.isLoggedIn) {
      return []
    }

    // 根据权限过滤菜单
    return filterMenuByPermission(Array.isArray(baseMenus) ? [...baseMenus] : [])
  })

  /**
   * 获取默认激活的菜单项（用户有权限访问的第一个菜单）
   */
  const getFirstAccessibleMenu = (): string => {
    const findFirstAccessibleMenu = (items: MenuItem[]): string | null => {
      for (const item of items) {
        if (item.children && item.children.length > 0) {
          const childResult = findFirstAccessibleMenu(item.children)
          if (childResult) return childResult
        } else {
          // 检查是否有访问权限
          if (!item.permission || authChecker.value?.hasPermission?.(item.permission)) {
            return item.index
          }
        }
      }
      return null
    }

    // 优先使用配置的默认菜单项
    const defaultItems = navigationConfig.value.defaultMenuItems
    if (defaultItems?.enabled && defaultItems.items?.length > 0) {
      const defaultMenu = findFirstAccessibleMenu(defaultItems.items)
      if (defaultMenu) return defaultMenu
    }

    // 如果没有配置或配置的菜单项无权限，则从当前菜单中查找
    return findFirstAccessibleMenu(currentMenuItems.value) || getDefaultActiveMenu()
  }

  /**
   * 菜单点击处理
   * @param index 菜单索引
   * @param emit 事件发射器
   */
  const handleMenuSelect = (index: string, emit?: (event: 'menuSelect', index: string) => void) => {
    activeMenu.value = index
    emit?.('menuSelect', index)
    router.push(index)
  }

  /**
   * 更新需要展开的父菜单
   * @param targetMenu 目标菜单
   */
  const updateDefaultOpeneds = (targetMenu: string) => {
    const openeds: string[] = []
    const expandConfig = navigationConfig.value.expandCollapse

    // 遍历当前菜单配置，找到包含目标菜单的父菜单
    currentMenuItems.value.forEach((item: MenuItem) => {
      if (item.children) {
        const hasActiveChild = item.children.some((child: MenuItem) => child.index === targetMenu)
        if (hasActiveChild) {
          openeds.push(item.index)
        }
      }
    })

    defaultOpeneds.value = openeds

    // 如果启用了状态记忆功能，保存到本地存储
    if (expandConfig?.rememberState && expandConfig.storageKey) {
      try {
        localStorage.setItem(expandConfig.storageKey, JSON.stringify(openeds))
      } catch (error) {
        console.warn('Failed to save menu expand state to localStorage:', error)
      }
    }
  }

  /**
   * 根据路径获取对应的菜单项
   * @param path 路径
   * @returns 菜单项或null
   */
  const getMenuItemByPath = (path: string): MenuItem | null => {
    const findMenuItem = (items: MenuItem[], targetPath: string): MenuItem | null => {
      for (const item of items) {
        if (item.index === targetPath) {
          return item
        }
        if (item.children) {
          const found = findMenuItem(item.children, targetPath)
          if (found) return found
        }
      }
      return null
    }

    return findMenuItem(currentMenuItems.value, path)
  }

  /**
   * 检查路径是否有权限访问
   * @param path 路径
   * @returns 是否有权限
   */
  const hasPathPermission = (path: string): boolean => {
    return currentMenuItems.value.some((item) => {
      if (item.children) {
        return item.children.some((child) => child.index === path)
      }
      return item.index === path
    })
  }

  /**
   * 处理路径映射
   * @param path 原始路径
   * @returns 映射后的路径
   */
  const handlePathMapping = (path: string): string => {
    const routeMatching = navigationConfig.value.routeMatching

    // 如果有自定义匹配函数，使用自定义逻辑
    if (routeMatching?.customMatcher) {
      // customMatcher 可以返回 boolean 或 string
      // 如果返回 string，直接使用；如果返回 boolean，根据结果决定返回值
      const menuRoute = (route.meta?.activeMenu as string) || path
      const matchResult = routeMatching.customMatcher(path, menuRoute)
      
      if (typeof matchResult === 'string') {
        return matchResult
      } else if (matchResult === true) {
        return menuRoute
      } else {
        return path
      }
    }

    // 使用路由元信息中的 activeMenu，如果没有则返回原路径
    return (route.meta?.activeMenu as string) || path
  }

  // 监听路由变化，更新活跃菜单
  watch(
    () => route.path,
    (newPath) => {
      // 处理路径映射
      const targetMenu = handlePathMapping(newPath)
      activeMenu.value = targetMenu

      // 检查是否需要展开父菜单
      updateDefaultOpeneds(targetMenu)
    },
    { immediate: true }
  )

  // 监听用户登录状态变化
  watch(
    () => authChecker.value?.isLoggedIn,
    (isLoggedIn, oldIsLoggedIn) => {
      // 防止初始化时的重复触发
      if (isLoggedIn === oldIsLoggedIn) return
      
      if (isLoggedIn) {
        // 用户登录后，延迟执行跳转逻辑，避免与其他响应式更新冲突
        nextTick(() => {
          const defaultMenu = getFirstAccessibleMenu()
          if (defaultMenu && route.path !== defaultMenu) {
            // 使用 replace 而不是 push，避免在历史记录中留下痕迹
            router.replace(defaultMenu)
          }
        })
      }
    },
    { flush: 'post' } // 在DOM更新后执行，避免与其他watcher冲突
  )

  // 组件挂载时初始化
  onMounted(() => {
    // 如果启用了状态记忆功能，从本地存储恢复展开状态
    const expandConfig = navigationConfig.value.expandCollapse
    if (expandConfig?.rememberState && expandConfig.storageKey) {
      try {
        const savedState = localStorage.getItem(expandConfig.storageKey)
        if (savedState) {
          defaultOpeneds.value = JSON.parse(savedState)
        }
      } catch (error) {
        console.warn('Failed to restore menu expand state from localStorage:', error)
      }
    }
    // ponytail: 路由跳转副作用由 NavigationMenu.vue 的 onMounted 负责，且受 enableRouteWatch prop 控制；
    // hook 不应主动执行 router.push，否则使用方设置 enable-route-watch=false 也会被强制跳转。
  })

  return {
    // 响应式状态
    activeMenu,
    defaultOpeneds,
    currentMenuItems,
    
    // 配置对象
    navigationConfig,
    
    // 方法
    handleMenuSelect,
    updateDefaultOpeneds,
    getFirstAccessibleMenu,
    getDefaultActiveMenu,
    getMenuItemByPath,
    hasPathPermission,
    filterMenuByPermission,
    handlePathMapping,
    getCurrentMenuType
  }
}