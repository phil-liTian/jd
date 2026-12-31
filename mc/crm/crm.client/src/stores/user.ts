import { defineStore } from 'pinia'
import { GetPermission } from '@/api/auth'

export const useUserStore = defineStore('user', {
  state: () => ({
    permissions: [] as string[]
  }),
  actions: {
    /**
     * 从接口加载并缓存当前用户的权限列表
     */
    async loadPermissions() {
      try {
        const res = await GetPermission()
        // 接口原始结构: { m: 1, d: [{ ID, Name, SiteID }] }
        if (res?.m === 1 && Array.isArray(res.d)) {
          this.permissions = res.d.map((item: any) => item.Name)
        }
      } catch (e) {
        console.error('[useUserStore] loadPermissions error:', e)
      }
    },
    /**
     * 判断是否拥有指定权限
     */
    hasPermission(permission: string): boolean {
      if (!permission) return false
      return this.permissions.includes(permission)
    },
    /**
     * 清空权限（登出时调用）
     */
    clearPermissions() {
      this.permissions = []
    }
  }
})