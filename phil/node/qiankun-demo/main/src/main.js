import Vue from 'vue'
import VueRouter from 'vue-router'
import App from './App.vue'
import { registerMicroApps, start } from 'qiankun'

Vue.use(VueRouter)

const router = new VueRouter({
  mode: 'history',
  routes: [
    { path: '/', component: { template: '<div>主应用首页</div>' } },
    { path: '/sub-vue/*', component: { template: '<div id="sub-vue"></div>' } }
  ]
})

registerMicroApps([
  {
    name: 'sub-vue',
    entry: '//localhost:3001',
    container: '#sub-vue',
    activeRule: '/sub-vue'
  }
])

start()

new Vue({
  router,
  render: h => h(App)
}).$mount('#app')