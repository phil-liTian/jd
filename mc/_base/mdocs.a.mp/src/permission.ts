import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import config from '@/utils/config'
import checkPermission from '@/utils/permission'
NProgress.configure({ showSpinner: false })
/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 15
 * 项目  AppID: 5
 */
interface menuO {
  appId: string | any
  siteId: number
  groupId: number
  subGroupId: number
  mallId: number
  shopId: number
}

const menu_data: menuO = {
  appId: '4', // 项目层：5, 运营层4
  siteId: 0, // 101
  groupId: 0, // 集团层
  subGroupId: 0,
  mallId: 0,
  shopId: 0,
}

const setTitle = (to: any) => {
  const { titleOption, titleProp, title } = to.meta
  if (titleOption && titleProp) {
    to.meta.title = titleOption[to.query[titleProp]] || title
  }
}

router.afterEach(() => {
  NProgress.done()
})

// URL 部分 mgroupID mallID
router.beforeEach(async (to: any, from: any, next: any) => {
  NProgress.start()
  setTitle(to)
  document.title = `${to.meta.title || ''} - 互动项目管理系统`
  const hasToken = getToken()

  const tempmallid = to.query.mallID || to.query.mallID || to.query.mallid || to.query.mallId || to.query.projectId
  const permisstion: any = to.meta.permission
  const mallId = Number(tempmallid)
  const groupId = to.query.mgroupID || to.query.groupId

  menu_data.mallId = mallId
  await store.dispatch('user/setMallId', mallId)
  menu_data.groupId = groupId ? Number(groupId) : 0

  if (to.meta.appId) {
    menu_data.appId = to.meta.appId
  }

  if (to.meta.isUnLogin) {
    next()
  } else if (hasToken) {
    if (to.path === '/login') {
      next({ path: '/' })
      NProgress.done()
    } else {
      const hasGetMenu = store.getters.menus.length
      const menu_data_s = store.getters.menu_data_s
      // 用户name
      const name = store.getters.name
      if (hasGetMenu && menu_data_s.appId == menu_data.appId) {
        next()
      } else {
        try {
          await store.dispatch('user/getMenu', menu_data)
          mallId && (await store.dispatch('user/getBasic', mallId ? { MallID: mallId } : {}))

          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            // await store.dispatch('user/getMemberPools', { groupId: menu_data.groupId })
            await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission')
          }

          if (permisstion) {
            if (permisstion.some((item: any) => checkPermission(item))) {
              next()
            } else {
              ElMessage.error('无访问权限')
              next(false)
            }
          } else {
            next()
          }
        } catch (error) {
          await store.dispatch('user/resetToken')
          ElMessage.error(error || '出现错误了')
          location.href = `${config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
  }
})
