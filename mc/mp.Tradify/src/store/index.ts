/*
 * @Author: phil
 * @Date: 2025-08-22 11:50:41
 */
import { createPinia } from 'pinia';
import piniaPluginPersistedstate from 'pinia-plugin-persistedstate';

export const store = createPinia();
store.use(piniaPluginPersistedstate);

export const setupStore = (app) => {
	app.use(store);
};
