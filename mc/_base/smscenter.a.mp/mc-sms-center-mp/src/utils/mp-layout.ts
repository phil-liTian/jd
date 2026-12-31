import { RouteRecordRaw } from 'vue-router'
import { routes as constantRoutes } from '../router/index'
import router from '../router/index'
import store from'../store'

interface FullRoutePath {
  fullPath: string
  meta: Record<string, unknown>
}

// 拼接路由路径的函数
function concatRoutePaths(routes: Array<RouteRecordRaw>): FullRoutePath[] {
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
    }
  }

  routes.forEach((route) => {
    processRoute(route, route.path || '')
  })

  return fullPaths
}

const fullRoutePaths = concatRoutePaths(constantRoutes)

document.addEventListener('submenu-click', (event: Event) => {
  const { url } = (event as CustomEvent<{ url: string }>).detail

  for (const item of fullRoutePaths) {
    if (url && url.includes(item.fullPath)) {
      const [, queryString] = url.split('?')

      let query: Record<string, string> = {}
      if (queryString) {
        const params = new URLSearchParams(queryString)
        query = Object.fromEntries(params.entries())
      }

      router
        .push({
          path: item.fullPath,
          query: query,
        })
        .catch((err) => {
          console.error('路由跳转失败:', err)
        })
      break
    }
  }
})

document.addEventListener('menu-loaded', (event: Event) => {
  const { menuList } = (event as CustomEvent<{ menuList: unknown[] }>).detail

  if (menuList && menuList.length > 0) {
    store.dispatch('user/setMenu', { menuList })
  }
})