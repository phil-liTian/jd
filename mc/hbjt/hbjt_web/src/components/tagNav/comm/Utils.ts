import { CompNameAndRouteName, CustomRouteMetaData } from '../typing'
import {
  LocationQuery,
  RouteComponent,
  RouteLocationNormalized,
  RouteMeta,
} from 'vue-router'

export const QUERY_PARAM_NAME_COMP_MUTIL_TAB = '__compMutilTab'
export const QUERY_PARAM_NAME_TAB_UK = '__tabUK'

export function buildDynCompName(tabUK: string) {
  return `DynCompName${tabUK.toUpperCase()}`
}
export function getTabUkFromQuery(query: LocationQuery) {
  const tabUK = query[QUERY_PARAM_NAME_TAB_UK]
  if (!tabUK) {
    throw new Error('当前query参数中必须包含: tabUK')
  }
  return tabUK.toString()
}
export function buildCompNameFromLocationQuery(query: LocationQuery) {
  const tabUK = getTabUkFromQuery(query)
  return buildDynCompName(tabUK)
}

/**
 * 是否启用了同一组件打开多个tab的模式
 *
 * @param   {LocationQuery}  query  [query description]
 *
 * @return  {[type]}                [return description]
 */
export function isEnableCompMutilTabMode(query: LocationQuery) {
  if (
    query[QUERY_PARAM_NAME_COMP_MUTIL_TAB] &&
    query[QUERY_PARAM_NAME_COMP_MUTIL_TAB].toString().toLowerCase() ===
      'true' &&
    query[QUERY_PARAM_NAME_TAB_UK]
  ) {
    return true
  }
  return false
}

/**
 * 从路由配置中获取vue组件名相关信息
 * @return  {[type]} 如果路由配置中没有name配置，则直接返回void, 如果路由的query参数中newTab为true且tabUK有值，则vue组件名根据tabUK生成，否则 vue组件名为实际的组件名
 */
export async function getCompNameFromRouteLocationNormalizedWrapper(
  route: RouteLocationNormalized
): Promise<CompNameAndRouteName | undefined> {
  const routeName = route.name as string
  if (!routeName) return

  const customMetaData = getCustomRouteMateData(route)
  if (isEnableCompMutilTabMode(route.query)) {
    return {
      routeName,
      compName: buildCompNameFromLocationQuery(route.query),
      ...customMetaData,
    }
  } else {
    return getCompNameRouteNameFromRouteLocationNormalized(route)
  }
}

/**
 * 从路由配置中获取vue组件名相关信息
 *
 * @return  {[type]}  如果路由配置中没有name配置，则直接返回void, 如果路由的query参数中newTab为true且tabUK有值，则vue组件名根据tabUK生成，否则 vue组件名为实际的组件名
 */
export async function getCompNameFromRouteLocationNormalizedCacheWrapper(
  route: RouteLocationNormalized,
  routeNameCompNameCacheMap: Map<string, CompNameAndRouteName>
) {
  const routeName = route.name as string
  if (!routeName) return

  // 先从缓存中获取
  let routeNameCompName = routeNameCompNameCacheMap.get(routeName)
  const enableCompMutilTabMode = isEnableCompMutilTabMode(route.query)
  if (enableCompMutilTabMode || !routeNameCompName) {
    // 缓存中未获取到或当前启用了同一组件打开多个tab的模式，则总是获取最新的数据
    routeNameCompName = await getCompNameFromRouteLocationNormalizedWrapper(
      route
    )
  }

  if (routeNameCompName && !enableCompMutilTabMode) {
    // 只有未启用同一组件打开多个tab的模式时才缓存，因为该模式启用时，使用的组件是动态名组件（组件动态名生成方式是根据当前query参数的 tabUK 生成的）。所以无需缓存路由与组件之间的配置关系
    routeNameCompNameCacheMap.set(
      routeNameCompName.routeName,
      routeNameCompName
    )
  }
  return routeNameCompName
}

export function getDataFromRouteMeta<T>(
  meta: RouteMeta,
  fieldName: string,
  defaultVal: T
): T {
  const val = meta[fieldName]
  if (val === undefined || val === null) {
    return defaultVal
  } else {
    return val as T
  }
}

/**
 * 从路由组件中获取真实的组件名
 *
 * 暂时发现 RouteComponent 有两种情况：
 * 一. RouteComponent 就是一个 vue 的 Component, 此时又分为两种情况：
 *      1. vue组件未定义组件name：那么vue会自动根据文件名生成组件名，并放入 `__name` 属性
 *      2. vue组件定义了组件name: 那么此时要取 name 值，则直接访问 name 属性即可
 * 二. RouteComponent 是一个函数。此时的路由引入方式为: `component: () => import('@/pages/Home.vue')`
 *     要获取到这个函数表示组件的组件名，需要先执行这个函数，执行这个函数会返回一个Promise值，Promise的内容
 *     就是组件对象，这个组件对象的name获取也像上面一的情况一样，需要分为两种情况获取
 *
 * @param   {RouteComponent<string>}  routeComp  路由组件
 *
 * @return  {Promise<string>}                    组件名
 */
async function getCompName(routeComp: RouteComponent): Promise<string> {
  let tmp = routeComp
  if (tmp instanceof Function) {
    // @ts-ignore
    tmp = await routeComp()
    // @ts-ignore
    return tmp.default.name || tmp.default.__name
  } else {
    // @ts-ignore
    return tmp.name || tmp.__name
  }
}

export function getCustomRouteMateData(
  route: RouteLocationNormalized
): CustomRouteMetaData {
  const closeAble = getDataFromRouteMeta(route.meta, 'closeAble', true)
  const keepAlive = getDataFromRouteMeta(route.meta, 'keepAlive', true)
  return { closeAble, keepAlive }
}
export async function getCompNameRouteNameFromRouteLocationNormalized(
  route: RouteLocationNormalized
): Promise<CompNameAndRouteName | undefined> {
  const routeName = route.name as string
  if (!routeName) return

  const matchedRouteArr = route.matched
  for (const routeInfo of matchedRouteArr) {
    if (routeInfo.name === routeName) {
      /*
            important: 当SFC的组件定义中有使用name属性指定组件名时, routeInfo.components?.default?.name 可以取到值
            important: 当SFC的组件定义中没使用name属性指定组件名时, routeInfo.components?.default?.name 取不到值，vue 3.2.34 或以上的版本会自动根据文件名生成对应的name，但该name在__name上
             */
      if (!routeInfo.components || !routeInfo.components.default) {
        console.warn(`路由[ ${routeInfo.name.toString()} ]未映射vue组件`)
        return undefined
      }
      const compName = await getCompName(routeInfo.components.default)
      if (!compName) {
        console.warn(
          `未从路由[ ${routeInfo.name.toString()} ]中获取到对应vue组件名`
        )
        return undefined
      }
      const customMetaData = getCustomRouteMateData(route)
      return { compName, routeName, ...customMetaData }
    }
  }
}
