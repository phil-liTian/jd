import './qiankun/public-path.js'
import { createApp } from 'vue'
import App from './App.vue'
import router, { routes } from './router'
import store from './store'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import '@/permission.ts'
import '@/styles/common.scss'
import '@/styles/redefine.scss'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import checkPermission from '@/utils/permission'
import './utils/mp-layout.ts'

// const app = createApp(App)

// app.config.globalProperties.checkPermission = checkPermission

// for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
//   app.component(key, component)
// }

// app.use(router)
// app.use(store)
// app.use(ElementPlus, {
//   locale: zhCn,
// })

// app.config.warnHandler = () => null
// app.mount('#app')

let app: any = null

/**
 * 渲染函数
 * 两种情况：主应用生命周期钩子中运行 / 微应用单独启动时运行
 */
function render(props: any = {}) {
  const { container, sendEvent = () => {} } = props
  app = createApp(App)

  sendEvent(routes)
  app.config.globalProperties.checkPermission = checkPermission

  for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
    app.component(key, component)
  }

  app.use(router)
  app.use(store)
  app.use(ElementPlus, {
    locale: zhCn,
  })

  app.config.warnHandler = () => null
  
  // 挂载应用
  if (container) {
    app.mount(container.querySelector('#app'))
  } else {
    app.mount('#app')
  }
}

// 独立运行时，直接挂载应用
if (!(window as any).__POWERED_BY_QIANKUN__) {
  render()
}

/**
 * bootstrap 只会在微应用初始化的时候调用一次，下次微应用重新进入时会直接调用 mount 钩子，不会再重复触发 bootstrap。
 * 通常我们可以在这里做一些全局变量的初始化，比如不会在 unmount 阶段被销毁的应用级别的缓存等。
 */
export async function bootstrap() {
  console.log('[InvoicecenterApp] bootstraped')
}

/**
 * 应用每次进入都会调用 mount 方法，通常我们在这里触发应用的渲染方法
 */
export async function mount(props: any) {
  console.log('[InvoicecenterApp] mount', props)
  render(props)
}

/**
 * 应用每次 切出/卸载 会调用的方法，通常在这里我们会卸载微应用的应用实例
 */
export async function unmount(props: any) {
  console.log('[InvoicecenterApp] unmount', props)
  if (app) {
    app.unmount()
    app = null
  }
}

/**
 * 可选生命周期钩子，仅使用 loadMicroApp 方式加载微应用时生效
 */
export async function update(props: any) {
  console.log('[InvoicecenterApp] update', props)
}

