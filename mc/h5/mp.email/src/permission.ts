import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'

NProgress.configure({ showSpinner: false })

/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 15
 * 商场  AppID: 5
 */
interface menuO {
  AppID: string
  SiteID: number
  GroupID: number
  SubGroupID: number
  MallID: number
  ShopID: number
}

const menu_data: menuO = {
  AppID: '5',
  SiteID: 0,
  GroupID: 0,
  SubGroupID: 0,
  MallID: 0,
  ShopID: 0,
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
  document.title = `${to.meta.title || ''} - 互动商场管理系统`
  const hasToken = getToken()

  // 层级类型
  const mgroupID = Number(to.query.mgroupID)
  const mallId = Number(to.query.mallID)

  // 默认是运营层
  let appId = '4'

  // meta 记录 商场层 mall:true, 不带mid时 跳404
  if (to.meta.mall) {
    appId = enum_appid['mallID']
    menu_data.MallID = mallId
  } else if (mgroupID) {
    appId = enum_appid['mgroupID']
    menu_data.GroupID = mgroupID
    await store.dispatch('user/resetMall')
  } else {
    await store.dispatch('user/resetMall')
  }

  menu_data.AppID = appId
  await store.dispatch('user/setAppid', appId)
  await store.dispatch('user/setMallId', mallId)

  if (hasToken) {
    if (to.path === '/login') {
      next({ path: '/' })
      NProgress.done()
    } else {
      const hasGetMenu = store.getters.menus[appId]
      // 用户name
      const name = store.getters.name
      if (hasGetMenu) {
        next()
      } else {
        try {
          if ( !window.__POWERED_BY_QIANKUN__ ) {
            // await store.dispatch('user/getMenu', {
            //   appId: menu_data.AppID,
            //   groupId: menu_data.GroupID,
            //   mallId: menu_data.MallID,
            //   siteId: menu_data.SiteID,
            // })
          } 
          
          mallId && (await store.dispatch('user/getBasic', mallId ? { MallID: mallId } : {}))

          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission')
          }

          next()
        } catch (error) {
          await store.dispatch('user/resetToken')
          ElMessage.error(error || '出现错误了')
          location.href = `${process.env.VUE_APP_LOGIN}?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
          next()
        }
      }
    }
  } else {
    location.href = `${process.env.VUE_APP_LOGIN}?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  NProgress.done()
})
