import Vue from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'

import './utils/mp-layout'

import 'normalize.css/normalize.css' // A modern alternative to CSS resets
import ElementUI from 'element-ui'
import 'element-ui/lib/theme-chalk/index.css'

// import '@/styles/index.scss' // global css

// npm包版本
// import LayComponent from 'mp.layout/index'
// import 'mp.layout/src/styles/index.scss'

// 本地自定义版本
import LayComponent from '@/components/mp-layout/index'
import '@/components/mp-layout/styles/index.scss'

import '@/styles/redefine.scss'

import EmptyArea from '@/components/empty'
import LoadingArea from '@/components/loading'
import pageHead from '@/components/pagehead'
import { checkMenu } from '@/utils/checkmenu'
import config from '@/utils/config'
let propOptions = {
  baseUrl: config.local,
  menuApi: '', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: `${config.local}a/passport/LoginOut`,
  passwordUrl: `${config.local}a/passport`,
  handleUrl: `${config.local}a/publicpage/service`,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  authConfigApi: `${config.local}api/pmsn/frame/authConfig/current`,
}
import mp_menu from '@/utils/mp_menu'
import './icons' // icon
import '@/permission' // permission control
import './track.js'

import '@/utils/permission' // permission control

import _ from 'lodash'
Vue.use(LayComponent, {
  router,
  propOptions: propOptions,
  menu_data: {
    appId: 7,
    siteId: 57,
    mallId: 0,
    subGroupId: 0,
    mallId: 0,
    shopId: 0,
  },
  beforeEachCallback(menu_data, { to, from, next, menuList }) {
    const reg = /^\/auth\/(?:index|Index)$/i
    if (reg.test(to.path)) {
      next()
      return {}
    }
    // 组织架构页面
    const item = mp_menu.find((item) => {
      return to.path.includes(item.path)
    })
    const { appID: urlAppId, mgroupID } = to.query
    if (item) {
      menu_data.appId = item.appId
      menu_data.siteId = item.siteId
    }

    if (urlAppId === '15') {
      // 集团层
      menu_data.appId = urlAppId
      menu_data.groupId = mgroupID
    }
    if (urlAppId === '8') {
      menu_data.appId = urlAppId
      menu_data.groupId = mgroupID
      menu_data.siteId = 74
    }
    if (to.path === '/noauth/index') {
      next()
    }
    if (to.path !== '/organization/list') {
      if (menuList.length) {
        if (checkMenu(to.meta.PermissionName)) {
          next()
        } else {
          next({
            path: '/noauth/index',
          })
        }
      }
    }
    return menu_data
  },
})
Vue.prototype._ = _

import elTableInfiniteScroll from 'el-table-infinite-scroll'
Vue.use(elTableInfiniteScroll)

Vue.config.productionTip = false

Vue.use(ElementUI, {
  size: 'small', // set element-ui default size
})

Vue.component('EmptyArea', EmptyArea)
Vue.component('LoadingArea', LoadingArea)
Vue.component('pageHead', pageHead)

// 滚动条
import vuescroll from 'vuescroll'
Vue.use(vuescroll, {
  ops: {
    bar: {
      background: 'rgba(0, 0, 0, 0.2)',
      onlyShowBarOnScroll: false,
    },
  }, // 在这里设置全局默认配置
  name: 'myScroll', // 在这里自定义组件名字，默认是vueScroll
})

window.vuedata = new Vue({
  router,
  store,
  render: (h) => h(App),
}).$mount('#app')
