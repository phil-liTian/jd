import type { RouteRecordRaw } from 'vue-router'
import router, { routes } from '../router/index'
import store from '../stores/index'

interface FullRoutePath {
  fullPath: string
  meta: Record<string, any>
}

// 拼接路由路径，展开嵌套子路由
function concatRoutePaths(routeList: Array<RouteRecordRaw>): FullRoutePath[] {
  const fullPaths: FullRoutePath[] = []

  function processRoute(route: RouteRecordRaw, parentPath = '') {
    if (route.children && route.children.length > 0) {
      route.children.forEach((child) => {
        const fullPath = parentPath + '/' + (child.path || '')

        fullPaths.push({
          fullPath,
          meta: child.meta || {},
        })

        if (child.children && child.children.length > 0) {
          processRoute(child, fullPath + '/')
        }
      })
    } else {
      fullPaths.push({
        fullPath: parentPath || route.path || '',
        meta: route.meta || {},
      })
    }
  }

  routeList.forEach((route) => {
    processRoute(route, route.path || '')
  })

  return fullPaths
}

const fullRoutePaths = concatRoutePaths(routes)

// 布局菜单点击 -> 路由跳转
document.addEventListener('submenu-click', (event: Event) => {
  const { url } = (event as CustomEvent).detail || {}

  for (const item of fullRoutePaths) {
    if (url && item.fullPath && url.includes(item.fullPath)) {
      const [, queryString] = url.split('?')

      let query: Record<string, string> = {}
      if (queryString) {
        const params = new URLSearchParams(queryString)
        query = Object.fromEntries(params.entries())
      }

      router
        .push({
          path: item.fullPath,
          query,
        })
        .catch((err) => {
          console.error('路由跳转失败:', err)
        })
      break
    }
  }
})

// 布局菜单加载完成 -> 写入 store
document.addEventListener('menu-loaded', (event: Event) => {
  const { menuList, sysInfo } = (event as CustomEvent).detail || {}

  if (menuList && menuList.length > 0) {
    store.dispatch('user/setMenu', { menuList, sysInfo })
  }
})
