import router from './router'
import storeApp from '@/stores/app'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import { mcSession } from '@/utils/index'

NProgress.configure({ showSpinner: false })

/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 30
 * 项目  AppID: 31
 */
interface menuO {
  appId: string
  siteId: number
  groupId: number
  subgroupId: number
  mallId: number
  shopId: number
}

const menu_data: menuO = {
  appId: '30',
  siteId: 0,
  groupId: 0,
  subgroupId: 0,
  mallId: 0,
  shopId: 0,
}

// URL 部分 projectId
router.beforeEach(async (to, from, next) => {
  const appStore = storeApp()
  NProgress.start()
  document.title = `${to.meta.title || ''} - 客户数据平台`
  const hasToken = getToken()

  // 层级类型
  const projectId = Number(to.query.projectId || to.query.projectID)

  // 默认是运营层
  let appId = '30'
  // 确定是哪一层
  if (projectId) {
    appId = '31'
  }

  menu_data.appId = appId
  await appStore.setAppid(appId)
  await appStore.setMallId(projectId)
  if (to && to.meta) {
    appStore.setLayout({ micro_to: to, child_to: to })
  }
  if (hasToken) {
    if (to.path === '/login') {
      next({ path: '/' })
      NProgress.done()
    } else {
      let hasGetMenu = appStore.menus[appId]
      console.log(appStore.menus)
      const mcAppID = mcSession.get('mcAppID')
      if (mcAppID != appId) {
        await appStore.resetMall(appId)
        hasGetMenu = null
      }
      mcSession.set('mcAppID', appId)
      // 用户name
      const name = appStore.name
      if (hasGetMenu) {
        next()
      } else {
        try {
          await appStore.getMenu({ ...menu_data, mallId: 0 })

          if (!name) {
            await appStore.getUserInfo({})
            await appStore.getPermission()
          }

          next()
        } catch (error) {
          await appStore.resetToken()
          ElMessage.error(error || '出现错误了')
          location.href = `${import.meta.env.VITE_APP_LOCAL}a/passport/mclogin?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${import.meta.env.VITE_APP_LOCAL}a/passport/mclogin?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  NProgress.done()
})

// microApp.router.beforeEach((to, from, appName) => {
//   const routes = router.options.routes
//   const micro_to = findRoute(routes, to.pathname)
//   store.dispatch('app/setLayout', { micro_to, child_to: to })
// })

// function findRoute(routes: any, child_pathname: string) {
//   const findItem = routes
//     .flatMap((x: any) => x.children || [])
//     .find((c: any) => child_pathname.includes('a/console/' + c.meta.name + '/'))
//   return findItem
// }
