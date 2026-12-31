/*
 * @Author: phil
 * @Date: 2025-05-08 17:14:26
 */
import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import 'normalize.css/normalize.css'
import 'element-plus/dist/index.css'
import App from './App.vue'
import router from './router'
import store from './store'

import SvgIcon from '@/icons/index'
import '@/permission.ts'
import '@/styles/common.scss'
import '@/styles/redefine.scss'
import { LayComponentPlugin } from 'phil.menu/index'

import checkPermission from '@/utils/permission'

export const app = createApp(App)

import '@/utils/mp.layout.js'
app.config.globalProperties.checkPermission = checkPermission

app.use(LayComponentPlugin, {})
app.use(SvgIcon)
app
  .use(ElementPlus, {
    locale: zhCn,
  })
  .use(store)
  .use(router)
  .mount('#app')
