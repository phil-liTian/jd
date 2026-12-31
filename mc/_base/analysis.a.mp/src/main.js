import Vue from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'
import axios from 'axios'
import Router from 'vue-router'
Vue.use(Router)

let app = null
import '@/plugin/importjs.js'

// import BiInput from '@/components/Plugins/BiInputs'
// Vue.use(BiInput)

// 中英文
import VueI18n from 'vue-i18n'
Vue.use(VueI18n)
const i18n = new VueI18n({
  locale: 'CN', // 语言标识
  messages: {
    CN: require('@/assets/lang/cn'), // 中文语言包
    EN: require('@/assets/lang/en'), // 英文语言包
  },
})

// 滚动条
import vuescroll from 'vuescroll'
Vue.use(vuescroll, {
  ops: {
    bar: {
      background: 'rgba(0, 0, 0, 0.2)',
      onlyShowBarOnScroll: false,
    },
  }, // 在这里设置全局默认配置
  name: 'myScroll', // 在这里自定义组件名字，默认是vueScroll
})

// const routerPush = Router.prototype.push
// Router.prototype.push = function push(location) {
//   return routerPush.call(this, location).catch(error => error)
// }

import commonJs from '@/script/common.js'
Vue.prototype.$commonJs = commonJs
import commJs1 from '@/script/common1.js'
Vue.prototype.$commJs1 = commJs1
import commJs2 from '@/script/common2.js'
Vue.prototype.$commJs2 = commJs2

Vue.prototype.$axios = axios

Vue.prototype.copy = data => JSON.parse(JSON.stringify(data))

import ElementUI from 'element-ui'
import 'element-ui/lib/theme-chalk/index.css'
Vue.use(ElementUI)

//先 npm uninstall @panasonic/bi-common 卸载
//再 npm i @panasonic/bi-common 安装最新的

import './permission'
import './track'
//优化表格卡顿
// import plTable from 'pl-table'
// import 'pl-table/themes/index.css'
// import 'pl-table/themes/plTableStyle.css'
// Vue.use(plTable)
//"@panasonic/bi-common": "file:../@panasonic/bi-common",
import dayjs from 'dayjs'
import weekday from 'dayjs/plugin/weekday'
import 'dayjs/locale/zh-cn'
dayjs.extend(weekday)
import isSameOrBefore from 'dayjs/plugin/isSameOrBefore'
dayjs.extend(isSameOrBefore)
dayjs.locale('zh-cn')
Vue.prototype.moment = dayjs

import VueClipboard from 'vue-clipboard2'
Vue.use(VueClipboard)

import lo_ from 'lodash'
Vue.prototype.$lo_ = lo_

import * as echarts from 'echarts'
Vue.prototype.$echarts = echarts
import 'echarts-wordcloud'

Vue.config.productionTip = false
Vue.prototype.Event = new Vue()

import BI_config from '@/utils/config'
Vue.prototype.$TenantMode = BI_config.tenantMode
Vue.prototype.$EnvIsMallcoo = BI_config.tenantMode == 'Mallcoo'

// 埋点方法
import { trackView } from '@/script/buriedPoint/index.js'
Vue.prototype.$trackView = trackView

// 基座初始化
function dataListener(opts) {
  switch (opts.type) {
    case 'navigate': // 当基座下发跳转指令时进行跳转
      console.log('navigate', opts)
      router.push(opts.data.path)
      break
    case 'analysis-iframe': // 当基座触发获取子应用书签卡片参数时，返回参数
      window.getAnalysisIframeParam('iframe-parent')
      break
  }
}
window.mount = () => {
  app = new Vue({
    router,
    store,
    render: h => h(App),
  }).$mount('#app')

  window.microApp?.addDataListener(dataListener, true)
}
window.unmount = () => {
  app.$destroy()
  app.$el.innerHTML = ''
  app = null
  window.microApp?.removeDataListener(dataListener)
}

// 如果不在微前端环境，则直接执行mount渲染
if (!window.__MICRO_APP_ENVIRONMENT__) {
  window.mount()
}
