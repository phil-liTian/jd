import './qiankun/public-path.js'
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

import _ from "lodash";
import './qiankun/element.js'
import './utils/mp-layout.js'
Vue.prototype._ = _;

Vue.config.productionTip = false;

Vue.use(ElementUI, {
  size: "small" // set element-ui default size
});

// 滚动条
import vuescroll from "vuescroll";
import CKEditor from "@ckeditor/ckeditor5-vue2";
Vue.use(CKEditor);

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
//   render: h => h(App)
// }).$mount("#app");


let instance = null 

function render(props = {}) {
  const { container, sendEvent = () => {}, setMenuData = () => {} } = props;
  sendEvent(routes)
  instance = new Vue({
    router,
    store,
    render: h => h(App)
  })
  
  instance.$mount(container ? container.querySelector('#app') : '#app');
}
// 独立运行时需要加载permission
if (!window.__POWERED_BY_QIANKUN__) {
  render();
}
export async function bootstrap() {
	console.log('[vue] app bootstraped');
}

export async function mount(props) {
	props.initDefData(() => {
		return {
			appId: '4',
			menuidentify: '/msg2/' // 站点名字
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

