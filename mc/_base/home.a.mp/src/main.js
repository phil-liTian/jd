import Vue from "vue";
import App from "./App.vue";
import router from "./router";
import store from "./store";

import "normalize.css/normalize.css"; // A modern alternative to CSS resets
import ElementUI from "element-ui";
import "element-ui/lib/theme-chalk/index.css";
import "@/directive/int.js";

import "@/components/mp.layout/src/styles/index.scss";
import "@/styles/common.scss";
import "@/styles/redefine.scss";

import "./icons"; // icon
import "@/permission"; // permission control

import "@/utils/permission"; // permission control

import enumData from "@/utils/enum";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import pageHead from "@/components/pagehead";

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

new Vue({
  router,
  store,
  render: h => h(App)
}).$mount("#app");
