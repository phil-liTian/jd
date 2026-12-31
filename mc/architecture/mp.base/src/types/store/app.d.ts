import type { Component } from 'vue';

/*
 * @Author: phil
 * @Date: 2025-07-11 16:30:39
 */
export interface AppState {
	siteId: number;
	appId: string;
	GroupID: number | string;
	menuidentify: string;
	mallInfo: Partial<IMallInfo>;
	mallToDoList: IMallToDoItem[];
	userInfo: IUserInfo;
	sysInfo: Partial<ISysInfo>;
	menuList: Partial<IMenuItem>[];
	menus: any;
	sideBar: ISideBar;
	routes: IRouteItem[];
	MallInfo: {
		MallID?: number,
		MallLogo?: string,
		MallName?: string
	},
	options: {
		baseUrl: string;
		menuApi: string;
		signoutUrl: string;
		passwordUrl: string;
		imgPath: string;
	};
	menuData: {
		SiteID?: number,
		AppID?: number,
		GroupID?: number,
		MallID?: number,
	}
}

export interface IMallInfo {
	city: string;
	id: number;
	groupId: number;
	logo: string;
	name: string;
	enName: string;
	MallLogo: string;
}

export interface IMallToDoItem {
	Count: null | number;
	Name: string;
	Url: string;
}

export interface IUserInfo {
	RealName?: string;
	[key: string]: any;
}

export interface ISysInfo {
	sysIcon: string;
	nameIcon: string;
	sysMenuType: number;
	sysName: string;
	sysUrl: string;
}

export interface IMenuItem {
	id: string;
	target: 1 | 2;
	url: string;
	icon: string;
	menuType: 1 | 2;
	name: string;
	GroupID: 0 | 1 | 3 | 4 | 5 | 6 | 7 | 8 | 11 | 12;
	childMenuList?: IMenuItem[];
}

export interface ISideBar {
	open?: boolean;
	hasSubMenus?: boolean
}

export interface IRouteItem {
	path: string;
	name?: string;
	meta: {
		title?: string;
	};
	children: IRouteItem[];
	component: Component;
}
