import './qiankun/public-path'
import Vue from "vue";
import App from "./App.vue";
import router, { routes } from "./router";
import store from "./store";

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
import './qiankun/element';
import './utils/mp-layout';


import moment from "moment";
moment.locale("zh-cn"); //设置语言
Vue.prototype.$moment = moment; //赋值使用

import _ from "lodash";
import { strExt } from "@/utils/strformattrt"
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

// new Vue({
//   router,
//   store,
//   render: h => h(App),
//   mounted() {
//     strExt()
//   }
// }).$mount("#app");

let instance = null;

function render(props = {}) {
  const { container, sendEvent = () => {} } = props;
  // 发送路由信息到主应用
  sendEvent(routes)
  
  instance = new Vue({
    router,
    store,
    render: h => h(App),
    mounted() {
      strExt()
    }
  }).$mount(container ? container.querySelector('#app') : '#app');
}

// 独立运行时
if (!window.__POWERED_BY_QIANKUN__) {
  render();
}

/**
 * bootstrap 只会在微应用初始化的时候调用一次，下次微应用重新进入时会直接调用 mount 钩子，不会再重复触发 bootstrap。
 * 通常我们可以在这里做一些全局变量的初始化，比如不会在 unmount 阶段被销毁的应用级别的缓存等。
 */
export async function bootstrap() {
  console.log('[customtools] vue app bootstraped');
}

/**
 * 应用每次进入都会调用 mount 方法，通常我们在这里触发应用的渲染方法
 */
export async function mount(props) {
  console.log('[customtools] props from main framework', props);
  props.initDefData(() => {
		return {
			appId: '17',
			menuidentify: '/customtools/' // 站点名字
		};
	});
  render(props);
}

/**
 * 应用每次 切出/卸载 会调用的方法，通常在这里我们会卸载微应用的应用实例
 */
export async function unmount() {
  if (instance) {
    instance.$destroy();
    instance.$el.innerHTML = '';
    instance = null;
  }
}

