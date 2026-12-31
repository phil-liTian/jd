import { createApp } from 'vue'
import App from './App.vue'
const app = createApp(App)
import router from './router'
import store from './store'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

import VueMarkdownEditor from '@kangc/v-md-editor'
import '@kangc/v-md-editor/lib/style/base-editor.css'
import vuepressTheme from '@kangc/v-md-editor/lib/theme/vuepress.js'
import '@kangc/v-md-editor/lib/theme/style/vuepress.css'
// import creatPrismTheme from '@kangc/v-md-editor/lib/theme/prism.js'
import Prism from 'prismjs'
import 'prismjs/components/prism-json'
import createMermaidPlugin from '@kangc/v-md-editor/lib/plugins/mermaid/cdn.js'
import '@kangc/v-md-editor/lib/plugins/mermaid/mermaid.css'

VueMarkdownEditor.use(vuepressTheme, { Prism })
VueMarkdownEditor.use(createMermaidPlugin())

import '@/permission.ts'
import checkPermission from '@/utils/permission'
import './utils/mp-layout'

import dayjs from 'dayjs'
dayjs.locale('zh-cn')
app.config.globalProperties.$dayjs = dayjs
app.provide('$dayjs', dayjs)

import _ from 'lodash'
import VueDraggable from 'vuedraggable'

app.config.globalProperties.lodash = _
app.config.globalProperties.checkPermission = checkPermission
app.component('draggable', VueDraggable)

app.use(router)
app.use(store)
app.use(ElementPlus, {
  locale: zhCn,
})
app.use(VueMarkdownEditor)
window.addEventListener(
  'dblclick',
  function (event) {
    event.preventDefault()
  },
  { passive: false }
)
app.mount('#app')
