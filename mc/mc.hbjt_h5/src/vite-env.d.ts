/*
 * @Author: phil
 * @Date: 2025-05-06 10:33:51
 */
/// <reference types="vite/client" />

declare module '*.vue' {
	import { DefineComponent } from 'vue';
	const component: DefineComponent<{}, {}, any>;
	export default component;
}
