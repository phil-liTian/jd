import Vue from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'

import 'normalize.css/normalize.css' // A modern alternative to CSS resets
import ElementUI from 'element-ui'
import 'element-ui/lib/theme-chalk/index.css'

// import '@/styles/index.scss' // global css

import 'mp.layout/src/styles/index.scss'
import '@/styles/redefine.scss'

import EmptyArea from '@/components/empty'
import LoadingArea from '@/components/loading'
import pageHead from '@/components/pagehead'

import './icons' // icon
import '@/permission' // permission control
import './track.js'

import '@/utils/permission' // permission control

import _ from 'lodash'
Vue.prototype._ = _

Vue.config.productionTip = false

Vue.use(ElementUI, {
  size: 'small', // set element-ui default size
})

Vue.component('EmptyArea', EmptyArea)
Vue.component('LoadingArea', LoadingArea)
Vue.component('pageHead', pageHead)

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

function dataListener(opts) {
  switch (opts.type) {
    case 'navigate': // 当基座下发跳转指令时进行跳转
      router.push(opts.data.path.replace('/a/console/pmsn-cdp', ''))
      break
  }
}

let app = null
window.mount = () => {
  app = new Vue({
    router,
    store,
    render: (h) => h(App),
  }).$mount('#app')
  window.microApp?.addDataListener(dataListener, true)
}
// 👇 将卸载操作放入 unmount 函数，就是上面步骤2中的卸载函数
window.unmount = () => {
  window.microApp?.removeDataListener(dataListener)
  app.$destroy()
  app.$el.innerHTML = ''
  app = null
}

// 如果不在微前端环境，则直接执行mount渲染
if (!window.__MICRO_APP_ENVIRONMENT__) {
  window.mount()
}
