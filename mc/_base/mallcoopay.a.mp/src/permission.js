import router from './router'
import store from './store'
import { Message } from 'element-ui'
// import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import config from '@/utils/config'
import Vue from 'vue'
let propOptions = {
  baseUrl: `${config.mpBase}/`,
  menuApi: '', //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: `${config.mpBase}/a/passport/LoginOut`,
  passwordUrl: `${config.mpBase}/a/pmsn`,
  handleUrl: `${config.mpBase}/a/publicpage/service`,
  imgPath: config.pic,
  authConfigApi: `${config.mpBase}/api/pmsn/frame/authConfig/current`,
}
import LayComponent from 'mp.layout/index'
// NProgress.configure({ showSpinner: false })
/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 15
 * 项目  AppID: 5
 * 商户  AppID: _
 */
Vue.use(LayComponent, {
  router,
  propOptions,
  menu_data: {
    appId: 4,
    siteId: 0,
    subGroupId: 0,
    mallId: 0,
    shopId: 0,
  },
  beforeEachCallback: async (menu_data, { to, from, next, menuList }) => {
    menu_data = await routerBeforeEach(to, from, next, menuList)
    return menu_data
  },
})
let menu_data = {
  AppID: null,
  SiteID: 0,
  GroupID: 0,
  SubGroupID: 0,
  MallID: 0,
  ShopID: 0,
}

// 平台枚举appid
let enum_appid = {
  mgroupID: '15',
  mallID: '5',
  operatorID: '4',
}
async function routerBeforeEach(to, from, next, menuList) {
  document.title = `${to.meta.title || ''} - 互动项目管理系统`
  // determine whether the user has logged in
  const hasToken = getToken()
  // 层级类型

  const mgroupID = to.query.mgroupID
  const mallID = to.query.mallID

  // 默认运营层
  let appId = '5'

  // meta 记录 项目层 mall:true, 不带mid时 跳404
  debugger
  if (to.meta.mall) {
    if (!mallID) {
      next({ path: '/404' })
      return
    }
    appId = enum_appid['mallID']
    menu_data.MallID = mallID
    // } else if (mgroupID) {
    //   appId = enum_appid['mgroupID']
    //   menu_data.GroupID = mgroupID
    //   await store.dispatch('user/resetMall')
  } else {
    await store.dispatch('user/resetMall')
  }

  menu_data.AppID = appId
  await store.dispatch('user/setAppid', appId)
  await store.dispatch('user/setMallId', mallID)
  await store.dispatch('user/setGroupID', 6)

  // next()
  // return
  if (hasToken) {
    if (to.path === '/login') {
      // if is logged in, redirect to the home page
      next({ path: '/' })
      // NProgress.done()
    } else {
      // 用户name
      const name = store.getters.name
      if (name) {
        // next()
      } else {
        try {
          // todo  接口得拆  用户（仅一次）|项目 两个
          await store.dispatch('user/getBasic', mallID ? { MallID: mallID } : {})

          // 获取环境
          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission')
          }

          // next()
          // return
        } catch (error) {
          await store.dispatch('user/resetToken')
          Message.error(error || 'Has Error')
          location.href = `${config.mpBase}/a/passport/mclogin?callbackUrl=${encodeURIComponent(location.href)}`
          // NProgress.done()
        }
      }
    }
  } else {
    location.href = `${config.mpBase}/a/passport/mclogin?callbackUrl=${encodeURIComponent(location.href)}`
  }
  menu_data = {
    appId: menu_data.AppID,
    siteId: menu_data.SiteID,
    mallId: menu_data.MallID,
    groupId: menu_data.GroupID,
    version: menu_data.Version,
  }
  return menu_data
}
// URL 部分 mgroupID mallID shopID
// router.beforeEach(async (to, from, next) => {
//   // start progress bar
//   // NProgress.start()
// })