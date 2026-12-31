import router from './router'
import NProgress from 'nprogress'
import { getToken } from '@/utils/auth'
import config from '@/utils/config'
import useGlobalStore from '@/stores/global'
import checkPermission from '@/utils/permission'
import { ElMessageBox } from 'element-plus'

router.beforeEach(async (to: any, from: any, next) => {
  const permission: any = to.meta.permission
  const globalStore = useGlobalStore()

  // 未登录,去登录
  if (!getToken()) {
    location.href = `${config.local}/a/passport/mclogin?callbackUrl=${encodeURIComponent(location.href)}`
    NProgress.done()
    return
  }
  
  // 没有用户信息,获取用户信息
  if (!globalStore.baseInfo && to.query.projectID) {
    await globalStore.fetchBaseInfo({
      projectID: to.query.projectID,
    })
  }

  document.title = to.meta.title || '智能营销'

  if (router.hasRoute(to.name)) {
    if (permission) {
      // 判断页面权限,没有权限不支持访问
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
    if (to.name !== 'list') {
      next({ name: 'list' })
    } else {
      next()
    }
  }
})

router.afterEach(() => {
  NProgress.done()
})

/* catch preload event */
window.addEventListener('vite:preloadError', () => {
  ElMessageBox.confirm('有新的更新,请刷新页面后重试', '温馨提示', {
    type: 'warning',
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    roundButton: true,
    showCancelButton: false,
    showClose: false,
  })
    .then(() => {
      window.location.reload()
    })
    .catch((res) => {})
})
