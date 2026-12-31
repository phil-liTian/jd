import Vue from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'
import { getUserInfo, getMenu } from '@/api/api'
import Router from 'vue-router'
import BI_config from '@/utils/config'
const routerPush = Router.prototype.push
Router.prototype.push = function push(location) {
  return routerPush.call(this, location).catch(error => error)
}

import ElementUI from 'element-ui'
import 'element-ui/lib/theme-chalk/index.css'
Vue.use(ElementUI)
import './assets/icon/iconfont.css'

import './track'

import elTableInfiniteScroll from 'el-table-infinite-scroll'
Vue.config.productionTip = false

Vue.prototype.globalClick = callback => {
  document.addEventListener('click', callback)
}

Vue.use(elTableInfiniteScroll)
/**
 * 元数据展示格式
 */
Vue.prototype.metaDataDisplayType = {
  INTEGER: '取整',
  TWO_DECIMAL: '两位小数(有值显示无值不显示)',
  TWO_DECIMAL_STRICT: '两位小数',
  PERCENTAGE: '百分比',
}

import commonJs from '@/script/common.js'
Vue.prototype.$commJs = commonJs

import VueClipboard from 'vue-clipboard2'
Vue.use(VueClipboard)

// 高亮
import hljs from 'highlight.js'
import 'highlight.js/styles/atom-one-dark.css'
Vue.directive('highlight', function(el) {
  let blocks = el.querySelectorAll('pre code')
  blocks.forEach(block => {
    hljs.highlightBlock(block)
  })
})

Vue.prototype.Event = new Vue()

import config from '@/utils/config'
Vue.prototype.$TenantMode = config.tenantMode
Vue.prototype.$EnvIsMallcoo = config.tenantMode == 'Mallcoo'
const getmenus = async () => {
  let res = await getMenu()
  let menus = res.data.map(x => {
    let icon = ''
    switch (x.title) {
      case '项目管理':
        icon = 'iconxiangmuguanli'
        break
      case '权限管理':
        icon = 'iconquanxian'
        break
      case '用户管理':
        icon = 'iconquanxian'
        break
      case '下载中心':
        icon = 'icondownload-fill'
        break
      case '预警管理':
        icon = 'iconyujing'
        break
      case '埋点管理':
        icon = 'iconmaidian'
        break
      case '日志管理':
        icon = 'iconguanli'
        break
      case '元数据管理':
        icon = 'iconyuanshuju'
        break
      case '模板管理':
        icon = 'iconmobanguanli'
        break
      case '数据源管理':
        icon = 'iconapidata'
        break
    }
    x.icon = icon
    x.children.forEach(item => {
      let index =
        (item.href.includes('/v2') && item.href.indexOf('/v2')) ||
        (item.href.includes('.com') && item.href.indexOf('.com/') + 4) ||
        (item.href.includes('.cn') && item.href.indexOf('.cn/') + 3)
      item.href = item.href.substring(index)
    })
    return x
  })
  store.commit('setMenus', menus)
  return menus
}

const start = async () => {
  let menus = []
  if (!store.state.userInfo.id) {
    const res = await getUserInfo()
    store.commit('setUserInfo', res.data.user)
    menus = await getmenus()
  }
  router.beforeEach((to, from, next) => {
    if (to.fullPath == `${BI_config.manageProxy}` || to.fullPath == `${BI_config.manageProxy}/`) {
      let firsturl = menus[0].children[0].href
      next({
        path: firsturl,
      })
    } else if (to.matched.length == 0) {
      next({
        path: `${BI_config.manageProxy}/404`,
      })
    } else {
      if (to.meta.points) {
        let projectID = to.params.projectID
        let userInfo = store.state.userInfo
        if (projectID && !userInfo.isSuperAdmin) {
          if (projectID == 1) {
            next({
              path: `${BI_config.manageProxy}/404`,
            })
            return
          }
          if (!userInfo.projectIDs.some(x => x == -1 || x == projectID)) {
            next({
              path: `${BI_config.manageProxy}/404`,
            })
            return
          }
        }
        if (commonJs._point(to.meta.points)) {
          next()
        } else {
          next({
            path: `${BI_config.manageProxy}/404`,
          })
        }
      } else {
        next()
      }
    }
  })
  // new Vue({
  //   router,
  //   store,
  //   render: h => h(App),
  // }).$mount('#app')
}

start()

// 基座初始化
let app = null

function dataListener(opts) {
  switch (opts.type) {
    case 'navigate': // 当基座下发跳转指令时进行跳转
      router.push(opts.data.path)
      break
  }
}
window.mount = () => {
  app = new Vue({
    router,
    store,
    render: h => h(App),
  }).$mount('#app')

  window.microApp?.addDataListener(dataListener, true)
}
window.unmount = () => {
  app.$destroy()
  app.$el.innerHTML = ''
  app = null
  window.microApp?.removeDataListener(dataListener)
}

// 如果不在微前端环境，则直接执行mount渲染
if (!window.__MICRO_APP_ENVIRONMENT__) {
  window.mount()
}
