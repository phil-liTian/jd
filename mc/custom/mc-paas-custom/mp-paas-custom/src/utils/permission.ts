import store from '@/stores'
export default function checkPermission(value: string): boolean {
  // 检查传入的 value 是否存在且长度大于0
  if (value && value.length > 0) {
    // 从 store.getters 中获取 roles，假设 store 是一个 Vuex store 实例
    const roles = store.getters && store.getters.roles
    // 将传入的 value 赋值给 permissionRoles，表示需要检查的权限
    const permissionRoles = value

    // 使用 some 方法检查 roles 数组中是否存在一个角色的 Name 属性等于 permissionRoles
    const hasPermission = roles.some((role: any) => {
      // 返回当前角色的 Name 是否等于需要检查的权限
      return permissionRoles === role.Name
    })

    // 如果没有找到匹配的权限，返回 false
    if (!hasPermission) {
      return false
    }
    // 如果找到匹配的权限，返回 true
    return true
  } else {
    // 如果传入的 value 为空或长度为0，直接返回 false
    return false
  }
}
