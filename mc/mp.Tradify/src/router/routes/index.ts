/*
 * @Author: phil
 * @Date: 2025-08-08 17:10:58
 */
import type { RouteRecordRaw } from 'vue-router';
import type { Recordable } from '@#/global.d.ts';

const modules = import.meta.glob('./modules/*.ts', { eager: true });

const routeModuleList: RouteRecordRaw[] = [];

Object.keys(modules).forEach((key) => {
	const mod = (modules as Recordable)[key].default || {};
	const modList = Array.isArray(mod) ? [...mod] : [mod];
	routeModuleList.push(...modList);
});
const RootRoute: RouteRecordRaw = {
	name: 'Root',
	path: '/',
	redirect: '/login'
};

export default [RootRoute, ...routeModuleList];
