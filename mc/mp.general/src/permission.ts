/*
 * @Author: phil
 * @Date: 2025-05-09 16:36:29
 */
import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import config from '@/utils/config'
import checkPermission from '@/utils/permission'

NProgress.configure({ showSpinner: false })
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
router.afterEach(() => {
  NProgress.done()
})

router.beforeEach(async (to, from, next) => {
  NProgress.start()
  document.title = `${to.meta.title || ''} - 互动商场管理系统`
  const hasToken = getToken()

  const tempmallid = to.query.mallID || to.query.mallID || to.query.mallid || to.query.mallId
  const permission: any = to.meta.permission
  
  const mallId = Number(tempmallid)

  menu_data.mallId = mallId
  menu_data.siteId = to.meta.siteId
  menu_data.groupId = to.query.mgroupID ? Number(to.query.mgroupID) : 0

  if (to.meta.appId) {
    menu_data.appId = to.meta.appId
  }

  await store.dispatch('user/setMallId', mallId)

  if (hasToken) {
    if (to.path === '/login') {
      next({ path: '/' })
      NProgress.done()
    } else {
      const hasGetMenu = !!store.getters.menus ? store.getters.menus[menu_data.appId] : {}
      const menu_data_s = store.getters.menu_data_s
      // 用户name
      const name = store.getters.name

      if (hasGetMenu && menu_data.appId === store.getters.appId) {
        if (permission) {
          if (permission.some((item: any) => checkPermission(item))) {
            next()
          } else {
            ElMessage.error('无访问权限')
            next(false)
          }
        } else {
          next()
        }
      } else {
        try {
          await store.dispatch('user/setAppid', menu_data.appId)
          await store.dispatch('user/getMenu', menu_data)
          mallId && (await store.dispatch('user/getBasic', mallId ? { MallID: mallId } : {}))

          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission')
          }

          if (permission) {
            console.log('permission', permission);
            
            if (permission.some((item: any) => checkPermission(item))) {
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
          location.href = `${config.local}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${config.local}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`
  }
})
