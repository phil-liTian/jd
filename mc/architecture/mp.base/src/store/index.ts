/*
 * @Author: phil
 * @Date: 2025-07-11 16:28:20
 */
import { createPinia } from 'pinia';
import type { App } from 'vue';

export const store = createPinia();

export const setupStore = (app: App) => {
	app.use(store);
};
