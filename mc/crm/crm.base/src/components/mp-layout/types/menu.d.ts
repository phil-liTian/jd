export interface IMenu {
  sysName: string;
  sysUrl: string;
  sysMenuType: 1 | 2; // 单纵还是双纵
  sysIcon: string;
  nameIcon: string;
  menuList: IMenuItem[];
}

export interface IMenuItem {
  id: number;
  icon: null | string;
  menuType: number;
  name: string;
  parentId: number;
  rank: number;
  siteId: null | string | number;
  target: number | string | null;
  url: string;
  childUrlList: string | null;
  childMenuList: IMenuItem[];
}

export interface IUserInfo {
  Name: string;
  RealName: string;
  [key: string]: any; // 允许任意字符串键和任意值
}
