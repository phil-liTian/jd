import { createApp } from 'vue'
import store from './stores'

import App from './App.vue'
import router from './router'
const app = createApp(App)

import '@/permission' // permission control
import '@/utils/mp-layout' // mp-layout 事件处理
// element-plus
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}
import '@/assets/style/css.scss'
import '@/assets/iconfont/iconfont.css'

import checkPermission from '@/utils/permission'

app.config.globalProperties.checkPermission = checkPermission
// app.config.globalProperties.pagePermisstion = permisstion
app.use(router)
app.use(store)
app.use(ElementPlus, { locale: zhCn, size: 'default', zIndex: 3000 })
app.mount('#app')
