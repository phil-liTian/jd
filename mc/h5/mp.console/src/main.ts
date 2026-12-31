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
    { name: 'org', url: process.env.VUE_APP_ORG_URL as string },
    { name: 'coupon', url: process.env.VUE_APP_COUPON_URL as string },
    { name: 'couponcodeexport', url: process.env.VUE_APP_COUPONCODEEXPORT_URL as string },
    { name: 'mdocs', url: process.env.VUE_APP_MDOCS_URL as string },
    { name: 'export', url: process.env.VUE_APP_EXPORT_URL as string },
    { name: 'open', url: process.env.VUE_APP_OPEN_URL as string },
    { name: 'crm', url: process.env.VUE_APP_CRM_URL as string },
    { name: 'crmrisk', url: process.env.VUE_APP_CRMRISK_URL as string },
    { name: 'memberight', url: process.env.VUE_APP_MEMBERIGHT_URL as string },
    { name: 'gift', url: process.env.VUE_APP_GIFT_URL as string },
    { name: 'smscenter', url: process.env.VUE_APP_SMSCENTER_URL as string },
    { name: 'ims', url: process.env.VUE_APP_IMS_URL as string },
    { name: 'skynet', url: process.env.VUE_APP_SKYNET_URL as string },
    { name: 'dashboard', url: process.env.VUE_APP_DASHBOARD_URL as string },
    { name: 'analysis', url: process.env.VUE_APP_ANALYSIS_URL as string },
    { name: 'bim', url: process.env.VUE_APP_BIM_URL as string },
    { name: 'msg', url: process.env.VUE_APP_MSG_URL as string },
    { name: 'crmgrowth', url: process.env.VUE_APP_CRMGROWTH_URL as string },
    { name: 'park', url: process.env.VUE_APP_PARK_URL as string },
    { name: 'opapp', url: process.env.VUE_APP_OPAPP_URL as string },
    { name: 'email', url: process.env.VUE_APP_EMAIL_URL as string },
  ],
  plugins: {
    modules: {
      // 支持开发环境和生产环境调试vite应用
      ims: [
        {
          loader(code) {
            const _host = new URL(location.href).searchParams.get('_host')
            if (process.env.NODE_ENV === 'development' || _host) {
              code = code.replace(/(from|import)(\s*['"])(\/a\/microapp\/ims\/)/g, (all) => {
                return all.replace('/a/microapp/ims/', `${_host || 'https://f.mp-midend-t.mallcoo.net:8001'}/a/microapp/ims/`)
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
