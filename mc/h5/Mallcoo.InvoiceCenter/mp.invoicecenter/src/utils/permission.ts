import { RolesInfo } from '@/typedec/store'

import store from '@/store'
export default function checkPermission(value: string, siteId?: number): boolean {
  if (value && value.length > 0) {
    const roles = store.getters && store.getters.roles
    const permissionRoles = value
    if(siteId || siteId === 0)
    {
      siteId = store.getters && store.getters.siteId;
    }
    
    const hasPermission = roles.some((role: RolesInfo) => {
      return siteId || siteId === 0 ? permissionRoles === role.Name && siteId === role.SiteID : permissionRoles === role.Name
    })

    if (!hasPermission) {
      return false
    }
    return true
  } else {
    return false
  }
}
