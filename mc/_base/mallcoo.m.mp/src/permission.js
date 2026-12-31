import router from "./router"
import store from "./store"
import { Message } from "element-ui"
import NProgress from "nprogress" // progress bar
import "nprogress/nprogress.css" // progress bar style
import { getToken } from "@/utils/auth" // get token from cookie

NProgress.configure({ showSpinner: false }) // NProgress Configuration

// {
//   "AppID": 5,
//   "SiteID": 0,
//   "GroupID": 0,
//   "SubGroupID": 0,
//   "MallID": 11482,
//   "ShopID": 0,
// }
/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 15
 * 商场  AppID: 5
 * 商户  AppID: _
 */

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
  mgroupID: "15",
  mallID: "5",
  operatorID: "4",
}

// URL 部分 mgroupID mallID shopID
router.beforeEach(async (to, from, next) => {
  // start progress bar
  NProgress.start()
  let title = `${to.meta.title || ""}`
  // 移动端
  if (to.meta.auth === false) {
    document.title = title
    next()
    return
  }

  document.title = `${title}`
  // determine whether the user has logged in
  const hasToken = getToken()
  // 层级类型
  // const mgroupID = to.query.mgroupID
  // const mallID = to.query.mallID

  // 默认运营层
  let appId = "4"
  // meta 记录 商场层 mall:true, 不带mid时 跳404
  // if (to.meta.mall) {
  //   if (!mallID) {
  //     next({ path: '/a/fun/404' })
  //     return
  //   }
  //   appId = enum_appid['mallID']
  //   menu_data.MallID = mallID
  // } else if (mgroupID) {
  //   appId = enum_appid['mgroupID']
  //   menu_data.GroupID = mgroupID
  //   await store.dispatch('user/resetMall')
  // } else {
  //   await store.dispatch('user/resetMall')
  // }

  menu_data.AppID = appId
  await store.dispatch("user/setAppid", appId)

  // next()
  // return
  if (hasToken) {
    if (to.path === "/login") {
      // if is logged in, redirect to the home page
      next({ path: "/" })
      NProgress.done()
    } else {
      // const hasGetMenu = store.getters.menus[appId]
      // // 用户name
      // const name = store.getters.name
      next()
      // if (hasGetMenu) {
      //   next()
      // } else {
      //   try {
      //     // get user info
      //     const { MenuList } = await store.dispatch('user/getMenu', menu_data)

      //     // todo  接口得拆  用户（仅一次）|商场 两个
      //     await store.dispatch('user/getBasic', mallID ? { MallID: mallID } : {})
      //     // 获取环境
      //     if (!name) {
      //       await store.dispatch('settings/changeEnv', location.host)
      //       await store.dispatch('user/getPermission')
      //     }

      //     next()
      //     return
      //     // generate accessible routes map based on roles
      //     const accessRoutes = await store.dispatch('permission/generateRoutes', menus)

      //     // dynamically add accessible routes
      //     router.addRoutes(accessRoutes)

      //     // hack method to ensure that addRoutes is complete
      //     // set the replace: true, so the navigation will not leave a history record
      //     next({ ...to, replace: true })
      //   } catch (error) {
      //     // remove token and go to login page to re-login
      //     await store.dispatch('user/resetToken')
      //     Message.error(error || 'Has Error')
      //     location.href = `${process.env.VUE_APP_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
      //     NProgress.done()
      //   }
      // }
    }
  } else {
    location.href = `${process.env.VUE_APP_M2_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  // finish progress bar
  NProgress.done()
})
