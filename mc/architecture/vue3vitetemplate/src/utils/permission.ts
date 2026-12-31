import store from '@/store'

export default function checkPermission(value: any): boolean {
  if (value) {
    const roles = store.getters && store.getters.roles

    const permissionRoles = value

    const hasPermission = roles.some((role: any) => {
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
