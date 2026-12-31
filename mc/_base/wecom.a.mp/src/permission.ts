import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import checkPermission from '@/utils/permission'
import config from '@/utils/config'

NProgress.configure({ showSpinner: false })
interface menuO {
  appId: any
  siteId: number
  groupId: number
  subGroupId: number
  mallId: number
  cbId: number
  shopId: number
}

const menu_data: menuO = {
  appId: '5', // 项目层：5, 运营层4, 集团层15, 品牌120
  siteId: 0, // 101
  groupId: 0, // 集团Id
  subGroupId: 0,
  mallId: 0,
  cbId: 0, // 品牌Id,
  shopId: 0,
}

router.beforeEach(async (to, from, next) => {
  NProgress.start()
  document.title = `${to.meta.title || ''} - 互动项目管理系统`
  const hasToken = getToken()

  let tempmallid = to.query.mallID || to.query.mallID || to.query.mallid || to.query.mallId
  const permission: any = to.meta.permission
  if (to.query.cbId) {
    tempmallid = process.env.VUE_APP_BRAND_MALL
  } 
  const mallId = Number(tempmallid)
  if (!to.query.cbId) {
    menu_data.mallId = mallId
  }

  menu_data.groupId = to.query.mgroupID ? Number(to.query.mgroupID) : 0

  if (to.meta.appId) {
    menu_data.appId = to.meta.appId
  }

  // 品牌
  if (to.query.cbId) {
    menu_data.appId = 120
    menu_data.cbId = Number(to.query.cbId)
  }

  await store.dispatch('user/setMallId', mallId)

  if (hasToken) {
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
            await store.dispatch('user/getPermission')
          }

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
        } catch (error) {
          await store.dispatch('user/resetToken')
          ElMessage.error(error || '出现错误了')
          location.href = `${config.loginUrl}/login?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${config.loginUrl}/login?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  NProgress.done()
})
