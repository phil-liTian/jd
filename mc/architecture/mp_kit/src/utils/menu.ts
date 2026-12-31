import type { RouteRecordRaw } from 'vue-router'

export function generateMenuTree(routes: RouteRecordRaw[], permissions: string[]): MenuItem[] {
  const hasPermission = (route: RouteRecordRaw): boolean => {
    const required = route.meta?.permission as string | undefined
    if (!required) return true
    return permissions.includes(required)
  }

  const filterRoutes = (routeList: RouteRecordRaw[]): MenuItem[] => {
    return routeList
      .filter(route => !route.meta?.hidden && route.meta?.title && hasPermission(route))
      .map(route => ({
        path: route.path,
        name: route.name as string,
        meta: {
          title: route.meta?.title as string,
          icon: route.meta?.icon as string | undefined,
          permission: route.meta?.permission as string | undefined,
          hidden: route.meta?.hidden as boolean | undefined,
        },
        children: route.children ? filterRoutes(route.children) : undefined,
      }))
      .filter(menu => !menu.children || menu.children.length > 0)
  }

  return filterRoutes(routes)
}
