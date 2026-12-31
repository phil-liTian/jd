import { CompNameAndRouteName } from '../typing';
import { Ref, ShallowRef } from 'vue';
import {
  onBeforeRouteUpdate,
  RouteLocationNormalized,
  useRoute,
} from 'vue-router';
import {
  getCompNameFromRouteLocationNormalizedCacheWrapper,
  getCustomRouteMateData,

} from '../comm/Utils';

export function useCustomOnBeforeRouteUpdate(
  include: Ref<string[]>,
  routeNameCompNameCacheMap: ShallowRef<Map<string, CompNameAndRouteName>>,
  routeNameArr: Ref<string[]>,
) {
  const $route = useRoute();

  addKeepAliveCache($route);
  watch($route, async (val, old) => {
    await addKeepAliveCache(val);
  })

  onBeforeRouteUpdate(async (to) => {
    // console.log('addKeepAliveCache');
    // await addKeepAliveCache(to);
  });

  async function addKeepAliveCache(route: RouteLocationNormalized) {
    const routeName = route.name as string;
    if (!routeName) return;
    if (!routeNameArr.value.includes(routeName)) return;

    const { keepAlive } = getCustomRouteMateData(route);

    if (keepAlive) {
      const routeNameCompName = await getCompNameFromRouteLocationNormalizedCacheWrapper(
        route,
        routeNameCompNameCacheMap.value,
      );

      if (routeNameCompName) {
        if (!include.value.includes(routeNameCompName.compName)) {
          include.value.push(routeNameCompName.compName);
        }
      }
    }
  }
}
