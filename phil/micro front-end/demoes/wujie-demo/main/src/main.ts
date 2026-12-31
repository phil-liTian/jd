/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { createApp } from 'vue'
import { setupApp, startApp } from 'wujie'
import WujieVue from 'wujie-vue3'
import './style.css'
import App from './App.vue'

const app = createApp(App)
app.use(WujieVue)
app.mount('#app')

const subApps: any[] = [
  {
    name: 'sub-app-vue', // 子应用唯一标识（必填）
    url: 'http://localhost:5175', // 子应用 HTML 入口（必填）
    container: '#subapp-container', // 挂载容器（必填，需与页面中的 DOM 匹配）
    props: { token: 'main-app-token' }, // 主应用向子应用传递的参数
    // 可选配置
    sandbox: {
      js: true, // 开启 JS 沙箱（默认 true）
      css: true, // 开启 CSS 沙箱（默认 true）
      shadowDom: false, // 是否用 Shadow DOM 隔离 CSS（默认 false，用 CSS 前缀隔离）
    },
    preload: true, // 是否预加载子应用资源（默认 false）
    alive: false, // 子应用卸载后是否保持激活状态（默认 false）
  },
  // 可添加更多子应用...
  // { name: 'sub-app-react', url: 'http://localhost:8082', container: '#subapp-container' }
];

subApps.forEach(app => setupApp(app));


startApp(subApps[0]);
