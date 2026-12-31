import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import 'normalize.css/normalize.css'
import 'element-plus/dist/index.css'
import App from './App.vue'
import router from './router'
import store from './store'
import _ from 'lodash'
import inputDirective from '@/utils/directive/input/install'

import SvgIcon from '@/icons/index'
import '@/permission.ts'
import './track.ts'
import './utils/mp-layout'

import '@/styles/common.scss'
import '@/styles/redefine.scss'

import checkPermission from '@/utils/permission'
import qyPermisstion from '@/utils/permission_config'

const app = createApp(App)
app.config.globalProperties.checkPermission = checkPermission
app.config.globalProperties.qyPermisstion = qyPermisstion
app.use(SvgIcon)
app.use(inputDirective)
app
  .use(ElementPlus, {
    locale: zhCn,
    size: 'default',
  })
  .use(store)
  .use(router)
  .mount('#app')
