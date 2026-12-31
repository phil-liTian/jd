import { createPinia } from 'pinia';
import type { App } from 'vue';

// 创建Pinia实例
export const store = createPinia();

export function setupPinia(app: App<Element>) {
  app.use(store);
}
