import { ref, computed } from 'vue'
import type { MenuItem, MenuConfig, MenuType } from '../types/menu-config'
import { createDefaultMenuConfig } from '../../../data/menu-configs/default-menu-config'

/**
 * 菜单状态管理 Hook
 * 
 * @param initialConfig 初始菜单配置
 * @param initialMenuType 初始菜单类型
 * @param initialAppName 初始应用名称
 * @returns 菜单状态相关的响应式状态和方法
 */
export function useMenuState(
  initialConfig?: MenuConfig,
  initialMenuType: MenuType = 'module',
  initialAppName = 'MetaCRM'
) {
  // 菜单配置状态
  const menuConfig = ref<MenuConfig>(initialConfig || createDefaultMenuConfig())
  
  // 菜单类型状态
  const menuType = ref<MenuType>(initialMenuType)
  
  // 应用名称状态
  const appName = ref<string>(initialAppName)
  
  // 侧边栏折叠状态
  const collapsed = ref<boolean>(false)

  /**
   * 更新菜单配置
   * @param newConfig 新的菜单配置
   */
  const updateMenuConfig = (newConfig: MenuConfig) => {
    menuConfig.value = newConfig
  }

  /**
   * 更新特定类型的菜单
   * @param type 菜单类型
   * @param items 菜单项数组
   */
  const updateMenuItems = (type: MenuType, items: MenuItem[]) => {
    if (Array.isArray(menuConfig.value[type])) {
      (menuConfig.value[type] as MenuItem[]) = items
    } else {
      // 如果不是数组类型，需要转换为数组
      menuConfig.value[type] = items as any
    }
  }

  /**
   * 添加菜单项
   * @param type 菜单类型
   * @param item 菜单项
   * @param parentIndex 父菜单索引（可选，用于添加子菜单）
   */
  const addMenuItem = (type: MenuType, item: MenuItem, parentIndex?: string) => {
    const currentItems = menuConfig.value[type]
    
    // 确保当前类型的菜单存在且为数组
    if (!currentItems) {
      menuConfig.value[type] = [] as any
    }
    
    const menuItems = Array.isArray(currentItems) ? currentItems : []

    if (parentIndex) {
      // 添加到父菜单的子菜单中
      const parentItem = findMenuItem(menuItems, parentIndex)
      if (parentItem) {
        if (!parentItem.children) {
          parentItem.children = []
        }
        parentItem.children.push(item)
      }
    } else {
      // 添加到顶级菜单
      menuItems.push(item)
      menuConfig.value[type] = menuItems as any
    }
  }

  /**
   * 移除菜单项
   * @param type 菜单类型
   * @param index 菜单索引
   */
  const removeMenuItem = (type: MenuType, index: string) => {
    const currentItems = menuConfig.value[type]
    if (!currentItems) return

    const removeFromArray = (items: MenuItem[]): boolean => {
      for (let i = 0; i < items.length; i++) {
        if (items[i].index === index) {
          items.splice(i, 1)
          return true
        }
        if (items[i].children && removeFromArray(items[i].children!)) {
          return true
        }
      }
      return false
    }

    if (Array.isArray(currentItems)) {
      removeFromArray(currentItems)
    }
  }

  /**
   * 查找菜单项
   * @param items 菜单项数组
   * @param index 菜单索引
   * @returns 找到的菜单项或null
   */
  const findMenuItem = (items: MenuItem[], index: string): MenuItem | null => {
    for (const item of items) {
      if (item.index === index) {
        return item
      }
      if (item.children) {
        const found = findMenuItem(item.children, index)
        if (found) return found
      }
    }
    return null
  }

  /**
   * 更新菜单项
   * @param type 菜单类型
   * @param index 菜单索引
   * @param updates 更新内容
   */
  const updateMenuItem = (type: MenuType, index: string, updates: Partial<MenuItem>) => {
    const currentItems = menuConfig.value[type]
    if (!currentItems) return

    const updateInArray = (items: MenuItem[]): boolean => {
      for (const item of items) {
        if (item.index === index) {
          Object.assign(item, updates)
          return true
        }
        if (item.children && updateInArray(item.children)) {
          return true
        }
      }
      return false
    }

    if (Array.isArray(currentItems)) {
      updateInArray(currentItems)
    }
  }

  /**
   * 设置菜单类型
   * @param type 菜单类型
   */
  const setMenuType = (type: MenuType) => {
    menuType.value = type
  }

  /**
   * 设置应用名称
   * @param name 应用名称
   */
  const setAppName = (name: string) => {
    appName.value = name
  }

  /**
   * 切换侧边栏折叠状态
   */
  const toggleCollapsed = () => {
    collapsed.value = !collapsed.value
  }

  /**
   * 设置侧边栏折叠状态
   * @param isCollapsed 是否折叠
   */
  const setCollapsed = (isCollapsed: boolean) => {
    collapsed.value = isCollapsed
  }

  /**
   * 重置菜单配置为默认配置
   */
  const resetMenuConfig = () => {
    menuConfig.value = createDefaultMenuConfig()
  }

  /**
   * 获取当前菜单类型的菜单项
   */
  const currentTypeMenuItems = computed(() => {
    const items = menuConfig.value.menuItems
    return Array.isArray(items) ? items : []
  })

  /**
   * 获取菜单项总数
   */
  const totalMenuItems = computed(() => {
    const countItems = (items: MenuItem[]): number => {
      return items.reduce((count, item) => {
        return count + 1 + (item.children ? countItems(item.children) : 0)
      }, 0)
    }

    return Object.values(menuConfig.value).reduce((total, items) => {
      if (Array.isArray(items)) {
        return total + countItems(items)
      }
      return total
    }, 0)
  })

  /**
   * 检查菜单配置是否为空
   */
  const isMenuConfigEmpty = computed(() => {
    return Object.values(menuConfig.value).every(items =>
      Array.isArray(items) ? items.length === 0 : true
    )
  })

  /**
   * 获取显示用的应用名称（根据折叠状态）
   */
  const displayAppName = computed(() => {
    return collapsed.value ? appName.value.charAt(0) : appName.value
  })

  return {
    // 响应式状态
    menuConfig,
    menuType,
    appName,
    collapsed,
    currentTypeMenuItems,
    totalMenuItems,
    isMenuConfigEmpty,
    displayAppName,

    // 菜单配置管理方法
    updateMenuConfig,
    updateMenuItems,
    addMenuItem,
    removeMenuItem,
    updateMenuItem,
    findMenuItem,
    resetMenuConfig,

    // 菜单类型管理方法
    setMenuType,

    // 应用名称管理方法
    setAppName,

    // 侧边栏状态管理方法
    toggleCollapsed,
    setCollapsed,

    // 工具方法
    createDefaultMenuConfig
  }
}