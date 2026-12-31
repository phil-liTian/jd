/*
 * @Author: phil
 * @Date: 2025-05-06 10:51:19
 */
import { createPinia } from 'pinia';

export const store = createPinia();

export const setupStore = (app) => {
	app.use(store);
};
