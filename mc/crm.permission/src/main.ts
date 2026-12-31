/*
 * @Author: phil
 * @Date: 2025-12-08 13:52:29
 */
import { createApp } from 'vue';
import 'element-plus/dist/index.css';
import App from './App.vue';
import ElementPlus from 'element-plus';
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'; // 简体中文
import { setupRouter, router} from '@r/index';
import { setupRouterGuard } from '@r/routes/guard';
import { setupPinia } from './store';
import './style/index.less';

console.log('123');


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

  app.mount('#app');
}

bootstrap();
