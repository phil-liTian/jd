import router from './router'
import store from './store'
import { Message } from 'element-ui'
import NProgress from 'nprogress' // progress bar
import 'nprogress/nprogress.css' // progress bar style

import { getToken } from '@/utils/auth' // get token from cookie
import mp_menu from '@/utils/mp_menu'
import config from '@/utils/config'
// import { checkMenu } from '@/utils/checkmenu'

NProgress.configure({
  showSpinner: false,
}) // NProgress Configuration

const menu_data = {
  SiteID: 57,
  AppID: 7,
  GroupID: 0,
  MallID: 0,
}

const appId = menu_data.AppID

// URL 部分 mgroupID mallID shopID
router.beforeEach(async (to, from, next) => {
  // start progress bar
  NProgress.start()
  const { appID: urlAppId, mgroupID } = to.query
  const rightTitle = ['4', '15'].includes(urlAppId) ? '互动项目系统' : '后台用户管理系统'

  document.title = `${to.meta.title || ''} -` + rightTitle

  // determine whether the user has logged in
  const hasToken = getToken()

  await store.dispatch('user/setAppid', urlAppId || appId)
  await store.dispatch('user/setGroupId', mgroupID)

  if (hasToken) {
    if (to.path === '/login') {
      // if is logged in, redirect to the home page
      next({
        path: '/',
      })
      NProgress.done()
    } else {
      let MenuList = []
      const hasGetMenu = store.getters.menus[appId] || []

      // 用户name
      const name = store.getters.name

      // get user info
      if (!name) {
        await store.dispatch('user/getCurrentUser', {})
      }

      // 组织架构页面
      const item = mp_menu.find((item) => {
        return to.path.includes(item.path)
      })
      if (item) {
        menu_data.AppID = item.appId
        menu_data.SiteID = item.siteId
      }

      if (urlAppId === '15') {
        // 集团层
        menu_data.AppID = urlAppId
        menu_data.GroupID = mgroupID
      }
      if (urlAppId === '8') {
        menu_data.AppID = urlAppId
        menu_data.GroupID = mgroupID
        menu_data.SiteID = 74
      }

      try {
        // if (!hasGetMenu.length) {
        //   const res = await store.dispatch('user/getMenu', menu_data)
        //   MenuList = res.MenuList || []
        // } else {
        //   MenuList = hasGetMenu
        // }

        if (!name) {
          await store.dispatch('settings/changeEnv', location.host)
          await store.dispatch('user/getPermission')
        }
        // if (to.path === '/noauth/index') {
        //   next()
        // }
        // if (to.path !== '/organization/list') {
        //   if (MenuList.length) {
        //     if (checkMenu(MenuList, to.meta.PermissionName)) {
        //       next()
        //     } else {
        //       next({
        //         path: '/noauth/index',
        //       })
        //     }
        //   }
        // }
        next()
      } catch (error) {
        Message({
          message: error || 'Error',
          type: 'error',
          duration: 1 * 1000,
          onClose: () => {
            location.href = `${config.loginUrl}/login?callbackUrl=${encodeURIComponent(location.href)}`
          },
        })
        NProgress.done()
      }
    }
  } else {
    if (to.path === '/gologin/index') {
      await store.dispatch('settings/changeEnv', location.host)
      next()
    } else {
      location.href = `${config.loginUrl}/login?callbackUrl=${encodeURIComponent(location.href)}`
    }
  }
})

router.afterEach((to) => {
  window.microApp?.dispatch({
    type: 'updateRoute',
    data: {
      to,
    },
  })
  // finish progress bar
  NProgress.done()
})
