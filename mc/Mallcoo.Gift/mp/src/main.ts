/*
 * @Author: phil
 * @Date: 2025-09-12 20:05:38
 */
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
import { renderWithQiankun, qiankunWindow } from 'vite-plugin-jd-qiankun'
import { routes } from '@/router/index.js'

import type { DefineComponent } from 'vue'

let app: any = null

if (!qiankunWindow.__POWERED_BY_QIANKUN__) {
  // @ts-ignore
  // import('./permission.ts')
  render()
}

function render(props: any = {}) {
  const { container, sendEvent = () => {}, checkPermission: baseCheckPermission = null } = props
  app = createApp(App)
  sendEvent(routes)

  for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
    app.component(key, component as DefineComponent)
  }

  app.config.globalProperties.$moment = moment
  app.config.globalProperties.lodash = _
  app.config.globalProperties.checkPermission = baseCheckPermission || checkPermission
  app.config.globalProperties.qyPermisstion = qyPermisstion
  app.component('draggable', VueDraggable)
  app.use(router)
  app.use(store)
  app.use(inputDirective)
  app.use(ElementPlus, {
    locale: zhCn,
  })

  app.mount(container ? container.querySelector('#app') : '#app')

  // 事件监听器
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
}

// 独立运行时

// import('./permission.ts')

// 导出生命周期函数
export async function bootstrap() {}

export async function mount(props: any) {
  render(props)
}

export async function unmount() {
  if (app) {
    app.unmount()
    app._container.innerHTML = ''
    app = null
  }
}

// 注册微应用生命周期
renderWithQiankun({
  mount,
  bootstrap,
  unmount,
  update: () => {
    console.log('update')
  },
})
