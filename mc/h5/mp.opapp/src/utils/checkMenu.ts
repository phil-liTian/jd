import store from '@/store'
// 校验菜单进入权限
export function checkMenu(PermissionName: string) {
  const roles = store.getters.roles
  if (roles instanceof Array !== true) return false
  if (!PermissionName) return false

  const p_name: any = []
  const roundFunc = (roles: any) => {
    if (!roles || !roles.length) return
    roles.forEach((f: any) => {
      if (f.Name) {
        p_name.push(f.Name)
      }
      //roundFunc(f.ChildMenuList)
    })
  }

  roundFunc(roles)

  // console.log(p_name, PermissionName)
  if (p_name.includes(PermissionName) || PermissionName === '--') {
    return true
  }
  return false
}
