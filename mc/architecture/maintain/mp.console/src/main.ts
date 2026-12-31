import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import '@/styles/element/index.css'
import App from './App.vue'
import router from './router'
import store from './store'

import SvgIcon from '@/icons/index'
import '@/permission.ts'

import '@/styles/reset.scss'
import '@/styles/common.scss'
import '@/styles/redefine.scss'
import '@/styles/child-app-hook/index.scss'

import checkPermission from '@/utils/permission'
import CKEditor from '@ckeditor/ckeditor5-vue'

// microApp
import microApp from '@micro-zoe/micro-app'
microApp.start({
  // 预加载
  preFetchApps: [
    { name: 'assistant', url: process.env.VUE_APP_ASSISTANT_URL as string },
    { name: 'photobonus', url: process.env.VUE_APP_PHOTOBONUS_URL as string },
    { name: 'ocrassist', url: process.env.VUE_APP_OCRASSIST_URL as string },
    { name: 'gift', url: process.env.VUE_APP_GIFT_URL as string },
    { name: 'community', url: process.env.VUE_APP_COMMUNITY_URL as string },
    { name: 'userriskcontrol', url: process.env.VUE_APP_CONTROL_URL as string },
  ],
  plugins: {
    modules: {
      // 支持开发环境和生产环境调试vite应用
      photobonus: [
        {
          loader(code) {
            const _host = new URL(location.href).searchParams.get('_host')
            if (process.env.NODE_ENV === 'development' || _host) {
              code = code.replace(/(from|import)(\s*['"])(\/a\/photobonus\/)/g, (all) => {
                return all.replace('/a/photobonus/', `${_host || 'https://f.mp-t.mallcoo.cn:8080'}/a/photobonus/`)
              })
            }
            return code
          },
        },
      ],
      ocrassist: [
        {
          loader(code) {
            const _host = new URL(location.href).searchParams.get('_host')
            if (process.env.NODE_ENV === 'development' || _host) {
              code = code.replace(/(from|import)(\s*['"])(\/a\/ocrassist\/)/g, (all) => {
                return all.replace('/a/ocrassist/', `${_host || 'https://f.mp-t.mallcoo.cn:8080'}/a/ocrassist/`)
              })
            }
            return code
          },
        },
      ],
    },
  },
})

const app = createApp(App)
app.config.globalProperties.checkPermission = checkPermission

app.use(SvgIcon)
app
  .use(ElementPlus, {
    locale: zhCn,
  })
  .use(CKEditor)
  .use(store)
  .use(router)
  .mount('#app')
