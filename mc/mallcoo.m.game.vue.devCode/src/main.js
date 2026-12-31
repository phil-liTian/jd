import Vue from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'
import alert from '@/utils/alert'
import 'babel-polyfill'

import '@css/index.scss'
import '@/utils/rem.js'
import '@/utils/point.js'

import '@/utils/point.js'

Vue.use(alert)
//axios.js
import request from '@/utils/axios'

Vue.prototype.$http = request

Vue.config.productionTip = false

new Vue({
  router,
  store,
  render: h => h(App)
}).$mount('#app')
