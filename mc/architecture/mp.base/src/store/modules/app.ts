/*
 * @Author: phil
 * @Date: 2025-07-11 16:28:47
 */
import { defineStore } from 'pinia';
import type { AppState, IMallInfo, IMallToDoItem, IUserInfo, ISysInfo, IMenuItem, ISideBar, IRouteItem } from '@/types/index';
import { store } from '..';
import { get, set, transformUrl } from '@/utils';
import authReq from '@a/auth';
import { formatImgUrl } from '@/utils/common';

const ENV = import.meta.env;
const LOCAL = ENV.VITE_LOCAL_URL;

export const useAppStore = defineStore('app', {
	state: (): AppState => ({
		siteId: 0,
		appId: '5',
		GroupID: '',
		menuidentify: '', // /home/
		mallInfo: {},
		mallToDoList: [],
		userInfo: {},
		sysInfo: {},
		menus: {},
		menuList: [],
		routes: [],
		sideBar: {
			open: true,
			hasSubMenus: false
		},
		menuData: {},
		MallInfo: {},
		options: {
			baseUrl: LOCAL,
			menuApi: LOCAL,
			signoutUrl: `${LOCAL}/a/passport/loginOut`,
			passwordUrl: `${LOCAL}/a/basic/pmsn`,
			imgPath: ENV.VITE_PIC_URL
		}
	}),
	getters: {
		getSiteId: (state: AppState) => {
			return state.siteId;
		},
		getAppId: (state: AppState) => {
			return state.appId;
		},
		getMenuData: (state: AppState) => {
			return state.menuData;
		},
		getGroupID: (state: AppState) => {
			return state.GroupID;
		},
		getMenus: (state: AppState) => {
			return state.menus;
		},
		getUserInfo: (state: AppState) => {
			return state.userInfo;
		},
		getMenuIdentify: (state: AppState) => {
			return state.menuidentify;
		},
		getMallInfo: (state: AppState) => {
			return state.mallInfo;
		},
		getSysInfo: (state: AppState) => {
			return state.sysInfo;
		},
		getMenuList: (state: AppState) => {
			return state.menuList;
		},
		getRoutes: (state: AppState) => {
			return state.routes;
		},
		// 获取拍平的route数组
		getFlattedRoutes: (state: AppState) => {
			const routeList: IRouteItem[] = [];
			const childFn = (list: IRouteItem[]) => {
				list.forEach((item) => {
					const p = item.path;
					// routeList.push(item);
					if (item.children?.length) {
						// childFn(item.children);
						item.children.map((j) => {
							if (!j.path.startsWith(p)) {
								routeList.push({ ...j, path: `${p}/${j.path}` });
							} else {
								routeList.push({ ...j });
							}
						});
					}
				});
			};

			childFn(state.routes);

			return routeList;
		},
		getOptions: (state: AppState) => {
			return state.options;
		},
		getSideBar: (state: AppState) => {
			return state.sideBar;
		}
	},
	actions: {
		setSiteId(siteId: number) {
			this.siteId = siteId;
		},
		setMenus(menus: IMenuItem[]) {
			this.menus[this.appId] = menus;
		},
		setAppId(appId: string) {
			this.appId = appId;
		},
		setMenuData(menuData: any) {
			this.menuData = menuData;
		},
		setGroupID(GroupID: number | string) {
			set('groupId', GroupID);
			this.GroupID = GroupID;
		},
		setMenuIdentify(menuidentify: string) {
			this.menuidentify = menuidentify;
		},
		setMallInfo(mallInfo: IMallInfo) {
			set('mallInfo', mallInfo);
			this.mallInfo = mallInfo;
		},
		setRoutes(routes: IRouteItem[]) {
			this.routes = routes;
		},
		setMallTodoList(mallTodoList: IMallToDoItem[]) {
			this.mallToDoList = mallTodoList;
		},
		setUserInfo(userInfo: IUserInfo) {
			set('userInfo', userInfo);
			this.userInfo = userInfo;
		},
		setSysInfo(sysInfo: ISysInfo) {
			this.sysInfo = sysInfo;
		},
		setMenuList(menuList: IMenuItem[]) {
			set('menuList', menuList);
			this.menuList = menuList;
		},
		setSiderBar(sideBar: ISideBar) {
			this.sideBar = {
				...this.sideBar,
				...sideBar
			};
		},
		/**
		 * 获取菜单数据
		 * @param params 请求参数
		 * @returns 菜单数据
		 */
		async getMenu2(params?: any) {
			try {
				const res = await authReq.requestGetMenu(
					Object.assign(
						{
							appId: this.appId,
							groupId: 0
							// groupId: this.GroupID
						},
						params || {}
					)
				);

				// 需要处理后端返回的路由 这样在菜单中才能找到对应的路由
				if (res?.menuList?.length) {
					// 兼容老数据的url a/home => a/basic/home
					const traverse = (list) => {
						list.map((v) => {
							if (v.url) {
								v.url = transformUrl(v.url);
							}
							if (v.childMenuList?.length) {
								traverse(v.childMenuList);
							}
						});
					};
					traverse(res.menuList);
					// 如果有菜单列表，也更新到menuList
					this.setMenuList(res.menuList);
					// 如果有按appId分类的菜单，更新到menus
					this.setMenus(res.menuList);

					const { sysUrl, sysName, sysMenuType, sysIcon, nameIcon } = res || {};

					const _sysInfo: ISysInfo = {
						sysUrl,
						sysName,
						sysMenuType,
						sysIcon,
						nameIcon
					};

					this.setSysInfo(_sysInfo);
					return res.menuList;
				}

				throw new Error('获取菜单数据失败');
			} catch (error) {
				console.error('获取菜单数据失败:', error);
				throw error;
			}
		},

		/**
		 * 获取商场基本信息
		 */

		async getBasic() {
			const imgPath = import.meta.env.VITE_PIC_URL;

			const res = await authReq.requestGetBasic({ MallID: get('mallId') });
			const { MallInfo, MallToDoList, UserInfo } = res;
			const logo = MallInfo.MallLogo || MallInfo.logo;

			MallInfo.MallLogo = logo && formatImgUrl(imgPath, logo, 42, 42);
			this.setMallInfo(MallInfo);
			this.setMallTodoList(MallToDoList);
			this.setUserInfo(UserInfo);
		}
	}
});

export const useAppStoreWithOut = () => {
	return useAppStore(store);
};
