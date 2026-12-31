/*
 * @Author: phil
 * @Date: 2025-06-03 15:26:23
 */
import store from '@/store'

export default function checkPermission(value: any): boolean {
  if (value) {
    const roles = store.getters && store.getters.roles

    const permissionRoles = value

    const hasPermission = roles.some((role: any) => {
      return permissionRoles === role.Name
    })

    if (!hasPermission && value != '--') {
      return false
    }
    return true
  } else {
    return false
  }
}

export function usePermission(roleList: string[]) {
  const hasPermissionMap = reactive<Record<string, boolean>>({})
  roleList.forEach((n) => {
    hasPermissionMap[n] = checkPermission(n)
  })
  return {
    hasPermissionMap,
  }
}
