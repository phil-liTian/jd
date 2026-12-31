import router from './router'
import store from './store'
import { Message } from 'element-ui'
import NProgress from 'nprogress' // progress bar
import 'nprogress/nprogress.css' // progress bar style

import { getToken } from '@/utils/auth' // get token from cookie
import mp_menu from '@/utils/mp_menu'
import { checkMenu } from '@/utils/checkmenu'
import config from '@/utils/config'

NProgress.configure({
  showSpinner: false,
}) // NProgress Configuration

const menu_data = {
  SiteID: 57,
  AppID: 7,
  GroupID: 0,
  MallID: 0,
}

const appId = menu_data.AppID

// URL 部分 mgroupID mallID shopID
router.beforeEach(async (to, from, next) => {
  console.log(to)
  const reg = /^\/auth\/(?:index|Index)$/i
  if (reg.test(to.path)) {
    next()
    return
  }
  // start progress bar
  NProgress.start()
  const { appID: urlAppId, mgroupID } = to.query
  const rightTitle = ['4', '15'].includes(urlAppId) ? '互动项目系统' : '后台用户管理系统'

  document.title = `${to.meta.title || ''} -` + rightTitle

  // determine whether the user has logged in
  const hasToken = getToken()

  await store.dispatch('user/setAppid', urlAppId || appId)
  await store.dispatch('user/setGroupId', mgroupID)

  if (hasToken) {
    // 用户name
    const name = store.getters.name;
    // get user info
    if (!name) {
      await store.dispatch("user/getCurrentUser", {});
    }
    try {

      if (!name) {
        await store.dispatch("settings/changeEnv", location.host);
        await store.dispatch("user/getPermission");
      }
      next();
    } catch (error) {
      Message({
        message: error || "Error",
        type: "error",
        duration: 1 * 1000,
        onClose: () => {
          const href = window.MallcooApi.loginUrl;
          location.href = href || `${config.login
            }/login?callbackUrl=${encodeURIComponent(location.href)}`;
        }

      });
      NProgress.done();
    }
  } else {
    if (to.path === '/gologin/index') {
      await store.dispatch('settings/changeEnv', location.host)
      next()
    } else {
      const href = window.MallcooApi.loginUrl
      location.href = href || `${config.login}/login?callbackUrl=${encodeURIComponent(location.href)}`
    }
  }
})

router.afterEach(() => {
  // finish progress bar
  NProgress.done()
})
