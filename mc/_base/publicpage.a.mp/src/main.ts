import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'

import VueMarkdownEditor from '@kangc/v-md-editor'
import '@kangc/v-md-editor/lib/style/base-editor.css'
import vuepressTheme from '@kangc/v-md-editor/lib/theme/vuepress.js'
import '@kangc/v-md-editor/lib/theme/style/vuepress.css'
import Prism from 'prismjs'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'

VueMarkdownEditor.use(vuepressTheme, { Prism })

import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import 'element-plus/dist/index.css'

import 'normalize.css/normalize.css'
import '@/styles/index.scss'
import '@/styles/customele.scss'

import './permission'
import SvgIcon from '@/icons/index'

const app = createApp(App)
app.use(SvgIcon).use(VueMarkdownEditor)
app.use(ElementPlus, {
  size: 'small',
  zIndex: 1000,
  locale: zhCn,
})

app.use(store).use(router).mount('#app')
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}
