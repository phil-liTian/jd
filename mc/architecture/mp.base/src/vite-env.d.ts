/*
 * @Author: phil
 * @Date: 2025-07-09 17:25:59
 */
/// <reference types="vite/client" />

declare module '*.vue' {
	import { DefineComponent } from 'vue';
	const component: DefineComponent<{}, {}, any>;
	export default component;
}
