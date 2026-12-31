/*
 * @Author: phil
 * @Date: 2025-05-15 11:37:12
 */
import type { App } from 'vue';

const modules = import.meta.glob('./**/index.vue', { eager: true });

export const registerComponents = (app: App) => {
	modules &&
		Object.keys(modules).forEach((key) => {
			const component = (modules[key] as any).default;
			app.component(component.name, component);
		});
};
