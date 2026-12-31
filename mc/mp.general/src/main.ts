/*
 * @Author: phil
 * @Date: 2025-05-09 16:36:29
 */
import { createApp } from 'vue'
import App from './App.vue'
const app = createApp(App)

import router from './router'
import store from './store'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import { setupMpMenu } from './utils/mp.menu'

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

import '@/styles/common.scss'
import '@/styles/redefine.scss'
// import '@/permission.ts'
import { LayComponentPlugin, pluginOptions } from './utils/mp.menu'
import checkPermission from '@/utils/permission'

app.config.globalProperties.checkPermission = checkPermission

app.use(LayComponentPlugin, pluginOptions)
app.use(router)
app.use(store)
app.use(ElementPlus, {
  locale: zhCn,
})

// setupMpMenu(app)

window.addEventListener(
  'dblclick',
  function (event) {
    event.preventDefault()
  },
  { passive: false }
)
app.mount('#app')
