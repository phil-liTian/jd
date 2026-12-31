import { createApp } from 'vue';
import './style.css';
import 'element-plus/dist/index.css';
import App from './App.vue';
import ElementPlus from 'element-plus';
import { setupRouter, router } from '@r/index';
import { setupRouterGuard } from '@r/routes/guard';
import { setupPinia } from './store';

async function bootstrap() {
  const app = createApp(App);
  app.use(ElementPlus);

  // 注册路由
  setupRouter(app);

  setupRouterGuard(router);

  // 注册pinia
  setupPinia(app);

  app.mount('#app');
}

bootstrap();
