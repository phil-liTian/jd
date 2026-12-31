import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import { mcSession } from '@/utils/index'
import microApp from '@micro-zoe/micro-app'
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
  groupID: '15',
  mallID: '5',
  operatorID: '4',
}

// URL 部分 groupID mallID
router.beforeEach(async (to, from, next) => {
  NProgress.start()
  document.title = `${to.meta.title || ''} - 互动项目管理系统`
  const hasToken = getToken()

  // 层级类型
  const groupId = Number(to.query.groupID)
  const mallId = Number(to.query.mallID) || Number(to.query.projectID)

  // 默认是运营层
  let appId = '4'

  // meta 记录 项目层 mall:true, 不带mid时 跳404
  if (to.meta.mall) {
    appId = enum_appid['mallID']
    menu_data.mallId = mallId
  } else if (groupId) {
    appId = enum_appid['groupID']
    menu_data.groupId = groupId
    await store.dispatch('user/resetMall')
  } else {
    await store.dispatch('user/resetMall')
  }

  menu_data.appId = appId
  await store.dispatch('user/setAppId', appId)
  await store.dispatch('user/setGroupId', groupId)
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
          ElMessage.error(error || '出现错误了')
          location.href = `${config.loginUrl}/Login?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${config.loginUrl}/Login?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

// router.afterEach(() => {
//   NProgress.done()
// })
let _window:any = window
router.afterEach((to) => {
  NProgress.done()
  _window.microApp?.dispatch({
    type: 'updateRoute',
    data: {
      to,
    },
  })
})