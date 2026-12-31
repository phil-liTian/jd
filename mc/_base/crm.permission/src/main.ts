/*
 * @Author: phil
 * @Date: 2025-12-08 13:52:29
 */
import { createApp } from 'vue';
import 'element-plus/dist/index.css';
import App from './App.vue';
import ElementPlus from 'element-plus';
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'; // 简体中文
import { setupRouter, router } from '@r/index';
import { setupRouterGuard } from '@r/routes/guard';
import { setupPinia } from './store';
import './style/index.less';
import { loadMpLayout } from './utils/load-mp-layout';
import { ensureAppMountEl } from './utils/mp-layout-mount';

async function bootstrap() {
  const app = createApp(App);
  app.use(ElementPlus, {
    size: 'default',
    locale: zhCn,
  });

  // 注册路由
  setupRouter(app);

  setupRouterGuard(router);

  // 注册pinia
  setupPinia(app);

  // CDN 清单或直连脚本加载 mp-layout，再挂业务
  await loadMpLayout();

  // mp-layout 事件需在 pinia 就绪后注册（menu-loaded 会写 store）
  await import('./utils/mp-layout');

  // 等外壳内容区就绪后再挂业务，避免 #app 被 CE 挤到外面
  const mountEl = await ensureAppMountEl();
  app.mount(mountEl);
}

bootstrap();
