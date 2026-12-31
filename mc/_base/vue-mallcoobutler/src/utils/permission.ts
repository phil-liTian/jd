export default function checkPermission(value: string, siteId?: number): boolean {
  if (value && value.length > 0) {
    const roles = useUserStore().roles
    const permissionRoles = value
    const hasPermission = roles.some((role: any) => {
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
