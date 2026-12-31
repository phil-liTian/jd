
// 校验菜单进入权限
export function checkMenu(MenuList, PermissionName) {
  // console.log(MenuList)
  if (MenuList instanceof Array !== true) return false
  if (!PermissionName) return false

  let p_name = []
  let roundFunc = (arr) => {
    if (!arr || !arr.length) return;

    arr.forEach(f => {
      if (f.PermissionName) {
        p_name.push(f.PermissionName)
      }
      roundFunc(f.ChildMenuList)
    })
  }

  roundFunc(MenuList)

  // console.log(p_name, PermissionName)
  if (p_name.includes(PermissionName) || PermissionName === '--') {
    return true
  }
  return false

}