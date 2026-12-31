import { ref, computed, isRef, type Ref } from 'vue'
import type { AuthChecker } from '../types/menu'


/**
 * 默认权限检查器（用于 MF 环境下的默认实现）
 */
const createDefaultAuthChecker = (): AuthChecker => ({
  isLoggedIn: true,
  hasPermission: () => true,
  hasAnyRole: () => true
})

/**
 * 权限管理 Hook
 *
 * @param customAuthChecker 自定义权限检查器，用于 MF 环境下的依赖注入
 * @returns 权限管理相关的响应式状态和方法
 */
export function useAuth(customAuthChecker?: AuthChecker | Ref<AuthChecker>) {
  // 使用自定义权限检查器或默认实现
  const authChecker = ref<AuthChecker>(
    customAuthChecker
      ? (isRef(customAuthChecker) ? customAuthChecker.value : customAuthChecker)
      : createDefaultAuthChecker()
  )

  /**
   * 更新权限检查器
   * @param newAuthChecker 新的权限检查器
   */
  const updateAuthChecker = (newAuthChecker: AuthChecker) => {
    authChecker.value = newAuthChecker
  }

  /**
   * 登录状态
   */
  const isLoggedIn = computed(() => authChecker.value.isLoggedIn)

  /**
   * 检查用户是否具有指定权限
   * @param permission 权限标识
   * @returns 是否具有权限
   */
  const hasPermission = (permission: string): boolean => {
    if (!permission) return true
    return authChecker.value.hasPermission(permission)
  }

  /**
   * 检查用户是否具有任一指定角色
   * @param roles 角色列表
   * @returns 是否具有任一角色
   */
  const hasAnyRole = (roles: string[]): boolean => {
    if (!roles || roles.length === 0) return true
    return authChecker.value.hasAnyRole(roles)
  }

  /**
   * 检查用户是否具有权限和角色
   * @param permission 权限标识
   * @param roles 角色列表
   * @returns 是否同时满足权限和角色要求
   */
  const hasAccess = (permission?: string, roles?: string[]): boolean => {
    let hasPermissionCheck = true
    let hasRoleCheck = true

    if (permission) {
      hasPermissionCheck = hasPermission(permission)
    }

    if (roles && roles.length > 0) {
      hasRoleCheck = hasAnyRole(roles)
    }

    return hasPermissionCheck && hasRoleCheck
  }

  return {
    // 响应式状态
    isLoggedIn,
    
    // 权限检查方法
    hasPermission,
    hasAnyRole,
    hasAccess,
    
    // 权限检查器管理
    updateAuthChecker,
    
    // 原始权限检查器（只读）
    authChecker: computed(() => authChecker.value)
  }
}

/**
 * 创建适配器，用于将现有的权限 store 适配为 AuthChecker 接口
 * @param authStore 现有的权限 store 或对象
 * @returns AuthChecker 接口实现
 */
export function createAuthAdapter(authStore: any): AuthChecker {
  return {
    get isLoggedIn() {
      // 支持多种可能的登录状态字段名
      return authStore.isLoggedIn || 
             authStore.loggedIn || 
             authStore.isLogin || 
             authStore.authenticated || 
             false
    },
    
    hasPermission(permission: string): boolean {
      // 支持多种可能的权限检查方法名
      if (typeof authStore.hasPermission === 'function') {
        return authStore.hasPermission(permission)
      }
      if (typeof authStore.checkPermission === 'function') {
        return authStore.checkPermission(permission)
      }
      if (Array.isArray(authStore.permissions)) {
        return authStore.permissions.includes(permission)
      }
      // 默认返回 true（开放权限）
      return true
    },
    
    hasAnyRole(roles: string[]): boolean {
      // 支持多种可能的角色检查方法名
      if (typeof authStore.hasAnyRole === 'function') {
        return authStore.hasAnyRole(roles)
      }
      if (typeof authStore.checkRole === 'function') {
        return roles.some(role => authStore.checkRole(role))
      }
      if (Array.isArray(authStore.roles)) {
        return roles.some(role => authStore.roles.includes(role))
      }
      if (typeof authStore.role === 'string') {
        return roles.includes(authStore.role)
      }
      // 默认返回 true（开放角色）
      return true
    }
  }
}