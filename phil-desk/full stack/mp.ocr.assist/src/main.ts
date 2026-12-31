import { createApp } from 'vue'
import { createPinia } from 'pinia'
import globalStore from '@/stores/global'

import App from './App.vue'
import router from './router'
const app = createApp(App)

// dayjs
import dayjs from 'dayjs'
import 'dayjs/locale/zh-cn'
// 扩展插件
import isSameOrBefore from 'dayjs/plugin/isSameOrBefore'
import isSameOrAfter from 'dayjs/plugin/isSameOrAfter'
dayjs.locale('zh-cn')
dayjs.extend(isSameOrBefore)
dayjs.extend(isSameOrAfter)
app.config.globalProperties.$dayjs = dayjs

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

import commonJS from './scripts/common'
app.config.globalProperties.$commonJS = commonJS

app.use(createPinia())
app.use(router)
app.use(ElementPlus, { locale: zhCn, size: 'default', zIndex: 3000 })

app.mount('#photobonus-app')
globalStore().getUserInfo()

// 监听基座下发的数据变化
;(window as any).eventCenterForPhotobonus?.addDataListener((opts: any) => {
  switch (opts.type) {
    case 'navigate': // 当基座下发跳转指令时进行跳转
      router.push(opts.data.path)
      break
    case 'userPermissionData': // 当基座下发用户权限数据时
      globalStore().handlePermission(opts.data)
      break
  }
}, true)
