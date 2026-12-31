import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import 'normalize.css/normalize.css'
import 'element-plus/dist/index.css'
import App from './App.vue'
import router from './router'
import store from './store'
import './utils/mp-layout'

import SvgIcon from '@/icons/index'
import '@/permission.ts'
import './track.ts'

import '@/styles/common.scss'
import '@/styles/redefine.scss'

import checkPermission from '@/utils/permission'

import CKEditor from '@ckeditor/ckeditor5-vue'

import * as ElementPlusIconsVue from '@element-plus/icons-vue'

const app = createApp(App)

for(const[key,component] of Object.entries(ElementPlusIconsVue)){
  app.component(key,component)
}

app.config.globalProperties.checkPermission = checkPermission

app.use(SvgIcon)

app
  .use(ElementPlus, {
    locale: zhCn,
  })
  .use(store)
  .use(router)
  .use(CKEditor)
  .mount('#app')
