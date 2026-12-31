import { RolesInfo } from '@/typedec/store'

import store from '@/store'
export default function checkPermission(value: string): boolean {
  if (value && value.length > 0) {
    const roles = store.getters && store.getters.roles
    console.log('roles', roles);
    
    const permissionRoles = value

    const hasPermission = roles.some((role: RolesInfo) => {
      return permissionRoles === role.Name
    })

    if (!hasPermission) {
      return false
    }
    return true
  } else {
    return false
  }
}
