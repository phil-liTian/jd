/*
 * @Author: phil
 * @Date: 2025-10-15 13:52:10
 */

import { createApp } from 'vue';
import 'element-plus/dist/index.css';
import ElementPlus from 'element-plus';
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'; // 简体中文
import './style/index.less';
import './design/index.less';
import App from './App.vue';
import router from './router';

const app = createApp(App);

app.use(ElementPlus, {
  locale: zhCn,
});
app.use(router);
app.mount('#app');
