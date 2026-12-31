import emitter from '../comm/Emitter';
import { Component, nextTick, onBeforeUnmount, Ref, ShallowRef } from 'vue';
import { buildDynCompName } from '../comm/Utils';
import {
  CompNameAndRouteName,
  RouteNameAndTabUK,
  RouteNameAndTabUKPromiseReslove,
} from '../typing';

/**
 * 通过路由名删除 keep-alive 缓存事件
 */
const removeKeepAliveCacheByRouteNameEvt = Symbol();
/**
 * 通过多个路由名删除 keep-alive 缓存事件
 *
 */
const removeKeepAliveCacheByMutilRouteNameEvt = Symbol();

/**
 * 删除keep-alive缓存。非compMutilTab模式的keep-alive缓存清除，只需传routeName即可。compMutilTab模式的keep-alive缓存清除，还需要传tabUK
 */
export function removeKeepAliveCache(routeNameAndTabUK: RouteNameAndTabUK) {
  return new Promise<void>((resolve, reject) => {
    const params: RouteNameAndTabUKPromiseReslove = {
      ...routeNameAndTabUK,
      reject,
      resolve,
    };
    emitter.emit(removeKeepAliveCacheByRouteNameEvt, params);
  });
}
/**
 * 删除多个keep-alive缓存。非compMutilTab模式的keep-alive缓存清除，只需传routeName即可。compMutilTab模式的keep-alive缓存清除，还需要传tabUK
 */
export function removeKeepAliveCacheMutil(
  routeNameAndTabUKArr: RouteNameAndTabUK[],
) {
  return new Promise<void>((resolve, reject) => {
    const params: MutilRouteNameAndTabUKPromiseReslove = {
      routeNameAndTabUKArr,
      reject,
      resolve,
    };
    emitter.emit(removeKeepAliveCacheByMutilRouteNameEvt, params);
  });
}

export interface MutilRouteNameAndTabUKPromiseReslove {
  routeNameAndTabUKArr: RouteNameAndTabUK[]
  resolve: () => void
  reject: (error: unknown) => void
}
export function useKeepAliveCacheRemove(
  include: Ref<string[]>,
  routeNameCompNameCacheMap: ShallowRef<Map<string, CompNameAndRouteName>>,
  dynCompNameCacheMap: ShallowRef<Map<string, Component>>,
) {
  /**
   * 删除keep-alive缓存。非compMutilTab模式的keep-alive缓存清除，只需传routeName即可。compMutilTab模式的keep-alive缓存清除，还需要传tabUK
   *
   * @param   {RouteNameAndTabUKPromiseReslove}  routeNameAndTabUK  [routeNameAndTabUK description]
   */
  function removeKeepAliveCacheEvtCall(
    routeNameAndTabUK: RouteNameAndTabUKPromiseReslove,
  ) {
    const { routeName, tabUK } = routeNameAndTabUK;
    const tmp = routeNameCompNameCacheMap.value.get(routeName);
    if (tmp) {
      // 非compMutilTab模式的keep-alive缓存清除
      include.value = include.value.filter(
        (compName) => compName !== tmp.compName,
      );
    }
    if (tabUK) {
      const dynCompName = buildDynCompName(tabUK);
      include.value = include.value.filter((compName) => compName !== dynCompName);
      // 清除自己缓存的动态组件实例(必须在nextTick中清除，否则清除完之后，界面重新渲染又会加入进来)
      nextTick(() => {
        dynCompNameCacheMap.value.delete(dynCompName);
      });
    }
  }
  function removeKeepAliveCacheEvtCallWrapper(
    routeNameAndTabUK: RouteNameAndTabUKPromiseReslove,
  ) {
    try {
      removeKeepAliveCacheEvtCall(routeNameAndTabUK);
      routeNameAndTabUK.resolve();
    } catch (error) {
      routeNameAndTabUK.reject(error);
    }
  }
  function doRemoveKeepAliveCacheEvtCall(routeNameAndTabUK: unknown) {
    removeKeepAliveCacheEvtCallWrapper(
      routeNameAndTabUK as RouteNameAndTabUKPromiseReslove,
    );
  }
  emitter.on(removeKeepAliveCacheByRouteNameEvt, doRemoveKeepAliveCacheEvtCall);

  function removeKeepAliveCacheMutilEvtCall(
    mutilRouteNameAndTabUK: MutilRouteNameAndTabUKPromiseReslove,
  ) {
    const { routeNameAndTabUKArr } = mutilRouteNameAndTabUK;
    if (routeNameAndTabUKArr && routeNameAndTabUKArr.length > 0) {
      const dynCompNameArr: string[] = [];
      let tmpInclude = include.value;
      routeNameAndTabUKArr.forEach((routeNameAndTabUK) => {
        const { routeName, tabUK } = routeNameAndTabUK;
        const tmp = routeNameCompNameCacheMap.value.get(routeName);
        if (tmp) {
          // 非compMutilTab模式的keep-alive缓存清除
          tmpInclude = tmpInclude.filter((compName) => compName !== tmp.compName);
        }
        if (tabUK) {
          const dynCompName = buildDynCompName(tabUK);
          tmpInclude = tmpInclude.filter((compName) => compName !== dynCompName);
          dynCompNameArr.push(dynCompName);
        }
      });
      include.value = tmpInclude;
      // 清除自己缓存的动态组件实例(必须在nextTick中清除，否则清除完之后，界面重新渲染又会加入进来)
      nextTick(() => {
        dynCompNameArr.forEach((dynCompName) => {
          dynCompNameCacheMap.value.delete(dynCompName);
        });
      });
    }
  }
  function removeKeepAliveCacheMutilEvtCallWrapper(
    mutilRouteNameAndTabUK: MutilRouteNameAndTabUKPromiseReslove,
  ) {
    try {
      removeKeepAliveCacheMutilEvtCall(mutilRouteNameAndTabUK);
      mutilRouteNameAndTabUK.resolve();
    } catch (error) {
      mutilRouteNameAndTabUK.reject(error);
    }
  }
  function doRemoveKeepAliveCacheMutilEvtCall(mutilRouteNameAndTabUK: unknown) {
    const params = mutilRouteNameAndTabUK as MutilRouteNameAndTabUKPromiseReslove;
    removeKeepAliveCacheMutilEvtCallWrapper(params);
  }
  emitter.on(
    removeKeepAliveCacheByMutilRouteNameEvt,
    doRemoveKeepAliveCacheMutilEvtCall,
  );
  onBeforeUnmount(() => {
    emitter.off(
      removeKeepAliveCacheByRouteNameEvt,
      doRemoveKeepAliveCacheEvtCall,
    );
    emitter.off(
      removeKeepAliveCacheByMutilRouteNameEvt,
      doRemoveKeepAliveCacheMutilEvtCall,
    );
  });
}
