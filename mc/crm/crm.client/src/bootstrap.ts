// 异步入口 bootstrap：由 main.ts 的 import('./bootstrap') 创建 MF 异步边界。
//
// vue / vue-router 已 eager 由 host 注入共享作用域；再拉 base/pinia 让远程
// Layout 复用同一份 Vue，避免插槽 ce=null。

import type { Pinia } from 'pinia'
import { createHead } from '@unhead/vue'
import i18n, { $getI18n } from '@/i18n'
import { loadRemoteDefault } from '@/remote-modules/base/load-remote'

import '@/assets/css/css.scss'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import ElementPlus from 'element-plus'
import ElInputI18n from '@/components/ElInputI18n.vue'
import EditorI18n from '@/components/EditorI18n.vue'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import checkPermission from '@/utils/permission'
import { ensureMpLayoutReady } from '@/utils/ensure-mp-layout'
import App from './App.vue'

async function bootstrap() {
  // 远程 base/Layout 挂载前预注册 WC；本地 5175+5173 时此处会直接 resolve
  await ensureMpLayoutReady()

  // 1) 先拉 base/pinia，触发 remote 容器 init + shareScope 注册
  // 2) 再消费 host 的 vue / router（与 MF3/app 顺序一致，避免双实例）
  const pinia = await loadRemoteDefault<Pinia>(() => import('base/pinia'))
  const [{ createApp }, { router }] = await Promise.all([import('vue'), import('./router')])

  const app = createApp(App)
  const head = createHead()

  for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
    app.component(key, component)
  }

  app.config.globalProperties.$getI18n = $getI18n
  app.config.globalProperties.checkPermission = checkPermission

  app.use(ElementPlus, {
    locale: zhCn,
    message: {
      duration: 5000
    }
  })

  app.use(ElInputI18n)
  app.use(EditorI18n)
  app.use(pinia)
  app.use(router)
  app.use(head)
  app.use(i18n)

  app.mount('#app')
}

bootstrap().catch((err) => {
  console.error('[clyconfig] bootstrap failed:', err)
})

export {}
