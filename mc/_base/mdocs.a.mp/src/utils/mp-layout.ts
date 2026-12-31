import type { RouteRecordRaw } from 'vue-router'
import { routes as constantRoutes } from '../router/index'
import router from '../router/index'
import store from '../store'

interface FullRoutePath {
  fullPath: string
  meta: Record<string, unknown>
}

// 拼接路由路径的函数
function concatRoutePaths(routes: Array<RouteRecordRaw>): FullRoutePath[] {
  const fullPaths: FullRoutePath[] = []

  function processRoute(route: RouteRecordRaw, parentPath = '') {
    // 如果有children，处理每个子路由
    if (route.children && route.children.length > 0) {
      route.children.forEach((child) => {
        // 拼接父路径和子路径
        const fullPath = parentPath + '/' + (child.path || '')

        fullPaths.push({
          fullPath,
          meta: child.meta || {},
        })

        // 递归处理子路由的children
        if (child.children && child.children.length > 0) {
          processRoute(child, fullPath + '/')
        }
      })
    }
  }

  // 处理所有路由
  routes.forEach((route) => {
    processRoute(route, route.path || '')
  })

  return fullPaths
}

// 获取所有完整路径
const fullRoutePaths = concatRoutePaths(constantRoutes)

document.addEventListener('submenu-click', (event: Event) => {
  const { url } = (event as CustomEvent<{ url: string }>).detail

  // 检查URL是否包含拼接后的路径
  for (const item of fullRoutePaths) {
    if (url && url.includes(item.fullPath)) {
      // 分离路径和查询参数
      const [, queryString] = url.split('?')

      // 解析查询参数
      let query: Record<string, string> = {}
      if (queryString) {
        const params = new URLSearchParams(queryString)
        query = Object.fromEntries(params.entries())
      }

      // 使用router.push跳转，包含查询参数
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

  // 使用store的setMenu方法设置菜单内容
  if (menuList && menuList.length > 0) {
    store.dispatch('user/setMenu', { menuList })
  }
})
