import 'element-plus/theme-chalk/src/message.scss';
import 'element-plus/theme-chalk/src/message-box.scss';
import 'element-plus/theme-chalk/src/dialog.scss';
import 'element-plus/theme-chalk/dark/css-vars.css';

import 'dayjs/locale/zh-cn';
import '@/assets/style/query-criteria.scss';
import '@/assets/style/init.scss';
import '@/assets/style/cmui.css';
import Editor from '@tinymce/tinymce-vue';

import { createApp } from 'vue';
import App from './App.vue';
import router from './router';
import icons from './icons';
import store from './store';
import directive from './directive';
import emojiClear from "@/directive/emojiClear";

const vue = createApp(App);

vue.use(store);
vue.use(router);
vue.use(icons);
vue.component('Editor', Editor);

directive(vue);

vue.mount('#app');
vue.directive('clearEmoij', emojiClear);
