import { createApp } from 'vue'
import App from './App.vue'
const app = createApp(App)
import router from './router'
import store from './store'
import './utils/mp-layout'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

import '@/styles/common.scss'
import '@/styles/redefine.scss'
import '@/permission.ts'
import checkPermission from '@/utils/permission'

import qyPermisstion from '@/utils/permission_config'
import inputDirective from '@/utils/directive/input/install'
import moment from 'moment'
import _ from 'lodash'
import VueDraggable from 'vuedraggable'

app.config.globalProperties.$moment = moment
app.config.globalProperties.lodash = _
app.config.globalProperties.checkPermission = checkPermission
app.config.globalProperties.qyPermisstion = qyPermisstion
app.component('draggable', VueDraggable)

app.use(router)
app.use(store)
app.use(inputDirective)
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
