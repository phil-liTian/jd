import { createApp } from 'vue';
import 'element-plus/dist/index.css';
import App from './App.vue';
import ElementPlus from 'element-plus';
import zhCn from 'element-plus/es/locale/lang/zh-cn';
import qyPermisstion from '@/utils/permission_config';
import checkPermission from '@/utils/checkPermission';
import { setupRouter, router } from '@r/index';
import { setupRouterGuard } from '@r/routes/guard';
import { setupPinia } from './store';
import inputDirective from '@/utils/directives/input/install';
import '@/utils/menuLoaded';

// import _ from 'lodash';
import './style/index.scss';

async function bootstrap() {
  const app = createApp(App);
  app.use(ElementPlus, {
    locale: zhCn,
  });

  // app.config.globalProperties.lodash = _;
  app.config.globalProperties.checkPermission = checkPermission;
  app.config.globalProperties.qyPermisstion = qyPermisstion;

  // 注册路由
  setupRouter(app);

  setupRouterGuard(router);

  // 注册pinia
  setupPinia(app);

  app.use(inputDirective);

  app.mount('#app');
}

bootstrap();
