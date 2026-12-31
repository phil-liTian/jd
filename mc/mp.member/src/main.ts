import './qiankun/public-path.js'
import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import 'normalize.css/normalize.css'
import 'element-plus/dist/index.css'
import App from './App.vue'
import router, { routes } from './router'
import store from './store'

import SvgIcon from '@/icons/index'
import '@/permission.ts'
import './track.ts'

import '@/styles/common.scss'
import '@/styles/redefine.scss'

import checkPermission from '@/utils/permission'

import CKEditor from '@ckeditor/ckeditor5-vue'

import * as ElementPlusIconsVue from '@element-plus/icons-vue'

// const app = createApp(App)

// for(const[key,component] of Object.entries(ElementPlusIconsVue)){
//   app.component(key,component)
// }

// app.config.globalProperties.checkPermission = checkPermission

// app.use(SvgIcon)

// app
//   .use(ElementPlus, {
//     locale: zhCn,
//   })
//   .use(store)
//   .use(router)
//   .use(CKEditor)
//   .mount('#app')



  let app: any = null

/**
 * 渲染函数
 * 两种情况：主应用生命周期钩子中运行 / 微应用单独启动时运行
 */
function render(props: any = {}) {
  const { container, sendEvent = () => {} } = props
  app = createApp(App)
  // app.config.globalProperties.checkPermission = checkPermission
  
  sendEvent(routes)
  // app.use(SvgIcon)
  // app
  //   .use(ElementPlus, {
  //     locale: zhCn,
  //   })
  //   .use(CKEditor)
  //   .use(store)
  //   .use(router)
  //   .mount(container ? container.querySelector('#app') : '#app')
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
    .mount(container ? container.querySelector('#app') : '#app')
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
  console.log('[vue] vue app bootstraped')
}

/**
 * 应用每次进入都会调用 mount 方法，通常我们在这里触发应用的渲染方法
 */
export async function mount(props: any) {
  console.log('[vue] props from main framework', props)
  props.initDefData(() => {
    return {
      appId: '5',
      menuidentify: '/memberight/',
    }
  })
  render(props)
}

/**
 * 应用每次 切出/卸载 会调用的方法，通常在这里我们会卸载微应用的应用实例
 */
export async function unmount(props: any) {
  console.log('[vue] unmount')
  if (app) {
    app.unmount()
    app = null
  }
}
