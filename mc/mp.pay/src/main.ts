import { createApp } from 'vue'
import { renderWithQiankun } from 'vite-plugin-jd-qiankun'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import 'normalize.css/normalize.css'
import 'element-plus/dist/index.css'
import App from './App.vue'
import router, { routes } from './router'
import store from './store'

import SvgIcon from '@/icons/index'
// import '@/permission.ts'

import '@/styles/common.scss'
import '@/styles/redefine.scss'

import checkPermission from '@/utils/permission'

const app = createApp(App)
app.config.globalProperties.checkPermission = checkPermission

app.use(SvgIcon)
app
  .use(ElementPlus, {
    locale: zhCn,
  })
  .use(store)
  .use(router)
  .mount('#app')

function render(props = {}) {
  const { sendEvent = () => {} } = props
  sendEvent(routes)
}

const mount = (props: any) => {
  props.initDefData(() => {
    return {
      appId: '5',
      menuidentify: '/pay/',
    }
  })
  render(props)
}

renderWithQiankun({
  mount,
  unmount() {},
  update() {},
  bootstrap() {},
})
