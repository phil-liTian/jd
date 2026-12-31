import { createApp } from 'vue'
import { createPinia } from 'pinia'
import '@/permission.ts'
import checkPermission from '@/utils/permission'
import router from '@/router'
import App from './App.vue'
import NutUI from '@nutui/nutui'
import { QuillEditor } from '@vueup/vue-quill'
import '@vueup/vue-quill/dist/vue-quill.snow.css'
import '@nutui/nutui/dist/style.css'
import 'vant/lib/index.css'

import KBoneUI from 'kbone-ui/wx-components'
KBoneUI.register()

// 创建vue实例
const app = createApp(App)
app.component('QuillEditor', QuillEditor)
app.use(createPinia())
app.use(NutUI)
app.use(router)
app.mount('#app') // 挂载实例

app.config.globalProperties.checkPermission = checkPermission
