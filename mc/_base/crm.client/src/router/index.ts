import { createRouter, createWebHistory } from 'vue-router'
import { routes } from 'vue-router/auto-routes'
import { setupLayouts } from 'virtual:generated-layouts'
import { getToken } from '@/utils/auth'
import { getLocales, validLocales } from '@/i18n'
import { useUserStore } from '@/stores/user'
import { getCurrentGroupIdText } from '@/utils/group'

export const router = createRouter({
  history: createWebHistory((import.meta as any).env.BASE_URL),
  routes: setupLayouts(routes),
  scrollBehavior(_to, _from, savedPosition) {
    if (savedPosition) {
      return savedPosition
    } else {
      return { top: 0 }
    }
  }
})

router.beforeEach(async (to, from, next) => {
  const hasToken = getToken()
  const isDev = import.meta.env.DEV
  console.log('to:', to)
  console.log(hasToken)
  if (to.meta.auth && !hasToken && !isDev) {
    // 页面需要权限，没有登录，跳转登录页（本地开发环境跳过）
    location.href = `${import.meta.env.VITE_LOGIN_URL}?callbackUrl=${encodeURIComponent(location.href)}`
    next(false)
  } else {
    // 已登录时加载权限列表（仅首次加载）
    if (hasToken || isDev) {
      const userStore = useUserStore()
      if (!userStore.permissions.length) {
        await userStore.loadPermissions()
      }

      // 避免 403 页面死循环
      if (to.name === 'forbidden') {
        next()
        return
      }
    }

    const currentLang = getLocales()
    const urlLang = to.query.lang as string

    // 集团参数：与 lang 同模式，以浏览器地址栏为准强制同步，站内跳转/切换页面不能丢集团
    const currentGroupIdText = getCurrentGroupIdText()
    const urlGroupId = to.query.groupId as string
    if (currentGroupIdText === null) {
      // 地址栏没有集团：剔除路由上的集团参数（不允许靠老 query 残留定位集团）
      if (urlGroupId !== undefined) {
        const newQuery = { ...to.query }
        delete newQuery.groupId
        next({ ...to, query: newQuery })
        return
      }
    } else if (urlGroupId !== currentGroupIdText) {
      next({ ...to, query: { ...to.query, groupId: currentGroupIdText } })
      return
    }

    // 如果URL中没有语言参数，或者语言参数不合法，则添加当前语言
    if (!urlLang || !validLocales(urlLang)) {
      // 保留原有的查询参数，只添加或更新lang参数
      const newQuery = { ...to.query, lang: currentLang }
      next({ ...to, query: newQuery })
      return
    }
    
    // 如果URL中的语言与当前语言不一致，更新当前语言
    if (urlLang !== currentLang) {
      localStorage.setItem('language', urlLang)
      // 这里不立即刷新，让应用继续渲染，语言会在下次路由时生效
    }
  }
  
  next()
})
