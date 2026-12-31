/*
 * @Author: phil
 * @Date: 2025-07-25 16:11:53
 */
// import {} from 'vue-router'
import { ref } from 'vue';
import type { Router } from 'vue-router';
import NProgress from 'nprogress';
import router from '../index';
import { get, injectChildAppData, set } from '@/utils';
import type { IRouteItem } from '@/types';
import { useAppStoreWithOut } from '@/store/modules/app';
import { getToken } from '@/utils/auth';
import authReq from '@/apis/auth';
import { extend } from '@vue/shared';
const isRouteReady = ref(false);
NProgress.configure({ showSpinner: false });
const { setRoutes, getRoutes, setGroupID, setAppId, getMenu2, getMenus, getAppId } = useAppStoreWithOut();

export async function dynamicRoutes() {
	const routes = (await injectChildAppData()) as IRouteItem[];

	// routes.forEach((route: IRouteItem) => {
	// 	route.path = transformUrl(route.path);
	// });

	setRoutes(routes);

	routes.forEach((route: IRouteItem) => {
		router.addRoute(route);
	});
}

// const menu_data = {
// 	AppID: 5,
// 	SiteID: 0,
// 	GroupID: 0,
// 	SubGroupID: 0,
// 	MallID: 0,
// 	ShopID: 0
// };

// 平台枚举appid
const enum_appid = {
	mgroupID: '15',
	mallID: '5',
	operatorID: '4'
};

const menu_enum = {
	appId: 4, // 运营
	groupId: 9, // 集团
	projectId: 5 // 项目
};

/**
 * 设置路由守卫
 * @param router - Vue Router实例
 * @description 配置全局前置守卫和后置守卫，处理进度条、页面标题和动态路由加载
 */
export const setupRouterGuard = (router: Router) => {
	router.beforeEach(async (to, from, next) => {
		if (to.path === from.path && to.query.mallID === '{mallID}') {
			next({ path: from.path, query: from.query });
			return;
		}

		NProgress.start();

		setTitle(to);
		document.title = `${to.meta.title || ''} - 互动商场管理系统`;
		const hasToken = getToken();
		// const permission: any = to.meta.permission;

		if (!isRouteReady.value && !getRoutes.length) {
			await dynamicRoutes();
			isRouteReady.value = true;
		}
		if (hasToken) {
			const _mallId = (from.query['mallId'] || from.query['mallID']) as string;
			const { getFlattedRoutes } = useAppStoreWithOut();
			const routeItem: any = getFlattedRoutes.find((v) => v.path === to.path);
			let metaAppId: number | undefined = undefined;
			if (routeItem && routeItem.meta.appid) {
				metaAppId = routeItem.meta.appid as number;
			}

			if (to.fullPath.includes('{mallID}') && _mallId) {
				to.query = extend(to.query, { mallId: _mallId });

				to.fullPath = to.fullPath.replace('{mallID}', _mallId);
			}

			if (from.query['orgId']) {
				to.query = extend(to.query, { orgId: from.query.orgId });
				to.fullPath = to.fullPath.replace('{mgroupID}', from.query.orgId as string);
			}

			const mgroupID = to.query.mgroupID || to.query.orgId || to.query.groupID;
			const mallId = to.query.mallID;

			if (metaAppId == menu_enum['groupId']) {
				setAppId('9');
			} else if (mallId) {
				setAppId(enum_appid['mallID']);
			} else if (mgroupID) {
				setGroupID(Number(mgroupID));
				// setAppId(enum_appid['mgroupID']);
			} else {
				// const { getGroupID } = useAppStoreWithOut()

				const _appId = get('appId') || to.query.appID;

				// if ( _appId && getGroupID ) {
				if (_appId) {
					setAppId(_appId);
				}
				setGroupID('');
			}

			const _toMallId = to.query?.mallId || to.query?.mallID;
			if (_toMallId) {
				// 在子应用中也需要用到mallId, 为了向前兼容 mallId存放到缓存中
				// @ts-ignore
				localStorage.setItem(`mallId`, _toMallId);
			}

			if (!getMenus[getAppId]) {
				const params: any = {
					shopId: 0,
					subShopId: 0
				};

				if (_toMallId) {
					params.mallId = Number(_toMallId);
				}

				getMenu2(params);
			}

			// 处理权限
			const roles = await authReq.requestGetPermission();

			set('roles', roles);
			// debugger;
			if (to.path.indexOf('/a/basic/') === -1) {
				const path = to.path.replace('/a/', '/a/basic/');
				next({ path, query: to.query });

				return;
			}

			next();
		} else {
			if (!isRouteReady.value && !getRoutes.length) {
				await dynamicRoutes();
				isRouteReady.value = true;

				// @ts-ignore
				next({ ...to, replace: true });
			} else {
				// @ts-ignore
				next();
			}
		}
	});

	router.afterEach(() => {
		NProgress.done();
		// console.log('afterEach', to, from);
		return true;
	});
};

/**
 * 设置路由标题
 * @param to 路由对象，包含meta属性
 * @description 根据路由meta中的titleOption和titleProp设置动态标题
 */
function setTitle(to: any) {
	const { titleOption, titleProp, title } = to.meta;
	if (titleOption && titleProp) {
		to.meta.title = titleOption[to.query[titleProp]] || title;
	}
}
