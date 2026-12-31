import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { createHead } from '@unhead/vue'
import { router } from './router'

import '@/assets/css/index.scss'

import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
import ElementPlus from 'element-plus'

import App from './App.vue'

const app = createApp(App)
const head = createHead()

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

// 全局消息默认5s
app.use(ElementPlus, {
  message: {
    duration: 5000
  }
})

app.use(createPinia())
app.use(router)
app.use(head)

app.mount('#app')
