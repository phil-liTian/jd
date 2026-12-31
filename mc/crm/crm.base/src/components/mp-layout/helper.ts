/*
 * @Author: phil
 * @Date: 2025-12-09 18:02:14
 */

// export const flatMenuList = menuList => {
//   for (let i = 0; i < menuList.length; i++) {

//   }
// }
const list: any[] = [];

export const flatMenuList = menuList => {
  if (list.length) return list;
  for (let i = 0; i < menuList.length; i++) {
    const menuItem = menuList[i];
    if (menuItem?.childMenuList?.length) {
      flatMenuList(menuItem.childMenuList);
    } else {
      list.push(menuItem);
    }
  }

  return list;
};
