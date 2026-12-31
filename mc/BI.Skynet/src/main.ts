import { createApp } from 'vue'
import mitt from 'mitt'
import App from './App.vue'
import router from './router'
import store from './store'
import './permission.ts'
import './track.ts'

import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import locale from 'element-plus/lib/locale/lang/zh-cn' // 中文

import '@/assets/style/css.scss'

import * as ElementPlusIconsVue from '@element-plus/icons-vue'

import BiInput from '@/components/Plugins/BiInputs/index.vue'

import Cookies from 'js-cookie'

import dayjs from 'dayjs'
import WeekDay from 'dayjs/plugin/weekday'
dayjs.extend(WeekDay)
dayjs.locale('zh-cn')

import commJS from '@/scripts/common'

// 基座初始化
function dataListener(opts: any) {
  switch (opts.type) {
    case 'navigate': // 当基座下发跳转指令时进行跳转
      router.push(opts.data.path.replace('/a/console/skynet', ''))
      break
  }
}
let _window: any = window
_window.mount = () => {
  const app = createApp(App)
  for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
    app.component(key, component)
  }

  app.component('BiInput', BiInput)
  app.config.globalProperties.$moment = dayjs
  app.config.globalProperties.$commJS = commJS
  app.use(ElementPlus, { locale }).use(store).use(router).mount('#app')

  type Events = {
    foo: string
    bar?: number
  }

  app.config.globalProperties.$bus = mitt<Events>()

  app.config.globalProperties.$Cookies = Cookies
  _window.microApp?.addDataListener(dataListener, true)
}
_window.unmount = () => {
  _window.microApp?.removeDataListener(dataListener)
}

// 如果不在微前端环境，则直接执行mount渲染
if (!_window.__MICRO_APP_ENVIRONMENT__) {
  _window.mount()
}
