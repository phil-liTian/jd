/*
 * @Author: phil
 * @Date: 2025-06-23 14:04:29
 */
/*
 * @Author: phil
 * @Date: 2025-05-15 11:39:52
 */
import { type Component, type App } from 'vue';

type customComponent = Component & { displayName?: string };

export type WithInstall<T> = T & {
	install(app: App): void;
};

export const withInstall = <T extends customComponent>(
	component: T,
	alias?: string
) => {
	(component as Record<string, unknown>).install = (app: App) => {
		const componentName = component.name || component.displayName;
		if (!componentName) return;
		app.component(componentName, component);
		if (alias) {
			app.config.globalProperties[alias] = component;
		}
	};

	return component as WithInstall<T>;
};

export const debounce = (cb: (...arg: any[]) => void, wait: number = 300) => {
	let timer: number | null = null;
	return (...args: any[]) => {
		if (timer) clearTimeout(timer);
		timer = setTimeout(() => {
			cb(...args);
		}, wait);
	};
};

export const isEmpty = (val: any): boolean => {
	if (val == null) return true;
	if (typeof val === 'string') return val.trim() === '';
	if (Array.isArray(val)) return val.length === 0;
	if (typeof val === 'object') return Object.keys(val).length === 0;
	return false;
};

export const throttle = <T extends (...args: any[]) => any>(
	func: T,
	delay: number = 300
): ((...args: Parameters<T>) => void) => {
	let lastCallTime = 0;
	return (...args: Parameters<T>) => {
		const now = Date.now();
		console.log('now - lastCallTime >= delay', now, lastCallTime, delay);

		if (now - lastCallTime >= delay) {
			func(...args);
			lastCallTime = now;
		}
	};
};
