/*
 * @Author: phil
 * @Date: 2025-07-16 14:28:07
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
import mallcooEditorV3 from 'mallcoo_editor_v3'
import inputDirective from '@/utils/directive/input/install'
const app = createApp(App)

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

app.config.globalProperties.lodash = _
app.config.globalProperties.checkPermission = checkPermission
app.config.globalProperties.qyPermisstion = qyPermisstion

console.log('app start');


app.use(router)
app.use(store)
app.use(mallcooEditorV3)
app.use(inputDirective)
app.use(ElementPlus, {
  locale: zhCn,
})

app.mount('#assistant-app')
;(window as any).eventCenterForAssist?.addDataListener((opts: any) => {
  switch (opts.type) {
    case 'navigate': // 当基座下发跳转指令时进行跳转
      router.push(opts.data.path)
      break
    case 'userPermissionData': // 当基座下发用户权限数据时
      console.log('用户权限数据：', opts.data)
      break
  }
}, true)

window.addEventListener('message', (e) => {
  console.log('e.origin', e.origin);
  
  if (e.origin === 'https://f.mp-t.mallcoo.cn:8083') {
    window.isAssistantFrame = true // Ensure TypeScript recognizes this property
  }
})



