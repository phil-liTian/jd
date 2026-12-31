import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import '@/permission.ts'
import './track.ts'
import '@/styles/common.scss'
import '@/styles/redefine.scss'
import './utils/mp-layout'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import checkPermission from '@/utils/permission'

const app = createApp(App)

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
app.mount('#app')
