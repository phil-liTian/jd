import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import { mcSession } from '@/utils/index'
import { checkMenu } from '@/utils/checkMenu'
import config from '@/utils/config'

NProgress.configure({ showSpinner: false })

/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 15
 * 项目  AppID: 5
 */
interface menuO {
  appId: string
  siteId: number
  groupId: number
  subGroupId: number
  mallId: number
  shopId: number
}

const menu_data: menuO = {
  appId: '5',
  siteId: 0,
  groupId: 0,
  subGroupId: 0,
  mallId: 0,
  shopId: 0,
}

// 平台枚举appid
const enum_appid = {
  mgroupID: '15',
  mallID: '5',
  operatorID: '4',
}

// URL 部分 mgroupID mallID
router.beforeEach(async (to, from, next) => {
  NProgress.start()
  document.title = `${to.meta.title || ''} - 互动项目管理系统`
  const hasToken = getToken()

  // 层级类型
  const mgroupID = Number(to.query.mgroupID)
  const mallId = Number(to.query.mallID)

  // 默认是运营层
  let appId = '4'

  // meta 记录 项目层 mall:true, 不带mid时 跳404
  if (to.meta.mall) {
    appId = enum_appid['mallID']
    menu_data.mallId = mallId
  } else if (mgroupID) {
    appId = enum_appid['mgroupID']
    menu_data.groupId = mgroupID
    await store.dispatch('user/resetMall')
  } else {
    await store.dispatch('user/resetMall')
  }

  menu_data.appId = appId
  await store.dispatch('user/setAppid', appId)
  await store.dispatch('user/setMallId', mallId)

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
          // const { menuList = [] } = await store.dispatch('user/getMenu', menu_data)
          let menuList = []
          if ( !window.__POWERED_BY_QIANKUN__ ) { 
            const res = await store.dispatch('user/getMenu', menu_data)
            menuList = res.menuList
          } else {
            menuList = JSON.parse(localStorage.getItem('menuList') || '[]')
          }

          mallId && (await store.dispatch('user/getBasic', mallId ? { MallID: mallId } : {}))

          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission')
          }
          if (menuList.length) {
            if (checkMenu(to.meta.PermissionName as string)) {
              next()
            } else {
              location.href = `${config.commpageUrl}/noauth`
            }
          }

          // next()
        } catch (error) {
          await store.dispatch('user/resetToken')
          ElMessage.error(error || '出现错误了')
          location.href = `${config.mpBase}/a/passport/mclogin?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${config.mpBase}/a/passport/mclogin?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  NProgress.done()
})
