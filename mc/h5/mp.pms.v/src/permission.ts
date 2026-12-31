import router from './router'
import store from './store'
import { ElMessage } from 'element-plus'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/auth'
import checkPermission from '@/utils/permission'

NProgress.configure({ showSpinner: false })
interface menuO {
  appId: string | any
  siteId: number | any
  groupId: number
  subGroupId: number
  mallId: number
  shopId: number
  cbId: string | any
}

const menu_data: menuO = {
  appId: '4', // 商场层：5, 运营层：4，客户层：18
  siteId: 102, // 101
  groupId: 0,
  subGroupId: 0,
  mallId: 0,
  shopId: 0,
  cbId: '',
}

const setTitle = (to: any) => {
  const { titleOption, titleProp, title } = to.meta
  if (titleOption && titleProp) {
    to.meta.title = titleOption[to.query[titleProp]] || title
  }
}
const setPermisstion = (to: any) => {
  const { titleProp, type, permisstions, permisstion, otherPermisstion } = to.meta
  if (type && otherPermisstion) {
    return to.query[type] == 1 ? otherPermisstion : permisstion
  }
  if (titleProp && permisstions) {
    return permisstions[to.query[titleProp]]
  }
  return permisstion
}
const setActiveMenu = (to: any) => {
  const { titleProp } = to.meta
  if (titleProp) {
    return to.query[titleProp] === 'approvechild' || to.query[titleProp] === 'maintchild' ? 'ProductManage' : to.meta.activeMenu
  }
  return to.meta.activeMenu
}

router.beforeEach(async (to, from, next) => {
  NProgress.start()
  setTitle(to)
  to.meta.activeMenu = setActiveMenu(to)
  document.title = `${to.meta.title || ''} - 互动商场管理系统`
  const hasToken = getToken()

  const tempmallid = to.query.mallID || to.query.mallID || to.query.mallid || to.query.mallId
  let permisstion: any = setPermisstion(to)
  const mallId = Number(tempmallid)

  menu_data.mallId = mallId

  if (to.meta.appId) {
    menu_data.appId = to.meta.appId
  }

  if (to.meta.siteId) {
    menu_data.siteId = to.meta.siteId
  }

  await store.dispatch('user/setMallId', mallId)

  if (hasToken) {
    if (to.path === '/login') {
      next({ path: '/' })
      NProgress.done()
    } else {
      const hasGetMenu = store.getters.menus
      const menu_data_s = store.getters.menu_data_s
      // console.log('menu_data_s',hasGetMenu, menu_data_s);
      // 用户name
      const name = store.getters.name
      next()
      if (hasGetMenu && menu_data_s.appId == menu_data.appId) {
        next()
      } else {
        try {
          if (menu_data.appId == 18) {
            menu_data.cbId = to.query.customerid
          }
          const { menuList = [] } = await store.dispatch('user/getMenu', menu_data)
          mallId && (await store.dispatch('user/getBasic', mallId ? { MallID: mallId } : {}))

          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission', menu_data.siteId)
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
          location.href = `${process.env.VUE_APP_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${process.env.VUE_APP_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  NProgress.done()
})
