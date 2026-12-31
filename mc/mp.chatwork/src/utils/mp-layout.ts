import router from '@/router'
import store from '@/store'

// 拼接路由路径的函数
function concatRoutePaths(routes: any[]) {
  const fullPaths: Array<{ fullPath: string; meta: any }> = []

  function processRoute(route: any, parentPath: string = '') {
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

// 获取所有路由配置
function getAllRoutes() {
  const routes = router.getRoutes()
  return concatRoutePaths(routes)
}

// 处理子菜单点击事件
document.addEventListener('submenu-click', (event: any) => {
  const { url } = event.detail

  if (!url) return

  const allRoutes = getAllRoutes()

  for (const item of allRoutes) {
    if (url.includes(item.fullPath)) {
      const [, queryString] = url.split('?')

      let query = {}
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

// 处理菜单加载完成事件
document.addEventListener('menu-loaded', (event: any) => {
  const { menuList } = event.detail

  if (menuList && menuList.length > 0) {
    store.dispatch('user/setMenu', { MenuList: menuList })
  }
})

// 导出函数供外部使用
export function initMpLayout() {
  console.log('mp-layout 初始化完成')
}
