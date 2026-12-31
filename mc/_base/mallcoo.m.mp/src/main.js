import Vue from "vue"
import App from "./App.vue"
import router from "./router"
import store from "./store"
import common from "@/utils/common"
import "normalize.css/normalize.css" // A modern alternative to CSS resets
import ElementUI from "element-ui"
import "element-ui/lib/theme-chalk/index.css"

import "@/styles/index.scss" // global css
import "./icons" // icon
import "@/permission" // permission control

import "@/utils/permission" // permission control

import _ from "lodash"
import VueAwesomeSwiper from "vue-awesome-swiper"
import "swiper/css/swiper.css"

import KBoneUI from "kbone-ui/wx-components"
KBoneUI.register()

Vue.prototype._ = _
Vue.use(VueAwesomeSwiper /* { default options with global component } */)
Vue.config.productionTip = false

Vue.use(ElementUI, {
  size: "small", // set element-ui default size
})

//忽略Vue对开放标签的检查
Vue.config.ignoredElements = [
  // 用一个 `RegExp` 忽略所有“wx-”开头的元素
  // 仅在 2.5+ 支持
  /^wx-/,
]

import { Field, Uploader, DatetimePicker, List, Dialog, Toast, RadioGroup, Radio, Popover, Search } from "vant"
import "vant/lib/field/style"
import "vant/lib/uploader/style"
import "vant/lib/datetime-picker/style"
import "vant/lib/list/style"
import "vant/lib/dialog/style"
import "vant/es/toast/style"
Vue.use(Field)
  .use(DatetimePicker)
  .use(Uploader)
  .use(List)
  .use(Dialog)
  .use(Toast)
  .use(Radio)
  .use(RadioGroup)

// 滚动条
import vuescroll from "vuescroll"
Vue.use(vuescroll, {
  ops: {
    bar: {
      background: "rgba(0, 0, 0, 0.2)",
      onlyShowBarOnScroll: false,
    },
  }, // 在这里设置全局默认配置
  name: "myScroll", // 在这里自定义组件名字，默认是vueScroll
})

import infiniteScroll from "vue-infinite-scroll"
Vue.use(infiniteScroll)

// common整个绑定到原型上
Vue.prototype.$common = common
Object.setPrototypeOf(Vue.prototype, common)

Vue.prototype.bus = new Vue()

new Vue({
  router,
  store,
  render: h => h(App),
}).$mount("#app")
