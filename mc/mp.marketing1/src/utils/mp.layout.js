/*
 * @Author: phil
 * @Date: 2025-05-08 17:14:26
 */
import { app } from '../main'
import router, { routes as constantRoutes } from '../router'
import { getToken } from '@/utils/auth'

let menu_data = {
  appId: '5',
  siteId: 0,
  groupId: 0,
  subGroupId: 0,
  mallId: 0,
  shopId: 0,
  mpEdition: 'menu',
}

// 平台枚举appid
// let enum_appid = {
//   mgroupID: "15",
//   mallID: "5",
//   operatorID: "4"
// };


router.beforeEach((to, from, next) => {
  setTimeout(async () => {
    const options = {
      hasToken: getToken(),
      menu_data,
    }
    next()
    // window.setRouterHandler({ to, from, next, options })
  }, 100)
})

window.onload = function () {
  if (window.LayComponentPlugin) {
    console.log('window.LayComponentPlugin', window.LayComponentPlugin);
    
    app.use(window.LayComponentPlugin, {
      // process变量
      envConfig: process.env,
      router,
      appId: '4',
      menu_data: {},
      constantRoutes,
      beforeEachCallback: () => {
        console.log('TODO: beforeEachCallback')
      },
    })
  }
}
