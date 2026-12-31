/*
 * @Author: phil
 * @Date: 2025-05-09 16:46:04
 */
// /*
//  * @Author: phil
//  * @Date: 2025-05-09 16:46:04
//  */
import { LayComponentPlugin, setRouter } from 'phil.menu/index'
import router from '@/router'

import { App } from 'vue'

// console.log('LayComponentPlugin', LayComponentPlugin)

interface menuO {
  appId: string | any
  siteId: number | any
  groupId: number
  subGroupId: number
  mallId: number
  shopId: number
}

const menu_data: menuO = {
  appId: '5', // 商场层：5, 运营层4, 集团层15
  siteId: '', // 站点siteId
  groupId: 0, // 集团Id
  subGroupId: 0,
  mallId: 0,
  shopId: 0,
}

router.beforeEach((to, from, next) => {
  setTimeout(async () => {
    const options = {
      hasToken: getToken(),
      menu_data,
      beforeEachCallback: async (to: any, from: any, next, menu_data) => {
        // 例如
        // return Promise.resolve().then(() => {
        //   console.log('menu_data', menu_data);
        // })
        // 或者
        // menu_data.appId = '';
      },
      setStoreData: ({ app, user, permission }: { app: any; user: any; permission: any }) => {
        store.dispatch('user/setRoles', user.roles)
      },
    }
    setRouter({ to, from, next, options })
  }, 100)
})

// 需配置VITE_local，为重定向地址的baseUrl
const pluginOptions = {
  appId: '5',
  envConfig: import.meta.env as any,
}

export { LayComponentPlugin, pluginOptions }

// export const setupMpMenu = (app: App) => {
//   console.log('window.LayComponentPlugin', window.LayComponentPlugin)

//   window.onload = function () {
//     if (window.LayComponentPlugin) {
//       // console.log('window.LayComponent', window.LayComponentPlugin);
//       // app.component('LayComponent', window.LayComponentPlugin);
//       app.use(window.LayComponentPlugin, {
//         // process变量
//         // mpVersion: '1.0.53',
//         // envConfig: process.env,
//         // router,
//         appId: '4',
//         menu_data: {},
//         // constantRoutes
//       })
//     }
//   }
// }
