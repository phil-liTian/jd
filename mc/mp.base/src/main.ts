import App from './App.vue'
import { createApp } from 'vue'

import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'

import 'normalize.css/normalize.css'
import 'element-plus/dist/index.css'
import router from './router'
import store from './store'
import microApp from '@micro-zoe/micro-app'

import SvgIcon from '@/icons/index'
import '@/permission.ts'

import '@/styles/common.scss'
import '@/styles/redefine.scss'

import checkPermission from '@/utils/permission'
import CKEditor from '@ckeditor/ckeditor5-vue'

let app = createApp(App)
app.config.globalProperties.checkPermission = checkPermission

app.use(SvgIcon)
app
  .use(ElementPlus, {
    locale: zhCn,
  })
  .use(CKEditor)

  .use(store)
  .use(router)
  .mount('#app')

function dataListener(opts: any) {
  switch (opts.type) {
    case 'navigate': // 当基座下发跳转指令时进行跳转
      router.push(opts.data.path.replace('/a/console/org', ''))
      break
  }
}
;(window as any).mount = () => {
  ;(window as any).microApp?.addDataListener(dataListener, true)
}
;(window as any).unmount = () => {
  ;(window as any).microApp?.removeDataListener(dataListener)
}
// 如果不在微前端环境，则直接执行mount渲染
if (!(window as any).__MICRO_APP_ENVIRONMENT__) {
  ;(window as any).mount()
}
