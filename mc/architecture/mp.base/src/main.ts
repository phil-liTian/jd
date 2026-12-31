/*
 * @Author: phil
 * @Date: 2025-07-09 17:25:59
 */
import { createApp } from 'vue';
import ElementPlus from 'element-plus';
import { registerMicroApps, start, setDefaultMountApp } from 'qiankun';
import App from './App.vue';
// import 'element-plus/dist/index.css';
import 'element-plus/theme-chalk/src/index.scss';
import router from './router/index';
import { microApps } from '@/config/micro-app.ts';
import { setupRouterGuard } from './router/guard';
import { registerComponents } from './components/jd-base';
import './lib/favicon';
import './assets/fonts/iconfont.css';
import './config/global';

const app = createApp(App);

app.use(router);

setupRouterGuard(router);

registerComponents(app);
// console.log('基座挂载容器是否存在：', document.querySelector('#parent-app')); // ③ 验证容器是否生成

const parentAppContainer = document.querySelector('#parent-app');

if (!parentAppContainer) {
	const container = document.createElement('div');
	container.id = 'parent-app';
	document.body.appendChild(container);
}

const vueInstance = app.mount('#parent-app');
app.use(ElementPlus, {
	namespace: 'jd'
});

registerMicroApps(microApps);

// setDefaultMountApp('/a/basic/Activity/home/index');
// email/emaillist
setDefaultMountApp('/a/basic/');
// start();

// window.addEventListener('DOMContentLoaded', () => {
// 	console.log('DOMContentLoaded');

//   // registerMicroApps([/* 子应用配置 */]);
//   // start();
// });

vueInstance.$nextTick().then(() => {
	// console.log('准备启动 qiankun，此时容器是否存在：', !!document.querySelector('#subapp-viewport')); // ④ 验证容器是否生成
	start({
		// 优化措施 关闭预加载 按需加载
		prefetch: false
	});
	// console.log('qiankun start 执行完成'); // ⑤ 验证 start 是否执行
});
