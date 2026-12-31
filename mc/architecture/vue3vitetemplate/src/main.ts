/*
 * @Author: phil
 * @Date: 2025-07-09 18:14:30
 */
import { createApp } from 'vue'
import App from './App.vue'
const app = createApp(App)
import router from './router'
import store from './store'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import { routes } from '@/router/index'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

import '@/permission.ts'
import checkPermission from '@/utils/permission'

app.config.globalProperties.checkPermission = checkPermission

app.use(router)
app.use(store)
app.use(ElementPlus, {
  locale: zhCn,
})
window.addEventListener(
  'dblclick',
  function (event) {
    event.preventDefault()
  },
  { passive: false }
)
app.mount('#app')
