/*
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
 */
import { createApp } from 'vue'
import './style.css'
import App from './App.vue'

declare global {
  interface Window {
    // 是否存在无界
    __POWERED_BY_WUJIE__?: boolean;
    // 子应用mount函数
    __WUJIE_MOUNT: () => void;
    // 子应用unmount函数
    __WUJIE_UNMOUNT: () => void | Promise<void>;
    // 子应用无界实例
    __WUJIE: { mount: () => void };
  }
}


if (window.__POWERED_BY_WUJIE__) {
  let instance: any;
  window.__WUJIE_MOUNT = () => {
    instance = createApp(App).mount('#app')
  }

  // window.__WUJIE.mount();
} else {
  console.log('window.__POWERED_BY_WUJIE__', window.__POWERED_BY_WUJIE__);
  createApp(App).mount('#app')
}




