import { createApp } from 'vue';
import './style.css';
import 'element-plus/dist/index.css';
import App from './App.vue';
import ElementPlus from 'element-plus';
import zhCn from 'element-plus/es/locale/lang/zh-cn';
import { setupRouter, router } from '@r/index';
import { setupRouterGuard } from '@r/routes/guard';
import { setupPinia } from './store';
import './utils/mp-layout';
import permission from '@/directives/permission';

async function bootstrap() {
  const app = createApp(App);
  app.directive('permission', permission);
  app.use(ElementPlus, { locale: zhCn });

  // 注册路由
  setupRouter(app);

  setupRouterGuard(router);

  // 注册pinia
  setupPinia(app);

  app.mount('#app');
}

bootstrap();
