import { createApp } from 'vue';
import './style.css';
import 'element-plus/dist/index.css';
import App from './App.vue';
import ElementPlus from 'element-plus';
import zhCn from 'element-plus/es/locale/lang/zh-cn';
import { setupRouter, router } from '@r/index';
import { setupRouterGuard } from '@r/routes/guard';
import { setupPinia } from './store';
import { useUserStore } from '@s/modules/user';
import { useTabsStore, STORAGE_KEY as TABS_STORAGE_KEY } from '@s/modules/tabs';
import { permission } from './directives/permission';
import './utils/mp-layout';

async function bootstrap() {
  const app = createApp(App);
  app.use(ElementPlus, { locale: zhCn });

  // 注册按钮级权限指令
  app.directive('permission', permission);

  // 注册pinia
  setupPinia(app);

  // 在 Router 启动首次导航前完成权限预热，避免刷新受保护页面时误判为无权限。
  setupRouterGuard(router);

  // 权限加载失败不阻断页面启动，前端进入 fail-open，后端接口仍会执行最终鉴权。
  const userStore = useUserStore();
  await Promise.all([
    userStore.loadAuth().catch(() => undefined),
    userStore.getPermission({}).catch(() => undefined),
  ]);

  // 注册路由（app.use(router) 会立即触发首次导航）
  setupRouter(app);

  // 持久化标签栏到 sessionStorage，F5 刷新后由 stores/tabs 的 loadTabs 恢复
  const tabsStore = useTabsStore();
  tabsStore.$subscribe((_mutation, state) => {
    try {
      sessionStorage.setItem(TABS_STORAGE_KEY, JSON.stringify(state.tabs));
    } catch {
      // ignore quota / serialization errors
    }
  });

  app.mount('#app');
}

bootstrap();
