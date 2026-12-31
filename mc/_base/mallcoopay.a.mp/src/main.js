import Vue from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'

import 'normalize.css/normalize.css'
import ElementUI from 'element-ui'
import 'element-ui/lib/theme-chalk/index.css'

import 'mp.layout/src/styles/index.scss'
import '@/styles/common.scss'
import '@/styles/dzglobal.scss'
import './utils/mp-layout'

import './icons'
import '@/permission'
// import './track'

import '@/utils/permission'

import inputDirective from '@/utils/directive/input/install'
Vue.use(inputDirective)

import _ from 'lodash'
Vue.prototype._ = _

Vue.config.productionTip = false

Vue.use(ElementUI, {
  size: 'small',
})

// 滚动条
import vuescroll from 'vuescroll'
Vue.use(vuescroll, {
  ops: {
    bar: {
      background: 'rgba(0, 0, 0, 0.2)',
      onlyShowBarOnScroll: false,
    },
  },
  name: 'myScroll',
})

new Vue({
  router,
  store,
  render: h => h(App),
}).$mount('#app')
