import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import m_config from '@/utils/config'

NProgress.configure({ showSpinner: false })

/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 15
 * 商场  AppID: 5
 */
interface menuO {
  appId: any
  siteId: any
  groupId: any
  subgroupId: any
  mallId: any
  shopId: any
}
let menu_data: menuO = {
  appId: 5,
  siteId: 0,
  groupId: 0,
  subgroupId: 0,
  mallId: 0,
  shopId: 0,
}

// 平台枚举appid
let enum_appid = {
  mgroupID: '15',
  mallID: '5',
  operatorID: '4',
}

// URL 部分 mgroupID mallID
router.beforeEach(async (to, from, next) => {
  if (to.path.includes('/Doc/')) {
    next()
    return
  }
  // 后台编辑判断登录
  if (!to.path.includes('docs/Oper') && !to.path.includes('docs/Support')) {
    next()
    return
  }

  const baseUrl = '/a/mdocs'
  if ( to.path.startsWith(baseUrl) && (window as any).__POWERED_BY_QIANKUN__ ) {
    next( { path: to.path.replace(baseUrl, '/a/basic/mdocs'), query: to.query } )
    return
  }

  NProgress.start()
  document.title = `${to.meta.title || ''} - 互动商场管理系统`
  const hasToken = getToken()

  // 层级类型
  const mgroupID = to.query.mgroupID
  const mallId = to.query.mallID

  // 默认是运营层
  let appId = '4'

  // meta 记录 商场层 mall:true, 不带mid时 跳404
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
      const hasGetMenu = store.getters.menus[appId]
      // 用户name
      const name = store.getters.name
      if (hasGetMenu) {
        next()
      } else {
        try {
          await store.dispatch('user/getMenu', menu_data)
          mallId && (await store.dispatch('user/getBasic', mallId ? { MallID: mallId } : {}))

          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission')
          }

          next()
        } catch (error) {
          await store.dispatch('user/resetToken')
          ElMessage.error!(error || '出现错误了')
          location.href = `${m_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${m_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  NProgress.done()
})
