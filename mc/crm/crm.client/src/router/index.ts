import { createRouter, createWebHistory } from 'vue-router'
import { routes } from 'vue-router/auto-routes'
import { setupLayouts } from 'virtual:generated-layouts'
import { getToken } from '@/utils/auth'
import { getLocales, validLocales } from '@/i18n'
import { useUserStore } from '@/stores/user'
import { getCurrentGroupIdText } from '@/utils/group'
import { isChunkLoadError, reloadForChunkLost } from '@/chunk-lost-reload'

export const router = createRouter({
  history: createWebHistory((import.meta as any).env.BASE_URL),
  routes: [
    ...setupLayouts(routes),
    // 深链路径拼错或被裁剪过度（如 /operation/account/acustom 裸路径）时 vue-router 零匹配，
    // 主内容区静默空白且无任何提示；兜底重定向回首页，由首页自行按现有逻辑渲染。
    { path: '/:pathMatch(.*)*', redirect: '/' }
  ],
  scrollBehavior(_to, _from, savedPosition) {
    if (savedPosition) {
      return savedPosition
    } else {
      return { top: 0 }
    }
  }
})

// 路由懒加载 chunk 在发版后被替换下线时，跳转会拿到动态 import 失败；
// 该错误会被 vue-router 吞在导航流程里而不进 unhandledrejection，这里显式兜底刷新
router.onError((error) => {
  if (isChunkLoadError(error)) {
    reloadForChunkLost(`router.onError: ${error.message || error}`)
  }
})

router.beforeEach(async (to, from, next) => {
  const hasToken = getToken()
  const isDev = import.meta.env.DEV
  if (to.meta.auth && !hasToken && !isDev) {
    // 页面需要权限，没有登录，跳转登录页（本地开发环境跳过）
    location.href = `${import.meta.env.VITE_LOGIN_URL}?callbackUrl=${encodeURIComponent(location.href)}`
    next(false)
  } else {
    // 已登录时加载权限列表（仅首次加载）
    if (hasToken || isDev) {
      const userStore = useUserStore()
      if (!userStore.permissions.length) {
        // 权限列表加载不允许绑架首次导航：深链冷启动时该接口一旦挂起/慢，
        // 主内容区会被长时间空白（axios 50s 超时才兜底），用户感知为「页面永远不挂载」。
        // 竞态等待 2s 覆盖正常网况；超时先放行渲染，权限到达后组件内 checkPermission
        // 读取响应式 store，权限按钮会随后自动出现。
        await Promise.race([
          userStore.loadPermissions(),
          new Promise((resolve) => setTimeout(resolve, 2000))
        ])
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
