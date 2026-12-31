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

  if (hasToken) {
    // 根据路由code 找到菜单 查看菜单销控
    const defaultMenus = store.state.defaultMenus
    if (defaultMenus.length > 0) {
      commonJs._salejudge(to)
    }
    next()
  } else {
    location.href = `${BI_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

router.afterEach(() => {
  // finish progress bar
  NProgress.done()
})
