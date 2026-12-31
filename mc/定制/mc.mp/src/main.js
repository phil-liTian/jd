import './public-path'
import Vue from "vue";
import App from "./App.vue";
import router, { routes } from "./router";
import store from "./store";
import "./utils/mp-layout";

import "normalize.css/normalize.css"; // A modern alternative to CSS resets
import ElementUI from "element-ui";
import "element-ui/lib/theme-chalk/index.css";
import "@/directive/int.js";

//import '@/styles/index.scss' // global css

import "mp.layout/src/styles/index.scss";
import "@/styles/common.scss";
import "@/styles/redefine.scss";

import "./icons"; // icon
import "@/permission"; // permission control

import "@/utils/permission"; // permission control

import enumData from "@/utils/enum";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import pageHead from "@/components/pagehead";
import './element'

import _ from "lodash";
Vue.prototype._ = _;

Vue.config.productionTip = false;

Vue.use(ElementUI, {
  size: "small" // set element-ui default size
});

// 滚动条
import vuescroll from "vuescroll";
Vue.use(vuescroll, {
  ops: {
    bar: {
      background: "rgba(0, 0, 0, 0.2)",
      onlyShowBarOnScroll: false
    }
  }, // 在这里设置全局默认配置
  name: "myScroll" // 在这里自定义组件名字，默认是vueScroll
});

Vue.component("EmptyArea", EmptyArea);
Vue.component("LoadingArea", LoadingArea);
Vue.component("pageHead", pageHead);
Vue.component("enumData", enumData);

// new Vue({
//   router,
//   store,
//   render: h => h(App)
// }).$mount("#app");

let instance = null;

function render(props = {}) {
  const { container, sendEvent = () => {} } = props;

  sendEvent(routes)
  // sendEvent(routes)
  instance = new Vue({
    router,
    store,
    render: h => h(App)
  })
  
  instance.$mount(container ? container.querySelector('#app') : '#app');
}

// 独立运行时
if (!window.__POWERED_BY_QIANKUN__) {
  // import('./permission').then(() => {
    
  // })

  render();
}

export async function bootstrap() {
  console.log('[vue] app bootstraped');
}

export async function mount(props) {
  props.initDefData(() => {
    const url = location.href;
    const isSurvey = /\/survey/.test(url);
    const appId = isSurvey ? '5' : '4';
    // 确保 Vuex 中的 appId 同步更新，便于后续菜单拉取
    store.dispatch('user/setAppid', appId);
    return {
      appId,
      menuidentify: '/home/',
    };
  });
  render(props);
}

export async function unmount() {
  if (instance) {
    instance.$destroy();
    instance.$el.innerHTML = '';
    instance = null;
  }
}


