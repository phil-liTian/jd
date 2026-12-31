<script setup lang="ts">
import { computed, watch, onMounted, nextTick, ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import type { MenuType, AuthAdapter, RouterAdapter } from './types/menu'
import type { MenuConfig } from './types/menu-config'
import { useAuth } from './hooks/useAuth'
import { useMenuNavigation } from './hooks/useMenuNavigation'
import { useMenuState } from './hooks/useMenuState'

defineOptions({
  name: 'NavigationMenu'
})

/**
 * NavigationMenu组件Props接口
 * 支持微前端(MF)环境使用，通过适配器模式注入外部依赖
 */
interface Props {
  /** 侧边栏是否折叠状态 */
  collapsed?: boolean
  /** 菜单显示类型：'module' | 'function' | 'all' */
  menuType?: MenuType
  /** 应用名称，显示在侧边栏头部 */
  appName?: string
  /** 菜单配置数据，包含所有菜单项信息 */
  menuConfig?: MenuConfig
  /**
   * 权限适配器 - 用于MF环境中注入权限逻辑
   * 提供权限检查、角色验证等功能的外部实现
   */
  authAdapter?: AuthAdapter
  /**
   * 路由适配器 - 用于MF环境中注入路由逻辑
   * 提供路由跳转功能的外部实现，支持不同路由框架
   */
  routerAdapter?: RouterAdapter
  /** 是否启用权限过滤，控制菜单项的权限验证 */
  enablePermissionFilter?: boolean
  /** 是否启用路由监听，控制活跃菜单的自动更新 */
  enableRouteWatch?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  collapsed: false,
  menuType: 'module',
  appName: 'MetaCRM',
  enablePermissionFilter: true,
  enableRouteWatch: true
})

// Emits
const emit = defineEmits<{
  toggleSidebar: []
  menuSelect: [index: string]
  menuConfigChange: [config: MenuConfig]
  permissionDenied: [menuIndex: string, permission: string]
}>()

// Vue Router
const router = useRouter()
const route = useRoute()

// 使用菜单状态hooks
const {
  menuConfig,
  menuType,
  collapsed: menuCollapsed,
  currentTypeMenuItems,
  displayAppName,
  updateMenuConfig,
  setMenuType,
  setAppName,
  setCollapsed
} = useMenuState(props.menuConfig, props.menuType, props.appName)

// 权限检查器 - 使用 computed 替代 watchEffect，避免循环依赖
const authChecker = computed(() => {
  if (!props.authAdapter) {
    return {
      isLoggedIn: true,
      hasPermission: () => true,
      hasAnyRole: () => true
    }
  }
  
  return {
    // 确保isLoggedIn是布尔值，支持函数和布尔值两种类型
    isLoggedIn: typeof props.authAdapter.isLoggedIn === 'function'
      ? props.authAdapter.isLoggedIn()
      : Boolean(props.authAdapter.isLoggedIn),
    hasPermission: props.authAdapter.hasPermission.bind(props.authAdapter),
    hasAnyRole: props.authAdapter.hasAnyRole.bind(props.authAdapter)
  }
})

// 使用权限管理hooks - 直接传递 computed ref
const {
  hasPermission,
  hasAnyRole,
  isLoggedIn,
  hasAccess
} = useAuth(authChecker)

// 使用菜单导航hooks - 直接传递 computed ref
const {
  activeMenu,
  defaultOpeneds,
  handleMenuSelect: navigationMenuSelect,
  updateDefaultOpeneds,
  getDefaultActiveMenu,
  filterMenuByPermission
} = useMenuNavigation(
  menuConfig,
  menuType,
  authChecker
)

// 计算过滤后的菜单项
const filteredMenuItems = computed(() => {
  if (!props.enablePermissionFilter) {
    return currentTypeMenuItems.value
  }

  // 如果用户未登录，返回空菜单
  if (!isLoggedIn.value) {
    return []
  }

  // 根据权限过滤菜单
  const filtered = filterMenuByPermission([...currentTypeMenuItems.value])
  return filtered
})

// 菜单选择处理
const handleMenuSelect = (index: string) => {
  // enableRouteWatch=false 时仅 emit 选中事件，不执行路由跳转（演示场景）
  if (props.enableRouteWatch) {
    navigationMenuSelect(index)
  }
  emit('menuSelect', index)
}

// 使用 watch 监听 props 变化，避免 watchEffect 的循环依赖问题
watch(
  () => props.collapsed,
  (newValue) => {
    if (newValue !== undefined && newValue !== menuCollapsed.value) {
      setCollapsed(newValue)
    }
  },
  { immediate: true }
)

// 防止循环更新的标识
const isInternalUpdate = ref(false)

// 优化 Props 同步逻辑，避免循环触发
watch(
  () => props.menuType,
  (newValue) => {
    if (!isInternalUpdate.value && newValue !== menuType.value) {
      isInternalUpdate.value = true
      nextTick(() => {
        setMenuType(newValue)
        isInternalUpdate.value = false
      })
    }
  },
  { immediate: true }
)

watch(
  () => props.appName,
  (newValue) => {
    if (!isInternalUpdate.value && newValue && newValue !== displayAppName.value) {
      isInternalUpdate.value = true
      nextTick(() => {
        setAppName(newValue)
        isInternalUpdate.value = false
      })
    }
  },
  { immediate: true }
)

watch(
  () => props.menuConfig,
  (newValue) => {
    if (!isInternalUpdate.value && newValue && JSON.stringify(newValue) !== JSON.stringify(menuConfig.value)) {
      isInternalUpdate.value = true
      nextTick(() => {
        updateMenuConfig(newValue)
        isInternalUpdate.value = false
      })
    }
  },
  { immediate: true }
)

// 优化路由监听，使用 flush: 'post' 确保在 DOM 更新后执行
if (props.enableRouteWatch) {
  watch(
    () => route.path,
    (newPath) => {
      if (isInternalUpdate.value) return
      
      let targetMenu = newPath
      
      // 检查是否有自定义的活跃菜单配置
      if (route.meta?.activeMenu) {
        targetMenu = (route.meta.activeMenu as string) || newPath
      }
      
      // 只有当目标菜单确实发生变化时才更新
      if (activeMenu.value !== targetMenu) {
        isInternalUpdate.value = true
        nextTick(() => {
          activeMenu.value = targetMenu
          // 检查是否需要展开父菜单
          updateDefaultOpeneds(targetMenu)
          isInternalUpdate.value = false
        })
      }
    },
    { immediate: true, flush: 'post' }
  )
}

// 优化登录状态监听，使用更严格的防抖和状态检查
let loginStatusTimer: ReturnType<typeof setTimeout> | null = null
let isNavigating = ref(false)

watch(
  () => isLoggedIn.value,
  (loggedIn, wasLoggedIn) => {
    // 避免重复处理相同的登录状态或正在导航时的状态变化
    if (loggedIn === wasLoggedIn || isNavigating.value || isInternalUpdate.value) return
    
    if (loginStatusTimer) {
      clearTimeout(loginStatusTimer)
    }
    
    loginStatusTimer = setTimeout(async () => {
      if (loggedIn && props.enableRouteWatch && !isNavigating.value) {
        isNavigating.value = true
        isInternalUpdate.value = true
        
        try {
          // 用户登录后，自动跳转到有权限的第一个菜单
          const defaultMenu = getDefaultActiveMenu()
          if (defaultMenu && route.path !== defaultMenu) {
            if (props.routerAdapter?.push) {
              await props.routerAdapter.push(defaultMenu)
            } else {
              await router.push(defaultMenu)
            }
          }
        } catch (error) {
          console.warn('Navigation failed:', error)
        } finally {
          // 确保状态重置
          await nextTick()
          isNavigating.value = false
          isInternalUpdate.value = false
        }
      }
    }, 150) // 增加防抖延迟到 150ms
  },
  { flush: 'post' }
)

// 组件挂载时初始化 - 使用 nextTick 确保组件完全挂载后再执行
onMounted(async () => {
  // 等待组件完全挂载
  await nextTick()
  
  // 如果用户已登录但当前路径没有权限，跳转到默认菜单
  if (isLoggedIn.value && props.enableRouteWatch && !isNavigating.value && !isInternalUpdate.value) {
    const currentPath = route.path
    const hasCurrentPathPermission = filteredMenuItems.value.some((item) => {
      if (item.children) {
        return item.children.some((child) => child.index === currentPath)
      }
      return item.index === currentPath
    })

    if (!hasCurrentPathPermission) {
      isNavigating.value = true
      isInternalUpdate.value = true
      
      try {
        const defaultMenu = getDefaultActiveMenu()
        if (defaultMenu && defaultMenu !== currentPath) {
          if (props.routerAdapter?.push) {
            await props.routerAdapter.push(defaultMenu)
          } else {
            await router.push(defaultMenu)
          }
        }
      } catch (error) {
        console.warn('Initial navigation failed:', error)
      } finally {
        // 延迟重置状态，确保路由跳转完成
        setTimeout(() => {
          isNavigating.value = false
          isInternalUpdate.value = false
        }, 200)
      }
    }
  }
})

// 监听菜单配置变化，通知父组件
watch(
  () => menuConfig.value,
  (newConfig) => {
    emit('menuConfigChange', newConfig)
  },
  { deep: true }
)

// 暴露方法给父组件
defineExpose({
  getDefaultActiveMenu: () => getDefaultActiveMenu(),
  updateDefaultOpeneds: (targetMenu: string) => updateDefaultOpeneds(targetMenu),
  updateMenuConfig,
  setMenuType,
  setAppName,
  setCollapsed,
  hasPermission,
  hasAnyRole,
  hasAccess
})
</script>

<template>
  <div class="navigation-menu">
    <!-- 侧边栏头部 开始 -->
    <div class="sidebar-header">
      <div class="logo">
        <span>{{ displayAppName }}</span>
      </div>
    </div>
    <!-- 侧边栏头部 结束 -->

    <!-- 菜单内容 开始 -->
    <el-menu 
      :default-active="activeMenu" 
      :default-openeds="defaultOpeneds" 
      :collapse="menuCollapsed" 
      :unique-opened="true" 
      background-color="#fff" 
      text-color="#303133" 
      active-text-color="#409eff" 
      @select="handleMenuSelect"
    >
      <template v-for="item in filteredMenuItems" :key="item.index">
        <!-- 有子菜单的情况 -->
        <el-sub-menu v-if="item.children && item.children.length > 0" :index="item.index">
          <template #title>
            <el-icon><component :is="item.icon" /></el-icon>
            <span>{{ item.title }}</span>
          </template>
          <el-menu-item 
            v-for="child in item.children" 
            :key="child.index" 
            :index="child.index"
          >
            {{ child.title }}
          </el-menu-item>
        </el-sub-menu>
        <!-- 没有子菜单的情况 -->
        <el-menu-item v-else :index="item.index">
          <el-icon><component :is="item.icon" /></el-icon>
          <template #title>{{ item.title }}</template>
        </el-menu-item>
      </template>
    </el-menu>
    <!-- 菜单内容 结束 -->

    <!-- 空状态提示 -->
    <div v-if="filteredMenuItems.length === 0" class="empty-menu">
      <el-empty description="暂无可访问的菜单" />
    </div>
  </div>
</template>

<style scoped lang="scss">
.navigation-menu {
  display: flex;
  flex-direction: column;
  height: 100%;
  background: #fff;
}
.sidebar-header {
  height: 64px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-bottom: 1px solid #e4e7ed;
  flex-shrink: 0;
  background: #fff;
}

.logo {
  font-size: 20px;
  font-weight: bold;
  color: #409eff;
  transition: all 0.3s cubic-bezier(0.645, 0.045, 0.355, 1);
}

.el-menu {
  flex: 1;
  border-right: none;
  overflow-y: auto;
  background-color: #fff;
}

.empty-menu {
  display: flex;
  align-items: center;
  justify-content: center;
  height: 200px;
  color: #909399;
}

.el-menu--collapse {
  .logo {
    font-size: 16px;
  }
}

:deep(.el-menu-item),
:deep(.el-sub-menu__title) {
  height: 56px;
  line-height: 56px;
  padding: 0 20px;
  color: #303133;
  cursor: pointer;
  position: relative;
  transition: all 0.3s cubic-bezier(0.645, 0.045, 0.355, 1);
  border-bottom: none;
}

:deep(.el-menu-item:hover),
:deep(.el-sub-menu__title:hover) {
  background-color: transparent !important;
}

:deep(.el-menu-item.is-active) {
  background-color: #409eff !important;
  color: #fff !important;
  
  /* 选中状态的图标颜色 */
  .el-icon {
    color: #fff;
  }
}

:deep(.el-sub-menu__title) {
  /* 子菜单箭头样式 */
  .el-sub-menu__icon-arrow {
    transition: transform 0.3s cubic-bezier(0.645, 0.045, 0.355, 1);
  }
}

/* 展开状态的子菜单箭头 */
:deep(.el-sub-menu.is-opened > .el-sub-menu__title .el-sub-menu__icon-arrow) {
  transform: rotateZ(180deg);
}

:deep(.el-menu--inline) {
  
  .el-menu-item {
    height: 50px;
    line-height: 50px;
    padding-left: 60px !important;
    background-color: transparent;
    color: #606266;
    
    /* 子菜单项选中效果 */
    &.is-active {
      position: relative;
      
      /* 选中指示器 */
      &::before {
        content: '';
        position: absolute;
        left: 0;
        top: 0;
        width: 3px;
        height: 100%;
        background-color: #fff;
      }
    }
  }
}

:deep(.el-icon) {
  margin-right: 8px;
  font-size: 16px;
  color: inherit;
  transition: color 0.3s cubic-bezier(0.645, 0.045, 0.355, 1);
}

:deep(.el-menu-item span),
:deep(.el-sub-menu__title span) {
  font-size: 14px;
  font-weight: 400;
  transition: all 0.3s cubic-bezier(0.645, 0.045, 0.355, 1);
}

.el-menu::-webkit-scrollbar {
  width: 6px;
}

.el-menu::-webkit-scrollbar-track {
  background: #f1f1f1;
}

.el-menu::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 3px;
}

@keyframes menuItemActive {
  0% {
    transform: scale(1);
  }
  50% {
    transform: scale(1.02);
  }
  100% {
    transform: scale(1);
  }
}

:deep(.el-menu-item.is-active),
:deep(.el-menu--inline .el-menu-item.is-active) {
  animation: menuItemActive 0.3s ease-out;
}

@media (max-width: 768px) {
  .sidebar-header {
    height: 56px;
  }
  
  .logo {
    font-size: 18px;
  }
  
  :deep(.el-menu-item),
  :deep(.el-sub-menu__title) {
    height: 48px;
    line-height: 48px;
    padding: 0 16px;
  }
  
  :deep(.el-menu--inline .el-menu-item) {
    height: 44px;
    line-height: 44px;
    padding-left: 48px !important;
  }
}
</style>
