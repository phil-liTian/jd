
// 校验菜单进入权限
export function checkMenu(MenuList, PermissionName) {
  if (MenuList instanceof Array !== true) return false;
  const p_name = [];
  const roundFunc = (arr) => {
    if (!arr || !arr.length) return;

    arr.forEach(f => {
      if (f.PermissionName) {
        p_name.push(f.PermissionName);
      }
      roundFunc(f.ChildMenuList);
    });
  };

  roundFunc(MenuList);

  if (!PermissionName || p_name.includes(PermissionName) || PermissionName === "--") {
    return true;
  }
  return false;
}
