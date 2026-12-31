import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import { mcSession } from '@/utils/index'
import microApp from '@micro-zoe/micro-app'

NProgress.configure({ showSpinner: false })

/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 30
 * 商场  AppID: 31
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
  await store.dispatch('user/setAppid', appId)
  await store.dispatch('user/setMallId', projectId)
  if (to && to.meta) {
    store.dispatch('app/setLayout', { micro_to: to, child_to: to })
  }
  if (hasToken) {
    if (to.path === '/login') {
      next({ path: '/' })
      NProgress.done()
    } else {
      let hasGetMenu = store.getters.menus[appId]
      const mcAppID = mcSession.get('mcAppID')
      if (mcAppID != appId) {
        await store.dispatch('user/resetMall', appId)
        hasGetMenu = null
      }
      mcSession.set('mcAppID', appId)
      // 用户name
      const name = store.getters.name
      if (hasGetMenu) {
        next()
      } else {
        try {
          // await store.dispatch('user/getMenu', { ...menu_data, mallId: 0 })
          // mallId && (await store.dispatch('user/getBasic', mallId ? { MallID: mallId } : {}))
          document.addEventListener('menu-loaded', (event) => {
            const { menuList } = event.detail
            // 使用store的setMenu方法设置菜单内容
            if (menuList && menuList.length > 0) {
              store.dispatch('user/setMenu', { MenuList: menuList })
            }
          })

          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            await store.dispatch('user/getProjectList')
            // await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission')
          }

          next()
        } catch (error: any) {
          if (
            error &&
            error.code == 'ECONNABORTED' &&
            error.message == 'Request aborted' &&
            error.name == 'AxiosError'
          ) {
            NProgress.done()
            return
          }
          await store.dispatch('user/resetToken')
          ElMessage.error(error || '出现错误了')
          location.href = `${import.meta.env.VITE_APP_LOCAL}a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${import.meta.env.VITE_APP_LOCAL}a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  NProgress.done()
})

microApp.router.beforeEach((to, from, appName) => {
  // 如果是数据面板页面 增加属性 data-pagetype='dashboard'
  if (to.pathname.includes('/dashboard/Index/')) {
    window.document.documentElement.setAttribute('data-pagetype', 'dashboard')
  } else {
    window.document.documentElement.setAttribute('data-pagetype', '')
  }

  const routes = router.options.routes
  const micro_to = findRoute(routes, to.pathname)
  store.dispatch('app/setLayout', { micro_to, child_to: to })
})

function findRoute(routes: any, child_pathname: string) {
  const findItem = routes
    .flatMap((x: any) => x.children || [])
    .find((c: any) => child_pathname.includes('a/console/' + c.meta.name + '/'))
  return findItem
}
