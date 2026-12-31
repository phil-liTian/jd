/*
 * @Author: phil
 * @Date: 2025-05-23 09:47:56
 */
import { createApp } from 'vue'
import App from './App.vue'
const app = createApp(App)
import router from './router'
import store from './store'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import '@/assets/style/base.scss'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import { registerComponents } from '@/components/hbjt-base/index.ts'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

import '@/permission.ts'
import '@/utils/mp-layout.ts'
import checkPermission from '@/utils/permission'
import qyPermisstion from '@/utils/permission_config'

app.config.globalProperties.checkPermission = checkPermission
app.config.globalProperties.qyPermisstion = qyPermisstion
registerComponents(app)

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
