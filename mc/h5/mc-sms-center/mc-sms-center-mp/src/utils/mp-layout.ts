/*
 * @Author: phil
 * @Date: 2026-01-22 20:41:18
 */
import { routes } from '@/router/index'
import router from '@/router/index'
import store from '@/store'

interface RoutePath {
  fullPath: string
  meta: any
}

interface SubmenuClickEvent extends Event {
  detail: {
    url: string
  }
}

interface MenuLoadedEvent extends Event {
  detail: {
    menuList: any[]
  }
}

// 拼接路由路径的函数
function concatRoutePaths(routes: any[]): RoutePath[] {
  const fullPaths: RoutePath[] = []

  function processRoute(route: any, parentPath = '') {
    if (route.children && route.children.length > 0) {
      route.children.forEach((child: any) => {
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

  routes.forEach((route: any) => {
    processRoute(route, route.path || '')
  })

  return fullPaths
}

const fullRoutePaths = concatRoutePaths(routes)

document.addEventListener('submenu-click', (event) => {
  const { url } = (event as SubmenuClickEvent).detail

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
        .catch((err: any) => {
          console.error('路由跳转失败:', err)
        })
      break
    }
  }
})

document.addEventListener('menu-loaded', (event) => {
  const { menuList } = (event as MenuLoadedEvent).detail

  if (menuList && menuList.length > 0) {
    store.dispatch('user/setMenu', { MenuList: menuList })
  }
})
