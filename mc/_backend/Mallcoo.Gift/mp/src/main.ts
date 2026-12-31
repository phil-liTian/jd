import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import '@/styles/common.scss'
import '@/styles/redefine.scss'
import '@/permission.ts'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import _ from 'lodash'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import checkPermission from '@/utils/permission'
import qyPermisstion from '@/utils/permission_config'
import inputDirective from '@/utils/directive/input/install'
import moment from 'moment'
import VueDraggable from 'vuedraggable'
const app = createApp(App)

import type { DefineComponent } from 'vue'

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component as DefineComponent)
}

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

app.mount('#app')
;(window as any).eventCenterForGift?.addDataListener((opts: any) => {
  switch (opts.type) {
    case 'navigate': // 当基座下发跳转指令时进行跳转
      router.push(opts.data.path)
      break
    case 'userPermissionData': // 当基座下发用户权限数据时
      console.log('用户权限数据：', opts.data)
      break
  }
}, true)
