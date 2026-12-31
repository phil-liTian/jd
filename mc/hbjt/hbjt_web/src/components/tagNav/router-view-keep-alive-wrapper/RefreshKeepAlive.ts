import emitter from '../comm/Emitter';
import { nextTick, onBeforeUnmount, Ref, ShallowRef } from 'vue';
import { useRouter } from 'vue-router';
import {
  buildDynCompName,
  getCustomRouteMateData,
  QUERY_PARAM_NAME_TAB_UK,
} from '../comm/Utils';
import {
  CompNameAndRouteName,
  RefreshInterceptor,
  RouteTransitionName,
} from '../typing';

const refreshRouteEvt = Symbol();

export function refreshRoute(refreshInterceptor?: RefreshInterceptor) {
  emitter.emit(refreshRouteEvt, refreshInterceptor);
}

let refreshTimeoutFlag: number | undefined;
export function useRefresh(
  showRouterView: Ref<boolean>,
  routeNameCompNameCacheMap: ShallowRef<Map<string, CompNameAndRouteName>>,
  include: Ref<string[]>,
  transitionName: Ref<RouteTransitionName>,
) {
  const $router = useRouter();
  function routeRefresh(refreshInterceptor?: RefreshInterceptor) {
    if (refreshTimeoutFlag !== undefined) {
      clearTimeout(refreshTimeoutFlag);
    }
    refreshTimeoutFlag = setTimeout(() => {
      const curRoute = $router.currentRoute.value;
      const curRouteName = curRoute.name as string;
      if (!curRouteName) return;

      const { query } = $router.currentRoute.value;
      let compName: undefined | string;
      if (query && query[QUERY_PARAM_NAME_TAB_UK]) {
        const tabUK = query[QUERY_PARAM_NAME_TAB_UK] as string;
        compName = buildDynCompName(tabUK);
      } else {
        const tmp = routeNameCompNameCacheMap.value.get(curRouteName);
        if (tmp) {
          compName = tmp.compName;
        }
      }
      // if (!compName) return; // bug-53580，不管是否keepAlive, 均刷新
      // 清除keep-alive缓存
      include.value = include.value.filter((item) => item !== compName);

      const { keepAlive } = getCustomRouteMateData(curRoute);
      // 清除组件实例
      showRouterView.value = false;
      // 备份路由切换动效名称
      const backTransitionName = transitionName.value;
      // 临时禁止路由切换动效
      transitionName.value = 'none';
      refreshInterceptor
        && refreshInterceptor.refreshBefore
        && refreshInterceptor.refreshBefore();
      nextTick(() => {
        // 重新创建组件实例
        showRouterView.value = true;
        if (keepAlive && compName) {
          include.value.push(compName);
        }
        refreshInterceptor
          && refreshInterceptor.refreshAfter
          && refreshInterceptor.refreshAfter();
      }).finally(() => {
        // 恢复路由切换动效
        transitionName.value = backTransitionName;
        refreshTimeoutFlag = undefined;
        refreshInterceptor
          && refreshInterceptor.refreshFinally
          && refreshInterceptor.refreshFinally();
      });
    }, 300);
  }

  function doRouteRefresh(refreshInterceptor: unknown) {
    routeRefresh(refreshInterceptor as RefreshInterceptor);
  }
  emitter.on(refreshRouteEvt, doRouteRefresh);
  onBeforeUnmount(() => {
    emitter.off(refreshRouteEvt, doRouteRefresh);
  });
  return { routeRefresh };
}
