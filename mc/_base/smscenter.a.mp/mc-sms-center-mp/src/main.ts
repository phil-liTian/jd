import { createApp } from 'vue'

import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'

import 'normalize.css/normalize.css'
import 'element-plus/dist/index.css'
import App from './App.vue'
import router from './router'
import store from './store'

import SvgIcon from '@/icons/index'
import './utils/mp-layout'
import '@/permission.ts'
import './track.ts'

import '@/styles/common.scss'
import '@/styles/redefine.scss'

import checkPermission from '@/utils/permission'
import CKEditor from '@ckeditor/ckeditor5-vue'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
// @ts-ignore
import hljs from 'vue3-hljs'
import '@/styles/highlight.css'
const app = createApp(App)
app.config.globalProperties.checkPermission = checkPermission

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

app.use(SvgIcon)
app
  .use(ElementPlus, {
    locale: zhCn,
  })
  .use(CKEditor)

  .use(store)
  .use(router)
  .use(hljs)
  .mount('#app')
