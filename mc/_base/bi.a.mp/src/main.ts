import { createApp } from 'vue'
import { createPinia } from 'pinia'

import App from './App.vue'
const app = createApp(App)
import router from './router'

import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'

import * as ElementPlusIconsVue from '@element-plus/icons-vue'
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

// dayjs
import dayjs from 'dayjs'
import 'dayjs/locale/zh-cn'
// 扩展插件
import weekday from 'dayjs/plugin/weekday'
import 'dayjs/locale/zh-cn'
dayjs.extend(weekday)
import isSameOrBefore from 'dayjs/plugin/isSameOrBefore'
import isSameOrAfter from 'dayjs/plugin/isSameOrAfter'
dayjs.locale('zh-cn')
dayjs.extend(isSameOrBefore)
dayjs.extend(isSameOrAfter)
app.provide('dayjs', dayjs)

import VXETable from 'vxe-table'
import 'vxe-table/lib/style.css'
function useTable(app) {
  app.use(VXETable)
}

// 将自动注册所有组件为全局组件
import VueGridLayout from 'vue-grid-layout'

app.use(createPinia())
app.use(router)
app.use(useTable)
app.use(VueGridLayout)
app.use(ElementPlus, { locale: zhCn, size: 'default', zIndex: 3000 })

app.mount('#app')

import '@/permission.ts'
