import Vue from "vue";
import App from "./App.vue";
import router from "./router";
import store from "./store";

import PageHead from '@/components/PageHead'
import "normalize.css/normalize.css"; // A modern alternative to CSS resets
import ElementUI from "element-ui";
import "element-ui/lib/theme-chalk/index.css";
import "@/directive/int.js";
import './utils/mp-layout'

//import '@/styles/index.scss' // global css

import "mp.layout/src/styles/index.scss";
import "@/styles/common.scss";
import "@/styles/redefine.scss";

import "./icons"; // icon
import "@/permission"; // permission control
import './track'

import "@/utils/permission"; // permission control

import _ from "lodash";
import { strExt } from "@/utils/strformattrt"
import moment from 'moment'
import { formatImgUrl } from "@/utils";
import config from "@/utils/config";

Vue.prototype.$moment = moment
Vue.prototype._ = _;
Vue.prototype.$config = config;

Vue.config.productionTip = false;

Vue.prototype.formatImgUrl=formatImgUrl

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

Vue.component('PageHead',PageHead)

new Vue({
  router,
  store,
  render: h => h(App),
  mounted() {
    strExt()
  }
}).$mount("#app");
