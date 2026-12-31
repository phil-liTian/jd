import { createApp } from 'vue'
import { createPinia } from 'pinia'
import fastclick from 'fastclick'

import App from './App.vue'
import router from './router'
const app = createApp(App)


// 权限
import '@/permission'

// 页面埋点
import '@/track'

// dayjs
import dayjs from 'dayjs'
import 'dayjs/locale/zh-cn'

// 日历扩展插件
import isSameOrBefore from 'dayjs/plugin/isSameOrBefore'
import isSameOrAfter from 'dayjs/plugin/isSameOrAfter'
dayjs.locale('zh-cn')
dayjs.extend(isSameOrBefore)
dayjs.extend(isSameOrAfter)

// element-plus
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}
import '@/assets/style/index.scss'
import '@/assets/iconfont/iconfont.css'

// 权限
import checkPermission from '@/utils/permission'
import checkPermissionXK from '@/utils/permission_xk'
import permisstion from '@/utils/permission_config'

// 工具函数
import commonJS from '@/scripts/common'

// 自定义指令
import focusDirective from '@/utils/directives/focus'
import inputDirective from '@/utils/directives/input/install'
import dragPreventClickDirective from '@/utils/directives/dragPreventClick'

// 代码高亮
import 'highlight.js/styles/a11y-light.css'
import hljs from 'highlight.js/lib/core'
import json from 'highlight.js/lib/languages/json'
import hljsVuePlugin from '@highlightjs/vue-plugin'
hljs.registerLanguage('json', json)

// 全局变量
app.config.globalProperties.$dayjs = dayjs
app.config.globalProperties.checkPermission = checkPermission
app.config.globalProperties.checkPermissionXK = checkPermissionXK
app.config.globalProperties.pagePermisstion = permisstion
app.config.globalProperties.$commonJS = commonJS

// 注册全局指令
app.directive('focus', focusDirective)
app.directive('drag-prevent-click', dragPreventClickDirective)

// router、store
app.use(createPinia())
app.use(router)
app.use(inputDirective)
app.use(hljsVuePlugin)
app.use(ElementPlus, { locale: zhCn, size: 'default', zIndex: 3000 })

app.mount('#app')

// fastclick（处理移动端需要点击2次才能跳转问题）
if ('addEventListener' in document) {
  document.addEventListener(
    'DOMContentLoaded',
    function () {
      fastclick.FastClick.attach(document.body)
    },
    false
  )
  document.body.addEventListener('touchstart', function () {})
}
