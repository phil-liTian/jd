import Vue from "vue";
import App from "./App.vue";
import router from "./router";
import store from "./store";
import moment from 'moment'

import "normalize.css/normalize.css"; // a modern alternative to CSS resets

import Element from "element-ui";
import "./styles/element-variables.scss";

import "@/styles/index.scss"; // global css
// import "@/styles/icons.css"; // 图标 css
Vue.config.productionTip = false;

import "./permission";

Vue.prototype.$moment = moment;

Vue.use(Element, {
  size: "small" // set element-ui default size
});

new Vue({
  router,
  store,
  render: h => h(App)
}).$mount("#app");
