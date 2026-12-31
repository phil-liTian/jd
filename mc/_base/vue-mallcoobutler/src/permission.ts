import router from './router'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import checkPermission from '@/utils/permission'
import { showToast } from '@nutui/nutui'
import { gotoLogin } from '@/utils/login'

NProgress.configure({ showSpinner: false })
/**
 * 路由层级 (不同层级获取不同menu, 进行重置)
 * 运营  AppID: 4
 * 集团  AppID: 15
 * 商场  AppID: 5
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
  appId: '5', // 商场层：5, 运营层4
  siteId: 0, // 101
  groupId: 0, // 集团层
  subGroupId: 0,
  mallId: 0,
  shopId: 0,
}

const setTitle = to => {
  const { titleOption, titleProp, title } = to.meta
  if (titleOption && titleProp) {
    to.meta.title = titleOption[to.query[titleProp]] || title
  }
}

router.afterEach(() => {
  NProgress.done()
})

// URL 部分 mgroupID mallID
router.beforeEach(async (to, from, next) => {
  useUserStore().removeRequest() // 清除上个页面未请求完成的请求

  NProgress.start()
  setTitle(to)
  document.title = `${to.meta.title || ''}`
  const hasToken = useUserStore().token

  const tempmallid = to.query.mallID || to.query.mallID || to.query.mallid || to.query.mallId || to.query.projectId || to.query.mid
  const permisstion: any = to.meta.permission
  const mallId = Number(tempmallid)
  const shopID = to.query.shopID || to.query.shopID
  menu_data.mallId = mallId
  menu_data.shopId = shopID ? Number(shopID) : 0
  if (to.meta.appId) {
    menu_data.appId = to.meta.appId
  }

  await useUserStore().getweixinConfigOuth(to.query) //获取微信配置和环境变量

  if (hasToken) {
    if (to.path === '/login') {
      next({ path: '/' })
      NProgress.done()
    } else {
      // 用户name
      const name = useUserStore().name
      try {
        if (!name) {
          await useUserStore().getUserInfo()
          await useUserStore().getPermission()
        }
        if (permisstion) {
          if (permisstion.some((item: any) => checkPermission(item))) {
            next()
          } else {
            showToast.fail('无访问权限')
            next(false)
          }
        } else {
          next()
        }
      } catch (error: any) {
        // await store.dispatch('user/resetToken')
        showToast.fail(error || '出现错误了')
        gotoLogin()
        NProgress.done()
      }
    }
  } else {
    gotoLogin()
  }
})
