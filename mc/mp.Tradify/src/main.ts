/*
 * @Author: phil
 * @Date: 2025-08-07 11:20:37
 */
import { createApp } from 'vue';
import Antd from 'ant-design-vue';
import 'ant-design-vue/dist/reset.css';
import App from './App.vue';
import './style/index.less';
import { registerComponents } from '@c/jd-base';
import { setupRouter, setupRouterGuard } from '@r/index';
import { setupStore } from './store/index.ts';
import { router } from './router/index.ts';

const bootstrap = async () => {
	const app = createApp(App);
	// 注册路由
	setupRouter(app);

	// 注册全局状态管理
	setupStore(app);

	// 导航守卫
	setupRouterGuard(router);

	// 注册全局组件
	registerComponents(app);
	app.use(Antd);

	app.mount('#app');
};

bootstrap();
