import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import '@/styles/element/index.css'
import App from './App.vue'
import store from './store'
import router from './router'
import microApp from '@micro-zoe/micro-app'

import '@/permission.ts'

import '@/styles/reset.scss'
import '@/styles/common.scss'
import '@/styles/redefine.scss'
import '@/styles/child-app-hook/index.scss'

import checkPermission from '@/utils/permission'

microApp.start({
  'disable-memory-router': true, // 关闭虚拟路由系统
  'disable-patch-request': true, // 关闭对子应用请求的拦截
})

const app = createApp(App)
app.config.globalProperties.checkPermission = checkPermission

app
  .use(ElementPlus, {
    locale: zhCn,
    namespace: 'ec',
  })
  // .use(SvgIcon)
  .use(store)
  .use(router)
  .mount('#app')
