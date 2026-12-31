import router from './router'
import store from './store'
import NProgress from 'nprogress' // progress bar
import 'nprogress/nprogress.css' // progress bar style
import { getToken } from '@/utils/auth' // get token from cookie
import BI_config from '@/utils/config'
import commonJs from '@/script/common.js'

NProgress.configure({ showSpinner: false }) // NProgress Configuration

router.beforeEach(async (to, from, next) => {
  // start progress bar
  NProgress.start()
  // determine whether the user has logged in
  const hasToken = getToken()

  // 如果是跳转
  if (from.hash) {
    store.commit('setFullPath', to.fullPath)
  }

  if (hasToken) {
    // 根据路由code 找到菜单 查看菜单销控
    const defaultMenus = store.state.defaultMenus
    if (defaultMenus.length > 0) {
      commonJs._salejudge(to)
    }
    if (from.query && (from.query.projectID || from.query.projectId) && !(to.query && (to.query.projectID || to.query.projectId))) {
      next({ path: to.fullPath, query: { ...to.query, projectID: from.query.projectID || from.query.projectId } })
    } else {
      next()
    }
  } else {
    location.href = `${BI_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach((to, from) => {
  // finish progress bar
  NProgress.done()
  window.microApp?.dispatch({
    type: 'updateRoute',
    data: {
      to,
    },
  })
})
