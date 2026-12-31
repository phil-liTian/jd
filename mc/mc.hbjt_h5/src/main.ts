/*
 * @Author: phil
 * @Date: 2025-05-06 17:59:57
 */
import { createApp } from 'vue';
import './style/index.less';
import App from './App.vue';
import { setupRouter } from './router';
import { registerComponents } from '@c/hbjt-base/index';
// import { setWxConfig } from './utils/wxConfig';
import { setupStore } from './store';
import './assets/iconfont/iconfont.js';
const bootstrap = async () => {
	const app = createApp(App);
	// 注册路由
	setupRouter(app);

	// 注册全局状态管理
	setupStore(app);

	// 设置wx配置
	// setWxConfig();

	// 注册全局组件
	registerComponents(app);

	app.mount('#app');
};

bootstrap();
