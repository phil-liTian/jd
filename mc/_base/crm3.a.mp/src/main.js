import Vue from "vue";
import App from "./App.vue";
import router from "./router";
import store from "./store";

import "normalize.css/normalize.css"; // A modern alternative to CSS resets
import ElementUI from "element-ui";
import "element-ui/lib/theme-chalk/index.css";

import "@/styles/index.scss"; // global css
import "mp.layout/src/styles/index.scss";
import "@/styles/sidebar.scss"; // global css
import "@/styles/redefine.scss";

import EmptyArea from "@/components/user/empty";
import LoadingArea from "@/components/user/loading";
import pageHead from "@/components/pagehead";
import ExportDialog from "@/components/exportdialog/index";

import "./icons"; // icon
import "@/permission"; // permission control
import "./track";

import "@/utils/permission"; // permission control

import _ from "lodash";
Vue.prototype._ = _;

Vue.config.productionTip = false;

Vue.use(ExportDialog);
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

new Vue({
  router,
  store,
  render: h => h(App)
}).$mount("#app");
