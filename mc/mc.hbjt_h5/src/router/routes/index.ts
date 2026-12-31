/*
 * @Author: phil
 * @Date: 2025-05-06 13:56:07
 */
import type { RouteRecordRaw } from 'vue-router';

const modules = import.meta.glob('./modules/*.ts', { eager: true });

const routeModuleList: RouteRecordRaw[] = [];

Object.keys(modules).forEach((key) => {
	const mod = (modules as Recordable)[key].default || {};
	const modList = Array.isArray(mod) ? [...mod] : [mod];
	routeModuleList.push(...modList);
});
const RootRoute: RouteRecordRaw = {
	name: 'Root',
	path: '/a/hbci/',
	redirect: '/a/hbci/routerPlanner'
};

export default [RootRoute, ...routeModuleList];
