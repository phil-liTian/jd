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
  appId: '5', // 商场层：5, 运营层4, 集团层15,40商户层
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

  const tempmallid = to.query.MallID || to.query.mallID || to.query.mallid || to.query.mallId || 0
  const permission: any = to.meta.permission
  const mallId = Number(tempmallid)
  //公共层面带有pcl
  const ispcl = to.query.ispcl === '1' 
  menu_data.mallId = mallId
  menu_data.siteId = to.meta.siteId
  menu_data.groupId =
    to.query.GroupId ||
    to.query.GroupID ||
    to.query.Groupid ||
    to.query.groupID ||
    to.query.groupid ||
    to.query.groupId ||
    to.query.groupID ||
    to.query.mgroupID ||
    to.query.mgroupId ||
    to.query.mgroupid
      ? Number(to.query.mgroupID || to.query.mgroupId || to.query.mgroupid)
      : 0
  const shopId = to.query.shopID || to.query.shopid || to.query.ShopId || to.query.ShopID || 0
  if (to.meta.appId) {
    menu_data.appId = to.meta.appId
  }
 if (menu_data.groupId > 0 && to.meta.g_appId) {
    menu_data.appId = to.meta.g_appId
  } else if (mallId > 0 && to.meta.appId && shopId == 0) {
    menu_data.appId = to.meta.appId
  }else if(shopId > 0 && to.meta.s_appId){
    menu_data.appId = to.meta.s_appId
  } else if(ispcl){
    //公共层为运营层面
    menu_data.appId = 4
  }
  menu_data.shopId = shopId
  await store.dispatch('user/setMallId', mallId)
  //  if (!isNullOrEmpty(menu_data.groupId)) {
  await store.dispatch('user/setGroupId', menu_data.groupId)
  await store.dispatch('user/setShopId', shopId)

  // }
  if (hasToken) {
    if (to.path === '/login') {
      next({ path: '/' })
      NProgress.done()
    } else {
      const hasGetMenu = store.getters.menus ? store.getters.menus[menu_data.appId] : {}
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
          // await store.dispatch('user/getMenu', menu_data)
          mallId && (await store.dispatch('user/getBasic', mallId ? { MallID: mallId } : {}))

          if (!name) {
            await store.dispatch('user/getUserInfo', {})
            await store.dispatch('settings/changeEnv', location.host)
            await store.dispatch('user/getPermission')
            if (mallId > 0) {
              await store.dispatch('user/getMallConfig', { MallID: mallId })
            }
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
          location.href = `${config.local}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`
          NProgress.done()
        }
      }
    }
  } else {
    location.href = `${config.local}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`
  }
})
